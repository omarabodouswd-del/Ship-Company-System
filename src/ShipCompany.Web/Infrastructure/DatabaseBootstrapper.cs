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

        candidates.Add("Server=localhost;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=(local);Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=.\\SQLEXPRESS;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=(localdb)\\MSSQLLocalDB;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=np:\\\\localhost\\pipe\\sql\\query;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=np:(local);Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=lpc:localhost;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
        candidates.Add("Server=lpc:(local);Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");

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
            DatabaseState.SchemaIncomplete => "The SQL database was found, but its tables are not ready" + detail + ". Close every black window, run run.bat again, and send me this whole message.",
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

            candidates.Add("Server=localhost;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=(local);Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=.\\SQLEXPRESS;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=(localdb)\\MSSQLLocalDB;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=np:localhost;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=np:\\\\localhost\\pipe\\sql\\query;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=np:(local);Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=lpc:localhost;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=lpc:(local);Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");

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

        using (var master = new SqlConnection(new SqlConnectionStringBuilder(connection) { InitialCatalog = "master", ConnectTimeout = 5 }.ConnectionString))
        {
            master.Open();
            using var create = master.CreateCommand();
            create.CommandText = "IF DB_ID(N'ShipCompanyDb') IS NULL CREATE DATABASE [ShipCompanyDb];";
            create.ExecuteNonQuery();
        }

        using var check = new SqlConnection(new SqlConnectionStringBuilder(connection) { ConnectTimeout = 5 }.ConnectionString);
        check.Open();
        using (var probe = check.CreateCommand())
        {
            probe.CommandText = "SELECT CASE WHEN OBJECT_ID(N'[dbo].[User]') IS NULL THEN 1 ELSE 0 END;";
            var needsSetup = Convert.ToInt32(probe.ExecuteScalar()) == 1;
            if (!needsSetup)
            {
                State = DatabaseState.Ready;
                logger.LogInformation("Database connection verified: {Server}, database {Database}.", builder.DataSource, builder.InitialCatalog);
                return;
            }
        }

        var scriptsPath = Path.Combine(contentRootPath, "database");
        if (!Directory.Exists(scriptsPath))
        {
            scriptsPath = Path.Combine(AppContext.BaseDirectory, "database");
        }

        if (!Directory.Exists(scriptsPath))
        {
            scriptsPath = Path.GetFullPath(Path.Combine(contentRootPath, "..", "..", "database"));
        }

        if (!Directory.Exists(scriptsPath))
        {
            State = DatabaseState.SchemaIncomplete;
            LastError = "database scripts folder was not found next to the application (checked " + contentRootPath + " and " + AppContext.BaseDirectory + ")";
            logger.LogWarning("Database schema is missing and no database scripts folder was found next to the application.");
            return;
        }

        foreach (var script in Directory.GetFiles(scriptsPath, "0*.sql").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                foreach (var batch in SplitBatches(File.ReadAllText(script)))
                {
                    using var command = check.CreateCommand();
                    command.CommandText = batch;
                    command.CommandTimeout = 120;
                    command.ExecuteNonQuery();
                }

                logger.LogInformation("Applied database script {Script}.", Path.GetFileName(script));
            }
            catch (Exception ex)
            {
                State = DatabaseState.SchemaIncomplete;
                LastError = script + " failed: " + FirstLine(ex.Message);
                logger.LogError(ex, "Database script {Script} failed.", Path.GetFileName(script));
                return;
            }
        }

        State = DatabaseState.Ready;
        logger.LogInformation("Database setup completed on {Server}, database {Database}.", builder.DataSource, builder.InitialCatalog);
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
