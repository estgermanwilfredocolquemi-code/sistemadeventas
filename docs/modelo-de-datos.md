# Modelo de datos

Este documento separa el esquema utilizado por la aplicación del modelo académico de 17 tablas. Son dos alcances distintos.

## Esquema actual de la aplicación

La aplicación consulta SQL Server mediante `src/NexCodeSales/Data/SalesRepository.cs`. El script de instalación `database/01_create_database.sql` crea cuatro tablas:

| Tabla | Datos principales | Uso |
| --- | --- | --- |
| `Products` | `ProductId`, `Name`, `Category`, `Price`, `Stock`, `ImagePath` | Catálogo e inventario |
| `Customers` | `CustomerId`, `Name`, `Phone`, `Email` | Directorio de clientes |
| `Sales` | `SaleId`, `CustomerId`, `SaleDate`, `Total` | Cabecera e historial de ventas |
| `SaleDetails` | `SaleDetailId`, `SaleId`, `ProductId`, `Quantity`, `UnitPrice` | Productos de cada venta |

`Sales.CustomerId` referencia a `Customers`. `SaleDetails.SaleId` referencia a `Sales` y `SaleDetails.ProductId` referencia a `Products`. La aplicación crea la cabecera, las líneas y la actualización de stock en una transacción SQL.

Las imágenes de muestra usan rutas relativas al directorio de la aplicación. Las imágenes seleccionadas se copian en el perfil local del usuario y la ruta se guarda en `Products.ImagePath`.

## Modelo académico del Hito 3 (no integrado)

El documento del Hito 3 describe un modelo relacional de 17 tablas para usuarios y roles, proveedores, catálogo, inventario, promociones, preventas, ventas y reportes. La aplicación actual no crea ni consulta esas tablas. El diseño lógico se conserva a continuación como referencia del trabajo académico, no como descripción del esquema ejecutado.

## Alcance del modelo lógico final descrito

El modelo representa roles y usuarios, clientes y vendedores, catálogo e inventario, descuentos y promociones, preventas y ventas, proveedores y reportes semanales. Usa SQL Server y la convención de nombres en minúsculas, `snake_case`, sin tildes, con tablas plurales y restricciones con prefijos `pk_`, `fk_`, `uq_`, `ck_` y `df_`.

| Tabla | Propósito | Clave primaria |
| --- | --- | --- |
| `roles` | Catálogo de roles | `id_rol` |
| `proveedores` | Empresas proveedoras | `id_proveedor` |
| `categorias` | Clasificación de productos | `id_categoria` |
| `descuentos` | Descuentos y vigencia | `id_descuento` |
| `usuarios` | Cuentas y rol asignado | `id_usuario` |
| `vendedores` | Perfil de vendedor asociado a usuario | `id_vendedor` |
| `clientes` | Perfil de cliente asociado a usuario | `id_cliente` |
| `productos` | Catálogo comercial | `id_producto` |
| `inventarios` | Existencias por producto | `id_inventario` |
| `promociones` | Promociones comerciales | `id_promocion` |
| `preventas` | Cabecera de reserva | `id_preventa` |
| `ventas` | Cabecera de venta | `id_venta` |
| `detalles_ventas` | Productos y cantidades de una venta | `id_detalle_venta` |
| `proveedores_productos` | Relación proveedor–producto y precio de compra | `id_proveedor` + `id_producto` |
| `ventas_promociones` | Relación venta–promoción | `id_venta` + `id_promocion` |
| `preventas_productos` | Productos reservados y precio | `id_preventa` + `id_producto` |
| `reportes_semanales` | Resumen histórico por semana | `id_reporte_semanal` |

## Relaciones principales del modelo académico

- `roles` 1:N `usuarios`; `usuarios` 1:0..1 `vendedores` y 1:0..1 `clientes`.
- `categorias` 1:N `productos`; `descuentos` 0..1:N `productos`.
- `productos` 1:1 `inventarios`.
- `clientes` y `vendedores` se relacionan 1:N con `preventas` y `ventas`.
- `ventas` 1:N `detalles_ventas`; `productos` 1:N `detalles_ventas`.
- `proveedores` y `productos` se relacionan N:M mediante `proveedores_productos`.
- `ventas` y `promociones` se relacionan N:M mediante `ventas_promociones`.
- `preventas` y `productos` se relacionan N:M mediante `preventas_productos`.

El Hito propone guardar existencias en `inventarios.stock_actual`, no duplicarlas en `productos`; calcular subtotales desde cantidad y precio unitario; y almacenar hashes de contraseñas. Estas decisiones pertenecen al diseño académico y no al esquema SQL actual de la aplicación.

## SQL histórico

`database/legacy/sistemaventas.sql` es una versión anterior recibida con el material. Contiene 18 tablas y no coincide ni con el esquema actual de la aplicación ni con el modelo académico final de 17 tablas. No debe utilizarse como script de instalación. La copia del repositorio elimina la instrucción que borraba la base y reemplaza credenciales de ejemplo por marcadores.

El archivo físico del modelo académico de 17 tablas no estaba en el material recibido, por lo que no se ha verificado contra un DDL canónico.
