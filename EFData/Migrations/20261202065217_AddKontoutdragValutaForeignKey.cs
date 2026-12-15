using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFData.Migrations
{
    /// <inheritdoc />
    public partial class AddKontoutdragValutaForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ValutaKod",
                table: "Kontoutdrag",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE [kontoutdrag] " +
                "SET [ValutaKod] = [valuta].[Kod] " +
                "FROM [Kontoutdrag] AS [kontoutdrag] " +
                "INNER JOIN [Valuta] AS [valuta] ON [kontoutdrag].[Valuta] = [valuta].[Kod] " +
                "WHERE [kontoutdrag].[Valuta] IS NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_Kontoutdrag_ValutaKod",
                table: "Kontoutdrag",
                column: "ValutaKod");

            migrationBuilder.AddForeignKey(
                name: "FK_Kontoutdrag_Valuta",
                table: "Kontoutdrag",
                column: "ValutaKod",
                principalTable: "Valuta",
                principalColumn: "Kod");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Kontoutdrag_Valuta",
                table: "Kontoutdrag");

            migrationBuilder.DropIndex(
                name: "IX_Kontoutdrag_ValutaKod",
                table: "Kontoutdrag");

            migrationBuilder.DropColumn(
                name: "ValutaKod",
                table: "Kontoutdrag");
        }
    }
}
