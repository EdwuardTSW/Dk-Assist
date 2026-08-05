using DkAssist.Domain.Models;
using DkAssist.Domain.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Infrastructure.Data
{
    /// <summary>
    /// Contexto de base de datos para DkAssist. Define los <c>DbSet</c> de todas las entidades persistidas
    /// y centraliza la configuración EF Core del proyecto.
    /// </summary>
    public class DkAssistDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly ITenantProvider? tenantProvider;

        public DkAssistDbContext(DbContextOptions<DkAssistDbContext> options) : base(options)
        {
        }

        public DkAssistDbContext(DbContextOptions<DkAssistDbContext> options, ITenantProvider tenantProvider) : base(options)
        {
            this.tenantProvider = tenantProvider;
        }

        private int NegocioId => tenantProvider?.NegocioId ?? 0;

        public DbSet<Negocio> Negocios => Set<Negocio>();
        /// <summary>Acceso a la tabla <c>Clientes</c>.</summary>
        public DbSet<Cliente> Clientes => Set<Cliente>();

        /// <summary>Acceso a la tabla <c>Productos</c>.</summary>
        public DbSet<Producto> Productos => Set<Producto>();

        /// <summary>Acceso a la tabla <c>ProductoCaracteristicas</c>.</summary>
        public DbSet<ProductoCaracteristica> ProductoCaracteristicas => Set<ProductoCaracteristica>();

        /// <summary>Acceso a la tabla <c>Proveedores</c>.</summary>
        public DbSet<Proveedor> Proveedores => Set<Proveedor>();

        /// <summary>Acceso a la tabla <c>Pedidos</c>.</summary>
        public DbSet<Pedido> Pedidos => Set<Pedido>();

        /// <summary>Acceso a la tabla <c>PedidoItems</c>.</summary>
        public DbSet<PedidoItem> PedidoItems => Set<PedidoItem>();

        /// <summary>Acceso a la tabla <c>Cotizaciones</c>.</summary>
        public DbSet<Cotizacion> Cotizaciones => Set<Cotizacion>();

        /// <summary>Acceso a la tabla <c>CotizacionItems</c>.</summary>
        public DbSet<CotizacionItem> CotizacionItems => Set<CotizacionItem>();

        /// <summary>Acceso a la tabla <c>MovimientosStock</c>.</summary>
        public DbSet<MovimientoStock> MovimientosStock => Set<MovimientoStock>();

        /// <summary>Acceso a la tabla <c>Citas</c>.</summary>
        public DbSet<Cita> Citas => Set<Cita>();

        /// <summary>Acceso a la tabla <c>Pagos</c>.</summary>
        public DbSet<Pago> Pagos => Set<Pago>();

        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("AspNetUsers");
                entity.HasIndex(user => user.NormalizedUserName).IsUnique();
                entity.HasIndex(user => user.NormalizedEmail);
            });
            modelBuilder.Entity<IdentityRole>(entity =>
            {
                entity.ToTable("AspNetRoles");
                entity.HasIndex(role => role.NormalizedName).IsUnique();
                entity.HasData(
                    new IdentityRole { Id = "role-administrador", Name = DkRoles.Administrador, NormalizedName = "ADMINISTRADOR", ConcurrencyStamp = "role-administrador" },
                    new IdentityRole { Id = "role-empleado", Name = "Empleado", NormalizedName = "EMPLEADO", ConcurrencyStamp = "role-empleado" });
            });
            modelBuilder.Entity<IdentityUserRole<string>>().ToTable("AspNetUserRoles").HasKey(link => new { link.UserId, link.RoleId });

            if (Database.IsNpgsql())
            {
                ConfigurePostgreSqlModel(modelBuilder);
            }

            modelBuilder.Entity<ProductoCaracteristica>()
                .HasOne(c => c.Producto)
                .WithMany(p => p.Caracteristicas)
                .HasForeignKey(c => c.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Cliente)
                .WithMany()
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PedidoItem>()
                .HasOne(i => i.Pedido)
                .WithMany(p => p.Items)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PedidoItem>()
                .HasOne(i => i.Producto)
                .WithMany()
                .HasForeignKey(i => i.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cotizacion>()
                .HasOne(c => c.Cliente)
                .WithMany()
                .HasForeignKey(c => c.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CotizacionItem>()
                .HasOne(i => i.Cotizacion)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CotizacionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CotizacionItem>()
                .HasOne(i => i.Producto)
                .WithMany()
                .HasForeignKey(i => i.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoStock>()
                .HasOne(m => m.Producto)
                .WithMany()
                .HasForeignKey(m => m.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Cliente)
                .WithMany()
                .HasForeignKey(c => c.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Pedido)
                .WithMany()
                .HasForeignKey(p => p.PedidoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(user => user.Negocio)
                .WithMany()
                .HasForeignKey(user => user.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);

            ConfigureTenantEntity<Cliente>(modelBuilder);
            ConfigureTenantEntity<Producto>(modelBuilder);
            ConfigureTenantEntity<ProductoCaracteristica>(modelBuilder);
            ConfigureTenantEntity<Proveedor>(modelBuilder);
            ConfigureTenantEntity<Pedido>(modelBuilder);
            ConfigureTenantEntity<PedidoItem>(modelBuilder);
            ConfigureTenantEntity<Cotizacion>(modelBuilder);
            ConfigureTenantEntity<CotizacionItem>(modelBuilder);
            ConfigureTenantEntity<MovimientoStock>(modelBuilder);
            ConfigureTenantEntity<Cita>(modelBuilder);
            ConfigureTenantEntity<Pago>(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                .Where(type => typeof(ITenantEntity).IsAssignableFrom(type.ClrType)))
            {
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(CreateTenantFilter(entityType.ClrType));
            }
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            AssignNegocioId();
            ValidateTenantReferences();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            AssignNegocioId();
            ValidateTenantReferences();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void AssignNegocioId()
        {
            if (NegocioId == 0)
            {
                return;
            }

            foreach (var entry in ChangeTracker.Entries<ITenantEntity>().Where(entry => entry.State == EntityState.Added))
            {
                entry.Entity.NegocioId = NegocioId;
            }

            foreach (var entry in ChangeTracker.Entries<ITenantEntity>().Where(entry => entry.State == EntityState.Modified))
            {
                if (entry.Entity.NegocioId != NegocioId)
                {
                    throw new InvalidOperationException("No se puede cambiar el negocio de una entidad existente.");
                }
            }
        }

        private void ValidateTenantReferences()
        {
            foreach (var entry in ChangeTracker.Entries<ITenantEntity>()
                .Where(entry => entry.State is EntityState.Added or EntityState.Modified))
            {
                foreach (var foreignKey in entry.Metadata.GetForeignKeys()
                    .Where(foreignKey => typeof(ITenantEntity).IsAssignableFrom(foreignKey.PrincipalEntityType.ClrType)))
                {
                    var foreignKeyValue = foreignKey.Properties[0].PropertyInfo?.GetValue(entry.Entity);
                    if (foreignKeyValue is null || Equals(foreignKeyValue, 0)) continue;

                    var principal = ChangeTracker.Entries()
                        .FirstOrDefault(candidate => candidate.Metadata.ClrType == foreignKey.PrincipalEntityType.ClrType
                            && Equals(foreignKey.PrincipalKey.Properties[0].PropertyInfo?.GetValue(candidate.Entity), foreignKeyValue));
                    var principalNegocioId = principal?.Entity is ITenantEntity tenantEntity
                        ? tenantEntity.NegocioId
                        : GetNegocioId(foreignKey.PrincipalEntityType.ClrType, foreignKeyValue);

                    if (principalNegocioId != entry.Entity.NegocioId)
                    {
                        throw new InvalidOperationException("Las referencias entre entidades deben pertenecer al mismo negocio.");
                    }
                }
            }
        }

        private int GetNegocioId(Type entityType, object foreignKeyValue)
        {
            var entity = Find(entityType, foreignKeyValue);
            return entity is ITenantEntity tenantEntity ? tenantEntity.NegocioId : -1;
        }

        private System.Linq.Expressions.LambdaExpression CreateTenantFilter(Type entityType)
        {
            var parameter = System.Linq.Expressions.Expression.Parameter(entityType, "entity");
            var property = System.Linq.Expressions.Expression.Property(parameter, nameof(ITenantEntity.NegocioId));
            var currentTenant = System.Linq.Expressions.Expression.Property(
                System.Linq.Expressions.Expression.Constant(this), nameof(NegocioId));
            return System.Linq.Expressions.Expression.Lambda(
                System.Linq.Expressions.Expression.Equal(property, currentTenant), parameter);
        }

        private static void ConfigureTenantEntity<TEntity>(ModelBuilder modelBuilder)
            where TEntity : class, ITenantEntity
        {
            modelBuilder.Entity<TEntity>()
                .HasOne<Negocio>()
                .WithMany()
                .HasForeignKey(entity => entity.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TEntity>().HasIndex(entity => entity.NegocioId);
        }

        private static void ConfigurePostgreSqlModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>().Property(p => p.Precio).HasPrecision(18, 2);
            modelBuilder.Entity<Pedido>().Property(p => p.Total).HasPrecision(18, 2);
            modelBuilder.Entity<PedidoItem>().Property(p => p.PrecioUnitario).HasPrecision(18, 2);
            modelBuilder.Entity<Cotizacion>().Property(p => p.Total).HasPrecision(18, 2);
            modelBuilder.Entity<CotizacionItem>().Property(p => p.PrecioUnitario).HasPrecision(18, 2);
            modelBuilder.Entity<Pago>().Property(p => p.Monto).HasPrecision(18, 2);

            modelBuilder.Entity<Cliente>().Property(c => c.FechaRegistro).HasColumnType("timestamp with time zone");
            modelBuilder.Entity<Pedido>().Property(p => p.Fecha).HasColumnType("timestamp with time zone");
            modelBuilder.Entity<Pedido>().Property(p => p.FechaEntrega).HasColumnType("date");
            modelBuilder.Entity<Cotizacion>().Property(c => c.Fecha).HasColumnType("timestamp with time zone");
            modelBuilder.Entity<Cotizacion>().Property(c => c.Vigencia).HasColumnType("date");
            modelBuilder.Entity<Cita>().Property(c => c.FechaHora).HasColumnType("timestamp with time zone");
            modelBuilder.Entity<MovimientoStock>().Property(m => m.Fecha).HasColumnType("timestamp with time zone");
            modelBuilder.Entity<Pago>().Property(p => p.Fecha).HasColumnType("timestamp with time zone");
        }
    }
}
