# C4 Nivel 2: Contenedores de DkAssist

## Propósito

Este diagrama muestra los proyectos que componen la solución, sus dependencias principales, la persistencia y la infraestructura real de integración y despliegue.

```mermaid
C4Container
    title DkAssist - C4 Nivel 2 - Contenedores

    Person(usuario, "Usuario del negocio", "Usa DkAssist desde un navegador.")

    System_Boundary(dkassist, "DkAssist") {
        Container(presentation, "DkAssist.Presentation", "ASP.NET Core MVC / .NET 10", "Aplicación web, controladores, vistas Razor, view models, composición de dependencias y generación de PDF.")
        Container(application, "DkAssist.Application", ".NET 10", "Servicios de aplicación y reglas de negocio.")
        Container(domain, "DkAssist.Domain", ".NET 10", "Entidades de negocio e interfaces de repositorio.")
        Container(infrastructure, "DkAssist.Infrastructure", "EF Core 10", "DbContext, repositorios, migraciones y carga de datos de demostración.")
        Container(api, "DkAssist.Api", "HttpClient / .NET 10", "Biblioteca de integración con catálogos REST externos y fallback local.")
        Container(tests, "DkAssist.Tests", "xUnit / Moq", "Suite de 73 pruebas automatizadas; no participa en runtime.")
        ContainerDb(sqlite, "dkassist.db", "SQLite", "Persistencia de clientes, productos, proveedores, pedidos, cotizaciones, stock, citas y pagos.")
    }

    System_Ext(fakestore, "FakeStore API", "Catálogo externo de productos.")
    System_Ext(dummyjson, "DummyJSON", "Catálogo externo alternativo de productos.")
    System_Ext(github, "GitHub Actions", "Pipeline build-and-test, package y deploy-aws.")
    System_Ext(aws, "AWS Elastic Beanstalk", "Entorno donde se ejecuta el paquete publicado de DkAssist.Presentation.")

    Rel(usuario, presentation, "Usa la aplicación", "HTTPS")
    Rel(presentation, application, "Invoca servicios de aplicación", "Inyección de dependencias")
    Rel(presentation, infrastructure, "Configura DbContext y repositorios", "Inyección de dependencias")
    Rel(presentation, api, "Consulta catálogos de proveedores", "Inyección de dependencias")
    Rel(application, domain, "Usa entidades y contratos", "Referencia .NET")
    Rel(infrastructure, domain, "Implementa contratos de persistencia", "Referencia .NET")
    Rel(infrastructure, sqlite, "Lee y escribe datos", "EF Core / SQLite")
    Rel(api, fakestore, "Obtiene productos", "HTTP GET / JSON")
    Rel(api, dummyjson, "Obtiene productos", "HTTP GET / JSON")
    Rel(tests, presentation, "Valida componentes de presentación")
    Rel(tests, application, "Valida servicios y reglas de negocio")
    Rel(tests, infrastructure, "Valida repositorios")
    Rel(github, tests, "Ejecuta las 73 pruebas", "dotnet test")
    Rel(github, presentation, "Compila y publica", "dotnet build / publish")
    Rel(github, aws, "Despliega el paquete", "AWS CLI / OIDC")
    Rel(aws, presentation, "Hospeda y ejecuta")
```

## Notas

- `DkAssist.Api` no expone endpoints propios; es una biblioteca consumida por `DkAssist.Presentation` para consultar FakeStore API y DummyJSON.
- Los proyectos Application, Domain, Infrastructure y Api se publican como dependencias de la aplicación MVC, no como procesos desplegados por separado.
- La cadena `DefaultConnection` configura SQLite mediante `Data Source=dkassist.db`.
- El workflow `.github/workflows/deploy.yml` exige que `build-and-test` termine antes de `package`, y que `package` termine antes de `deploy-aws`.
