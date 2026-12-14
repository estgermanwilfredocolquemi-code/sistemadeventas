using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace NexCodeSales.Data;

internal sealed record DatabaseSettings(string Server, string DatabaseName = "NexCodeSales", bool TrustServerCertificate = true);

internal static class Database
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NexCodeSales", "settings.json");

    private static DatabaseSettings _settings = LoadSettings();

    internal static string Server
    {
        get
        {
            var env = Environment.GetEnvironmentVariable("NEXCODE_SQLSERVER");
            if (string.IsNullOrWhiteSpace(env)) return _settings.Server;
            try { return new SqlConnectionStringBuilder(env).DataSource; }
            catch (ArgumentException) { return env; }
        }
    }

    internal static string ConnectionString
    {
        get
        {
            var env = Environment.GetEnvironmentVariable("NEXCODE_SQLSERVER");
            if (!string.IsNullOrWhiteSpace(env)) return env;
            return BuildConnectionString(_settings);
        }
    }

    internal static string BuildConnectionString(DatabaseSettings settings) => new SqlConnectionStringBuilder
    {
        DataSource = settings.Server,
        InitialCatalog = settings.DatabaseName,
        IntegratedSecurity = true,
        Encrypt = true,
        TrustServerCertificate = settings.TrustServerCertificate,
        ConnectTimeout = 5
    }.ConnectionString;

    internal static async Task TestConnectionAsync(string server)
    {
        var settings = _settings with { Server = server.Trim() };
        await using var connection = new SqlConnection(BuildConnectionString(settings with { DatabaseName = "master" }));
        await connection.OpenAsync();
        await using var command = new SqlCommand("SELECT DB_ID(@databaseName);", connection);
        command.Parameters.AddWithValue("@databaseName", settings.DatabaseName);
        if (await command.ExecuteScalarAsync() is DBNull or null)
            throw new InvalidOperationException($"No existe la base de datos {settings.DatabaseName}. Ejecuta database/01_create_database.sql en SSMS.");

        // Confirmar que la identidad de Windows de la aplicación puede abrir la base, no solo el servidor.
        await using var appConnection = new SqlConnection(BuildConnectionString(settings));
        await appConnection.OpenAsync();
    }

    internal static void SaveServer(string server)
    {
        Environment.SetEnvironmentVariable("NEXCODE_SQLSERVER", null);
        _settings = _settings with { Server = server.Trim() };
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true }));
    }

    internal static SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(ConnectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    private static DatabaseSettings LoadSettings()
    {
        try
        {
            if (File.Exists(SettingsPath))
                return JsonSerializer.Deserialize<DatabaseSettings>(File.ReadAllText(SettingsPath))
                    ?? new DatabaseSettings(@".\SQLEXPRESS");
        }
        catch (IOException) { }
        catch (JsonException) { }
        return new DatabaseSettings(@".\SQLEXPRESS");
    }
}

