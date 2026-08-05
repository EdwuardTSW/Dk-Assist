# Migraciones por proveedor

DkAssist conserva las migraciones de SQLite en `DkAssist.Infrastructure/Migrations` para desarrollo local y pruebas. Estas migraciones contienen tipos y anotaciones de SQLite, por lo que no se deben aplicar a PostgreSQL.

Las migraciones de PostgreSQL viven en `DkAssist.Migrations.PostgreSql/Migrations`. El proyecto usa Npgsql y contiene una migracion inicial independiente que representa el modelo actual sin datos de demostracion.

La aplicacion selecciona el proveedor mediante `Database:Provider`:

- `SQLite` solo se admite en Development y usa las migraciones de `DkAssist.Infrastructure`.
- `PostgreSQL` usa las migraciones de `DkAssist.Migrations.PostgreSql`.

## Crear una migracion PostgreSQL futura

En PowerShell, configure una cadena local o de desarrollo que no contenga secretos reales y ejecute:

```powershell
$env:Database__Provider = "PostgreSQL"
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Database=dkassist_dev;Username=postgres;Password=local-only"
dotnet ef migrations add NombreDeLaMigracion --project DkAssist.Migrations.PostgreSql/DkAssist.Migrations.PostgreSql.csproj --startup-project DkAssist.Presentation/DkAssist.Presentation.csproj --context DkAssistDbContext --output-dir Migrations
```

## Revisar migraciones sin conectar

SQLite:

```powershell
dotnet ef migrations list --project DkAssist.Infrastructure/DkAssist.Infrastructure.csproj --startup-project DkAssist.Presentation/DkAssist.Presentation.csproj --context DkAssistDbContext --no-connect
```

PostgreSQL:

```powershell
$env:Database__Provider = "PostgreSQL"
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Database=dkassist_dev;Username=postgres;Password=local-only"
dotnet ef migrations list --project DkAssist.Migrations.PostgreSql/DkAssist.Migrations.PostgreSql.csproj --startup-project DkAssist.Presentation/DkAssist.Presentation.csproj --context DkAssistDbContext --no-connect
```

## Aplicar migraciones PostgreSQL

La aplicacion no aplica migraciones en Production por defecto. Cuando exista una base PostgreSQL aprobada y respaldada, la aplicacion debe realizarse con un procedimiento controlado fuera de esta etapa:

```powershell
$env:Database__Provider = "PostgreSQL"
$env:ConnectionStrings__DefaultConnection = "<cadena administrada por secreto>"
dotnet ef database update --project DkAssist.Migrations.PostgreSql/DkAssist.Migrations.PostgreSql.csproj --startup-project DkAssist.Presentation/DkAssist.Presentation.csproj --context DkAssistDbContext
```

No use cadenas reales en archivos versionados ni ejecute este comando contra AWS sin una revision de despliegue, respaldo y rollback.

## Tipos monetarios y temporales

Las columnas monetarias persistidas usan `numeric(18,2)`: precio de producto, precios unitarios, totales de pedidos y cotizaciones, y monto de pago. Los subtotales se calculan y no se persisten.

Los instantes tecnicos (`FechaRegistro`, fechas de pedido, cotizacion, pago y movimiento) y las citas se almacenan como `timestamp with time zone` en UTC. `FechaEntrega` y `Vigencia` son fechas civiles y se almacenan como `date`.

Las citas se introducen como hora civil mediante `datetime-local`. `BusinessTime:TimeZoneId` configura de forma explicita la zona que se utiliza para convertirlas a UTC; el valor inicial es `America/Merida`. En Production se puede sobrescribir sin versionar mediante `BusinessTime__TimeZoneId`. La zona IANA `America/Merida` se resuelve directamente en Linux y .NET la asigna al identificador de zona equivalente en Windows.

SQLite no conserva el `DateTime.Kind`. Cuando se leen valores `Unspecified`, DkAssist los muestra sin conversión para no reinterpretar una hora histórica. La migración futura de datos debe clasificar cada valor histórico: los instantes técnicos creados por el servidor y el seeder se originaron en UTC, mientras que las citas de formularios antiguos fueron horas civiles sin zona. Antes de importarlos a PostgreSQL se debe decidir y documentar la transformación de cada conjunto; esta preparación no modifica datos SQLite.
