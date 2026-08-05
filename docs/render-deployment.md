# Despliegue en Render

## Crear el servicio

1. En Render, crea un Blueprint y selecciona el repositorio de DkAssist.
2. Render detecta `render.yaml` y crea el Web Service `dkassist` en Ohio, plan gratuito, desde la rama `APostgres`.
3. Revisa las variables no sensibles declaradas por el Blueprint antes de crear el servicio.

## Configurar Neon de forma privada

En Render, agrega el valor de `ConnectionStrings__DefaultConnection` en las variables de entorno del servicio. Usa la cadena Npgsql proporcionada por Neon y no la copies en archivos, commits, logs ni GitHub Actions.

Las migraciones PostgreSQL deben aplicarse mediante el procedimiento controlado documentado en `postgresql-migrations.md` antes del despliegue. Production tiene `DatabaseInitialization__ApplyMigrations=false` y `DatabaseInitialization__SeedDemoData=false`, por lo que el arranque no migra ni inserta datos demo.

## Verificar el servicio

Una vez publicado, Render muestra la URL publica del servicio. Verifica:

```text
https://<servicio>.onrender.com/health
```

La respuesta debe ser HTTP 200. Render usa esa misma ruta como health check.

## Consideraciones del plan gratuito

- El filesystem del contenedor es efimero. Las imagenes de productos guardadas localmente no tienen persistencia garantizada y deben migrarse a almacenamiento de objetos antes de uso real.
- El servicio gratuito se duerme tras inactividad y el siguiente acceso puede presentar cold start.
- Para detener el servicio, usa Suspend en el panel de Render. Para eliminarlo, selecciona Delete Service en la configuracion del servicio.
