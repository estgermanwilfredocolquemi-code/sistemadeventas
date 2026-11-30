using Microsoft.Data.SqlClient;

namespace NexCodeSales.Data;

internal static class Database
{
    // Override with the NEXCODE_SQLSERVER environment variable when SQL Server
    // uses a different instance or authentication method.
    private const string DefaultConnectionString =
        "Server=localhost;Database=NexCodeSales;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

    internal static string ConnectionString =>
        Environment.GetEnvironmentVariable("NEXCODE_SQLSERVER") ?? DefaultConnectionString;

    internal static SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }
}
