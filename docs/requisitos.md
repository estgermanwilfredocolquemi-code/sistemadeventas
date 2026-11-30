# Requisitos y estado

Este documento describe la versión actual Windows Forms conectada a SQL Server. “Implementado” indica que la funcionalidad está presente en el código; no significa que se haya probado contra una instancia SQL Server de producción.

## Funcionales

| ID | Requisito verificable | Estado |
| --- | --- | --- |
| RF-01 | La aplicación abre una interfaz Windows Forms con navegación para productos, clientes, ventas e informes. | Implementado |
| RF-02 | La aplicación lista y busca productos, muestra su stock y permite agregar o editar productos. | Implementado |
| RF-03 | La aplicación permite agregar y editar clientes y consultar sus compras. | Implementado |
| RF-04 | La aplicación permite registrar una venta con varios productos y un cliente. | Implementado en código; falta prueba de integración con SQL Server |
| RF-05 | Al registrar una venta, el sistema vuelve a validar stock y precio y guarda cabecera, detalles y descuento de stock en una transacción. | Implementado en código; falta prueba de integración con SQL Server |
| RF-06 | Los datos de productos, clientes y ventas persisten en SQL Server. | Implementado para las cuatro tablas del script actual |
| RF-07 | El usuario puede elegir y probar la conexión a una instancia SQL Server. | Implementado |
| RF-08 | Las imágenes de muestra del catálogo se cargan y las imágenes elegidas se guardan en el perfil local. | Implementado en código |
| RF-09 | Las vistas de administrador, vendedor y cliente autentican al usuario y aplican permisos. | Pendiente |
| RF-10 | La aplicación administra proveedores, promociones, preventas, devoluciones y facturas. | Pendiente |
| RF-11 | La aplicación registra bajas o anulaciones con auditoría. | Pendiente |

## Calidad y operación

| ID | Criterio verificable | Estado |
| --- | --- | --- |
| RNF-01 | La solución restaura y compila con .NET 10 en Windows. | Pendiente de confirmar en el flujo actualizado de GitHub Actions |
| RNF-02 | La aplicación se ejecuta en Windows con SQL Server y la base inicial preparada. | Documentado; falta prueba de aceptación completa |
| RNF-03 | Los comandos SQL que escriben datos usan parámetros y el registro de venta es transaccional. | Implementado en el repositorio |
| RNF-04 | La compilación automática usa un runner compatible con Windows Forms. | Configurado en `.github/workflows/dotnet-build.yml`; pendiente de resultado |
| RNF-05 | Las pruebas automatizadas cubren operaciones y casos de error. | Pendiente; aún no hay proyecto de pruebas |
| RNF-06 | La autenticación y autorización protegen datos personales antes de uso real. | Pendiente |

## Verificación recomendada

Después de cada cambio, compila la solución y, cuando esté disponible una instancia de prueba, valida conexión, altas/ediciones, historial y una venta con stock suficiente e insuficiente. No marques una prueba de integración como aprobada basándote solo en una compilación.
