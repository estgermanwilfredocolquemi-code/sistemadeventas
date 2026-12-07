namespace NexCodeSales.Models;

internal sealed record WebOrder(int Id, string Code, string Customer, string Phone, string Zone, string Address,
    string Items, decimal Total, string Status, DateTime CreatedAt, int? DeliveryMinutes);
