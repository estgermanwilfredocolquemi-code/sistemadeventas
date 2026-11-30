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
            "SELECT ProductId, Name, Category, Price, Stock FROM dbo.Products ORDER BY Name;", connection);
        using var reader = command.ExecuteReader();
        var products = new List<Product>();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Category = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Stock = reader.GetInt32(4)
            });
        }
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
        {
            customers.Add(new Customer
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Email = reader.IsDBNull(3) ? "" : reader.GetString(3)
            });
        }
        return customers;
    }

    internal void AddProduct(string name, string category, decimal price, int stock)
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "INSERT INTO dbo.Products (Name, Category, Price, Stock) VALUES (@name, @category, @price, @stock);",
            connection);
        command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = name;
        command.Parameters.Add("@category", SqlDbType.NVarChar, 80).Value = category;
        command.Parameters.Add("@price", SqlDbType.Decimal).Value = price;
        command.Parameters["@price"].Precision = 12;
        command.Parameters["@price"].Scale = 2;
        command.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
        command.ExecuteNonQuery();
    }

    internal void AddCustomer(string name, string phone, string email)
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "INSERT INTO dbo.Customers (Name, Phone, Email) VALUES (@name, @phone, @email);", connection);
        command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = name;
        command.Parameters.Add("@phone", SqlDbType.NVarChar, 30).Value =
            string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone.Trim();
        command.Parameters.Add("@email", SqlDbType.NVarChar, 180).Value =
            string.IsNullOrWhiteSpace(email) ? DBNull.Value : email.Trim();
        command.ExecuteNonQuery();
    }

    internal decimal CreateSale(int productId, int customerId, int quantity)
    {
        using var connection = Database.OpenConnection();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using var priceCommand = new SqlCommand(
                "SELECT Price FROM dbo.Products WITH (UPDLOCK, ROWLOCK) WHERE ProductId = @productId AND Stock >= @quantity;",
                connection, transaction);
            priceCommand.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
            priceCommand.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
            var priceValue = priceCommand.ExecuteScalar();
            if (priceValue is null)
                throw new InvalidOperationException("El producto no existe o no tiene stock suficiente.");

            var price = (decimal)priceValue;
            var total = price * quantity;

            using var saleCommand = new SqlCommand(
                "INSERT INTO dbo.Sales (CustomerId, Total) OUTPUT INSERTED.SaleId VALUES (@customerId, @total);",
                connection, transaction);
            saleCommand.Parameters.Add("@customerId", SqlDbType.Int).Value = customerId;
            var totalParameter = saleCommand.Parameters.Add("@total", SqlDbType.Decimal);
            totalParameter.Precision = 12;
            totalParameter.Scale = 2;
            totalParameter.Value = total;
            var saleId = (int)saleCommand.ExecuteScalar()!;

            using var detailCommand = new SqlCommand(
                "INSERT INTO dbo.SaleDetails (SaleId, ProductId, Quantity, UnitPrice) VALUES (@saleId, @productId, @quantity, @price);",
                connection, transaction);
            detailCommand.Parameters.Add("@saleId", SqlDbType.Int).Value = saleId;
            detailCommand.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
            detailCommand.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
            var unitPrice = detailCommand.Parameters.Add("@price", SqlDbType.Decimal);
            unitPrice.Precision = 12;
            unitPrice.Scale = 2;
            unitPrice.Value = price;
            detailCommand.ExecuteNonQuery();

            using var stockCommand = new SqlCommand(
                "UPDATE dbo.Products SET Stock = Stock - @quantity WHERE ProductId = @productId AND Stock >= @quantity;",
                connection, transaction);
            stockCommand.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
            stockCommand.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
            if (stockCommand.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("El stock cambió; actualiza la lista e intenta de nuevo.");

            transaction.Commit();
            return total;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    internal (int Products, int Customers, int Sales, decimal Revenue) GetSummary()
    {
        using var connection = Database.OpenConnection();
        using var command = new SqlCommand(
            "SELECT (SELECT COUNT(*) FROM dbo.Products), (SELECT COUNT(*) FROM dbo.Customers), " +
            "(SELECT COUNT(*) FROM dbo.Sales), COALESCE((SELECT SUM(Total) FROM dbo.Sales), 0);", connection);
        using var reader = command.ExecuteReader();
        reader.Read();
        return (reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetDecimal(3));
    }
}
