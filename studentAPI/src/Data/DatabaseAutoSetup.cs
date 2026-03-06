using System.Text;
using System.Text.RegularExpressions;
using MySqlConnector;

namespace StudentAPI.Data;

public static class DatabaseAutoSetup
{
    public static async Task InitializeAsync(IServiceProvider services, IWebHostEnvironment environment)
    {
        ILogger logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseAutoSetup");
        DatabaseConfig config = DbHandler.GetDatabaseConfig();

        if (!config.IsValid())
        {
            logger.LogWarning("Database environment variables are missing. Skipping auto setup.");
            return;
        }

        string scriptPath = Path.Combine(environment.ContentRootPath, "src", "Data", "db_setup.sql");
        if (!File.Exists(scriptPath))
        {
            logger.LogWarning("Database setup script not found at {Path}. Skipping auto setup.", scriptPath);
            return;
        }

        string rawSql = await File.ReadAllTextAsync(scriptPath);
        HashSet<string> requiredTables = ParseRequiredTables(rawSql);

        await using MySqlConnection serverConnection = new(config.BuildServerConnectionString());
        await serverConnection.OpenAsync();

        bool databaseExists = await DatabaseExistsAsync(serverConnection, config.Database);
        if (!databaseExists)
        {
            await CreateDatabaseAsync(serverConnection, config.Database);
            logger.LogInformation("Created database {DatabaseName}.", config.Database);
        }

        await using MySqlConnection dbConnection = new(config.BuildDatabaseConnectionString());
        await dbConnection.OpenAsync();

        if (requiredTables.Count == 0)
        {
            logger.LogWarning("No CREATE TABLE statements found in db_setup.sql. Skipping schema check.");
            return;
        }

        List<string> missingTables = await GetMissingTablesAsync(dbConnection, config.Database, requiredTables);
        if (missingTables.Count == 0)
        {
            logger.LogInformation("Database schema check passed. No missing tables.");
            return;
        }

        logger.LogInformation("Missing tables detected: {MissingTables}. Applying schema setup script.", string.Join(", ", missingTables));
        string safeSchemaSql = BuildSafeSchemaSql(rawSql);
        await ExecuteSqlBatchAsync(dbConnection, safeSchemaSql);
        logger.LogInformation("Database schema setup completed.");
    }

    private static async Task<bool> DatabaseExistsAsync(MySqlConnection serverConnection, string databaseName)
    {
        const string existsQuery = "SELECT COUNT(*) FROM information_schema.schemata WHERE schema_name = @databaseName;";
        await using MySqlCommand cmd = new(existsQuery, serverConnection);
        cmd.Parameters.AddWithValue("@databaseName", databaseName);

        object? result = await cmd.ExecuteScalarAsync();
        long count = Convert.ToInt64(result);
        return count > 0;
    }

    private static async Task CreateDatabaseAsync(MySqlConnection serverConnection, string databaseName)
    {
        string safeDatabaseName = databaseName.Replace("`", "``");
        string createSql = $"CREATE DATABASE IF NOT EXISTS `{safeDatabaseName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
        await using MySqlCommand cmd = new(createSql, serverConnection);
        await cmd.ExecuteNonQueryAsync();
    }

    private static HashSet<string> ParseRequiredTables(string sql)
    {
        Regex tableRegex = new(@"\bCREATE\s+TABLE\s+(?:IF\s+NOT\s+EXISTS\s+)?`?([A-Za-z0-9_]+)`?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        MatchCollection matches = tableRegex.Matches(sql);

        return matches
            .Select(match => match.Groups[1].Value)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static async Task<List<string>> GetMissingTablesAsync(MySqlConnection dbConnection, string databaseName, HashSet<string> requiredTables)
    {
        List<string> tableNames = requiredTables.ToList();
        List<string> parameterNames = tableNames.Select((_, index) => $"@t{index}").ToList();

        string query = $@"
SELECT table_name
FROM information_schema.tables
WHERE table_schema = @databaseName
  AND table_name IN ({string.Join(",", parameterNames)});";

        await using MySqlCommand cmd = new(query, dbConnection);
        cmd.Parameters.AddWithValue("@databaseName", databaseName);

        for (int i = 0; i < tableNames.Count; i++)
        {
            cmd.Parameters.AddWithValue(parameterNames[i], tableNames[i]);
        }

        HashSet<string> existing = new(StringComparer.OrdinalIgnoreCase);
        await using MySqlDataReader reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            existing.Add(reader.GetString(0));
        }

        return requiredTables.Where(table => !existing.Contains(table)).OrderBy(name => name).ToList();
    }

    private static string BuildSafeSchemaSql(string rawSql)
    {
        string withoutDbCommands = Regex.Replace(
            rawSql,
            @"^\s*(DROP\s+DATABASE|CREATE\s+DATABASE|USE)\b[^;]*;\s*$",
            string.Empty,
            RegexOptions.IgnoreCase | RegexOptions.Multiline);

        string createIfNotExists = Regex.Replace(
            withoutDbCommands,
            @"\bCREATE\s+TABLE\s+(?!IF\s+NOT\s+EXISTS)(`?[A-Za-z0-9_]+`?)",
            "CREATE TABLE IF NOT EXISTS $1",
            RegexOptions.IgnoreCase);

        return createIfNotExists;
    }

    private static async Task ExecuteSqlBatchAsync(MySqlConnection connection, string sql)
    {
        foreach (string statement in SplitSqlStatements(sql))
        {
            if (string.IsNullOrWhiteSpace(statement))
            {
                continue;
            }

            await using MySqlCommand cmd = new(statement, connection);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private static IEnumerable<string> SplitSqlStatements(string sql)
    {
        StringBuilder current = new();
        bool inSingleQuote = false;
        bool inDoubleQuote = false;

        foreach (char c in sql)
        {
            if (c == '\'' && !inDoubleQuote)
            {
                inSingleQuote = !inSingleQuote;
            }
            else if (c == '"' && !inSingleQuote)
            {
                inDoubleQuote = !inDoubleQuote;
            }

            if (c == ';' && !inSingleQuote && !inDoubleQuote)
            {
                string statement = current.ToString().Trim();
                if (!string.IsNullOrWhiteSpace(statement))
                {
                    yield return statement;
                }

                current.Clear();
                continue;
            }

            current.Append(c);
        }

        string last = current.ToString().Trim();
        if (!string.IsNullOrWhiteSpace(last))
        {
            yield return last;
        }
    }
}