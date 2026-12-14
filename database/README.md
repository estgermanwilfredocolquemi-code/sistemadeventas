# Base de datos de NexCode Sales

La aplicación Windows Forms usa SQL Server para guardar productos, clientes, ventas y pedidos web. El esquema vigente está en [01_create_database.sql](01_create_database.sql).

## Preparar una instancia nueva

1. Instala e inicia el motor de SQL Server (Express o Developer) en Windows.
2. Abre `01_create_database.sql` en SQL Server Management Studio (SSMS).
3. Conéctate a la instancia que usará la aplicación y ejecuta el script completo.
4. El script crea la base `NexCodeSales`, las tablas y los datos de muestra que aún no existan. Se puede ejecutar otra vez sin duplicar tablas ni productos de muestra.
5. En la aplicación, abre **Conexión SQL**, escribe el nombre de esa misma instancia y pulsa **Probar conexión**.

La configuración inicial usa autenticación integrada de Windows y la instancia `./SQLEXPRESS`. Si el servidor tiene otro nombre, selecciónalo en la ventana de conexión. La aplicación guarda esa preferencia localmente en el perfil de Windows, no en GitHub.

## Seguridad y mantenimiento

- El script no elimina ni recrea la base de datos existente.
- No agregues contraseñas reales al script, al código ni a archivos versionados. Para autenticación SQL, configura la cadena de conexión localmente mediante `NEXCODE_SQLSERVER`.
- `legacy/sistemaventas.sql` se conserva solo como referencia histórica. No es el esquema actual y no debe usarse para instalar la versión vigente.
- La tienda web y la aplicación de escritorio deben apuntar a la misma instancia de SQL Server para compartir pedidos.
