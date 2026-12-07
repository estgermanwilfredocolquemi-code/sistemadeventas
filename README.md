# NexCode Sales

Aplicación de escritorio académica para ventas e inventario, desarrollada con C# y .NET 10 Windows Forms. Usa SQL Server para almacenar productos, clientes y ventas.

> La selección de perfiles Administrador, Vendedor y Cliente es solo una demostración visual. La aplicación todavía no tiene cuentas, inicio de sesión ni autorización real.

## Vista previa

<p align="center">
  <img src="src/NexCodeSales/Assets/Products/laptop.png" alt="Laptop del catálogo" width="150" />
  <img src="src/NexCodeSales/Assets/Products/monitor.png" alt="Monitor del catálogo" width="150" />
  <img src="src/NexCodeSales/Assets/Products/keyboard.png" alt="Teclado del catálogo" width="150" />
  <img src="src/NexCodeSales/Assets/Products/headphones.png" alt="Audífonos del catálogo" width="150" />
</p>

<p align="center"><em>Algunos productos de muestra incluidos en el catálogo de NexCode Sales.</em></p>

## Funciones disponibles

- Consultar y buscar productos e inventario; agregar y editar productos.
- Asociar imágenes a productos. Las imágenes elegidas se copian al perfil local del usuario.
- Registrar clientes y editar sus datos.
- Registrar ventas con varios productos. El sistema vuelve a comprobar precio y stock en SQL Server y guarda venta, detalle y descuento de inventario en una transacción.
- Consultar historial de ventas, compras por cliente y resúmenes.
- Configurar y probar la instancia de SQL Server desde la aplicación.

## Requisitos

- Windows 10 u 11.
- SDK de .NET 10.
- SQL Server 2019 o posterior (Express o Developer sirven para desarrollo).
- SSMS para ejecutar el script inicial de la base de datos.

## Instalación y ejecución

Clona el repositorio:

```powershell
git clone https://github.com/estgermanwilfredocolquemi-code/sistemadeventas.git
cd sistemadeventas
```

En SSMS, conéctate a la instancia de SQL Server que usarás y ejecuta [database/01_create_database.sql](database/01_create_database.sql). Luego, desde la raíz del repositorio:

```powershell
dotnet restore NexCodeSales.slnx
dotnet build NexCodeSales.slnx --configuration Release
dotnet run --project src/NexCodeSales/NexCodeSales.csproj
```

La conexión inicial usa autenticación integrada de Windows con `.\SQLEXPRESS`. Si tu instancia tiene otro nombre, selecciónala en **Conexión SQL** y prueba la conexión. Usa la misma instancia al ejecutar el script en SSMS.

También puedes establecer `NEXCODE_SQLSERVER` antes de iniciar la aplicación. Por ejemplo:

```powershell
$env:NEXCODE_SQLSERVER = "Server=.\SQLEXPRESS;Database=NexCodeSales;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
```

No incluyas credenciales reales en archivos versionados.

## Estructura

```text
.
├── .github/workflows/       # Compilación automática en Windows
├── database/                # Script actual y SQL histórico
├── docs/                    # Arquitectura, requisitos y guías
├── scripts/                 # Utilidad de compilación
├── src/NexCodeSales/        # Aplicación Windows Forms
│   ├── Assets/Products/     # Imágenes de muestra
│   ├── Data/                # Conexión y repositorio SQL
│   └── Models/              # Modelos de productos, clientes y ventas
└── tests/                   # Estado y notas de pruebas
```

## Base de datos y pruebas

El script actual crea la base `NexCodeSales` y las tablas `Products`, `Customers`, `Sales` y `SaleDetails`. No implementa todavía el modelo académico completo de 17 tablas. Revisa [el modelo de datos](docs/modelo-de-datos.md) y [la guía de base de datos](database/README.md).

GitHub Actions restaura y compila la solución en un runner Windows. Aún no hay un proyecto de pruebas automatizadas ni pruebas de integración contra SQL Server; una compilación exitosa no sustituye esas comprobaciones.

## Limitaciones conocidas

- Los perfiles no autentican usuarios ni protegen el historial de clientes.
- No se han implementado proveedores, promociones, preventas, devoluciones, facturas ni eliminación con auditoría.
- La aplicación requiere conexión a SQL Server para cargar y guardar datos.
- El SQL histórico de `database/legacy` no debe utilizarse para instalar la aplicación.

## Documentación

- [Visión y alcance](docs/vision-y-alcance.md)
- [Requisitos y estado](docs/requisitos.md)
- [Arquitectura](docs/arquitectura.md)
- [Manual de instalación y ejecución](docs/manuales/ejecucion-local.md)
- [Modelo de datos](docs/modelo-de-datos.md)
- [Planificación y seguimiento](docs/planificacion/)
- [Equipo y acuerdos](docs/equipo/)
- [Contribuir](CONTRIBUTING.md)
- [Seguridad](SECURITY.md)
- [Registro de cambios](CHANGELOG.md)
- [Licencia](LICENSE)
