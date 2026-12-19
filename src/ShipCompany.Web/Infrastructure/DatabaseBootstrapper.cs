using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Web.Infrastructure;

public enum DatabaseState
{
    Unknown,
    NoServer,
    SchemaIncomplete,
    Ready
}

public static class DatabaseBootstrapper
{
    private static readonly object Gate = new();
    private static bool _completed;

    public static DatabaseState State { get; private set; } = DatabaseState.Unknown;

    public static string? LastError { get; private set; }

    public static bool DemoMode { get; private set; }

    private static bool _probed;
    private static string? _reachable;

    /// <summary>
    /// Runs before the app is built: when no SQL Server instance answers on this PC the
    /// DbContext is swapped to an in-memory store seeded with demo data, so every screen
    /// keeps working (clearly labelled as demo). Returns true when demo mode is active.
    /// The reachability probe runs once per process; the DbContext swap runs per host.
    /// </summary>
    public static bool TryEnableDemoFallback(IServiceCollection services, IConfiguration configuration, ILogger? logger = null)
    {
        logger ??= NullLogger.Instance;
        var demo = false;
        lock (Gate)
        {
            if (!_probed)
            {
                _probed = true;
                _reachable = FindReachable(configuration, logger);
            }

            demo = _reachable is null;
            if (demo)
            {
                DemoMode = true;
            }
        }

        if (!demo)
        {
            return false;
        }

        State = DatabaseState.NoServer;
        var stale = services
            .Where(d => d.ServiceType == typeof(DbContextOptions<ShipCompanyDbContext>) || d.ServiceType == typeof(ShipCompanyDbContext))
            .ToList();
        foreach (var descriptor in stale)
        {
            services.Remove(descriptor);
        }

        services.AddDbContext<ShipCompanyDbContext>(options => options.UseInMemoryDatabase("ShipCompanyDemo"));
        logger.LogWarning("No SQL Server instance answered on this PC. Starting in DEMO MODE with sample data.");
        return true;
    }

    private static string? FindReachable(IConfiguration configuration, ILogger logger)
    {
        var configured = configuration.GetConnectionString("DefaultConnection");
        var candidates = new List<string>();
        if (!string.IsNullOrWhiteSpace(configured))
        {
            candidates.Add(configured);
        }

        candidates.Add("Server=localhost;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=(local);Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=.\\SQLEXPRESS;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=(localdb)\\MSSQLLocalDB;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=np:\\\\localhost\\pipe\\sql\\query;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=np:(local);Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=lpc:localhost;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=lpc:(local);Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");

        foreach (var candidate in candidates.Distinct())
        {
            if (ServerIsReachable(candidate, logger))
            {
                return candidate;
            }
        }

        return null;
    }

    public static string UnreachableMessage()
    {
        var detail = string.IsNullOrWhiteSpace(LastError) ? string.Empty : " [" + LastError + "]";
        return State switch
        {
            DatabaseState.NoServer => "SQL Server was not found on this PC. Press Win+R, type services.msc, start 'SQL Server (MSSQLSERVER)', then run run.bat again.",
            DatabaseState.SchemaIncomplete => "The SQL database was found, but it is not ready for this app" + detail + ". Close every black window, and send me this whole message.",
            DatabaseState.Ready => "The database is connected but the save failed" + detail + ". Send me this whole message.",
            _ => "The app could not verify the database" + detail + ". Close every black window and run run.bat again."
        };
    }

    public static void ResolveAndProvision(IConfiguration configuration, IWebHostEnvironment environment, ILogger logger)
    {
        lock (Gate)
        {
            if (_completed)
            {
                return;
            }

            _completed = true;
        }

        try
        {
            if (DemoMode)
            {
                return;
            }

            var configured = configuration.GetConnectionString("DefaultConnection");
            var candidates = new List<string>();
            if (!string.IsNullOrWhiteSpace(configured))
            {
                candidates.Add(configured);
            }

            candidates.Add("Server=localhost;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=(local);Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=.\\SQLEXPRESS;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=(localdb)\\MSSQLLocalDB;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=np:localhost;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=np:\\\\localhost\\pipe\\sql\\query;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=np:(local);Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=lpc:localhost;Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=lpc:(local);Database=ShipCompanyDB;Trusted_Connection=True;TrustServerCertificate=True");

            string? reachable = null;
            foreach (var candidate in candidates.Distinct())
            {
                if (ServerIsReachable(candidate, logger))
                {
                    reachable = candidate;
                    break;
                }
            }

            if (reachable is null)
            {
                State = DatabaseState.NoServer;
                logger.LogWarning("No reachable SQL Server instance was found on this PC.");
                return;
            }

            if (!string.Equals(reachable, configured, StringComparison.OrdinalIgnoreCase))
            {
                logger.LogWarning("The configured database connection could not be reached. Using {Connection} instead.", Redact(reachable));
                configuration["ConnectionStrings:DefaultConnection"] = reachable;
            }

            logger.LogInformation("Using database connection {Connection}.", Redact(reachable));
            Provision(reachable, environment.ContentRootPath, logger);
        }
        catch (Exception ex)
        {
            LastError = FirstLine(ex.Message);
            logger.LogError(ex, "Automatic database setup did not complete.");
        }
    }

    private static bool ServerIsReachable(string candidate, ILogger logger)
    {
        var probe = new SqlConnectionStringBuilder(candidate)
        {
            InitialCatalog = "master",
            ConnectTimeout = 2
        };

        try
        {
            using var connection = new SqlConnection(probe.ConnectionString);
            connection.Open();
            logger.LogInformation("SQL Server answered on {Server}.", probe.DataSource);
            return true;
        }
        catch (SqlException ex) when (ex.Number == 4060)
        {
            logger.LogInformation("SQL Server answered on {Server} (error {Number}).", probe.DataSource, ex.Number);
            return true;
        }
        catch (SqlException ex)
        {
            logger.LogInformation("No answer on {Server}: error {Number} {Message}", probe.DataSource, ex.Number, ex.Message);
            return false;
        }
        catch (Exception ex)
        {
            logger.LogInformation("No answer on {Server}: {Message}", probe.DataSource, ex.Message);
            return false;
        }
    }

    private static void Provision(string connection, string contentRootPath, ILogger logger)
    {
        var builder = new SqlConnectionStringBuilder(connection);

        // The canonical script (ShipCompany_Complete_SSMS.sql) DROPs ShipCompanyDB when
        // it exists before recreating it. It runs when the database is missing, or when
        // the database does not match this app's schema AFTER a safety backup has been
        // written. A current ShipCompanyDB is never touched again.
        using (var master = new SqlConnection(new SqlConnectionStringBuilder(connection) { InitialCatalog = "master", ConnectTimeout = 5 }.ConnectionString))
        {
            master.Open();
            using var probe = master.CreateCommand();
            probe.CommandText = "SELECT CASE WHEN DB_ID(N'ShipCompanyDB') IS NULL THEN 0 ELSE 1 END;";
            var alreadyExists = Convert.ToInt32(probe.ExecuteScalar()) == 1;

            var mustBuild = true;
            if (alreadyExists)
            {
                mustBuild = !SchemaIsCurrent(connection, out var tableCount);
                if (mustBuild)
                {
                    if (tableCount > 0 && !BackupExistingDatabase(master, logger))
                    {
                        State = DatabaseState.SchemaIncomplete;
                        LastError = "ShipCompanyDB holds tables this app does not recognise and the safety backup failed, so nothing was changed";
                        logger.LogWarning("ShipCompanyDB has an unexpected structure and a safety backup could not be written, so nothing was changed.");
                        return;
                    }

                    logger.LogWarning("ShipCompanyDB does not match this app's schema. A safety backup was written and the database is now rebuilt from ShipCompany_Complete_SSMS.sql.");
                }
            }

            if (mustBuild)
            {
                var scriptPath = FindBootstrapScript(contentRootPath);
                if (scriptPath is null)
                {
                    State = DatabaseState.SchemaIncomplete;
                    LastError = "database/ShipCompany_Complete_SSMS.sql was not found next to the application (checked " + contentRootPath + " and " + AppContext.BaseDirectory + ")";
                    logger.LogWarning("ShipCompanyDB needs to be (re)built and the setup script was not found next to the application.");
                    return;
                }

                foreach (var batch in SplitBatches(File.ReadAllText(scriptPath)))
                {
                    using var command = master.CreateCommand();
                    command.CommandText = batch;
                    command.CommandTimeout = 300;
                    command.ExecuteNonQuery();
                }

                logger.LogInformation("Applied database setup script {Script}.", Path.GetFileName(scriptPath));
            }
        }

        using var check = new SqlConnection(new SqlConnectionStringBuilder(connection) { ConnectTimeout = 5 }.ConnectionString);
        check.Open();
        using (var probe = check.CreateCommand())
        {
            probe.CommandText = "SELECT CASE WHEN OBJECT_ID(N'[dbo].[VOYAGE]') IS NOT NULL AND COL_LENGTH(N'[dbo].[USER]', N'Password') IS NOT NULL THEN 1 ELSE 0 END;";
            var ready = Convert.ToInt32(probe.ExecuteScalar()) == 1;
            if (!ready)
            {
                State = DatabaseState.SchemaIncomplete;
                LastError = "ShipCompanyDB still does not have the ShipCompanyDB tables after setup";
                logger.LogWarning("ShipCompanyDB still does not match the ShipCompanyDB schema after running the setup script.");
                return;
            }
        }

        State = DatabaseState.Ready;
        logger.LogInformation("Database connection verified: {Server}, database {Database}.", builder.DataSource, builder.InitialCatalog);
    }

    private static bool SchemaIsCurrent(string connection, out int tableCount)
    {
        using var check = new SqlConnection(new SqlConnectionStringBuilder(connection) { ConnectTimeout = 5 }.ConnectionString);
        check.Open();
        using var command = check.CreateCommand();
        command.CommandText = @"SELECT (SELECT COUNT(*) FROM sys.tables),
CASE WHEN OBJECT_ID(N'[dbo].[VOYAGE]') IS NOT NULL AND COL_LENGTH(N'[dbo].[USER]', N'Password') IS NOT NULL THEN 1 ELSE 0 END;";
        using var reader = command.ExecuteReader();
        reader.Read();
        tableCount = reader.GetInt32(0);
        return reader.GetInt32(1) == 1;
    }

    private static bool BackupExistingDatabase(SqlConnection master, ILogger logger)
    {
        try
        {
            var fileName = "ShipCompanyDB-pre-migration-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + ".bak";
            using var backup = master.CreateCommand();
            backup.CommandText = "BACKUP DATABASE [ShipCompanyDB] TO DISK = @fileName WITH INIT, COPY_ONLY;";
            backup.Parameters.AddWithValue("@fileName", fileName);
            backup.CommandTimeout = 300;
            backup.ExecuteNonQuery();
            logger.LogWarning("A safety backup of the previous ShipCompanyDB was written to the SQL Server default backup folder as {FileName}.", fileName);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not back up the existing ShipCompanyDB before rebuilding it.");
            return false;
        }
    }

    private static string? FindBootstrapScript(string contentRootPath)
    {
        foreach (var scriptsPath in new[]
        {
            Path.Combine(contentRootPath, "database"),
            Path.Combine(AppContext.BaseDirectory, "database"),
            Path.GetFullPath(Path.Combine(contentRootPath, "..", "..", "database"))
        })
        {
            var candidate = Path.Combine(scriptsPath, "ShipCompany_Complete_SSMS.sql");
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private static IEnumerable<string> SplitBatches(string script)
    {
        var current = new System.Text.StringBuilder();
        foreach (var line in script.Replace("\r\n", "\n").Split('\n'))
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(line, @"^\s*GO\s*$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                if (current.Length > 0)
                {
                    yield return current.ToString();
                    current.Clear();
                }
            }
            else
            {
                current.Append(line).Append('\n');
            }
        }

        if (current.Length > 0)
        {
            yield return current.ToString();
        }
    }

    private static string FirstLine(string message)
    {
        var line = message.Split('\n')[0].Split('\r')[0];
        return line.Length <= 160 ? line : line.Substring(0, 160);
    }

    private static string Redact(string connection)
    {
        var builder = new SqlConnectionStringBuilder(connection);
        return builder.DataSource + " / " + builder.InitialCatalog;
    }
}
