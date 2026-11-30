# Manual de instalación y ejecución local

## Requisitos

- Windows 10 u 11.
- SDK de .NET 10 instalado y disponible en `PATH`.
- Motor de SQL Server 2019 o posterior (Express o Developer sirven para desarrollo).
- SSMS para ejecutar el script de instalación de la base de datos.
- Git para clonar el repositorio.

## Preparar SQL Server

1. Inicia la instancia que usarás. La configuración inicial de la aplicación apunta a `.\SQLEXPRESS`.
2. En SSMS, conéctate a esa misma instancia.
3. Abre y ejecuta `database/01_create_database.sql`. El script crea `NexCodeSales`, las tablas utilizadas por la aplicación y datos de ejemplo.
4. Si utilizas otra instancia, la aplicación permite seleccionarla y probarla en **Conexión SQL**.

## Restaurar, compilar y ejecutar

Desde la raíz del repositorio:

```powershell
dotnet --version
dotnet restore NexCodeSales.slnx
dotnet build NexCodeSales.slnx --configuration Release
dotnet run --project src/NexCodeSales/NexCodeSales.csproj
```

La aplicación es Windows Forms y requiere Windows para ejecutarse. SQL Server debe estar iniciado y la base de datos creada antes de abrirla.

## Configurar una cadena de conexión alternativa

La aplicación usa autenticación integrada de Windows por defecto. Para la sesión actual de PowerShell, puedes definir `NEXCODE_SQLSERVER` antes de ejecutar:

```powershell
$env:NEXCODE_SQLSERVER = "Server=.\SQLEXPRESS;Database=NexCodeSales;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
dotnet run --project src/NexCodeSales/NexCodeSales.csproj
```

No guardes contraseñas en el repositorio. Si configuras autenticación SQL, protege la cadena y evita compartirla.

## Problemas comunes

- **No se encuentra `dotnet`:** instala el SDK de .NET 10 y abre una terminal nueva.
- **SDK incompatible:** revisa las versiones instaladas con `dotnet --list-sdks`.
- **Error de conexión SQL 40:** confirma que el servicio del motor está activo, que el nombre de instancia coincide con el de SSMS y que el script se ejecutó en esa misma instancia. SSMS por sí solo no instala ni inicia el motor.
- **No existe `NexCodeSales`:** ejecuta `database/01_create_database.sql` en la instancia seleccionada y vuelve a probar la conexión.
- **Falla la compilación en CI:** revisa que GitHub Actions use un runner Windows para el proyecto Windows Forms.
