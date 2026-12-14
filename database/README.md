# Base de datos de NexCode Sales

La aplicación Windows Forms usa SQL Server para guardar productos, clientes, ventas y pedidos web. El esquema vigente está en [01_create_database.sql](01_create_database.sql).

## Instalación

1. Instala e inicia el motor SQL Server Express o Developer.
2. Abre `01_create_database.sql` en SQL Server Management Studio (SSMS), conéctate a la instancia que usará la app y ejecuta todo el script.
3. En NexCode Sales, abre **Conexión SQL**, escribe el nombre de esa misma instancia y pulsa **Probar conexión**.

El script crea `NexCodeSales`, sus tablas y los registros de muestra. No elimina la base existente y evita duplicar productos de muestra al ejecutarse otra vez.

## Corregir acceso del usuario de Windows

Si la aplicación informa que no puede abrir `NexCodeSales` para tu usuario, abre `02_grant_windows_access.sql` y cambia `DOMINIO\\Usuario` por el usuario que aparece en el error. En la captura de este equipo el usuario es `DESKTOP-S8ITEG5\\HP`. Ejecuta el script en SSMS conectado a la instancia correcta con una cuenta que administre SQL Server. El script concede solo lectura y escritura en la base de la aplicación. Luego pulsa **Probar conexión** de nuevo.

## Seguridad

- No subas contraseñas ni cadenas de conexión privadas a GitHub.
- `legacy/sistemaventas.sql` es una referencia histórica; no lo uses para instalar el esquema vigente.
- La tienda web y la aplicación deben conectarse a la misma instancia SQL Server para compartir pedidos.
