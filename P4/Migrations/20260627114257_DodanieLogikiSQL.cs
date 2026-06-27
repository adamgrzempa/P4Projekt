using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P4.Migrations
{
    public partial class DodanieLogikiSQL : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE TRIGGER trg_PoDodaniuPozycji
                ON PozycjeZamowienia
                AFTER INSERT
                AS
                BEGIN
                    SET NOCOUNT ON;
                
                    DECLARE @SKUID VARCHAR(50), @Ilosc INT, @Cena DECIMAL(10,2), @ZamowienieID INT;
                    
                    SELECT @SKUID = SKUID, @Ilosc = Ilosc, @Cena = CenaJednostkowa, @ZamowienieID = ZamowienieID 
                    FROM inserted;
                
                    IF EXISTS (SELECT 1 FROM Produkty WHERE SKUID = @SKUID AND StanMagazynowy < @Ilosc)
                    BEGIN
                        RAISERROR ('Błąd: Niewystarczający stan magazynowy do realizacji tej pozycji.', 16, 1);
                        ROLLBACK TRANSACTION;
                        RETURN;
                    END
                
                    UPDATE Produkty
                    SET StanMagazynowy = StanMagazynowy - @Ilosc
                    WHERE SKUID = @SKUID;
                
                    UPDATE Zamowienia
                    SET WartoscCalkowita = WartoscCalkowita + (@Ilosc * @Cena)
                    WHERE ZamowienieID = @ZamowienieID;
                END;
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_ZmienStatusZamowienia
                    @ZamowienieID INT,
                    @NowyStatus VARCHAR(50)
                AS
                BEGIN
                    SET NOCOUNT ON;
                
                    IF NOT EXISTS (SELECT 1 FROM Zamowienia WHERE ZamowienieID = @ZamowienieID)
                    BEGIN
                        RAISERROR ('Błąd: Zamówienie o podanym ID nie istnieje w systemie.', 16, 1);
                        RETURN;
                    END
                
                    UPDATE Zamowienia
                    SET Status = @NowyStatus,
                        DataRealizacji = CASE 
                            WHEN @NowyStatus = 'Zakończone' THEN GETDATE() 
                            ELSE DataRealizacji 
                        END
                    WHERE ZamowienieID = @ZamowienieID;
                END;
            ");

            migrationBuilder.Sql(@"
                CREATE VIEW vw_NieoplaconeFaktury AS
                SELECT 
                    f.FakturaNumer,
                    f.DataWystawienia,
                    f.TerminPlatnosci,
                    f.Kwota,
                    k.Nazwa AS NazwaKlienta,
                    k.Telefon AS TelefonKontaktowy,
                    DATEDIFF(day, f.TerminPlatnosci, GETDATE()) AS DniOpoznienia
                FROM Faktury f
                INNER JOIN Zamowienia z ON f.ZamowienieID = z.ZamowienieID
                INNER JOIN Klienci k ON z.KlientID = k.KlientID
                WHERE f.CzyZaplacona = 0;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_PoDodaniuPozycji;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_ZmienStatusZamowienia;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_NieoplaconeFaktury;");
        }
    }
}