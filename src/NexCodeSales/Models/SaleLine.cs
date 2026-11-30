namespace NexCodeSales.Models;

internal sealed record SaleLine(int ProductId, string ProductName, int Quantity, decimal UnitPrice)
{
    internal decimal LineTotal => Quantity * UnitPrice;
}

internal sealed record DashboardStats(int Products, int Customers, int SalesToday, decimal RevenueToday, int LowStock);

