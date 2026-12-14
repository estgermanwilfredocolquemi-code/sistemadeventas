using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var connectionString = Environment.GetEnvironmentVariable("NEXCODE_SQLSERVER")
    ?? builder.Configuration.GetConnectionString("NexCodeSales")
    ?? "Server=localhost\\SQLEXPRESS;Database=NexCodeSales;Trusted_Connection=True;TrustServerCertificate=True;";
var app = builder.Build();
var webRoot = new[]
{
    Path.Combine(app.Environment.ContentRootPath, "web"),
    Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "..", "web"))
}.FirstOrDefault(Directory.Exists);
if (webRoot is not null)
{
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = new PhysicalFileProvider(webRoot) });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(webRoot) });
}

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", service = "NexCodeSales API" }));

app.MapPost("/api/orders", async (CreateOrderRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Phone) ||
        string.IsNullOrWhiteSpace(request.Zone) || string.IsNullOrWhiteSpace(request.Address) ||
        request.Items.Count == 0 || request.Items.Count > 50)
        return Results.BadRequest(new { message = "Completa los datos y agrega entre 1 y 50 productos." });
    if (request.Items.Any(i => string.IsNullOrWhiteSpace(i.Name) || i.Quantity is < 1 or > 99))
        return Results.BadRequest(new { message = "Uno de los productos o cantidades no es válido." });

    var requestedItems = request.Items
        .GroupBy(i => i.Name.Trim(), StringComparer.OrdinalIgnoreCase)
        .Select(group => new { Name = group.First().Name.Trim(), Quantity = group.Sum(i => i.Quantity) })
        .ToList();
    if (requestedItems.Any(i => i.Quantity > 99))
        return Results.BadRequest(new { message = "La cantidad máxima por producto es 99." });

    var code = $"NC-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid():N}"[..18].ToUpperInvariant();
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
    try
    {
        var verifiedItems = new List<OrderItemRequest>();
        foreach (var requested in requestedItems)
        {
            await using var productCommand = new SqlCommand(
                "SELECT TOP(1) Name, Price, Stock FROM dbo.Products WITH (UPDLOCK, HOLDLOCK) WHERE Name=@name;",
                connection, transaction);
            productCommand.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = requested.Name;
            await using var productReader = await productCommand.ExecuteReaderAsync();
            if (!await productReader.ReadAsync())
            {
                await transaction.RollbackAsync();
                return Results.BadRequest(new { message = $"El producto '{requested.Name}' ya no está disponible en el catálogo SQL." });
            }

            var name = productReader.GetString(0);
            var price = productReader.GetDecimal(1);
            var stock = productReader.GetInt32(2);
            await productReader.DisposeAsync();
            if (stock < requested.Quantity)
            {
                await transaction.RollbackAsync();
                return Results.BadRequest(new { message = $"Stock insuficiente de {name}. Disponible: {stock}." });
            }
            verifiedItems.Add(new OrderItemRequest(name, requested.Quantity, price));
        }

        var total = verifiedItems.Sum(i => i.Quantity * i.UnitPrice);
        await using (var command = new SqlCommand("""
            INSERT dbo.WebOrders (OrderCode, CustomerName, Phone, Email, Zone, Address, Note, Total, Status)
            VALUES (@code, @name, @phone, @email, @zone, @address, @note, @total, N'Pedido recibido');
            SELECT CONVERT(int, SCOPE_IDENTITY());
            """, connection, transaction))
        {
            command.Parameters.Add("@code", SqlDbType.VarChar, 24).Value = code;
            command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = request.Name.Trim();
            command.Parameters.Add("@phone", SqlDbType.NVarChar, 30).Value = request.Phone.Trim();
            command.Parameters.Add("@email", SqlDbType.NVarChar, 180).Value = (object?)request.Email ?? DBNull.Value;
            command.Parameters.Add("@zone", SqlDbType.NVarChar, 100).Value = request.Zone.Trim();
            command.Parameters.Add("@address", SqlDbType.NVarChar, 300).Value = request.Address.Trim();
            command.Parameters.Add("@note", SqlDbType.NVarChar, 500).Value = (object?)request.Note ?? DBNull.Value;
            var totalParameter = command.Parameters.Add("@total", SqlDbType.Decimal);
            totalParameter.Precision = 12;
            totalParameter.Scale = 2;
            totalParameter.Value = total;
            var orderId = (int)(await command.ExecuteScalarAsync() ?? throw new InvalidOperationException("No se creó el pedido."));
            foreach (var item in verifiedItems)
            {
                await using var detail = new SqlCommand(
                    "INSERT dbo.WebOrderItems (WebOrderId, ProductName, Quantity, UnitPrice) VALUES (@id, @name, @quantity, @price);",
                    connection, transaction);
                detail.Parameters.Add("@id", SqlDbType.Int).Value = orderId;
                detail.Parameters.Add("@name", SqlDbType.NVarChar, 160).Value = item.Name;
                detail.Parameters.Add("@quantity", SqlDbType.Int).Value = item.Quantity;
                var price = detail.Parameters.Add("@price", SqlDbType.Decimal);
                price.Precision = 12;
                price.Scale = 2;
                price.Value = item.UnitPrice;
                await detail.ExecuteNonQueryAsync();
            }
        }
        await transaction.CommitAsync();
        return Results.Created($"/api/orders/{code}", new { code, total, status = "Pedido recibido" });
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
});

app.MapGet("/api/orders/{code}", async (string code, string phone) =>
{
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new SqlCommand("SELECT OrderCode, CustomerName, Zone, Total, Status, CreatedAt, DeliveryMinutes FROM dbo.WebOrders WHERE OrderCode=@code AND Phone=@phone;", connection);
    command.Parameters.Add("@code", SqlDbType.VarChar, 24).Value = code;
    command.Parameters.Add("@phone", SqlDbType.NVarChar, 30).Value = phone;
    await using var reader = await command.ExecuteReaderAsync();
    if (!await reader.ReadAsync()) return Results.NotFound(new { message = "No encontramos un pedido con ese código y teléfono." });
    return Results.Ok(new { code = reader.GetString(0), name = reader.GetString(1), zone = reader.GetString(2), total = reader.GetDecimal(3), status = reader.GetString(4), createdAt = reader.GetDateTime(5), deliveryMinutes = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6) });
});

app.Run();

internal sealed record CreateOrderRequest(string Name, string Phone, string Zone, string Address, string? Note, List<OrderItemRequest> Items, string? Email = null);
internal sealed record OrderItemRequest(string Name, int Quantity, decimal UnitPrice);
