using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace P4.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategorie",
                columns: table => new
                {
                    KategoriaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaKategorii = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategorie", x => x.KategoriaID);
                });

            migrationBuilder.CreateTable(
                name: "Klienci",
                columns: table => new
                {
                    KlientID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NIP_PESEL = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nazwa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ulica = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Kod = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Miasto = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Kraj = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klienci", x => x.KlientID);
                });

            migrationBuilder.CreateTable(
                name: "Pracownicy",
                columns: table => new
                {
                    PracownikID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Imie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nazwisko = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DataZatrudnienia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Stanowisko = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pracownicy", x => x.PracownikID);
                });

            migrationBuilder.CreateTable(
                name: "Produkty",
                columns: table => new
                {
                    SKUID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    KategoriaID = table.Column<int>(type: "int", nullable: false),
                    Nazwa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CenaEwidencyjna = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    VAT = table.Column<decimal>(type: "decimal(4,2)", nullable: false),
                    StanMagazynowy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produkty", x => x.SKUID);
                    table.ForeignKey(
                        name: "FK_Produkty_Kategorie_KategoriaID",
                        column: x => x.KategoriaID,
                        principalTable: "Kategorie",
                        principalColumn: "KategoriaID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Zamowienia",
                columns: table => new
                {
                    ZamowienieID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KlientID = table.Column<int>(type: "int", nullable: false),
                    PracownikID = table.Column<int>(type: "int", nullable: false),
                    DataZlozenia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataRealizacji = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WartoscCalkowita = table.Column<decimal>(type: "decimal(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zamowienia", x => x.ZamowienieID);
                    table.ForeignKey(
                        name: "FK_Zamowienia_Klienci_KlientID",
                        column: x => x.KlientID,
                        principalTable: "Klienci",
                        principalColumn: "KlientID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Zamowienia_Pracownicy_PracownikID",
                        column: x => x.PracownikID,
                        principalTable: "Pracownicy",
                        principalColumn: "PracownikID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Faktury",
                columns: table => new
                {
                    FakturaNumer = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ZamowienieID = table.Column<int>(type: "int", nullable: false),
                    DataWystawienia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TerminPlatnosci = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Kwota = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    FormaPlatnosci = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CzyZaplacona = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faktury", x => x.FakturaNumer);
                    table.ForeignKey(
                        name: "FK_Faktury_Zamowienia_ZamowienieID",
                        column: x => x.ZamowienieID,
                        principalTable: "Zamowienia",
                        principalColumn: "ZamowienieID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PozycjeZamowienia",
                columns: table => new
                {
                    ZamowienieID = table.Column<int>(type: "int", nullable: false),
                    SKUID = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    Ilosc = table.Column<int>(type: "int", nullable: false),
                    CenaJednostkowa = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PozycjeZamowienia", x => new { x.ZamowienieID, x.SKUID });
                    table.ForeignKey(
                        name: "FK_PozycjeZamowienia_Produkty_SKUID",
                        column: x => x.SKUID,
                        principalTable: "Produkty",
                        principalColumn: "SKUID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PozycjeZamowienia_Zamowienia_ZamowienieID",
                        column: x => x.ZamowienieID,
                        principalTable: "Zamowienia",
                        principalColumn: "ZamowienieID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kategorie",
                columns: new[] { "KategoriaID", "NazwaKategorii" },
                values: new object[,]
                {
                    { 1, "Elektronika" },
                    { 2, "Akcesoria Biurowe" }
                });

            migrationBuilder.InsertData(
                table: "Klienci",
                columns: new[] { "KlientID", "Email", "Kod", "Kraj", "Miasto", "NIP_PESEL", "Nazwa", "Telefon", "Ulica" },
                values: new object[,]
                {
                    { 1, "biuro@xyz.pl", "00-111", "Polska", "Warszawa", "1234567890", "Firma XYZ Sp. z o.o.", "111222333", "Długa 5" },
                    { 2, "jan@kowalski.pl", "30-222", "Polska", "Kraków", "9876543210", "Jan Kowalski", "999888777", "Prosta 12" }
                });

            migrationBuilder.InsertData(
                table: "Pracownicy",
                columns: new[] { "PracownikID", "DataZatrudnienia", "Imie", "Nazwisko", "Stanowisko", "Status", "Telefon" },
                values: new object[] { 1, new DateTime(2022, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anna", "Nowak", "Specjalista ds. Sprzedaży", "Aktywny", "555666777" });

            migrationBuilder.InsertData(
                table: "Produkty",
                columns: new[] { "SKUID", "CenaEwidencyjna", "KategoriaID", "Nazwa", "StanMagazynowy", "VAT" },
                values: new object[,]
                {
                    { "LAP-001", 3500.00m, 1, "Laptop Pro 15", 12, 0.23m },
                    { "MYSZ-002", 120.00m, 1, "Mysz Bezprzewodowa", 45, 0.23m },
                    { "PAPIER-001", 20.00m, 2, "Papier Ksero A4", 3, 0.23m }
                });

            migrationBuilder.InsertData(
                table: "Zamowienia",
                columns: new[] { "ZamowienieID", "DataRealizacji", "DataZlozenia", "KlientID", "PracownikID", "Status", "WartoscCalkowita" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Zakończone", 4500.50m },
                    { 2, null, new DateTime(2023, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "W trakcie realizacji", 125.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Faktury_ZamowienieID",
                table: "Faktury",
                column: "ZamowienieID");

            migrationBuilder.CreateIndex(
                name: "IX_PozycjeZamowienia_SKUID",
                table: "PozycjeZamowienia",
                column: "SKUID");

            migrationBuilder.CreateIndex(
                name: "IX_Produkty_KategoriaID",
                table: "Produkty",
                column: "KategoriaID");

            migrationBuilder.CreateIndex(
                name: "IX_Zamowienia_KlientID",
                table: "Zamowienia",
                column: "KlientID");

            migrationBuilder.CreateIndex(
                name: "IX_Zamowienia_PracownikID",
                table: "Zamowienia",
                column: "PracownikID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Faktury");

            migrationBuilder.DropTable(
                name: "PozycjeZamowienia");

            migrationBuilder.DropTable(
                name: "Produkty");

            migrationBuilder.DropTable(
                name: "Zamowienia");

            migrationBuilder.DropTable(
                name: "Kategorie");

            migrationBuilder.DropTable(
                name: "Klienci");

            migrationBuilder.DropTable(
                name: "Pracownicy");
        }
    }
}
