# C4 Nivel 3: Componentes de DkAssist

## Propósito

Este diagrama detalla los componentes reales que participan en una solicitud web, desde los controladores MVC hasta EF Core y SQLite, e incluye la integración externa de catálogos.

```mermaid
C4Component
    title DkAssist - C4 Nivel 3 - Componentes

    Person(usuario, "Usuario del negocio", "Opera DkAssist desde el navegador.")

    Container_Boundary(presentation, "DkAssist.Presentation") {
        Component(program, "Program.cs", "Composition root", "Configura MVC, middleware, TimeProvider, EF Core, repositorios, servicios y clientes externos.")
        Component(controllers, "Controllers", "ASP.NET Core MVC", "Dashboard, Cliente, Producto, Proveedor, Pedido, Cotización, MovimientoStock, Cita, Pago y Home.")
        Component(webui, "Views y Models", "Razor / ViewModels", "Renderizan la interfaz, reciben formularios y aplican validación de entrada.")
        Component(pdf, "CotizacionPdfService", "QuestPDF", "Genera documentos PDF de cotizaciones.")
    }

    Container_Boundary(application, "DkAssist.Application") {
        Component(services, "Servicios de aplicación", ".NET", "ClienteService, ProductoService, ProveedorService, PedidoService, CotizacionService, MovimientoStockService, CitaService, PagoService y DashboardService.")
    }

    Container_Boundary(domain, "DkAssist.Domain") {
        Component(entities, "Modelos de dominio", "C#", "Cliente, Producto, Proveedor, Pedido, Cotización, MovimientoStock, Cita, Pago y sus elementos relacionados.")
        Component(contracts, "Interfaces de repositorio", "C#", "Contratos de acceso a datos consumidos por los servicios de aplicación.")
    }

    Container_Boundary(infrastructure, "DkAssist.Infrastructure") {
        Component(repositories, "Repositorios EF Core", "EF Core", "ClienteRepository, ProductoRepository, ProveedorRepository, PedidoRepository, CotizacionRepository, MovimientoStockRepository, CitaRepository y PagoRepository.")
        Component(dbcontext, "DkAssistDbContext", "EF Core DbContext", "Mapea entidades, relaciones y operaciones de persistencia.")
        Component(databaseSetup, "Migraciones y DemoDataSeeder", "EF Core", "Actualizan el esquema y preparan los datos de demostración al iniciar.")
    }

    Container_Boundary(api, "DkAssist.Api") {
        Component(catalogService, "ProveedorCatalogoService", ".NET", "Selecciona el catálogo solicitado y coordina la consulta.")
        Component(catalogClients, "FakeStoreCatalogClient y DummyJsonCatalogClient", "HttpClient", "Consultan productos con timeout, reintentos y deserialización JSON.")
        Component(fallback, "FallbackCatalogProducts", "Datos locales", "Proporciona una selección guardada cuando falla un catálogo externo.")
    }

    ContainerDb(sqlite, "dkassist.db", "SQLite", "Base de datos configurada por DefaultConnection.")
    System_Ext(fakestore, "FakeStore API", "Catálogo REST externo.")
    System_Ext(dummyjson, "DummyJSON", "Catálogo REST externo.")

    Rel(usuario, controllers, "Realiza solicitudes", "HTTPS")
    Rel(controllers, webui, "Recibe y devuelve modelos y vistas", "Model binding / Razor")
    Rel(controllers, services, "Ejecuta casos de uso", "DI")
    Rel(controllers, catalogService, "Consulta catálogos desde ProveedorController", "DI")
    Rel(controllers, pdf, "Genera PDF desde CotizacionController", "DI")
    Rel(services, entities, "Aplica reglas sobre")
    Rel(services, contracts, "Solicita persistencia mediante")
    Rel(repositories, contracts, "Implementa")
    Rel(repositories, dbcontext, "Consulta y guarda mediante")
    Rel(dbcontext, entities, "Mapea")
    Rel(dbcontext, sqlite, "Lee y escribe", "EF Core / SQLite")
    Rel(databaseSetup, dbcontext, "Aplica migraciones y carga datos")
    Rel(catalogService, catalogClients, "Selecciona y delega")
    Rel(catalogClients, fakestore, "Consulta products", "HTTP GET / JSON")
    Rel(catalogClients, dummyjson, "Consulta products", "HTTP GET / JSON")
    Rel(catalogClients, fallback, "Usa después de fallos o respuestas inválidas")
    Rel(program, controllers, "Configura rutas MVC")
    Rel(program, services, "Registra")
    Rel(program, repositories, "Registra")
    Rel(program, dbcontext, "Configura con UseSqlite")
    Rel(program, catalogClients, "Registra con AddHttpClient")
```

## Flujo principal

```text
Navegador
-> Controller MVC
-> Service de Application
-> Interface de repositorio en Domain
-> Repository de Infrastructure
-> DkAssistDbContext
-> SQLite
```

La consulta de resurtido sigue un flujo distinto: `ProveedorController -> ProveedorCatalogoService -> IProveedorCatalogoClient -> FakeStore API o DummyJSON`, con datos fallback locales cuando la consulta no puede completarse.
