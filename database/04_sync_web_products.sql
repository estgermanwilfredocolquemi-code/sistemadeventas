-- Sincroniza el catálogo web en la base NexCodeSales existente.
-- No elimina productos ni otras tablas; actualiza coincidencias y agrega los faltantes.
USE [NexCodeSales];
GO
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL THROW 50010, 'No existe dbo.Products en NexCodeSales.', 1;
IF COL_LENGTH(N'dbo.Products', N'WebDetail') IS NULL ALTER TABLE dbo.Products ADD WebDetail NVARCHAR(180) NULL;
IF COL_LENGTH(N'dbo.Products', N'WebImageUrl') IS NULL ALTER TABLE dbo.Products ADD WebImageUrl NVARCHAR(500) NULL;
IF COL_LENGTH(N'dbo.Products', N'WebBadge') IS NULL ALTER TABLE dbo.Products ADD WebBadge NVARCHAR(80) NULL;
GO
DECLARE @Catalog TABLE(Name NVARCHAR(120), Category NVARCHAR(80), Detail NVARCHAR(180), Price DECIMAL(12,2), ImageUrl NVARCHAR(500), Badge NVARCHAR(80) NULL, Stock INT);
INSERT @Catalog (Name,Category,Detail,Price,ImageUrl,Badge,Stock) VALUES
    (N'Coca-Cola Original', N'Bebidas', N'Bebida fría · 2 L', 16, N'https://images.unsplash.com/photo-1562952546-12992a813a51?auto=format&fit=crop&w=720&q=82', N'Más pedido', 18),
    (N'Fanta Naranja', N'Bebidas', N'Gaseosa · 2 L', 15, N'https://images.unsplash.com/photo-1664665239594-6164d65bba39?auto=format&fit=crop&w=720&q=82', N'Nuevo', 12),
    (N'Agua mineral', N'Bebidas', N'Sin gas · 2 L', 7, N'https://images.unsplash.com/photo-1548839140-29a749e1cf4d?auto=format&fit=crop&w=720&q=82', NULL, 24),
    (N'Jugo natural de naranja', N'Bebidas', N'Recién exprimido · 500 ml', 14, N'https://images.unsplash.com/photo-1613478223719-2ab802602423?auto=format&fit=crop&w=720&q=82', N'Natural', 10),
    (N'Jugo de frutilla', N'Bebidas', N'Pulpa natural · 500 ml', 15, N'https://images.unsplash.com/photo-1600271886742-f049cd451bba?auto=format&fit=crop&w=720&q=82', NULL, 8),
    (N'Agua con gas', N'Bebidas', N'Agua mineral · 1 L', 8, N'https://images.unsplash.com/photo-1559839914-17aae19cec71?auto=format&fit=crop&w=720&q=82', NULL, 11),
    (N'Papas fritas clásicas', N'Snacks', N'Saladas · 150 g', 9.5, N'https://images.unsplash.com/photo-1573080496219-bb080dd4f877?auto=format&fit=crop&w=720&q=82', N'Favorito', 20),
    (N'Galletas con chispas', N'Snacks', N'Paquete familiar · 200 g', 12, N'https://images.unsplash.com/photo-1499636136210-6f4ee915583e?auto=format&fit=crop&w=720&q=82', NULL, 14),
    (N'Chocolate con leche', N'Snacks', N'Barra · 100 g', 8, N'https://images.unsplash.com/photo-1511381939415-e44015466834?auto=format&fit=crop&w=720&q=82', NULL, 16),
    (N'Maní tostado', N'Snacks', N'Sin sal · 180 g', 10, N'https://images.unsplash.com/photo-1567892737950-30c4db37cd89?auto=format&fit=crop&w=720&q=82', NULL, 9),
    (N'Palomitas de maíz', N'Snacks', N'Para microondas · 90 g', 7, N'https://images.unsplash.com/photo-1578849278619-e73505e9610f?auto=format&fit=crop&w=720&q=82', NULL, 17),
    (N'Arroz grano de oro', N'Despensa', N'Largo · 1 kg', 13.5, N'https://images.unsplash.com/photo-1586201375761-83865001e31c?auto=format&fit=crop&w=720&q=82', NULL, 26),
    (N'Fideo spaghetti', N'Despensa', N'Pasta · 500 g', 8, N'https://images.unsplash.com/photo-1551462147-ff29053bfc14?auto=format&fit=crop&w=720&q=82', NULL, 23),
    (N'Aceite vegetal', N'Despensa', N'Girasol · 900 ml', 19, N'https://images.unsplash.com/photo-1474979266404-7eaacbcd87c5?auto=format&fit=crop&w=720&q=82', NULL, 13),
    (N'Azúcar blanca', N'Despensa', N'Bolsa · 1 kg', 9, N'https://images.unsplash.com/photo-1581441363689-1f3c3c414635?auto=format&fit=crop&w=720&q=82', NULL, 28),
    (N'Harina de trigo', N'Despensa', N'Sin preparar · 1 kg', 9.5, N'https://images.unsplash.com/photo-1627485937980-221c88ac04f9?auto=format&fit=crop&w=720&q=82', NULL, 18),
    (N'Café molido', N'Despensa', N'Tueste medio · 250 g', 24, N'https://images.unsplash.com/photo-1559525839-b184a4d698c7?auto=format&fit=crop&w=720&q=82', NULL, 7),
    (N'Pan de molde', N'Panadería', N'Blanco · 600 g', 14, N'https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&w=720&q=82', NULL, 8),
    (N'Croissant de mantequilla', N'Panadería', N'Unidad · horneado hoy', 7, N'https://images.unsplash.com/photo-1555507036-ab1f4038808a?auto=format&fit=crop&w=720&q=82', NULL, 12),
    (N'Leche entera', N'Lácteos', N'Pasteurizada · 1 L', 9, N'https://images.unsplash.com/photo-1563636619-e9143da7973b?auto=format&fit=crop&w=720&q=82', NULL, 18),
    (N'Queso mozzarella', N'Lácteos', N'Para pizza · 400 g', 32, N'https://images.unsplash.com/photo-1486297678162-eb2a19b0a32d?auto=format&fit=crop&w=720&q=82', NULL, 6),
    (N'Yogur de frutilla', N'Lácteos', N'Cremoso · 1 L', 17, N'https://images.unsplash.com/photo-1488477181946-6428a0291777?auto=format&fit=crop&w=720&q=82', NULL, 10),
    (N'Huevos de granja', N'Lácteos', N'Maple pequeño · 12 u', 18, N'https://images.unsplash.com/photo-1518569656558-1f25e69d93d7?auto=format&fit=crop&w=720&q=82', NULL, 9),
    (N'Manzana roja', N'Frutas y verduras', N'Fresca · por kg', 12, N'https://images.unsplash.com/photo-1567306226416-28f0efdc88ce?auto=format&fit=crop&w=720&q=82', NULL, 22),
    (N'Plátano de mesa', N'Frutas y verduras', N'Fresco · por kg', 11, N'https://images.unsplash.com/photo-1571771894821-ce9b6c11b08e?auto=format&fit=crop&w=720&q=82', NULL, 20),
    (N'Naranja de jugo', N'Frutas y verduras', N'Fresca · por kg', 10, N'https://images.unsplash.com/photo-1547514701-42782101795e?auto=format&fit=crop&w=720&q=82', NULL, 16),
    (N'Palta Hass', N'Frutas y verduras', N'Unidad · madura', 6.5, N'https://images.unsplash.com/photo-1523049673857-eb18f1d7b578?auto=format&fit=crop&w=720&q=82', NULL, 13),
    (N'Tomate', N'Frutas y verduras', N'Fresco · por kg', 9, N'https://images.unsplash.com/photo-1546094096-0df4bcaaa337?auto=format&fit=crop&w=720&q=82', NULL, 15),
    (N'Lechuga', N'Frutas y verduras', N'Cabeza fresca · unidad', 6, N'https://images.unsplash.com/photo-1622206151226-18ca2c9ab4a1?auto=format&fit=crop&w=720&q=82', NULL, 8),
    (N'Pizza pepperoni', N'Comidas', N'Congelada · familiar', 49, N'https://images.unsplash.com/photo-1513104890138-7c749659a591?auto=format&fit=crop&w=720&q=82', N'Lista para hornear', 5),
    (N'Hamburguesa clásica', N'Comidas', N'Carne, queso y verduras', 32, N'https://images.unsplash.com/photo-1568901346375-23c9450c58cd?auto=format&fit=crop&w=720&q=82', NULL, 7),
    (N'Pollo a la brasa', N'Comidas', N'Medio pollo · guarnición', 58, N'https://images.unsplash.com/photo-1598103442097-8b74394b95c6?auto=format&fit=crop&w=720&q=82', NULL, 4),
    (N'Helado de vainilla', N'Congelados', N'Pote familiar · 1 L', 26, N'https://images.unsplash.com/photo-1501446529957-6226bd447c46?auto=format&fit=crop&w=720&q=82', NULL, 6),
    (N'Detergente para ropa', N'Hogar', N'Rinde 20 lavados · 1 kg', 22, N'https://images.unsplash.com/photo-1585421514738-01798e348b17?auto=format&fit=crop&w=720&q=82', NULL, 10),
    (N'Papel higiénico', N'Hogar', N'Doble hoja · 4 rollos', 18, N'https://images.unsplash.com/photo-1584556812952-905ffd0c611a?auto=format&fit=crop&w=720&q=82', NULL, 14),
    (N'Comida para perro', N'Mascotas', N'Sabor carne · 1 kg', 29, N'https://images.unsplash.com/photo-1589924691995-400dc9ecc119?auto=format&fit=crop&w=720&q=82', NULL, 8);
UPDATE p SET Category=c.Category, Price=c.Price, Stock=c.Stock, WebDetail=c.Detail, WebImageUrl=c.ImageUrl, WebBadge=c.Badge
FROM dbo.Products p JOIN @Catalog c ON c.Name=p.Name;
INSERT dbo.Products (Name,Category,Price,Stock,WebDetail,WebImageUrl,WebBadge)
SELECT c.Name,c.Category,c.Price,c.Stock,c.Detail,c.ImageUrl,c.Badge FROM @Catalog c
WHERE NOT EXISTS (SELECT 1 FROM dbo.Products p WHERE p.Name=c.Name);
SELECT COUNT(*) AS WebProductsLoaded FROM dbo.Products WHERE WebImageUrl IS NOT NULL;
GO

