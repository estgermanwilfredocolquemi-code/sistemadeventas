# Visión y alcance

## Visión

NexCode Sales es una aplicación académica de escritorio para consultar inventario, administrar productos y clientes y registrar ventas mediante una interfaz Windows Forms.

## Usuarios objetivo

- Personal de tienda que necesita consultar catálogo e inventario y registrar ventas.
- Clientes de demostración que consultan el catálogo y un historial asociado a un cliente seleccionado.
- Estudiantes y desarrolladores que amplían el prototipo.

## Alcance implementado

La aplicación usa SQL Server para persistir productos, clientes y ventas. Permite consultar, agregar y editar productos y clientes; registrar ventas con varios productos; consultar historial e indicadores; configurar la conexión a SQL Server; y asociar imágenes al catálogo.

La base utilizada por la aplicación contiene las tablas `Products`, `Customers`, `Sales` y `SaleDetails`, definidas en `database/01_create_database.sql`.

## Fuera del alcance actual

Los perfiles Administrador, Vendedor y Cliente no autentican ni autorizan usuarios. La aplicación no implementa administración de proveedores, promociones, preventas, devoluciones, facturas ni auditoría de bajas. El modelo académico de 17 tablas documentado para el Hito 3 todavía no está conectado a la aplicación.

## Criterios para continuar

- La solución restaura y compila en un runner Windows.
- Se verifican las operaciones con una instancia de prueba SQL Server.
- Las pruebas automatizadas cubren reglas de venta, inventario y errores de conexión.
- Se implementa autenticación y autorización antes de usar datos personales o de negocio reales.
