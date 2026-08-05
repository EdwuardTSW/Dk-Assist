# ADR-10: Proteccion de datos

## Contexto

Las cookies de autenticacion y los tokens de Identity se protegen con ASP.NET Core Data Protection. Si cada instancia usa claves efimeras, una sesion deja de ser valida al reiniciar o al atenderse en otra instancia.

## Decision

La aplicacion registra Data Protection con el nombre estable `DkAssist`. En desarrollo se usan las claves locales predeterminadas. En produccion, el host debe persistir y compartir el key ring mediante la configuracion de infraestructura antes de ejecutar varias instancias.

## Consecuencias

No se almacenan claves en el repositorio ni en `appsettings`. Rotar o perder el key ring invalida las cookies existentes; el procedimiento operativo debe respaldarlo y restringir su acceso.
