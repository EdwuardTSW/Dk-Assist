# ADR-07: Identificación y gestión de deudas técnicas

| Campo | Valor |
|-------|-------|
| Autor | Edwuard Chay |
| Fecha | 15/07/2026 |

---

## Estado

Identificadas y pendientes de solución.

---

## Contexto

DkAssist es una aplicación web para apoyar la gestión de clientes, productos, proveedores, pedidos, cotizaciones, inventario, citas y pagos de negocios pequeños. La solución utiliza ASP.NET Core MVC sobre .NET 10, está organizada en proyectos de dominio, aplicación, infraestructura, presentación e integraciones externas, y persiste la información con Entity Framework Core y SQLite.

Para esta actividad se revisaron la estructura de la solución, el arranque de la aplicación, la configuración, la persistencia, los repositorios, los servicios, las pruebas automatizadas y la documentación arquitectónica. El objetivo fue registrar limitaciones existentes que permiten trabajar con el sistema actualmente, pero que pueden aumentar el riesgo o el esfuerzo de cambios futuros. No se consideran como deuda las funcionalidades que todavía no han sido desarrolladas.

---

## Deuda técnica 1: Carga automática de datos de demostración sin control por entorno

### Qué es

La aplicación ejecuta el cargador de datos de demostración cada vez que inicia, sin una opción de configuración que permita activarlo solo en un entorno destinado a demostraciones o desarrollo. Esta es la deuda de **configuración e infraestructura** seleccionada, porque afecta la preparación de la base de datos y el comportamiento del arranque según el entorno donde se ejecute la aplicación.

### Evidencia

- `DkAssist.Presentation/Program.cs` crea un alcance de servicios e invoca `DemoDataSeeder.SeedAsync` antes de comprobar si el entorno es de desarrollo.
- `DkAssist.Infrastructure/Data/DemoDataSeeder.cs` aplica las migraciones y luego inserta clientes, proveedores, productos, pedidos, cotizaciones, pagos, citas y movimientos identificados como datos de demostración.
- El cargador evita repetir el conjunto cuando encuentra un cliente con el dominio reservado para la demostración, pero no comprueba el entorno de ejecución ni una opción de configuración.
- `DkAssist.Presentation/appsettings.json` y `DkAssist.Presentation/appsettings.Development.json` no contienen una opción para habilitar o deshabilitar esta carga.

### Por qué existe

El propio componente se presenta como un cargador de datos para demostrar un mes de operación y los datos usan identificadores de demostración. Además, el ADR-01 documenta que el proyecto se desarrolla con alcance académico y tiempo limitado. Con esa evidencia, la implementación actual se entiende como una solución práctica para disponer de información visible al ejecutar el sistema; no hay evidencia que permita afirmar una causa más específica.

### Costo de no pagarla

Si la misma aplicación se ejecuta en un entorno que deba conservar únicamente datos reales, el arranque intentará agregar el conjunto de demostración cuando no encuentre su marcador. Esto puede mezclar información de ejemplo con información operativa. También deja unidas dos responsabilidades: actualizar el esquema mediante migraciones y preparar datos de muestra, lo que hace menos claro y menos controlable el proceso de inicio y despliegue.

### Propuesta de solución

Separar la aplicación de migraciones de la carga de datos de demostración y agregar una opción de configuración explícita para esta última. La carga debería ejecutarse solo cuando la opción esté habilitada en un entorno autorizado, con un valor seguro por defecto para los demás entornos. El procedimiento de despliegue debería indicar por separado cómo se aplican migraciones y cuándo se cargan datos de muestra.

### Prioridad

**Alta.** No impide el uso académico actual, pero debe atenderse antes de utilizar una base de datos con información operativa, porque el comportamiento ocurre automáticamente al iniciar la aplicación.

---

## Deuda técnica 2: Flujos MVC sin pruebas automatizadas de controladores o solicitudes HTTP

### Qué es

El proyecto tiene pruebas automatizadas para servicios de aplicación, repositorios, view models, generación de PDF, logging e integración con catálogos externos, pero no tiene pruebas que ejecuten los controladores MVC ni solicitudes HTTP contra la aplicación. Por ello, parte del comportamiento que conecta formularios, validación, servicios y respuestas web queda fuera de la verificación automatizada.

### Evidencia

- `DkAssist.Tests` contiene grupos de pruebas para `Application.Tests`, `Infrastructure.Tests` y varios view models y servicios de presentación.
- No existen archivos de pruebas de controladores en `DkAssist.Tests` ni referencias a clases `Controller`, `WebApplicationFactory` o `TestServer` dentro de sus pruebas.
- `DkAssist.Tests/DkAssist.Tests.csproj` referencia los proyectos de la solución y herramientas de pruebas unitarias, pero no configura una infraestructura de pruebas de la aplicación web.
- Los controladores en `DkAssist.Presentation/Controllers`, por ejemplo `PedidoController`, `CotizacionController` y `MovimientoStockController`, contienen decisiones que no cubren las pruebas actuales: respuestas `NotFound` y `BadRequest`, manejo de `ModelState`, redirecciones, mensajes en `TempData`, carga de listas y transformación entre entidades y view models.

### Por qué existe

La suite actual muestra una decisión práctica de probar de forma aislada las capas de aplicación, infraestructura y validación de modelos. Este enfoque permite avanzar con pruebas pequeñas y rápidas, pero dejó pendiente la unión entre esas piezas en la capa MVC. El alcance individual y académico documentado en el ADR-01 ayuda a explicar esa priorización; no se encontró documentación con una causa más concreta.

### Costo de no pagarla

Un cambio en rutas, model binding, transformaciones, redirecciones o composición de dependencias puede romper un flujo web aunque las pruebas de servicios y view models continúen pasando. La revisión de esos comportamientos depende entonces de pruebas manuales, lo que aumenta el tiempo de verificación y la posibilidad de detectar una regresión tarde.

### Propuesta de solución

Agregar primero pruebas enfocadas de los controladores con mayor cantidad de decisiones, como pedidos y cotizaciones, cubriendo entradas válidas, modelos inválidos, recursos inexistentes y redirecciones. Después, incorporar un conjunto pequeño de pruebas de integración HTTP para comprobar el arranque, la resolución de dependencias y los recorridos principales, usando una base de datos aislada para pruebas. La cobertura debe crecer por riesgo y no intentar probar cada línea.

### Prioridad

**Media.** Las pruebas existentes reducen el riesgo en la lógica y la persistencia, pero falta protección automatizada en el límite web. Conviene ampliar esa cobertura antes de realizar cambios importantes en controladores, rutas o formularios.

---

## Orden recomendado

Se recomienda pagar primero la deuda de carga automática de datos de demostración. Su comportamiento se ejecuta en cada arranque y puede afectar directamente los datos de un entorno no destinado a demostraciones. Después se debería ampliar la cobertura de pruebas MVC para reducir el costo de validar cambios posteriores y proteger los flujos web existentes.

---

## Diagramas

Los siguientes diagramas representan el estado actual observado. Las alternativas indicadas en las propuestas de solución todavía no están implementadas.

### Deuda 1: Flujo actual de inicio y carga de datos

```mermaid
flowchart TD
    A[Inicio de DkAssist] --> B[Crear alcance de servicios]
    B --> C[Ejecutar DemoDataSeeder.SeedAsync]
    C --> D[Aplicar migraciones]
    D --> E{Existen clientes de demostración?}
    E -->|No| F[Insertar conjunto de datos de demostración]
    E -->|Sí| G[Continuar el arranque]
    F --> G
    G --> H{Entorno de desarrollo?}
    H -->|No| I[Configurar manejo de errores, HSTS y HTTPS]
    H -->|Sí| J[Continuar sin middleware de producción]
    I --> K[Mapear rutas MVC]
    J --> K
    L[No hay opción de configuración ni validación de entorno antes de la carga] -.-> C
```

El diagrama muestra que la decisión sobre el entorno ocurre después de invocar el cargador. Por eso el seeder forma parte de todos los arranques con la configuración actual.

### Deuda 2: Límite actual de la cobertura automatizada

```mermaid
flowchart LR
    subgraph Cubierto[Componentes con pruebas automatizadas]
        A[Servicios de aplicación]
        B[Repositorios]
        C[View models]
        D[PDF, logging y catálogos externos]
    end

    subgraph NoCubierto[Flujo web sin pruebas automatizadas]
        E[Controladores MVC]
        F[Rutas y model binding]
        G[Respuestas HTTP y redirecciones]
        H[Mensajes TempData y carga de listas]
    end

    A --> E
    B --> A
    C --> E
    D --> E
    E --> F
    E --> G
    E --> H
```

Las pruebas actuales validan piezas importantes de manera aislada, pero la cobertura no continúa hasta las acciones MVC ni hasta una solicitud HTTP completa.

---

## Consecuencias

Resolver la primera deuda permitiría controlar de forma explícita cuándo se aplican migraciones y cuándo se insertan datos de ejemplo, haciendo más predecible el arranque en distintos entornos. Resolver la segunda permitiría detectar regresiones en respuestas y recorridos MVC sin depender solamente de revisión manual.

El esfuerzo general sería moderado: requiere definir opciones y un procedimiento de inicialización por entorno, además de diseñar datos aislados y casos representativos para pruebas de controladores e integración. Este ADR no incluye esos cambios ni modifica el comportamiento actual.

---

## Decisión

Las dos deudas quedan identificadas y documentadas para una iteración futura. En la Actividad 34 no se modifica código fuente, configuración o infraestructura, y no se implementa ninguna de las soluciones propuestas.
