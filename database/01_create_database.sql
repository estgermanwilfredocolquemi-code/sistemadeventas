IF DB_ID(N'NexCodeSales') IS NULL
    EXEC(N'CREATE DATABASE NexCodeSales');
GO

USE NexCodeSales;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        ProductId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Name NVARCHAR(120) NOT NULL,
        Category NVARCHAR(80) NOT NULL,
        Price DECIMAL(12,2) NOT NULL,
        Stock INT NOT NULL,
        CONSTRAINT CK_Products_Price CHECK (Price > 0),
        CONSTRAINT CK_Products_Stock CHECK (Stock >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        CustomerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
        Name NVARCHAR(120) NOT NULL,
        Phone NVARCHAR(30) NULL,
        Email NVARCHAR(180) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sales
    (
        SaleId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Sales PRIMARY KEY,
        CustomerId INT NOT NULL,
        SaleDate DATETIME2(0) NOT NULL CONSTRAINT DF_Sales_SaleDate DEFAULT SYSDATETIME(),
        Total DECIMAL(12,2) NOT NULL,
        CONSTRAINT CK_Sales_Total CHECK (Total >= 0),
        CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
    );
END;
GO

IF OBJECT_ID(N'dbo.SaleDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaleDetails
    (
        SaleDetailId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleDetails PRIMARY KEY,
        SaleId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(12,2) NOT NULL,
        CONSTRAINT CK_SaleDetails_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_SaleDetails_UnitPrice CHECK (UnitPrice >= 0),
        CONSTRAINT FK_SaleDetails_Sales FOREIGN KEY (SaleId) REFERENCES dbo.Sales(SaleId),
        CONSTRAINT FK_SaleDetails_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT dbo.Products (Name, Category, Price, Stock)
    VALUES (N'Laptop', N'Electrónica', 4500.00, 10),
           (N'Mouse', N'Accesorios', 80.00, 25),
           (N'Teclado', N'Accesorios', 150.00, 15);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    INSERT dbo.Customers (Name, Phone, Email)
    VALUES (N'Cliente General', N'70000000', N'cliente@example.com');
END;
GO
