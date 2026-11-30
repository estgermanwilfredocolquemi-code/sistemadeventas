# Base de datos

## Script utilizado por la aplicación

Ejecuta [01_create_database.sql](01_create_database.sql) en SQL Server. El script crea la base `NexCodeSales`, las tablas `Products`, `Customers`, `Sales` y `SaleDetails`, y carga productos y un cliente de muestra.

El script evita crear de nuevo las tablas existentes y evita volver a insertar productos de muestra con el mismo nombre. Está pensado como inicialización del esquema de esta versión; no sustituye un sistema completo de migraciones para actualizar esquemas arbitrarios.

## Esquema académico e histórico

El modelo relacional académico de 17 tablas se describe en [docs/modelo-de-datos.md](../docs/modelo-de-datos.md), pero aún no corresponde al esquema que consulta la aplicación.

[legacy/sistemaventas.sql](legacy/sistemaventas.sql) es un script histórico de una versión anterior. No lo uses para instalar esta aplicación: sus tablas y columnas no coinciden con el código actual. La copia archivada evita eliminar una base existente y reemplaza credenciales de muestra por marcadores.
