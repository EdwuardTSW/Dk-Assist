using DkAssist.Domain.Models;
using DkAssist.Domain.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Infrastructure.Data;

/// <summary>
/// Carga datos de demostracion para explicar un mes de operacion de DkAssist.
/// </summary>
public static class DemoDataSeeder
{
    private const string DemoEmailDomain = "demo.dkassist.local";

    public static async Task SeedAsync(
        DkAssistDbContext context,
        UserManager<ApplicationUser> userManager,
        string demoBusinessName,
        string demoAdminEmail,
        string? demoAdminPassword,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(demoAdminPassword))
        {
            throw new InvalidOperationException("Bootstrap:DemoAdminPassword debe configurarse para sembrar datos demo.");
        }

        var negocio = await context.Negocios.SingleOrDefaultAsync(n => n.Nombre == demoBusinessName, cancellationToken)
            .ConfigureAwait(false);
        if (negocio is null)
        {
            negocio = new Negocio { Nombre = demoBusinessName };
            context.Negocios.Add(negocio);
            await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var admin = await userManager.FindByEmailAsync(demoAdminEmail).ConfigureAwait(false);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = demoAdminEmail, Email = demoAdminEmail, NegocioId = negocio.Id };
            var result = await userManager.CreateAsync(admin, demoAdminPassword).ConfigureAwait(false);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
            result = await userManager.AddToRoleAsync(admin, DkRoles.Administrador).ConfigureAwait(false);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        if (await context.Clientes.IgnoreQueryFilters().AnyAsync(c => c.Email.EndsWith(DemoEmailDomain), cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 9, 0, 0, DateTimeKind.Utc);

        var clientes = new List<Cliente>
        {
            new() { Nombre = "Ana Martinez", Telefono = "809-555-0101", Email = $"ana.martinez@{DemoEmailDomain}", Direccion = "Santo Domingo Este", FechaRegistro = startOfMonth.AddDays(1) },
            new() { Nombre = "Carlos Rivera", Telefono = "809-555-0102", Email = $"carlos.rivera@{DemoEmailDomain}", Direccion = "Los Prados, Distrito Nacional", FechaRegistro = startOfMonth.AddDays(3) },
            new() { Nombre = "Luz Fernandez", Telefono = "829-555-0103", Email = $"luz.fernandez@{DemoEmailDomain}", Direccion = "Santiago de los Caballeros", FechaRegistro = startOfMonth.AddDays(6) },
            new() { Nombre = "Tienda Nova SRL", Telefono = "849-555-0104", Email = $"compras.nova@{DemoEmailDomain}", Direccion = "Av. 27 de Febrero", FechaRegistro = startOfMonth.AddDays(9) },
            new() { Nombre = "Miguel Torres", Telefono = "809-555-0105", Email = $"miguel.torres@{DemoEmailDomain}", Direccion = "Villa Mella", FechaRegistro = startOfMonth.AddDays(14) }
        };

        var proveedores = new List<Proveedor>
        {
            new() { Nombre = "Distribuidora Caribe", Contacto = "Elena Perez", Telefono = "809-555-1200", Email = "ventas@distcaribe.demo" },
            new() { Nombre = "TechSupply RD", Contacto = "Rafael Gomez", Telefono = "809-555-1300", Email = "contacto@techsupply.demo" },
            new() { Nombre = "OfiMarket", Contacto = "Marcos Diaz", Telefono = "809-555-1400", Email = "pedidos@ofimarket.demo" }
        };

        var productos = new List<Producto>
        {
            new() { Nombre = "Laptop empresarial 14 pulgadas", Descripcion = "Equipo portatil para oficina y ventas.", Precio = 42500m, Stock = 8, SKU = "DK-ELE-001", Categoria = ProductoCategoria.Electronica },
            new() { Nombre = "Mouse inalambrico", Descripcion = "Mouse ergonomico para estaciones de trabajo.", Precio = 950m, Stock = 34, SKU = "DK-ELE-002", Categoria = ProductoCategoria.Electronica },
            new() { Nombre = "Silla ergonomica", Descripcion = "Silla de oficina con soporte lumbar.", Precio = 7200m, Stock = 6, SKU = "DK-MUE-001", Categoria = ProductoCategoria.Muebles },
            new() { Nombre = "Escritorio compacto", Descripcion = "Escritorio moderno para espacios pequenos.", Precio = 9800m, Stock = 4, SKU = "DK-MUE-002", Categoria = ProductoCategoria.Muebles },
            new() { Nombre = "Caja de papel bond", Descripcion = "Resma multiple para impresion de oficina.", Precio = 1850m, Stock = 18, SKU = "DK-GEN-001", Categoria = ProductoCategoria.General },
            new() { Nombre = "Kit organizador de escritorio", Descripcion = "Accesorios para ordenar documentos y utiles.", Precio = 1350m, Stock = 22, SKU = "DK-GEN-002", Categoria = ProductoCategoria.General },
            new() { Nombre = "Audifonos Bluetooth", Descripcion = "Audifonos para llamadas y reuniones virtuales.", Precio = 2750m, Stock = 12, SKU = "DK-ELE-003", Categoria = ProductoCategoria.Electronica }
        };

        foreach (var entity in clientes.Cast<ITenantEntity>().Concat(proveedores).Concat(productos)) entity.NegocioId = negocio.Id;
        context.Clientes.AddRange(clientes);
        context.Proveedores.AddRange(proveedores);
        context.Productos.AddRange(productos);
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var pedidos = new List<Pedido>
        {
            CrearPedido(clientes[0], startOfMonth.AddDays(4), startOfMonth.AddDays(6), "Pagado", "Compra inicial para oficina en casa", [(productos[1], 2), (productos[5], 1)]),
            CrearPedido(clientes[1], startOfMonth.AddDays(8), startOfMonth.AddDays(11), "Pendiente", "Pendiente de confirmacion de entrega", [(productos[0], 1), (productos[6], 1)]),
            CrearPedido(clientes[2], startOfMonth.AddDays(13), startOfMonth.AddDays(17), "En proceso", "Preparar antes del viernes", [(productos[2], 2), (productos[3], 1)]),
            CrearPedido(clientes[3], startOfMonth.AddDays(18), startOfMonth.AddDays(22), "Pagado", "Pedido corporativo mensual", [(productos[4], 6), (productos[5], 4), (productos[1], 5)]),
            CrearPedido(clientes[4], startOfMonth.AddDays(23), startOfMonth.AddDays(27), "Pendiente", "Cliente solicitara factura fiscal", [(productos[6], 2), (productos[1], 2)])
        };

        foreach (var pedido in pedidos)
        {
            pedido.NegocioId = negocio.Id;
            foreach (var item in pedido.Items) item.NegocioId = negocio.Id;
        }
        context.Pedidos.AddRange(pedidos);
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var cotizaciones = new List<Cotizacion>
        {
            CrearCotizacion(clientes[0], startOfMonth.AddDays(2), "Aceptada", "Cotizacion convertida parcialmente en pedido", [(productos[0], 1), (productos[1], 1)]),
            CrearCotizacion(clientes[2], startOfMonth.AddDays(10), "Vigente", "Evaluando mobiliario adicional", [(productos[2], 4), (productos[3], 2)]),
            CrearCotizacion(clientes[3], startOfMonth.AddDays(16), "Vigente", "Propuesta para ampliacion de estaciones", [(productos[0], 3), (productos[6], 3), (productos[5], 6)]),
            CrearCotizacion(clientes[4], startOfMonth.AddDays(20), "Vencida", "Cliente no confirmo dentro del plazo", [(productos[4], 3), (productos[5], 2)])
        };

        foreach (var cotizacion in cotizaciones)
        {
            cotizacion.NegocioId = negocio.Id;
            foreach (var item in cotizacion.Items) item.NegocioId = negocio.Id;
        }
        context.Cotizaciones.AddRange(cotizaciones);

        var pagos = new[]
        {
            new Pago { Pedido = pedidos[0], Monto = pedidos[0].Total, Metodo = "Tarjeta", Fecha = startOfMonth.AddDays(4).AddHours(3), Referencia = "DEMO-TAR-0001" },
            new Pago { Pedido = pedidos[1], Monto = 15000m, Metodo = "Transferencia", Fecha = startOfMonth.AddDays(9).AddHours(2), Referencia = "DEMO-TRF-0002" },
            new Pago { Pedido = pedidos[3], Monto = pedidos[3].Total, Metodo = "Transferencia", Fecha = startOfMonth.AddDays(19).AddHours(4), Referencia = "DEMO-TRF-0003" },
            new Pago { Pedido = pedidos[4], Monto = 3000m, Metodo = "Efectivo", Fecha = startOfMonth.AddDays(24).AddHours(1), Referencia = "DEMO-EFE-0004" }
        };
        foreach (var pago in pagos) pago.NegocioId = negocio.Id;
        context.Pagos.AddRange(pagos);

        var citas = new[]
        {
            new Cita { Cliente = clientes[0], FechaHora = startOfMonth.AddDays(5).AddHours(1), Tipo = "Seguimiento", Estado = "Completada", Notas = "Validar satisfaccion del primer pedido." },
            new Cita { Cliente = clientes[1], FechaHora = startOfMonth.AddDays(12).AddHours(2), Tipo = "Entrega", Estado = "Programada", Notas = "Coordinar entrega de laptop y audifonos." },
            new Cita { Cliente = clientes[2], FechaHora = startOfMonth.AddDays(18).AddHours(4), Tipo = "Instalacion", Estado = "Confirmada", Notas = "Revisar ubicacion de mobiliario." },
            new Cita { Cliente = clientes[3], FechaHora = now.AddDays(2).Date.AddHours(10), Tipo = "Reunion comercial", Estado = "Programada", Notas = "Presentar propuesta de ampliacion." },
            new Cita { Cliente = clientes[4], FechaHora = now.AddDays(5).Date.AddHours(15), Tipo = "Cobro", Estado = "Programada", Notas = "Seguimiento a pago pendiente." }
        };
        foreach (var cita in citas) cita.NegocioId = negocio.Id;
        context.Citas.AddRange(citas);

        var movimientos = new[]
        {
            new MovimientoStock { Producto = productos[0], Tipo = MovimientoStockTipo.Entrada, Cantidad = 10, Fecha = startOfMonth.AddDays(1), Motivo = "Inventario inicial del mes" },
            new MovimientoStock { Producto = productos[1], Tipo = MovimientoStockTipo.Entrada, Cantidad = 50, Fecha = startOfMonth.AddDays(1), Motivo = "Compra a proveedor" },
            new MovimientoStock { Producto = productos[2], Tipo = MovimientoStockTipo.Entrada, Cantidad = 12, Fecha = startOfMonth.AddDays(3), Motivo = "Reposicion de mobiliario" },
            new MovimientoStock { Producto = productos[0], Tipo = MovimientoStockTipo.Salida, Cantidad = 1, Fecha = startOfMonth.AddDays(8), Motivo = "Pedido Carlos Rivera" },
            new MovimientoStock { Producto = productos[1], Tipo = MovimientoStockTipo.Salida, Cantidad = 9, Fecha = startOfMonth.AddDays(18), Motivo = "Pedidos del mes" },
            new MovimientoStock { Producto = productos[3], Tipo = MovimientoStockTipo.Salida, Cantidad = 1, Fecha = startOfMonth.AddDays(13), Motivo = "Pedido Luz Fernandez" },
            new MovimientoStock { Producto = productos[6], Tipo = MovimientoStockTipo.Salida, Cantidad = 3, Fecha = startOfMonth.AddDays(24), Motivo = "Pedidos pendientes" }
        };
        foreach (var movimiento in movimientos) movimiento.NegocioId = negocio.Id;
        context.MovimientosStock.AddRange(movimientos);

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static Pedido CrearPedido(Cliente cliente, DateTime fecha, DateTime fechaEntrega, string estado, string notas, (Producto producto, int cantidad)[] items)
    {
        var pedidoItems = items.Select(i => new PedidoItem
        {
            Producto = i.producto,
            Cantidad = i.cantidad,
            PrecioUnitario = i.producto.Precio
        }).ToList();

        return new Pedido
        {
            Cliente = cliente,
            Fecha = fecha,
            FechaEntrega = fechaEntrega,
            Estado = estado,
            Notas = notas,
            Items = pedidoItems,
            Total = pedidoItems.Sum(i => i.Subtotal)
        };
    }

    private static Cotizacion CrearCotizacion(Cliente cliente, DateTime fecha, string estado, string notas, (Producto producto, int cantidad)[] items)
    {
        var cotizacionItems = items.Select(i => new CotizacionItem
        {
            Producto = i.producto,
            Cantidad = i.cantidad,
            PrecioUnitario = i.producto.Precio
        }).ToList();

        return new Cotizacion
        {
            Cliente = cliente,
            Fecha = fecha,
            Vigencia = fecha.AddDays(15),
            Estado = estado,
            Notas = notas,
            Items = cotizacionItems,
            Total = cotizacionItems.Sum(i => i.Subtotal)
        };
    }
}
