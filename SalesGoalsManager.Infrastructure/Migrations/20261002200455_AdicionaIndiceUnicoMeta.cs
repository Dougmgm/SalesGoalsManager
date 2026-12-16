using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesGoalsManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaIndiceUnicoMeta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Meta_VendedorId",
                table: "Meta");

            migrationBuilder.CreateIndex(
                name: "IX_Meta_VendedorId_ProdutoId_Periodicidade",
                table: "Meta",
                columns: new[] { "VendedorId", "ProdutoId", "Periodicidade" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Meta_VendedorId_ProdutoId_Periodicidade",
                table: "Meta");

            migrationBuilder.CreateIndex(
                name: "IX_Meta_VendedorId",
                table: "Meta",
                column: "VendedorId");
        }
    }
}
