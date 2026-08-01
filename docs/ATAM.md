# Análisis ATAM de DkAssist

| Campo | Valor |
|-------|-------|
| Autor | Edwuard Chay |
| Fecha | 31/07/2026 |
| Sistema | DkAssist |

## Objetivo

Este documento aplica un análisis ATAM acotado a tres decisiones observables en la arquitectura actual de DkAssist: un riesgo, un trade-off y un punto de sensibilidad. El análisis relaciona cada decisión con atributos de calidad y con un escenario concreto, sin proponer cambios al código ni a la infraestructura existente.

## Riesgo: SQLite desplegado en cloud

### Decisión relacionada

DkAssist utiliza Entity Framework Core con SQLite. La cadena `DefaultConnection` tiene el valor `Data Source=dkassist.db`, y la aplicación ASP.NET Core MVC se publica en AWS Elastic Beanstalk mediante GitHub Actions.

### Justificación

SQLite reduce la complejidad inicial porque no requiere administrar un servidor de base de datos separado. Esta decisión es adecuada para el alcance académico, una sola aplicación y un volumen reducido de operaciones. Sin embargo, el archivo de base de datos queda asociado al almacenamiento del entorno donde se ejecuta la aplicación.

### Atributos de calidad afectados

- **Persistencia y confiabilidad:** los datos dependen de la conservación y respaldo del archivo `dkassist.db`.
- **Disponibilidad:** la pérdida, bloqueo o corrupción del archivo puede impedir operaciones del sistema.
- **Escalabilidad:** varias instancias de la aplicación no comparten automáticamente el mismo archivo SQLite.
- **Recuperabilidad:** la restauración depende de contar con una copia válida y un procedimiento de recuperación.

### Escenario concreto

**Fuente:** AWS Elastic Beanstalk reemplaza una instancia o el entorno aumenta a más de una instancia.

**Estímulo:** DkAssist necesita continuar leyendo y escribiendo los datos existentes del negocio.

**Entorno:** producción, con `dkassist.db` almacenado únicamente en el sistema de archivos local de la instancia.

**Respuesta esperada:** la aplicación conserva una única fuente de datos, sin pérdida ni divergencia entre instancias.

**Riesgo observado:** si el archivo no está en almacenamiento persistente y compartido, una instancia nueva puede no tener los datos anteriores; con varias instancias también pueden aparecer bases independientes. Antes de aumentar la escala o usar información operativa crítica, se debe evaluar una base de datos administrada o una estrategia explícita de persistencia y respaldo.

## Trade-off: arquitectura por capas frente a complejidad inicial

### Decisión relacionada

El ADR-03 adopta una arquitectura en capas. Los módulos siguen el flujo `Presentation -> Application -> Domain <- Infrastructure`, con controladores, servicios, contratos de repositorio, implementaciones EF Core y modelos de dominio separados.

### Justificación

La separación evita mezclar interfaz, reglas de negocio y persistencia. También permite probar los servicios con Moq y sustituir implementaciones de repositorio. El costo es una mayor cantidad de proyectos, clases, interfaces y registros de inyección de dependencias desde el inicio.

### Atributos de calidad afectados

- **Mantenibilidad y modificabilidad:** mejoran porque cada capa tiene una responsabilidad delimitada.
- **Testabilidad:** mejora porque Application depende de interfaces definidas en Domain.
- **Comprensibilidad:** mejora cuando se conoce el patrón, pero requiere entender el recorrido entre capas.
- **Velocidad de desarrollo inicial:** disminuye por el código y configuración necesarios para cada módulo.

### Escenario concreto

**Fuente:** el negocio solicita incorporar un nuevo módulo transaccional.

**Estímulo:** el desarrollador debe agregar el modelo, las reglas, la persistencia y la interfaz MVC.

**Entorno:** desarrollo normal sobre la solución actual.

**Respuesta esperada:** el módulo se integra sin mezclar consultas EF Core en controladores ni reglas de negocio en las vistas, y puede probarse de forma aislada.

**Trade-off observado:** será necesario crear o modificar componentes en varias capas, lo que exige más trabajo inicial que una implementación directa en el controlador. A cambio, el impacto queda localizado y el módulo conserva el mismo patrón que clientes, pedidos, cotizaciones, pagos y demás funcionalidades existentes.

## Punto de sensibilidad: cadena de conexión y configuración de EF Core

### Decisión relacionada

`DkAssist.Presentation/Program.cs` obtiene `DefaultConnection` de la configuración y registra `DkAssistDbContext` mediante `UseSqlite`. Durante el arranque, `DemoDataSeeder.SeedAsync` utiliza ese contexto para aplicar migraciones y preparar datos de demostración.

### Justificación

Centralizar la conexión en configuración permite que el código no contenga rutas específicas por entorno. Al mismo tiempo, una variación pequeña en el nombre, valor o procedencia de `DefaultConnection` cambia el archivo utilizado por EF Core y afecta el arranque completo de la aplicación.

### Atributos de calidad afectados

- **Desplegabilidad:** cada entorno debe proporcionar una configuración válida y accesible.
- **Disponibilidad:** un error de conexión puede impedir la inicialización de la aplicación.
- **Integridad de datos:** una ruta diferente puede crear o utilizar otra base de datos sin los datos esperados.
- **Operabilidad:** el diagnóstico depende de conocer qué fuente de configuración y qué ruta efectiva se aplicaron.

### Escenario concreto

**Fuente:** se configura `DefaultConnection` con un nombre incorrecto, una ruta no escribible o una ruta relativa resuelta desde otro directorio.

**Estímulo:** Elastic Beanstalk inicia una nueva versión de DkAssist y se ejecuta `DemoDataSeeder.SeedAsync`.

**Entorno:** despliegue o reinicio de producción.

**Respuesta esperada:** EF Core abre la base correcta, aplica las migraciones pendientes y la aplicación queda disponible.

**Sensibilidad observada:** un cambio pequeño en la cadena de conexión puede provocar un fallo de inicio o la creación de una base vacía en otra ubicación. Por ello, `DefaultConnection`, los permisos de la ruta y el comportamiento de migraciones deben verificarse como una unidad en cada entorno.

## Conclusión

La arquitectura actual prioriza simplicidad de entrega, separación de responsabilidades y capacidad de prueba. El principal riesgo operativo se concentra en la persistencia SQLite dentro de un entorno cloud, mientras que la cadena de conexión y el registro de EF Core constituyen el punto más sensible para el arranque y la integridad de los datos.
