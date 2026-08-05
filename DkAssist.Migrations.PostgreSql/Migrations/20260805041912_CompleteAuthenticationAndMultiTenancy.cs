using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DkAssist.Migrations.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class CompleteAuthenticationAndMultiTenancy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "Proveedores",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "Productos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "ProductoCaracteristicas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "Pedidos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "PedidoItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "Pagos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "MovimientosStock",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "CotizacionItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "Cotizaciones",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "Clientes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NegocioId",
                table: "Citas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Negocios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Negocios", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Negocios",
                columns: new[] { "Id", "FechaRegistro", "Nombre" },
                values: new object[] { 1, new DateTime(2026, 8, 5, 0, 0, 0, DateTimeKind.Utc), "Negocio existente" });

            migrationBuilder.Sql("UPDATE \"Citas\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"Clientes\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"Cotizaciones\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"CotizacionItems\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"MovimientosStock\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"Pagos\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"Pedidos\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"PedidoItems\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"ProductoCaracteristicas\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"Productos\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("UPDATE \"Proveedores\" SET \"NegocioId\" = 1 WHERE \"NegocioId\" = 0;");
            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('\"Negocios\"', 'Id'), (SELECT MAX(\"Id\") FROM \"Negocios\"));");

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Negocios_NegocioId",
                        column: x => x.NegocioId,
                        principalTable: "Negocios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "role-administrador", "role-administrador", "Administrador", "ADMINISTRADOR" },
                    { "role-empleado", "role-empleado", "Empleado", "EMPLEADO" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_NegocioId",
                table: "Proveedores",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_NegocioId",
                table: "Productos",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoCaracteristicas_NegocioId",
                table: "ProductoCaracteristicas",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_NegocioId",
                table: "Pedidos",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidoItems_NegocioId",
                table: "PedidoItems",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_NegocioId",
                table: "Pagos",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosStock_NegocioId",
                table: "MovimientosStock",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_CotizacionItems_NegocioId",
                table: "CotizacionItems",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_NegocioId",
                table: "Cotizaciones",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_NegocioId",
                table: "Clientes",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_NegocioId",
                table: "Citas",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_NegocioId",
                table: "AspNetUsers",
                column: "NegocioId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Citas_Negocios_NegocioId",
                table: "Citas",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Negocios_NegocioId",
                table: "Clientes",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cotizaciones_Negocios_NegocioId",
                table: "Cotizaciones",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CotizacionItems_Negocios_NegocioId",
                table: "CotizacionItems",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MovimientosStock_Negocios_NegocioId",
                table: "MovimientosStock",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Negocios_NegocioId",
                table: "Pagos",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PedidoItems_Negocios_NegocioId",
                table: "PedidoItems",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_Negocios_NegocioId",
                table: "Pedidos",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductoCaracteristicas_Negocios_NegocioId",
                table: "ProductoCaracteristicas",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Negocios_NegocioId",
                table: "Productos",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Proveedores_Negocios_NegocioId",
                table: "Proveedores",
                column: "NegocioId",
                principalTable: "Negocios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Citas_Negocios_NegocioId",
                table: "Citas");

            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Negocios_NegocioId",
                table: "Clientes");

            migrationBuilder.DropForeignKey(
                name: "FK_Cotizaciones_Negocios_NegocioId",
                table: "Cotizaciones");

            migrationBuilder.DropForeignKey(
                name: "FK_CotizacionItems_Negocios_NegocioId",
                table: "CotizacionItems");

            migrationBuilder.DropForeignKey(
                name: "FK_MovimientosStock_Negocios_NegocioId",
                table: "MovimientosStock");

            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Negocios_NegocioId",
                table: "Pagos");

            migrationBuilder.DropForeignKey(
                name: "FK_PedidoItems_Negocios_NegocioId",
                table: "PedidoItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_Negocios_NegocioId",
                table: "Pedidos");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductoCaracteristicas_Negocios_NegocioId",
                table: "ProductoCaracteristicas");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Negocios_NegocioId",
                table: "Productos");

            migrationBuilder.DropForeignKey(
                name: "FK_Proveedores_Negocios_NegocioId",
                table: "Proveedores");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Negocios");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_NegocioId",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Productos_NegocioId",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_ProductoCaracteristicas_NegocioId",
                table: "ProductoCaracteristicas");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_NegocioId",
                table: "Pedidos");

            migrationBuilder.DropIndex(
                name: "IX_PedidoItems_NegocioId",
                table: "PedidoItems");

            migrationBuilder.DropIndex(
                name: "IX_Pagos_NegocioId",
                table: "Pagos");

            migrationBuilder.DropIndex(
                name: "IX_MovimientosStock_NegocioId",
                table: "MovimientosStock");

            migrationBuilder.DropIndex(
                name: "IX_CotizacionItems_NegocioId",
                table: "CotizacionItems");

            migrationBuilder.DropIndex(
                name: "IX_Cotizaciones_NegocioId",
                table: "Cotizaciones");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_NegocioId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Citas_NegocioId",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "ProductoCaracteristicas");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "PedidoItems");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "MovimientosStock");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "CotizacionItems");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "NegocioId",
                table: "Citas");
        }
    }
}
