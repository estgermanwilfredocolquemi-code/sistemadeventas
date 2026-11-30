using System.Data;
using Microsoft.Data.SqlClient;
using NexCodeSales.Models;

namespace NexCodeSales.Data;

internal sealed class SalesRepository
{
    internal List<Product> GetProducts()
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "SELECT ProductId, Name, Category, Price, Stock, ImagePath FROM dbo.Products ORDER BY Name;", connection);
        using var reader = command.ExecuteReader();
        var products = new List<Product>();
        while (reader.Read())
            products.Add(new Product
            {
                Id = reader.GetInt32(0), Name = reader.GetString(1), Category = reader.GetString(2),
                Price = reader.GetDecimal(3), Stock = reader.GetInt32(4), ImagePath = reader.IsDBNull(5) ? "" : reader.GetString(5)
            });
        return products;
    }

    internal List<Customer> GetCustomers()
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "SELECT CustomerId, Name, Phone, Email FROM dbo.Customers ORDER BY Name;", connection);
        using var reader = command.ExecuteReader();
        var customers = new List<Customer>();
        while (reader.Read())
            customers.Add(new Customer
            {
                Id = reader.GetInt32(0), Name = reader.GetString(1),
                Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Email = reader.IsDBNull(3) ? "" : reader.GetString(3)
            });
        return customers;
    }

    internal void AddProduct(string name, string category, decimal price, int stock, string imagePath)
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "INSERT INTO dbo.Products (Name, Category, Price, Stock, ImagePath) VALUES (@name, @category, @price, @stock, @imagePath);", connection);
        command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = name;
        command.Parameters.Add("@category", SqlDbType.NVarChar, 80).Value = category;
        var priceParameter = command.Parameters.Add("@price", SqlDbType.Decimal);
        priceParameter.Precision = 12; priceParameter.Scale = 2; priceParameter.Value = price;
        command.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
        command.Parameters.Add("@imagePath", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(imagePath) ? DBNull.Value : imagePath;
        command.ExecuteNonQuery();
    }

    internal void UpdateProduct(int id, string name, string category, decimal price, int stock, string imagePath)
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "UPDATE dbo.Products SET Name=@name, Category=@category, Price=@price, Stock=@stock, ImagePath=@imagePath WHERE ProductId=@id;", connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = name;
        command.Parameters.Add("@category", SqlDbType.NVarChar, 80).Value = category;
        var priceParameter = command.Parameters.Add("@price", SqlDbType.Decimal);
        priceParameter.Precision = 12; priceParameter.Scale = 2; priceParameter.Value = price;
        command.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
        command.Parameters.Add("@imagePath", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(imagePath) ? DBNull.Value : imagePath;
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("El producto ya no existe.");
    }

    internal void AddCustomer(string name, string phone, string email)
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "INSERT INTO dbo.Customers (Name, Phone, Email) VALUES (@name, @phone, @email);", connection);
        command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = name;
        command.Parameters.Add("@phone", SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone.Trim();
        command.Parameters.Add("@email", SqlDbType.NVarChar, 180).Value = string.IsNullOrWhiteSpace(email) ? DBNull.Value : email.Trim();
        command.ExecuteNonQuery();
    }

    internal void UpdateCustomer(int id, string name, string phone, string email)
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "UPDATE dbo.Customers SET Name=@name, Phone=@phone, Email=@email WHERE CustomerId=@id;", connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = name;
        command.Parameters.Add("@phone", SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone.Trim();
        command.Parameters.Add("@email", SqlDbType.NVarChar, 180).Value = string.IsNullOrWhiteSpace(email) ? DBNull.Value : email.Trim();
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("El cliente ya no existe.");
    }

    internal decimal CreateSale(int customerId, IReadOnlyCollection<SaleLine> lines)
    {
        if (lines.Count == 0) throw new InvalidOperationException("Agrega por lo menos un producto a la venta.");

        using var connection = Database.OpenConnection();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            var pricedLines = new List<(SaleLine Line, decimal Price)>();
            decimal total = 0;
            foreach (var line in lines)
            {
                using var check = new SqlCommand(
                    "SELECT Price FROM dbo.Products WITH (UPDLOCK, ROWLOCK) WHERE ProductId = @id AND Stock >= @quantity;",
                    connection, transaction);
                check.Parameters.Add("@id", SqlDbType.Int).Value = line.ProductId;
                check.Parameters.Add("@quantity", SqlDbType.Int).Value = line.Quantity;
                var priceValue = check.ExecuteScalar();
                if (priceValue is null)
                    throw new InvalidOperationException($"No hay stock suficiente para {line.ProductName}. Actualiza el inventario e intenta otra vez.");
                var price = (decimal)priceValue;
                pricedLines.Add((line, price));
                total += price * line.Quantity;
            }

            using var sale = new SqlCommand(
                "INSERT INTO dbo.Sales (CustomerId, Total) OUTPUT INSERTED.SaleId VALUES (@customerId, @total);",
                connection, transaction);
            sale.Parameters.Add("@customerId", SqlDbType.Int).Value = customerId;
            var totalParameter = sale.Parameters.Add("@total", SqlDbType.Decimal);
            totalParameter.Precision = 12; totalParameter.Scale = 2; totalParameter.Value = total;
            var saleId = (int)sale.ExecuteScalar()!;

            foreach (var (line, price) in pricedLines)
            {
                using var detail = new SqlCommand(
                    "INSERT INTO dbo.SaleDetails (SaleId, ProductId, Quantity, UnitPrice) VALUES (@saleId, @productId, @quantity, @price);",
                    connection, transaction);
                detail.Parameters.Add("@saleId", SqlDbType.Int).Value = saleId;
                detail.Parameters.Add("@productId", SqlDbType.Int).Value = line.ProductId;
                detail.Parameters.Add("@quantity", SqlDbType.Int).Value = line.Quantity;
                var unitPrice = detail.Parameters.Add("@price", SqlDbType.Decimal);
                unitPrice.Precision = 12; unitPrice.Scale = 2; unitPrice.Value = price;
                detail.ExecuteNonQuery();

                using var stock = new SqlCommand(
                    "UPDATE dbo.Products SET Stock = Stock - @quantity WHERE ProductId = @id AND Stock >= @quantity;",
                    connection, transaction);
                stock.Parameters.Add("@quantity", SqlDbType.Int).Value = line.Quantity;
                stock.Parameters.Add("@id", SqlDbType.Int).Value = line.ProductId;
                if (stock.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("El inventario cambió durante el registro. Actualiza y vuelve a intentarlo.");
            }

            transaction.Commit();
            return total;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    internal DashboardStats GetDashboardStats()
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(@"
            SELECT
                (SELECT COUNT(*) FROM dbo.Products),
                (SELECT COUNT(*) FROM dbo.Customers),
                (SELECT COUNT(*) FROM dbo.Sales WHERE CAST(SaleDate AS date) = CAST(GETDATE() AS date)),
                COALESCE((SELECT SUM(Total) FROM dbo.Sales WHERE CAST(SaleDate AS date) = CAST(GETDATE() AS date)), 0),
                (SELECT COUNT(*) FROM dbo.Products WHERE Stock <= 5);", connection);
        using var reader = command.ExecuteReader();
        reader.Read();
        return new DashboardStats(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetDecimal(3), reader.GetInt32(4));
    }

    internal DataTable GetRecentSales(int top = 100)
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(@"
            SELECT TOP (@top) s.SaleId AS [N° venta], s.SaleDate AS [Fecha], c.Name AS [Cliente],
                   COUNT(d.SaleDetailId) AS [Artículos], s.Total AS [Total (Bs)]
            FROM dbo.Sales s
            INNER JOIN dbo.Customers c ON c.CustomerId = s.CustomerId
            LEFT JOIN dbo.SaleDetails d ON d.SaleId = s.SaleId
            GROUP BY s.SaleId, s.SaleDate, c.Name, s.Total
            ORDER BY s.SaleDate DESC;", connection);
        command.Parameters.Add("@top", SqlDbType.Int).Value = top;
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    internal DataTable GetCustomerPurchases(int customerId)
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(@"
            SELECT s.SaleDate AS [Fecha], s.SaleId AS [N° venta], p.Name AS [Producto],
                   d.Quantity AS [Cantidad], d.UnitPrice AS [Precio (Bs)],
                   d.Quantity * d.UnitPrice AS [Importe (Bs)]
            FROM dbo.Sales s
            INNER JOIN dbo.SaleDetails d ON d.SaleId=s.SaleId
            INNER JOIN dbo.Products p ON p.ProductId=d.ProductId
            WHERE s.CustomerId=@customerId
            ORDER BY s.SaleDate DESC;", connection);
        command.Parameters.Add("@customerId", SqlDbType.Int).Value = customerId;
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }
}

