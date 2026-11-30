namespace NexCodeSales.Models;

public sealed class Customer
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Phone { get; init; } = "";
    public string Email { get; init; } = "";

    public override string ToString() => Name;
}

