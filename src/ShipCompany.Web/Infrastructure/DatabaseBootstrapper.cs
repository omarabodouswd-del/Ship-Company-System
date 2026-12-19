using Microsoft.Data.SqlClient;

namespace ShipCompany.Web.Infrastructure;

public static class DatabaseBootstrapper
{
    private static readonly object Gate = new();
    private static bool _completed;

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
            candidates.Add("Server=np:(local);Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
            candidates.Add("Server=np:.\\SQLEXPRESS;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True");

            string? reachable = null;
            foreach (var candidate in candidates.Distinct())
            {
                if (ServerIsReachable(candidate))
                {
                    reachable = candidate;
                    break;
                }
            }

            if (reachable is null)
            {
                logger.LogWarning("No reachable SQL Server instance was found. Account and data features will show database setup steps until SQL Server is available.");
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
            logger.LogError(ex, "Automatic database setup did not complete. Follow the manual setup steps in README.md.");
        }
    }

    private static bool ServerIsReachable(string candidate)
    {
        var probe = new SqlConnectionStringBuilder(candidate)
        {
            InitialCatalog = "master",
            ConnectTimeout = 1
        };

        try
        {
            using var connection = new SqlConnection(probe.ConnectionString);
            connection.Open();
            return true;
        }
        catch (SqlException ex) when (ex.Number is 4060 or 18456 or 233)
        {
            return true;
        }
        catch (SqlException)
        {
            return false;
        }
        catch
        {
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
                logger.LogInformation("Database connection verified: {Server}, database {Database}.", builder.DataSource, builder.InitialCatalog);
                return;
            }
        }

        var scriptsPath = Path.Combine(contentRootPath, "database");
        if (!Directory.Exists(scriptsPath))
        {
            scriptsPath = Path.GetFullPath(Path.Combine(contentRootPath, "..", "..", "database"));
        }

        if (!Directory.Exists(scriptsPath))
        {
            logger.LogWarning("Database schema is missing and no database scripts folder was found next to the application. Run database/run_all.sql manually.");
            return;
        }

        foreach (var script in Directory.GetFiles(scriptsPath, "0*.sql").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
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

    private static string Redact(string connection)
    {
        var builder = new SqlConnectionStringBuilder(connection);
        return builder.DataSource + " / " + builder.InitialCatalog;
    }
}
