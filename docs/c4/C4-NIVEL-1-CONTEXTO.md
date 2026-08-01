# C4 Nivel 1: Contexto de DkAssist

## Propósito

Este diagrama presenta DkAssist desde la perspectiva del negocio: quién utiliza el sistema, qué responsabilidad tiene y con qué servicios externos reales se relaciona.

```mermaid
C4Context
    title DkAssist - C4 Nivel 1 - Contexto del sistema

    Person(usuario, "Usuario del negocio", "Emprendedor o personal administrativo que gestiona la operación diaria.")

    System(dkassist, "DkAssist", "Sistema web para gestionar clientes, productos, proveedores, pedidos, cotizaciones, inventario, citas, pagos y métricas del negocio.")

    System_Ext(fakestore, "FakeStore API", "Catálogo externo de productos para consulta de resurtido.")
    System_Ext(dummyjson, "DummyJSON", "Catálogo externo alternativo de productos para consulta de resurtido.")
    System_Ext(github, "GitHub Actions", "Automatiza compilación, 73 pruebas xUnit, empaquetado y despliegue.")
    System_Ext(aws, "AWS Elastic Beanstalk", "Hospeda la aplicación web desplegada.")

    Rel(usuario, dkassist, "Administra la operación del negocio", "Navegador / HTTPS")
    Rel(dkassist, fakestore, "Consulta productos y precios", "HTTP GET / JSON")
    Rel(dkassist, dummyjson, "Consulta productos y precios", "HTTP GET / JSON")
    Rel(github, dkassist, "Compila, prueba y empaqueta")
    Rel(github, aws, "Publica una versión de la aplicación")
    Rel(aws, dkassist, "Hospeda la aplicación")
```

## Alcance

- El usuario interactúa con DkAssist mediante las vistas MVC servidas por la aplicación.
- FakeStore API y DummyJSON son proveedores simulados de catálogos externos; no almacenan los datos internos del negocio.
- GitHub Actions y AWS Elastic Beanstalk forman parte del ciclo real de entrega y operación, no de la lógica de negocio.
- SQLite se detalla en el nivel 2 porque es una dependencia interna de persistencia del sistema.
