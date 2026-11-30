# Pruebas automatizadas

Todavía no hay un proyecto de pruebas automatizadas en el repositorio. GitHub Actions restaura y compila la solución en Windows, pero esa compilación no valida el comportamiento de la interfaz ni de SQL Server.

Al crear la suite, prioriza:

- Carrito vacío, cantidades no válidas y stock insuficiente.
- Verificación de que una venta fallida no deja cambios parciales.
- Cálculo del total usando el precio vigente en la base de datos.
- Altas y modificaciones de productos y clientes.
- Manejo de base de datos ausente o conexión interrumpida.

Las pruebas de integración deben usar una base de datos desechable y no datos reales.
