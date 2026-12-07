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
        ImagePath NVARCHAR(500) NULL,
        CONSTRAINT CK_Products_Price CHECK (Price > 0),
        CONSTRAINT CK_Products_Stock CHECK (Stock >= 0)
    );
END;
GO

IF COL_LENGTH(N'dbo.Products', N'ImagePath') IS NULL
    ALTER TABLE dbo.Products ADD ImagePath NVARCHAR(500) NULL;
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

IF OBJECT_ID(N'dbo.WebOrders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WebOrders
    (
        WebOrderId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_WebOrders PRIMARY KEY,
        OrderCode VARCHAR(24) NOT NULL CONSTRAINT UQ_WebOrders_OrderCode UNIQUE,
        CustomerName NVARCHAR(120) NOT NULL,
        Phone NVARCHAR(30) NOT NULL,
        Email NVARCHAR(180) NULL,
        Zone NVARCHAR(100) NOT NULL,
        Address NVARCHAR(300) NOT NULL,
        Note NVARCHAR(500) NULL,
        Total DECIMAL(12,2) NOT NULL,
        Status NVARCHAR(40) NOT NULL CONSTRAINT DF_WebOrders_Status DEFAULT N'Pedido recibido',
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_WebOrders_CreatedAt DEFAULT SYSDATETIME(),
        DeliveryMinutes INT NULL,
        CONSTRAINT CK_WebOrders_Total CHECK (Total >= 0)
    );
    CREATE INDEX IX_WebOrders_Phone_CreatedAt ON dbo.WebOrders(Phone, CreatedAt DESC);
    CREATE INDEX IX_WebOrders_Status_CreatedAt ON dbo.WebOrders(Status, CreatedAt DESC);
END;
GO

IF OBJECT_ID(N'dbo.WebOrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WebOrderItems
    (
        WebOrderItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_WebOrderItems PRIMARY KEY,
        WebOrderId INT NOT NULL,
        ProductName NVARCHAR(160) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(12,2) NOT NULL,
        CONSTRAINT CK_WebOrderItems_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_WebOrderItems_UnitPrice CHECK (UnitPrice >= 0),
        CONSTRAINT FK_WebOrderItems_WebOrders FOREIGN KEY (WebOrderId) REFERENCES dbo.WebOrders(WebOrderId)
    );
END;
GO

DECLARE @SampleProducts TABLE
(
    Name NVARCHAR(120), Category NVARCHAR(80), Price DECIMAL(12,2), Stock INT, ImagePath NVARCHAR(500)
);
INSERT INTO @SampleProducts (Name, Category, Price, Stock, ImagePath)
VALUES
    (N'Laptop 15 pulgadas', N'Computación', 4899.00, 8, N'Assets/Products/laptop.png'),
    (N'Mouse inalámbrico', N'Accesorios', 149.00, 28, N'Assets/Products/mouse.png'),
    (N'Teclado mecánico RGB', N'Accesorios', 389.00, 14, N'Assets/Products/keyboard.png'),
    (N'Monitor Full HD 24', N'Computación', 1299.00, 7, N'Assets/Products/monitor.png'),
    (N'Audífonos Bluetooth', N'Audio', 299.00, 21, N'Assets/Products/headphones.png'),
    (N'Webcam HD', N'Accesorios', 249.00, 11, N'Assets/Products/webcam.png'),
    (N'Memoria USB 64 GB', N'Almacenamiento', 69.00, 35, N'Assets/Products/usb-drive.png'),
    (N'SSD externo 1 TB', N'Almacenamiento', 799.00, 9, N'Assets/Products/external-ssd.png'),
    (N'Parlante portátil', N'Audio', 349.00, 13, N'Assets/Products/speaker.png'),
    (N'Teléfono inteligente', N'Telefonía', 2199.00, 6, N'Assets/Products/smartphone.png'),
    (N'Router Wi-Fi', N'Redes', 459.00, 12, N'Assets/Products/router.png'),
    (N'Impresora multifunción', N'Oficina', 1599.00, 4, N'Assets/Products/printer.png'),
    (N'Tablet 10 pulgadas', N'Telefonía', 1799.00, 5, N'Assets/Products/tablet.png'),
    (N'Cargador portátil', N'Accesorios', 189.00, 20, N'Assets/Products/power-bank.png'),
    (N'Control inalámbrico', N'Videojuegos', 429.00, 10, N'Assets/Products/game-controller.png'),
    (N'Lámpara de escritorio LED', N'Oficina', 179.00, 16, N'Assets/Products/desk-lamp.png'),
    (N'Micrófono USB', N'Audio', 529.00, 6, N'Assets/Products/microphone.png'),
    (N'Base refrigerante para laptop', N'Computación', 229.00, 8, N'Assets/Products/laptop-cooler.png');

INSERT INTO dbo.Products (Name, Category, Price, Stock, ImagePath)
SELECT seed.Name, seed.Category, seed.Price, seed.Stock, seed.ImagePath
FROM @SampleProducts AS seed
WHERE NOT EXISTS (SELECT 1 FROM dbo.Products AS product WHERE product.Name = seed.Name);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    INSERT dbo.Customers (Name, Phone, Email)
    VALUES (N'Cliente General', N'70000000', N'cliente@example.com');
END;
GO
