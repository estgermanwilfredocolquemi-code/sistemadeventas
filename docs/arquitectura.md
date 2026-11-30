# Arquitectura de la aplicación

## Componentes actuales

NexCode Sales es una aplicación de escritorio Windows Forms en C#/.NET 10. La interfaz, los modelos y el acceso a SQL Server están separados en archivos distintos.

| Componente | Ubicación | Responsabilidad |
| --- | --- | --- |
| Inicio | `src/NexCodeSales/Program.cs` | Inicializa Windows Forms y abre la ventana principal |
| Interfaz y navegación | `src/NexCodeSales/MainForm.cs` | Páginas, paneles, consultas, acciones y estado de conexión |
| Formularios | `ProductDialog.cs`, `CustomerDialog.cs`, `SaleDialog.cs`, `ConnectionSetupDialog.cs` | Alta/edición de registros, carrito y configuración de SQL |
| Modelos | `src/NexCodeSales/Models/` | Representa productos, clientes y líneas de venta |
| Acceso a datos | `src/NexCodeSales/Data/SalesRepository.cs` | Consultas, altas, modificaciones, reportes y registro de ventas |
| Configuración SQL | `src/NexCodeSales/Data/Database.cs` | Cadena de conexión, prueba de conexión y ajuste local |
| Imágenes | `src/NexCodeSales/Data/ProductImageStorage.cs` | Copia imágenes elegidas y crea miniaturas |
| Esquema inicial | `database/01_create_database.sql` | Crea la base de datos y carga datos de muestra |

## Persistencia actual

La aplicación se conecta a SQL Server. El script de instalación define las tablas `Products`, `Customers`, `Sales` y `SaleDetails`. El esquema académico de 17 tablas descrito en [modelo-de-datos.md](modelo-de-datos.md) es una propuesta independiente y todavía no está integrado.

La cadena predeterminada usa autenticación integrada de Windows y la instancia `.\SQLEXPRESS`. La instancia se puede elegir desde la aplicación. Las imágenes seleccionadas por el usuario se guardan bajo el perfil local de Windows; las imágenes incluidas con el proyecto se empaquetan con la aplicación.

## Flujo de una venta

1. La interfaz construye un carrito y evita agregar una cantidad mayor que el stock cargado.
2. El repositorio abre una transacción SQL y vuelve a comprobar precio y existencias.
3. Inserta la cabecera y los detalles de venta y descuenta las existencias.
4. Confirma todo en una sola transacción; si una operación falla, revierte los cambios.

## Límites y evolución

- Los perfiles Administrador, Vendedor y Cliente solo cambian las vistas. No hay autenticación ni autorización técnica.
- No se han implementado proveedores, promociones, preventas, devoluciones ni facturas.
- No existe una suite automatizada de pruebas. Conviene agregar pruebas para validación de productos, conexión y transacciones de venta.
- El proyecto usa Windows Forms y su compilación automatizada debe ejecutarse en Windows.
