using System.Data;
using Microsoft.Data.SqlClient;
using NexCodeSales.Models;

namespace NexCodeSales.Data;

internal sealed class WebOrdersRepository
{
    internal List<WebOrder> GetOrders()
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand("""
            SELECT o.WebOrderId, o.OrderCode, o.CustomerName, o.Phone, o.Zone, o.Address,
                   STRING_AGG(CONCAT(i.Quantity, N' × ', i.ProductName), N' · ') AS Items,
                   o.Total, o.Status, o.CreatedAt, o.DeliveryMinutes
            FROM dbo.WebOrders AS o
            LEFT JOIN dbo.WebOrderItems AS i ON i.WebOrderId = o.WebOrderId
            GROUP BY o.WebOrderId, o.OrderCode, o.CustomerName, o.Phone, o.Zone, o.Address,
                     o.Total, o.Status, o.CreatedAt, o.DeliveryMinutes
            ORDER BY o.CreatedAt DESC;
            """, connection);
        using var reader = command.ExecuteReader();
        var orders = new List<WebOrder>();
        while (reader.Read())
            orders.Add(new WebOrder(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                reader.GetString(4), reader.GetString(5), reader.IsDBNull(6) ? "" : reader.GetString(6),
                reader.GetDecimal(7), reader.GetString(8), reader.GetDateTime(9),
                reader.IsDBNull(10) ? null : reader.GetInt32(10)));
        return orders;
    }

    internal void UpdateStatus(int id, string status, int? deliveryMinutes)
    {
        string[] statuses = ["Pedido recibido", "En preparación", "Listo para salir", "En camino", "Entregado", "Cancelado"];
        if (!statuses.Contains(status)) throw new ArgumentException("Estado de pedido no válido.", nameof(status));
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand("UPDATE dbo.WebOrders SET Status=@status, DeliveryMinutes=@minutes WHERE WebOrderId=@id;", connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@status", SqlDbType.NVarChar, 40).Value = status;
        command.Parameters.Add("@minutes", SqlDbType.Int).Value = (object?)deliveryMinutes ?? DBNull.Value;
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("El pedido ya no existe.");
    }
}
