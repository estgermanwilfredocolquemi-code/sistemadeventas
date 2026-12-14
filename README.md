# NexCode Sales — Windows Forms + SQL Server

## Acceso rápido

- **Tienda web (catálogo):** [Abrir NexCode Market](https://raw.githack.com/estgermanwilfredocolquemi-code/sistemadeventas/main/web/index.html)
- **Ejecutable para Windows x64:** [Descargar la versión más reciente](https://github.com/estgermanwilfredocolquemi-code/sistemadeventas/releases/latest/download/NexCodeSales-win-x64.zip)
- **Cambios y publicaciones:** [Releases de GitHub](https://github.com/estgermanwilfredocolquemi-code/sistemadeventas/releases)

El enlace abre la tienda estática desde el repositorio. El registro de pedidos necesita que NexCodeSales.Api esté publicado y conectado a SQL Server; la API de pedidos aún no está publicada en un servidor accesible desde Internet.


## Actualización: perfiles, ventas y solución de conexión

La versión ampliada añade espacios para **Administrador**, **Vendedor** y **Cliente**, una ventana moderna con navegación lateral y panel de indicadores, búsquedas y edición de productos y clientes, historial de ventas, catálogo para clientes y ventas con varios productos. El perfil del vendedor puede registrar ventas; el portal del cliente permite consultar catálogo e historial asociado a un cliente elegido.

La selección de perfil todavía es visual: esta versión no incluye cuentas, contraseñas ni autorización por usuario. La administración de proveedores, promociones, preventas, impresión de facturas y eliminación con auditoría siguen como mejoras futuras.

### Si aparece el error de conexión 40

El error de la captura indica que SQL Server no encontró la instancia indicada o que el servicio no está iniciado. La app ahora muestra **Conexión SQL** para probar las instancias `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB` y `localhost`; elige la que exista en tu equipo.

1. En Windows abre **Servicios** (`services.msc`) y revisa que **SQL Server (SQLEXPRESS)** o tu instancia esté en estado **En ejecución**.
2. Si no aparece ese servicio, instala SQL Server Express con **Database Engine Services**. SSMS por sí solo es solo la herramienta de administración.
3. En SSMS conéctate a la instancia que elegiste y ejecuta `database/01_create_database.sql`.
4. En la app pulsa **Probar conexión**. Debe indicar tanto que la instancia responde como que existe `NexCodeSales`.

La aplicación intenta inicialmente conectarse a `.\SQLEXPRESS` con autenticación de Windows. También puedes usar `localhost` si instalaste una instancia predeterminada. La opción que guardes en la ventana de conexión se conserva para el próximo inicio.

Aplicación académica de ventas e inventario en C# Windows Forms. Productos, clientes y ventas se guardan en SQL Server.

## Requisitos

- Windows 10/11
- .NET 10 SDK
- SQL Server 2019 o posterior, o SQL Server Express/Developer
- SQL Server Management Studio (SSMS) para ejecutar el script inicial

## Preparar la base de datos

1. Abre `database/01_create_database.sql` en SSMS.
2. Conéctate a tu instancia local de SQL Server y ejecuta el script. Crea la base `NexCodeSales`, sus tablas y registros de muestra.
3. La conexión predeterminada usa Windows Authentication con la instancia `.\SQLEXPRESS`; la pantalla **Conexión SQL** permite elegir otra instancia y guarda la selección.

Si tu instancia es distinta, configura antes de iniciar la aplicación la variable de entorno `NEXCODE_SQLSERVER`, por ejemplo:

```powershell
$env:NEXCODE_SQLSERVER = "Server=.\SQLEXPRESS;Database=NexCodeSales;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
```

Para autenticación SQL, establece una cadena de conexión con `User ID` y `Password` en esa variable. No guardes credenciales en el código ni las subas al repositorio.

## Ejecutar

```powershell
dotnet restore src/NexCodeSales/NexCodeSales.csproj
dotnet run --project src/NexCodeSales/NexCodeSales.csproj
```

La ventana permite consultar y agregar productos, consultar y agregar clientes, registrar una venta y ver un resumen. Registrar una venta inserta el encabezado y detalle y descuenta el inventario dentro de una transacción.

## Estructura

- `src/NexCodeSales/MainForm.cs`: ventanas, controles y eventos de Windows Forms.
- `src/NexCodeSales/Data/SalesRepository.cs`: consultas parametrizadas, transacción de venta y acceso a SQL Server.
- `database/01_create_database.sql`: esquema y datos de muestra.

La app requiere que SQL Server esté activo y que el script inicial se haya ejecutado antes de abrirla.

## Estado técnico actualizado — Windows Forms + SQL Server

### Qué contiene esta versión

El proyecto ejecutable está en `src/NexCodeSales`. Es una aplicación de escritorio en C#/.NET 10 con una pantalla de inicio y navegación para productos, clientes, ventas, reportes y vistas de administrador, vendedor y cliente. Los roles son pantallas de demostración; no hay cuentas, contraseñas ni permisos de seguridad.

- **Catálogo variado:** 18 productos de computación, accesorios, audio, telefonía, redes, oficina y videojuegos, preparados como datos iniciales sin duplicarlos al volver a ejecutar el SQL.
- **Imágenes:** cada producto de muestra tiene una ilustración local propia en `src/NexCodeSales/Assets/Products`. El administrador puede seleccionar una fotografía PNG, JPG, WEBP o BMP al crear o editar productos; se copia a la carpeta local del usuario y queda asociada al registro.
- **Inventario:** búsqueda por nombre o categoría, edición de nombre, precio, categoría, stock e imagen; indicadores de stock disponible, bajo o agotado.
- **Clientes:** alta, edición, directorio e historial de compras por cliente.
- **Ventas:** carrito con varios productos; el precio y el stock se vuelven a comprobar en SQL al guardar. Cabecera, detalle y descuento de existencias se confirman en una sola transacción.
- **Paneles por perfil:** administrador con indicadores y gestión, vendedor con catálogo y registro de ventas, cliente con catálogo e historial. La selección del perfil no autentica al usuario.
- **Conexión:** ventana para elegir y probar ` .\SQLEXPRESS`, `(localdb)\MSSQLLocalDB` o `localhost`. La instancia elegida se guarda en `%LocalAppData%\NexCodeSales\settings.json`.

### Archivos principales

| Archivo | Responsabilidad |
| --- | --- |
| `src/NexCodeSales/MainForm.cs` | Interfaz, navegación, paneles y eventos de Windows Forms. |
| `src/NexCodeSales/ProductDialog.cs` | Formulario de producto, validación básica y selector de imagen. |
| `src/NexCodeSales/SaleDialog.cs` | Carrito y formulario de registro de una venta. |
| `src/NexCodeSales/Data/SalesRepository.cs` | Consultas parametrizadas, inventario, clientes, reportes y transacción SQL. |
| `src/NexCodeSales/Data/Database.cs` | Cadena de conexión, autenticación de Windows y ajustes locales. |
| `src/NexCodeSales/Data/ProductImageStorage.cs` | Copia de imágenes elegidas y creación de miniaturas. |
| `database/01_create_database.sql` | Base de datos, tablas y catálogo de muestra idempotente. |
| `src/NexCodeSales/Assets/Products/` | Ilustraciones incluidas para el catálogo de demostración. |

### Instalación desde un clon limpio

1. Instala el **SDK de .NET 10** y una instancia del **motor de SQL Server**. En Windows, Express o Developer sirven para desarrollo. SSMS es una herramienta cliente y no sustituye el motor.
2. Clona este repositorio y abre una terminal en la carpeta del proyecto.
3. Inicia el servicio de SQL Server. En `services.msc` puede aparecer como `SQL Server (SQLEXPRESS)`; usa el nombre de la instancia que realmente esté instalada.
4. Abre `database/01_create_database.sql` en SSMS conectado a esa instancia y ejecuta todo el script.
5. Desde la raíz del repositorio ejecuta:

   ```powershell
   dotnet restore src/NexCodeSales/NexCodeSales.csproj
   dotnet build src/NexCodeSales/NexCodeSales.csproj
   dotnet run --project src/NexCodeSales/NexCodeSales.csproj
   ```

6. Si la app no encuentra la instancia, pulsa **Conexión SQL**, selecciona el nombre correcto, prueba la conexión y guarda. Usa exactamente esa misma instancia al ejecutar el SQL en SSMS.

La conexión predeterminada utiliza autenticación integrada de Windows. Para configurar otra cadena en una terminal de PowerShell (solo para esa sesión), define `NEXCODE_SQLSERVER` antes de iniciar la app. No guardes contraseñas en el repositorio.

### Diagnóstico del error de instancia SQL (error 40)

El error 40 suele indicar un nombre de instancia incorrecto, el servicio detenido o que el motor no está instalado. Revisa en este orden:

1. En SSMS confirma que puedes conectarte al servidor usando el mismo nombre que introdujiste en NexCode Sales.
2. En `services.msc`, inicia el servicio de esa instancia; si no aparece, instala SQL Server Express incluyendo **Database Engine Services**.
3. Ejecuta `database/01_create_database.sql` en la instancia correcta.
4. En NexCode Sales usa **Conexión SQL → Probar conexión**. Si el mensaje dice que falta `NexCodeSales`, vuelve al paso 3.

**No hace falta una clave de OpenAI para ejecutar la aplicación.** El catálogo usa ilustraciones propias generadas para el proyecto, almacenadas localmente; no requiere descargar fotos en tiempo de ejecución.

### Evaluación técnica: cinco ejemplos

1. **Lógica y ciclos:** `Data/SalesRepository.cs`, método `CreateSale`. Recorre las líneas del carrito, valida existencias y calcula el total. Es importante para que cada operación use precios y stock válidos.
2. **Colecciones:** `Data/SalesRepository.cs`, `GetProducts` y `CreateSale`. Usa `List<Product>` y la colección de líneas de venta para representar el catálogo y el carrito.
3. **Orientación a objetos:** `Models/Product.cs`, `Models/Customer.cs` y `Data/SalesRepository.cs`. Los modelos encapsulan datos del dominio y el repositorio agrupa el acceso SQL; separa la interfaz de la persistencia.
4. **Formulario y eventos:** `ProductDialog.cs` conecta el botón de elegir fotografía con `ChooseImage` y valida nombre y categoría al guardar. `MainForm.cs` conecta botones de navegación y operaciones con eventos `Click`.
5. **C# con SQL Server:** `Data/SalesRepository.cs`, método `CreateSale`. Usa `SqlConnection`, comandos parametrizados y transacción para guardar venta, detalles y actualización de stock de forma atómica.

### Límites y siguiente trabajo recomendado

- Implementar autenticación, autorización por rol y contraseñas almacenadas de forma segura antes de usar datos reales.
- Agregar bajas lógicas con auditoría, proveedores, devolución de ventas, facturas e informes exportables.
- Ejecutar compilación y pruebas funcionales en Windows con NuGet accesible y una instancia real de SQL Server. La compilación depende de descargar `Microsoft.Data.SqlClient` desde NuGet.
- Las ilustraciones incluidas son imágenes de muestra; al instalar, pueden reemplazarse por fotos reales desde el formulario de productos.

## MISIÓN 02 — Evaluación de base de datos

### Proyecto semestral: NexCode Sales

La integración actual utiliza SQL Server. El esquema está definido en `database/01_create_database.sql`; las consultas de la aplicación están en `src/NexCodeSales/Data/SalesRepository.cs`. La matriz refleja las operaciones implementadas en este código, no una prueba contra una instancia en ejecución.

| Tabla | Create | Read | Update | Delete | Observación |
| --- | --- | --- | --- | --- | --- |
| `Products` | Sí | Sí | Sí | Pendiente | Alta, catálogo, edición y stock; no existe borrado desde la app. |
| `Customers` | Sí | Sí | Sí | Pendiente | Alta, directorio, edición e historial; no hay borrado desde la app. |
| `Sales` | Sí | Sí | N/A | N/A | Se inserta la cabecera y se lee en el historial. Conviene anular con auditoría, no borrar una venta contabilizada. |
| `SaleDetails` | Sí | Sí | N/A | N/A | Se crean detalles con la venta y se leen en el historial; no hay edición o borrado independiente. |

**Operaciones implementadas en el código:** alta y consulta de productos y clientes, actualización de productos y clientes, consulta de historial y compras por cliente, indicadores y registro de venta. La venta guarda cabecera y detalles y descuenta las existencias dentro de una transacción SQL. Los comandos de escritura están parametrizados y el stock/precio se valida al confirmar.

**Pendiente de validar en un servidor:** ejecutar el script desde cero en la instancia destino, repetirlo para confirmar que los datos de muestra no se duplican, probar cada alta/lectura/edición con SQL Server en ejecución y comprobar recuperación ante falta de stock o desconexión. La compilación aquí no pudo descargar el paquete NuGet por un error de autenticación SSL; por tanto, esta documentación describe el código, pero no afirma una prueba de integración exitosa en este entorno.

**Mejoras de base de datos recomendadas:** crear pruebas de integración; añadir índices para historial por cliente/fecha; establecer políticas de respaldo y restauración; agregar auditoría; definir cancelación de ventas con estado y reposición controlada; reforzar validaciones de correo/teléfono; y establecer una estrategia de migraciones versionadas. No habilitar borrado físico de ventas contabilizadas.

## MISIÓN 03 — Solicitud preliminar de infraestructura para Proxmox

La siguiente solicitud es preliminar para revisión docente, no una autorización de despliegue. Los recursos consideran una demostración académica con pocos usuarios concurrentes; la carga debe medirse antes de producción.

### Solicitud A — NexCode Sales (proyecto semestral)

| Pregunta | Solicitud preliminar |
| --- | --- |
| Componentes a instalar | Motor SQL Server, base `NexCodeSales`, script de esquema y datos iniciales, reglas de firewall y tareas de respaldo. La app Windows Forms se instala en los equipos de administrador/vendedor/cliente; no se despliega como sitio web. |
| Sistema operativo y software | Windows Server 2022 o 2025 x64; SQL Server 2022. SSMS puede instalarse en una estación administrativa, no es requisito del servidor. En estaciones: Windows 10/11 y .NET Desktop Runtime compatible con la compilación .NET 10. |
| Recursos | **4 vCPU, 8 GB RAM y 100 GB SSD** para una instancia académica con DB, registros y margen de crecimiento. Reservar almacenamiento separado o destino externo para respaldos. |
| Motor y versión | En desarrollo está preparado para Microsoft SQL Server vía `Microsoft.Data.SqlClient` 8.0.0. No se declara una versión del servidor verificada por este repositorio. Se propone SQL Server 2022; Express para práctica de baja carga o Standard si se requiere soporte/operación productiva. |
| Conexión de usuarios | La app de escritorio se conecta al SQL Server por TCP (puerto configurado, normalmente 1433) dentro de la red autorizada. Limitar firewall a las IP/VLAN de las estaciones; usar autenticación integrada si el entorno de dominio lo permite y cifrado TLS. Nunca exponer SQL directamente a Internet. |
| Justificación | La carga de consultas y ventas es pequeña, pero 8 GB dejan margen al sistema operativo y al motor; SSD ofrece espacio para la BD, logs y crecimiento académico. Los respaldos deben estar fuera del disco principal. |

**Condición de seguridad previa:** las vistas Administrador/Vendedor/Cliente actuales no implementan autenticación ni autorización por cuenta. Antes de conectar a datos reales se deben agregar identidades, permisos por rol, auditoría, cifrado y prueba de restauración. Para una implementación con clientes fuera de la LAN, interponer una API autenticada en vez de permitir conexiones directas a SQL Server.

## Tienda web de clientes — catálogo ampliado

La carpeta `web/` contiene una tienda adaptable a celular y escritorio con 36 productos de muestra: bebidas, snacks, despensa, panadería, lácteos, frutas y verduras, comidas, congelados, hogar y mascotas. Usa fotografías de producto servidas desde Unsplash; requiere conexión a Internet para cargarlas. Los precios y existencias son demostrativos.

La tienda permite buscar y filtrar productos, mantener una bolsa y crear pedidos con dirección, zona y nota. Los pedidos se escriben en SQL Server mediante NexCodeSales.Api y se administran desde Windows Forms en “Pedidos web”. El navegador conserva un listado local de consulta, pero la fuente compartida es la base de datos.

Imágenes provenientes de [Unsplash](https://unsplash.com/license). Las marcas comerciales visibles en las fotografías pertenecen a sus respectivos titulares.

Para revisar el catálogo sin registrar pedidos, abre `web/index.html` con Internet. Para crear y sincronizar pedidos, inicia la API y visita `http://localhost:5080` siguiendo la sección de preparación local.

## Identidad UNIFRANZ y conexión de pedidos web con Windows Forms

La tienda ahora muestra el logotipo institucional de UNIFRANZ en el encabezado. El archivo se sirve desde el sitio oficial de la universidad. En pantallas angostas se oculta para mantener utilizable la barra de búsqueda.

### Cómo funciona la conexión

```text
Tienda web (web/index.html)
        │ HTTP /api/orders
        ▼
NexCodeSales.Api (ASP.NET Core)
        │ SQL Server
        ├── WebOrders
        └── WebOrderItems
        ▲
        │ consulta y actualización de estado
Windows Forms · sección “Pedidos web”
```

El cliente envía nombre, teléfono, zona, dirección y productos. La API guarda el pedido en SQL Server y devuelve su código. Windows Forms consulta las tablas compartidas y permite cambiar el estado entre Pedido recibido, En preparación, Listo para salir, En camino, Entregado y Cancelado. El tiempo estimado se registra en minutos. El cliente puede consultar el estado desde cualquier dispositivo con el código del pedido y su teléfono; “Mis pedidos” también refresca los pedidos guardados en ese navegador.

### Preparación local

1. Ejecuta `database/01_create_database.sql` en SQL Server Management Studio. El script agrega las tablas web de manera idempotente; conserva y crea también los datos de ejemplo ya existentes.
2. Configura SQL Server en NexCode Sales desde **Conexión SQL**. Para la API, define `NEXCODE_SQLSERVER` con una cadena de conexión válida. Ejemplo para SQL Express con autenticación integrada:

   ```powershell
   $env:NEXCODE_SQLSERVER = 'Server=.\SQLEXPRESS;Database=NexCodeSales;Trusted_Connection=True;TrustServerCertificate=True;'
   ```

3. Abre una terminal en `src/NexCodeSales.Api` y ejecuta:

   ```powershell
   dotnet run --urls http://localhost:5080
   ```

   La tienda se sirve en `http://localhost:5080` y la API en `http://localhost:5080/api`. Mantén esa terminal abierta.
4. Ejecuta `src/NexCodeSales/NexCodeSales.csproj` desde Visual Studio. Entra en **Pedidos web** y pulsa **Recargar pedidos**.
5. Para probar el recorrido completo, abre la tienda local, envía una compra y luego cambia su estado desde Windows Forms. Vuelve a consultar **Mis pedidos** en el navegador.

### Antes de publicar para clientes

La vista de GitHub/raw.githack presenta archivos estáticos, no ejecuta `NexCodeSales.Api`. Para recibir pedidos desde Internet hay que publicar la API y SQL Server en un servidor accesible con HTTPS, configurar el origen permitido de CORS y apuntar la tienda al dominio de esa API. La API de este prototipo aún requiere autenticación y controles de servidor sobre catálogo y precios; no la expongas públicamente hasta implementar esas medidas. La disponibilidad de stock no se descuenta todavía al crear un pedido web.
