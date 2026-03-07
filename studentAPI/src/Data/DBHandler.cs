using Microsoft.EntityFrameworkCore;
using dotenv.net;

namespace StudentAPI.Data
{
    public sealed class DatabaseConfig
    {
        public string Host { get; init; } = string.Empty;
        public string User { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string Port { get; init; } = string.Empty;
        public string Database { get; init; } = string.Empty;

        public bool IsValid()
        {
            // print debug
            Console.WriteLine($"DatabaseConfig: Host={Host}, User={User}, Password={(string.IsNullOrEmpty(Password) ? "null" : "****")}, Port={Port}, Database={Database}");
            return !string.IsNullOrWhiteSpace(Host)
                   && !string.IsNullOrWhiteSpace(User)
                   //&& !string.IsNullOrWhiteSpace(Password) tf who da hell check password is empty or not, just let it be and let mysql handle it
                   && !string.IsNullOrWhiteSpace(Port)
                   && !string.IsNullOrWhiteSpace(Database);
        }

        public string BuildDatabaseConnectionString()
        {
            return $"server={Host};port={Port};database={Database};user={User};password={Password};";
        }

        public string BuildServerConnectionString()
        {
            return $"server={Host};port={Port};user={User};password={Password};";
        }
    }

    public static class DbHandler
    {
        private static string GetEnv(params string[] keys)
        {
            foreach (string key in keys)
            {
                string? value = Environment.GetEnvironmentVariable(key);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            return string.Empty;
        }

        public static DatabaseConfig GetDatabaseConfig()
        {
            DotEnv.Load();

            return new DatabaseConfig
            {
                Host = GetEnv("DB_HOST", "database_URL"),
                User = GetEnv("DB_USER", "database_user"),
                Password = GetEnv("DB_PASSWORD", "database_password"),
                Port = GetEnv("DB_PORT", "database_port"),
                Database = GetEnv("DB_NAME", "database_name")
            };
        }

        public static void ConfigureDatabase(IServiceCollection services)
        {
            DatabaseConfig config = GetDatabaseConfig();
            string connectionString = config.BuildDatabaseConnectionString();

            services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(connectionString,
                    ServerVersion.AutoDetect(connectionString)));
        }
    }
    
}