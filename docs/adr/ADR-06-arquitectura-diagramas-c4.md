# ADR-06: Arquitectura de DkAssist con diagramas C4

| Campo | Valor |
|-------|-------|
| Fecha | 2026-07-07 |
| Estado | Aceptado |
| Decision | Documentar la arquitectura actual con C4 nivel 1, 2 y 3 en Mermaid |

## Contexto

DkAssist es una aplicacion web para emprendedores y negocios pequenos que centraliza clientes, productos, proveedores, pedidos, cotizaciones, movimientos de stock, citas, pagos y dashboard operativo.

El codigo actual esta dividido en proyectos .NET 10 con arquitectura por capas:

- `DkAssist.Presentation`: aplicacion ASP.NET Core MVC, controladores, vistas Razor, view models, servicio de PDF, logging local y composicion en `Program.cs`.
- `DkAssist.Application`: servicios de aplicacion que implementan casos de uso sobre contratos del dominio.
- `DkAssist.Domain`: entidades de negocio e interfaces de repositorio.
- `DkAssist.Infrastructure`: `DkAssistDbContext`, repositorios EF Core, migraciones, seeder de datos demo y factory/decorator de repositorio de clientes.
- `DkAssist.Api`: clientes HTTP para catalogos externos de proveedores, con fallback local.
- `DkAssist.Tests`: pruebas automatizadas de servicios, repositorios, view models, integraciones externas y logging.

La aplicacion web registra sus dependencias en `DkAssist.Presentation/Program.cs`, usa SQLite mediante EF Core con la cadena `Data Source=dkassist.db`, consulta catalogos externos de FakeStore API y DummyJSON desde el modulo `DkAssist.Api`, y genera PDFs de cotizaciones con QuestPDF.

Se necesita una vista compartida de arquitectura que responda tres preguntas con distintos niveles de detalle:

- Nivel 1 Contexto: que es el sistema y quien lo usa.
- Nivel 2 Contenedores: de que piezas grandes se compone.
- Nivel 3 Componentes: que hay dentro de cada pieza que modifica el equipo.

## Decision

Documentar la arquitectura real de DkAssist usando el modelo C4 en Mermaid dentro de este ADR.

La documentacion queda organizada en tres diagramas:

- Nivel 1, contexto: para todos; responde que es DkAssist, quien lo usa y con que sistemas externos se relaciona.
- Nivel 2, contenedores: para el equipo tecnico; responde de que piezas grandes se compone la solucion.
- Nivel 3, componentes: para quien modifica codigo; responde que componentes hay dentro de la pieza principal `DkAssist.Presentation`.

Los tres diagramas quedan versionados como codigo dentro del repositorio, en este archivo Markdown.

La decision evita introducir componentes no existentes. Los nombres de contenedores y componentes corresponden a proyectos, carpetas, clases o responsabilidades observadas en el codigo actual.

## Alternativas Consideradas

| Alternativa | Resultado |
|-------------|-----------|
| Mantener solo el ADR de contenedores existente en `docs/ADR-06-EdwuardChay-DkAssist-Diagrama-Contenedores.md` | Insuficiente para la necesidad actual porque solo cubre el nivel 2 y no usa el path solicitado. |
| Usar diagramas UML de clases | Descartado porque el objetivo es explicar arquitectura por niveles, no documentar todas las clases ni metodos. |
| Crear imagenes externas en draw.io u otra herramienta | Descartado porque Mermaid permite versionar, revisar y mantener los diagramas junto al codigo. |
| Documentar solo estructura de carpetas | Descartado porque no explica usuarios, dependencias de runtime ni relaciones entre piezas. |

## Consecuencias

- La arquitectura queda documentada en el repositorio con un formato mantenible y revisable.
- El equipo puede navegar desde una vista general hasta componentes concretos sin leer todo el codigo primero.
- Cada cambio relevante de arquitectura debera actualizar este ADR o crear uno nuevo si cambia una decision importante.
- Los diagramas no reemplazan pruebas, contratos de codigo ni migraciones; son una vista de comunicacion arquitectonica.
- Mermaid C4 puede renderizarse de forma distinta segun la herramienta. Si un visor no soporta la sintaxis C4, el contenido sigue siendo legible como texto.

## Nivel 1: Contexto

Audiencia: todos los interesados del proyecto, incluyendo personas no tecnicas.

Pregunta que responde: que es DkAssist, quien lo usa y que dependencias externas tiene.

```mermaid
C4Context
    title DkAssist - C4 Nivel 1 - Contexto del sistema

    Person(usuario, "Usuario del negocio", "Emprendedor o personal administrativo.")

    System(dkassist, "DkAssist", "Sistema web para gestionar clientes, productos, proveedores, pedidos, cotizaciones, stock, citas, pagos y dashboard.")

    System_Ext(catalogos, "Catalogos externos", "FakeStore API y DummyJSON para consultar productos de resurtido.")
    System_Ext(sqlite, "SQLite", "Base de datos local del sistema.")
    System_Ext(archivos, "Archivos locales", "Logs operativos y PDFs de cotizaciones generados por la aplicacion.")

    Rel(usuario, dkassist, "Gestiona la operacion diaria", "Navegador web")
    Rel(dkassist, catalogos, "Consulta productos externos", "HTTP")
    Rel(dkassist, sqlite, "Guarda y consulta informacion del negocio", "EF Core / SQLite")
    Rel(dkassist, archivos, "Genera salidas locales", "ILogger / QuestPDF")
```

## Nivel 2: Contenedores

Audiencia: equipo tecnico que necesita entender la solucion y sus dependencias de runtime.

Pregunta que responde: de que piezas grandes se compone DkAssist y como se comunican.

```mermaid
C4Container
    title DkAssist - C4 Nivel 2 - Contenedores tecnicos

    Person(usuario, "Usuario del negocio", "Usa la aplicacion desde el navegador.")

    System_Boundary(dkassist, "DkAssist") {
        Container(web, "DkAssist.Presentation", "ASP.NET Core MVC", "Aplicacion web: rutas, controladores, vistas Razor, view models, PDF, logging y composicion DI.")
        Container(app, "DkAssist.Application", ".NET library", "Servicios de aplicacion para clientes, productos, proveedores, pedidos, cotizaciones, stock, citas, pagos y dashboard.")
        Container(domain, "DkAssist.Domain", ".NET library", "Entidades e interfaces que definen el modelo de negocio y contratos de repositorio.")
        Container(infra, "DkAssist.Infrastructure", "EF Core", "DbContext, repositorios, migraciones, seeder, factory y decorator.")
        Container(api, "DkAssist.Api", "HttpClient", "Clientes HTTP para catalogos externos y datos fallback.")
        Container(test, "DkAssist.Tests", "xUnit / Moq", "Pruebas automatizadas. No participa en runtime.")
    }

    ContainerDb(db, "dkassist.db", "SQLite", "Datos persistidos de DkAssist.")
    System_Ext(fakestore, "FakeStore API", "Catalogo externo.")
    System_Ext(dummyjson, "DummyJSON", "Catalogo externo.")
    System_Ext(files, "Archivos locales", "Logs y PDFs generados.")

    Rel(usuario, web, "Usa", "HTTP/HTTPS")
    Rel(web, app, "Invoca casos de uso", "DI")
    Rel(web, api, "Consulta catalogos de resurtido", "DI / HttpClient")
    Rel(web, infra, "Registra DbContext y repositorios", "DI")
    Rel(web, files, "Genera logs y PDFs", "ILogger / QuestPDF")
    Rel(app, domain, "Trabaja con entidades y contratos", "referencia .NET")
    Rel(infra, domain, "Implementa contratos", "referencia .NET")
    Rel(infra, db, "Persiste datos", "EF Core")
    Rel(api, fakestore, "Obtiene productos", "HTTP GET")
    Rel(api, dummyjson, "Obtiene productos", "HTTP GET")
    Rel(test, web, "Valida presentacion")
    Rel(test, app, "Valida servicios")
    Rel(test, infra, "Valida repositorios")
```

## Nivel 3: Componentes

Audiencia: desarrolladores que van a modificar codigo en la aplicacion web.

Pregunta que responde: que componentes hay dentro de la pieza principal `DkAssist.Presentation` y como se conectan con las demas capas.

```mermaid
C4Component
    title DkAssist - C4 Nivel 3 - Componentes de DkAssist.Presentation

    Person(usuario, "Usuario del negocio", "Realiza acciones desde el navegador.")

    Container_Boundary(presentation, "DkAssist.Presentation") {
        Component(startup, "Program.cs", "Composition root", "Configura MVC, rutas, middleware, DbContext SQLite, servicios, repositorios y catalogos externos.")
        Component(controllers, "Controllers", "ASP.NET Core MVC", "Reciben solicitudes y coordinan modulos: Dashboard, Cliente, Producto, Proveedor, Pedido, Cotizacion, MovimientoStock, Cita, Pago y Home.")
        Component(viewmodels, "Models", "ViewModels", "Validan y transportan datos entre formularios Razor y acciones MVC.")
        Component(views, "Views", "Razor views", "Renderizan pantallas CRUD, dashboard, catalogos externos, layout y vistas compartidas.")
        Component(pdf, "CotizacionPdfService", "QuestPDF", "Construye el archivo PDF de una cotizacion.")
        Component(logs, "CsvLoggerProvider / CsvLogger", "ILogger", "Escribe trazas locales cuando el proveedor esta registrado.")
    }

    Container(app, "DkAssist.Application", ".NET library", "Servicios de aplicacion.")
    Container(domain, "DkAssist.Domain", ".NET library", "Entidades e interfaces de repositorio.")
    Container(infra, "DkAssist.Infrastructure", "EF Core", "Repositorios, DbContext, migraciones y seeder.")
    Container(api, "DkAssist.Api", "HttpClient", "ProveedorCatalogoService y clientes FakeStore/DummyJSON.")
    ContainerDb(db, "dkassist.db", "SQLite", "Base de datos local.")
    System_Ext(ext, "FakeStore API / DummyJSON", "Catalogos externos.")
    System_Ext(files, "Archivos locales", "Logs y PDFs.")

    Rel(usuario, controllers, "Ejecuta acciones web", "HTTP/HTTPS")
    Rel(startup, controllers, "Mapea ruta por defecto y habilita MVC", "ASP.NET Core")
    Rel(startup, app, "Registra servicios de aplicacion", "DI")
    Rel(startup, infra, "Registra DbContext y repositorios", "DI")
    Rel(startup, api, "Registra clientes externos", "DI")
    Rel(controllers, viewmodels, "Reciben y validan datos", "model binding")
    Rel(controllers, views, "Devuelven HTML", "Razor")
    Rel(controllers, app, "Ejecutan casos de uso", "DI")
    Rel(controllers, api, "Consultan catalogos desde ProveedorController", "DI")
    Rel(controllers, pdf, "Solicitan PDF desde CotizacionController", "DI")
    Rel(logs, files, "Escribe trazas", "archivo local")
    Rel(pdf, files, "Genera PDF", "QuestPDF")
    Rel(app, domain, "Usa entidades y contratos", "referencia .NET")
    Rel(infra, domain, "Implementa contratos", "referencia .NET")
    Rel(infra, db, "Lee y escribe datos", "EF Core")
    Rel(api, ext, "Consulta productos", "HTTP GET")
```

## Notas

- El flujo principal de negocio observado es `Controller -> Service -> Repository Interface -> Repository EF Core -> SQLite`.
- `DkAssist.Presentation` referencia `DkAssist.Application`, `DkAssist.Infrastructure` y `DkAssist.Api`; `DkAssist.Application` y `DkAssist.Infrastructure` dependen de `DkAssist.Domain`.
- `DkAssist.Api` no es una API web publicada en este proyecto; es una biblioteca para integraciones HTTP externas.
- `DkAssist.Tests` no forma parte del runtime, pero aparece en el nivel 2 porque es una pieza real de la solucion que valida la arquitectura y comportamiento.
- `CsvLogger`, `CsvLoggerProvider` y `LoggingClienteRepository` existen en el codigo y estan cubiertos por pruebas. El registro runtime del proveedor de logging debe revisarse si se requiere que siempre escriba en `logs/dkassist-logs.txt` durante ejecucion normal.
- Si se agrega autenticacion, una API REST propia, un frontend separado, colas, almacenamiento externo o despliegue distribuido, los niveles 1 y 2 deberan actualizarse.
