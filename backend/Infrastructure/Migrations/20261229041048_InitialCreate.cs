using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FgvVendas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    CodCliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CNPJ = table.Column<string>(type: "varchar(14)", unicode: false, maxLength: 14, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.CodCliente);
                });

            migrationBuilder.CreateTable(
                name: "Produto",
                columns: table => new
                {
                    CodProduto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Preco = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Estoque = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produto", x => x.CodProduto);
                });

            migrationBuilder.CreateTable(
                name: "Pedido",
                columns: table => new
                {
                    CodPedido = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodCliente = table.Column<int>(type: "int", nullable: false),
                    DataPedido = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    ValorTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedido", x => x.CodPedido);
                    table.ForeignKey(
                        name: "FK_Pedido_Cliente_CodCliente",
                        column: x => x.CodCliente,
                        principalTable: "Cliente",
                        principalColumn: "CodCliente",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItensPedido",
                columns: table => new
                {
                    CodPedido = table.Column<int>(type: "int", nullable: false),
                    CodProduto = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    PrecoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensPedido", x => new { x.CodPedido, x.CodProduto });
                    table.ForeignKey(
                        name: "FK_ItensPedido_Pedido_CodPedido",
                        column: x => x.CodPedido,
                        principalTable: "Pedido",
                        principalColumn: "CodPedido",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItensPedido_Produto_CodProduto",
                        column: x => x.CodProduto,
                        principalTable: "Produto",
                        principalColumn: "CodProduto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Cliente",
                columns: new[] { "CodCliente", "CNPJ", "DataCadastro", "Email", "Nome" },
                values: new object[] { 1, "12345678000199", new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Utc), "joao.silva@email.com", "João da Silva" });

            migrationBuilder.InsertData(
                table: "Produto",
                columns: new[] { "CodProduto", "Estoque", "Nome", "Preco" },
                values: new object[,]
                {
                    { 1, 5, "Monitor LED 24\"", 899.90m },
                    { 2, 0, "Teclado USB", 79.90m },
                    { 3, 10, "Mouse Sem Fio", 119.50m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_CNPJ",
                table: "Cliente",
                column: "CNPJ",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItensPedido_CodProduto",
                table: "ItensPedido",
                column: "CodProduto");

            migrationBuilder.CreateIndex(
                name: "IX_Pedido_CodCliente",
                table: "Pedido",
                column: "CodCliente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItensPedido");

            migrationBuilder.DropTable(
                name: "Pedido");

            migrationBuilder.DropTable(
                name: "Produto");

            migrationBuilder.DropTable(
                name: "Cliente");
        }
    }
}
