using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FgvVendas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckConstraintsAndFixSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cliente",
                keyColumn: "CodCliente",
                keyValue: 1,
                column: "CNPJ",
                value: "12345678000195");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Produtos_Estoque_NaoNegativo",
                table: "Produto",
                sql: "[Estoque] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Produtos_Preco_Positivo",
                table: "Produto",
                sql: "[Preco] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ItensPedido_PrecoUnitario_Positivo",
                table: "ItensPedido",
                sql: "[PrecoUnitario] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ItensPedido_Quantidade_Positiva",
                table: "ItensPedido",
                sql: "[Quantidade] > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Produtos_Estoque_NaoNegativo",
                table: "Produto");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Produtos_Preco_Positivo",
                table: "Produto");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ItensPedido_PrecoUnitario_Positivo",
                table: "ItensPedido");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ItensPedido_Quantidade_Positiva",
                table: "ItensPedido");

            migrationBuilder.UpdateData(
                table: "Cliente",
                keyColumn: "CodCliente",
                keyValue: 1,
                column: "CNPJ",
                value: "12345678000199");
        }
    }
}
