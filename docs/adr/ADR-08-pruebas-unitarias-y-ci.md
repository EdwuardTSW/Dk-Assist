# ADR-08: Estrategia de pruebas unitarias y CI

| Campo | Valor |
|-------|-------|
| Autor | Edwuard Chay |
| Fecha | 22/07/2026 |

---

## Estado

Aceptado e implementado.

---

## Contexto

DkAssist es una aplicación web para apoyar la gestión de clientes, productos, proveedores, pedidos, cotizaciones, inventario, citas y pagos de negocios pequeños. La solución utiliza ASP.NET Core MVC sobre .NET 10 y está organizada en proyectos de dominio, aplicación, infraestructura, presentación, API y pruebas.

El proyecto ya contaba con una suite xUnit. Para la Actividad 37 se amplió la cobertura de reglas de negocio y se configuró un pipeline de integración continua que compila la solución y ejecuta las pruebas automáticamente.

La ampliación se concentró en servicios de la capa Application porque ahí se encuentran reglas importantes que pueden probarse de forma aislada mediante interfaces de repositorio y mocks, sin depender de SQLite, archivos, APIs externas o controladores HTTP.

---

## Decisión

Se decidió usar xUnit como framework de pruebas y Moq para sustituir las dependencias de repositorio durante las pruebas unitarias.

También se creó el workflow `.github/workflows/ci.yml`, configurado para ejecutarse en cada `push` y `pull request`. El pipeline utiliza .NET 10, restaura dependencias, compila la solución en modo Release y ejecuta todas las pruebas automatizadas.

---

## Clases seleccionadas

### MovimientoStockService

`MovimientoStockService` concentra la lógica que modifica el stock de los productos al registrar movimientos de entrada, salida o ajuste.

Las pruebas verifican que cada tipo de movimiento produzca el stock esperado y que no se guarde un movimiento cuando el producto indicado no existe.

Esta clase fue elegida porque una modificación incorrecta del stock puede afectar directamente el inventario disponible para pedidos y cotizaciones.

### CotizacionService

`CotizacionService` prepara cotizaciones antes de guardarlas o actualizarlas. Filtra ítems inválidos y recalcula el total según los productos, cantidades y precios válidos.

Las pruebas verifican que los ítems inválidos se eliminen y que el total se recalcule correctamente, incluyendo el caso donde no existe ningún ítem válido.

Esta clase fue elegida porque protege el cálculo económico que se muestra al cliente y que sirve como base para un pedido posterior.

### PagoService

`PagoService` registra pagos y sincroniza el estado de un pedido según el total pagado.

Las pruebas verifican que un pago completo cambie el estado del pedido a `Pagado` y que un pago parcial mantenga el estado `Pendiente` sin realizar actualizaciones innecesarias.

Esta clase fue elegida porque conecta los pagos registrados con el estado operativo de los pedidos.

---

## Evidencia de pruebas

La suite `DkAssist.Tests` contiene pruebas para las capas Application, Infrastructure y Presentation.

Para esta actividad se agregaron las siguientes clases:

- `MovimientoStockServiceBusinessRulesTests`
- `CotizacionServiceBusinessRulesTests`
- `PagoServiceBusinessRulesTests`

Las pruebas nuevas usan Arrange-Act-Assert y Moq para aislar los repositorios. La ejecución local finalizó con 73 pruebas correctas y sin errores.

---

## Pipeline de integración continua

El workflow ejecuta los siguientes comandos:

```text
dotnet restore DkAssist.slnx
dotnet build DkAssist.slnx --configuration Release --no-restore
dotnet test DkAssist.slnx --configuration Release --no-build
```

Con esta configuración, cada cambio enviado al repositorio se valida automáticamente antes de integrarse a otra rama.

## Consecuencias

La solución obtiene una verificación automática y repetible de sus reglas de negocio principales. Esto reduce el riesgo de que cambios futuros rompan la sincronización de inventario, cálculos de cotización o estados de pago.

Las pruebas de controladores MVC, solicitudes HTTP, archivos reales y APIs externas permanecen fuera del alcance de esta decisión. Esta limitación se relaciona con la deuda técnica de pruebas MVC/HTTP documentada en ADR-07.

## Decisión final

Se mantiene xUnit y Moq como herramientas para las pruebas unitarias de DkAssist. Se amplía la cobertura de servicios de negocio y se establece GitHub Actions como mecanismo de integración continua para compilar y ejecutar la suite en cada push y pull request.
