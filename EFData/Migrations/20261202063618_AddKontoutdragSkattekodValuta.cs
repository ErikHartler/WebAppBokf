using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFData.Migrations
{
    public partial class AddKontoutdragSkattekodValuta : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Skattekod",
                columns: table => new
                {
                    Kod = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Benamning = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skattekod", x => x.Kod);
                });

            migrationBuilder.CreateTable(
                name: "Valuta",
                columns: table => new
                {
                    Kod = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Benamning = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Valuta", x => x.Kod);
                });

            migrationBuilder.AddColumn<string>(
                name: "Skattekod",
                table: "Konto",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Konto_Skattekod",
                table: "Konto",
                column: "Skattekod");

            migrationBuilder.AddForeignKey(
                name: "FK_Konto_Skattekod",
                table: "Konto",
                column: "Skattekod",
                principalTable: "Skattekod",
                principalColumn: "Kod");

            migrationBuilder.CreateTable(
                name: "Kontoutdrag",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kundnummer = table.Column<int>(type: "int", nullable: true),
                    Frankontonummer = table.Column<string>(type: "varchar(10)", nullable: true),
                    Landskod = table.Column<string>(type: "varchar(5)", nullable: true),
                    Bokforingsdatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Transaktionsdatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Valuteringsdatum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Referens = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Valuta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Belopp = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TeckenBelopp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrsprungligValuta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrsprungligtBelopp = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MottagandeKontonummer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EgenReferensId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EgenReferens = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Transaktionskod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Transaktionskodtext = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Transaktionstext = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Handelsetext = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Saldo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TeckenSaldo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bankgironummer = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kontoutdrag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kontoutdrag_Konto_Frankontonummer",
                        column: x => x.Frankontonummer,
                        principalTable: "Konto",
                        principalColumn: "Konto");
                    table.ForeignKey(
                        name: "FK_Kontoutdrag_Kund_Kundnummer",
                        column: x => x.Kundnummer,
                        principalTable: "Kund",
                        principalColumn: "Kundnummer");
                    table.ForeignKey(
                        name: "FK_Kontoutdrag_Landskod_Landskod",
                        column: x => x.Landskod,
                        principalTable: "Landskod",
                        principalColumn: "Landskod");
                });

            migrationBuilder.InsertData(
                table: "Skattekod",
                columns: ["Kod", "Benamning"],
                values: new object[,]
                {
                    { "2.19", "Kundfordringar" },
                    { "2.26", "Kassa, bank och redovisningsmedel" },
                    { "2.27", "Bundet eget kapital" },
                    { "2.48", "Övr skulder" },
                    { "2.49", "Skatteskulder" },
                    { "3.1", "Nettoomsättning" },
                    { "3.11", "Övriga rörelsekostnader" },
                    { "3.16", "Övriga ränteintäkter och liknande resultatposter" },
                    { "3.18", "Räntekostnader och liknande resultatposter" },
                    { "3.26", "Skatt på årets resultat" },
                    { "3.27", "Årets resultat" },
                    { "3.8", "Personalkostnader" }
                });

            migrationBuilder.InsertData(
                table: "Valuta",
                columns: ["Kod", "Benamning"],
                values: new object[,]
                {
                    { "EUR", "Euros" },
                    { "SEK", "Svenska kronor" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kontoutdrag_Frankontonummer",
                table: "Kontoutdrag",
                column: "Frankontonummer");

            migrationBuilder.CreateIndex(
                name: "IX_Kontoutdrag_Kundnummer",
                table: "Kontoutdrag",
                column: "Kundnummer");

            migrationBuilder.CreateIndex(
                name: "IX_Kontoutdrag_Landskod",
                table: "Kontoutdrag",
                column: "Landskod");

            migrationBuilder.CreateIndex(
                name: "IX_Skattekod_Benamning",
                table: "Skattekod",
                column: "Benamning",
                unique: true,
                filter: "[Benamning] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Valuta_Benamning",
                table: "Valuta",
                column: "Benamning",
                unique: true,
                filter: "[Benamning] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Kontoutdrag");

            migrationBuilder.DropForeignKey(
                name: "FK_Konto_Skattekod",
                table: "Konto");

            migrationBuilder.DropIndex(
                name: "IX_Konto_Skattekod",
                table: "Konto");

            migrationBuilder.DropColumn(
                name: "Skattekod",
                table: "Konto");

            migrationBuilder.DropTable(name: "Valuta");
            migrationBuilder.DropTable(name: "Skattekod");
        }
    }
}
