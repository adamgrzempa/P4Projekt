using Microsoft.EntityFrameworkCore;
using P4.Models;

namespace P4.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Klient> Klienci { get; set; }
        public DbSet<Pracownik> Pracownicy { get; set; }
        public DbSet<Kategoria> Kategorie { get; set; }
        public DbSet<Produkt> Produkty { get; set; }
        public DbSet<Zamowienie> Zamowienia { get; set; }
        public DbSet<PozycjaZamowienia> PozycjeZamowienia { get; set; }
        public DbSet<Faktura> Faktury { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost;Database=BazaZamowien;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PozycjaZamowienia>()
                .HasKey(pz => new { pz.ZamowienieID, pz.SKUID });

            // dane testowe

            modelBuilder.Entity<Klient>().HasData(
                new Klient { KlientID = 1, Nazwa = "Firma XYZ Sp. z o.o.", NIP_PESEL = "1234567890", Ulica = "Długa 5", Kod = "00-111", Miasto = "Warszawa", Kraj = "Polska", Telefon = "111222333", Email = "biuro@xyz.pl" },
                new Klient { KlientID = 2, Nazwa = "Jan Kowalski", NIP_PESEL = "9876543210", Ulica = "Prosta 12", Kod = "30-222", Miasto = "Kraków", Kraj = "Polska", Telefon = "999888777", Email = "jan@kowalski.pl" }
            );

            modelBuilder.Entity<Pracownik>().HasData(
                new Pracownik { PracownikID = 1, Imie = "Anna", Nazwisko = "Nowak", DataZatrudnienia = new System.DateTime(2022, 5, 10), Telefon = "555666777", Status = "Aktywny", Stanowisko = "Specjalista ds. Sprzedaży" }
            );

            modelBuilder.Entity<Zamowienie>().HasData(
                new Zamowienie { ZamowienieID = 1, KlientID = 1, PracownikID = 1, DataZlozenia = new System.DateTime(2023, 10, 1), Status = "Zakończone", WartoscCalkowita = 4500.50m },
                new Zamowienie { ZamowienieID = 2, KlientID = 2, PracownikID = 1, DataZlozenia = new System.DateTime(2023, 10, 5), Status = "W trakcie realizacji", WartoscCalkowita = 125.00m }
            );
        }
    }
}