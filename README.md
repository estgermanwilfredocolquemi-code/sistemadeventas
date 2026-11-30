# Sistema de Ventas NexCode Sales

## Actualización: versión Windows Forms y SQL Server (30-11-2026)

Este bloque describe la versión actual del proyecto. Las secciones posteriores conservan la documentación original del prototipo de consola y sirven como referencia de su estado anterior.

NexCode Sales ahora cuenta con una interfaz de escritorio **Windows Forms** y persistencia en **SQL Server**. Permite consultar y agregar productos y clientes, registrar una venta y consultar un resumen. El registro de una venta guarda cabecera y detalle, valida existencias y descuenta stock dentro de una transacción.

### Requisitos actuales

- Windows 10/11 y SDK de .NET 10.
- SQL Server local (Developer, Express o instancia compatible).
- SQL Server Management Studio para preparar la base de datos.

### Preparar la base de datos y ejecutar

1. Ejecuta [database/01_create_database.sql](database/01_create_database.sql) en SSMS conectado a tu instancia. Crea `NexCodeSales`, las tablas y datos de muestra.
2. La conexión inicial usa Windows Authentication e intenta con `.\SQLEXPRESS`. Desde la app puedes probar otra instancia y guardar la opción. Si usas otra instancia, configura `NEXCODE_SQLSERVER` antes de iniciar, por ejemplo:

```powershell
$env:NEXCODE_SQLSERVER = "Server=.\SQLEXPRESS;Database=NexCodeSales;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
```

3. Desde la raíz del repositorio, ejecuta:

```powershell
dotnet restore src/NexCodeSales/NexCodeSales.csproj
dotnet run --project src/NexCodeSales/NexCodeSales.csproj
```

La app necesita que SQL Server esté iniciado y que el script se haya ejecutado. El proyecto referencia `Microsoft.Data.SqlClient` para conectar C# con SQL Server.



### Perfiles y funciones añadidas

- **Administrador:** panel de control con accesos al catálogo, clientes, ventas e indicadores. En esta versión el perfil es una vista; todavía no hay inicio de sesión ni permisos por cuenta.
- **Vendedor:** búsqueda de productos, consulta de stock y registro de una venta con varios artículos.
- **Cliente:** consulta del catálogo y del historial asociado al cliente seleccionado.
- Productos y clientes pueden agregarse y editarse. El historial muestra ventas recientes, cantidad de artículos y total.

### Si aparece el error de conexión 40

Ese mensaje significa que el nombre de instancia no responde o que el servicio SQL Server está detenido. En la ventana **Conexión SQL** prueba `.\\SQLEXPRESS`, `(localdb)\\MSSQLLocalDB` o `localhost`.

1. Abre `services.msc` y confirma que el servicio de tu instancia, por ejemplo **SQL Server (SQLEXPRESS)**, esté iniciado.
2. Si no existe ese servicio, instala SQL Server Express con **Database Engine Services**. SSMS solo administra el servidor; no lo instala.
3. En SSMS conéctate a la misma instancia y ejecuta `database/01_create_database.sql`.
4. En la app usa **Probar conexión**. La prueba indica por separado si no encuentra la instancia o si falta la base `NexCodeSales`.

La instancia escogida se guarda en la configuración local del usuario y se vuelve a usar en el siguiente inicio.

NexCode Sales es una aplicación de consola en C# para explorar las operaciones básicas de una tienda: consultar productos y existencias, agregar productos y registrar ventas.

## Estado actual

El código fuente proviene del proyecto incluido en `sistema de ventas.rar`. Se organizó bajo `src/NexCodeSales` y se conservó su comportamiento principal. La aplicación es un prototipo académico: mantiene sus datos en memoria mientras está abierta.

## Quiénes lo usan

- **Administrador:** consulta usuarios de ejemplo y ve las funciones previstas para su rol.
- **Vendedor:** consulta productos y clientes, y registra ventas.
- **Cliente:** consulta la lista de clientes de ejemplo.
- **Desarrollador:** compila y continúa el prototipo.

## Funciones implementadas

- Menú de consola con opciones para administrador, vendedor, cliente, productos, inventario, ventas, reportes y salida.
- Lista inicial de tres productos, un cliente y dos usuarios de muestra.
- Consulta de productos, clientes e inventario.
- Alta de productos durante la sesión.
- Registro de una venta de un producto, validación de cantidad y descuento del stock disponible.
- Reporte del total acumulado de ventas y conteos de productos, clientes y usuarios.
- Clasificación de inventario: sin stock, stock bajo (cinco unidades o menos) y disponible.

## Límites conocidos

- Productos, clientes, usuarios, existencias y ventas se reinician al cerrar la aplicación.
- Cada venta contiene un solo producto.
- Los datos de ejemplo y las operaciones son demostrativos.
- El menú presenta opciones por rol, pero no hay inicio de sesión ni verificación de permisos.
- La administración completa de usuarios, clientes, proveedores, promociones y reportes detallados sigue pendiente.
- La lógica y los menús están concentrados en `Program.cs`; separar responsabilidades es una mejora futura.

## Equipo

Las responsabilidades son una propuesta tomada del material de planificación del equipo y deben ratificarse antes de asignarlas como cargos permanentes.

| Integrante | Responsabilidad propuesta |
| --- | --- |
| Colque Mita German Wilfredo | Coordinación y análisis |
| Pozo Teran Axel Erwin | Diseño técnico |
| García Limachi Paola Andrea | Reglas de negocio y validación |
| Fernanda Jarjury Andreia | Documentación y pruebas |

## Requisitos

- SDK de .NET 10.
- Git para clonar y contribuir.
- Windows, macOS o Linux con soporte para aplicaciones de consola .NET.

## Instalar, compilar y ejecutar

Desde la raíz del repositorio:

```bash
dotnet --version
dotnet restore NexCodeSales.slnx
dotnet run --project src/NexCodeSales/NexCodeSales.csproj
```

Para compilar en modo de publicación:

```bash
dotnet build NexCodeSales.slnx --configuration Release
```

Al iniciar, el programa muestra el menú principal. Los cambios permanecen solo durante la sesión.

## Documentación

- [Visión y alcance](docs/vision-y-alcance.md)
- [Requisitos y su estado](docs/requisitos.md)
- [Arquitectura del programa](docs/arquitectura.md)
- [Modelo de datos del Hito 3 y estado de su SQL](docs/modelo-de-datos.md)
- [Plan de trabajo propuesto](docs/planificacion/planificacion.md)
- [Seguimiento](docs/planificacion/seguimiento.md)
- [Diagrama de arquitectura](docs/diagramas/arquitectura.mmd)
- [Manual de ejecución](docs/manuales/ejecucion-local.md)
- [Equipo](docs/equipo/integrantes-y-roles.md) y [acuerdos de trabajo](docs/equipo/acuerdos-de-trabajo.md)

## Base de datos

El modelo relacional propuesto para SQL Server y sus diferencias con el SQL recibido se describen en [modelo de datos](docs/modelo-de-datos.md). La aplicación actual todavía no se conecta a la base. El SQL recibido se conserva como referencia histórica en [database/](database/README.md).

## Calidad

GitHub Actions compila el proyecto en cada cambio a la rama principal y en cada pull request. No se incluye aún un proyecto de pruebas automatizadas; la compilación no sustituye las pruebas funcionales.

Consulta [cómo contribuir](CONTRIBUTING.md), el [registro de cambios](CHANGELOG.md), la [política de seguridad](SECURITY.md) y el aviso de [licencia](LICENSE).



