namespace NexCodeSales.Models;

public sealed class Product
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public string ImagePath { get; init; } = "";

    public override string ToString() => $"{Name} — Bs {Price:N2} (stock: {Stock})";
}

