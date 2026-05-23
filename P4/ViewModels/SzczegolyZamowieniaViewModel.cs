using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using P4.Data;
using P4.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace P4.ViewModels
{
    public partial class SzczegolyZamowieniaViewModel : ObservableObject
    {
        private readonly int _zamowienieId;

        [ObservableProperty] private Zamowienie _aktualneZamowienie;
        [ObservableProperty] private ObservableCollection<PozycjaZamowienia> _pozycje;
        [ObservableProperty] private ObservableCollection<Produkt> _dostepneProdukty;

        [ObservableProperty] private Produkt _wybranyProdukt;
        [ObservableProperty] private int _ilosc = 1;

        public SzczegolyZamowieniaViewModel(int zamowienieId)
        {
            _zamowienieId = zamowienieId;
            LadujDane();
        }

        private void LadujDane()
        {
            using var db = new AppDbContext();

            AktualneZamowienie = db.Zamowienia.Include(z => z.Klient).FirstOrDefault(z => z.ZamowienieID == _zamowienieId);

            var pozycjeZBazy = db.PozycjeZamowienia
                .Include(p => p.Produkt)
                .Where(p => p.ZamowienieID == _zamowienieId).ToList();
            Pozycje = new ObservableCollection<PozycjaZamowienia>(pozycjeZBazy);

            var produktyZBazy = db.Produkty.Where(p => p.StanMagazynowy > 0).ToList();
            DostepneProdukty = new ObservableCollection<Produkt>(produktyZBazy);
        }

        [RelayCommand]
        private void DodajPozycje()
        {
            if (WybranyProdukt == null || Ilosc <= 0)
            {
                MessageBox.Show("Wybierz produkt i podaj poprawną ilość.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Ilosc > WybranyProdukt.StanMagazynowy)
            {
                MessageBox.Show($"Brak wystarczającej ilości w magazynie! Dostępne: {WybranyProdukt.StanMagazynowy} szt.", "Braki na stanie", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            var istniejacaPozycja = db.PozycjeZamowienia
                .FirstOrDefault(p => p.ZamowienieID == _zamowienieId && p.SKUID == WybranyProdukt.SKUID);

            if (istniejacaPozycja != null)
                istniejacaPozycja.Ilosc += Ilosc;
            else
            {
                var nowaPozycja = new PozycjaZamowienia
                {
                    ZamowienieID = _zamowienieId,
                    SKUID = WybranyProdukt.SKUID,
                    Ilosc = Ilosc,
                    CenaJednostkowa = WybranyProdukt.CenaEwidencyjna
                };
                db.PozycjeZamowienia.Add(nowaPozycja);
            }

            var zamowienie = db.Zamowienia.Find(_zamowienieId);
            zamowienie.WartoscCalkowita += (WybranyProdukt.CenaEwidencyjna * Ilosc);

            var produktWDb = db.Produkty.Find(WybranyProdukt.SKUID);
            produktWDb.StanMagazynowy -= Ilosc;

            db.SaveChanges();

            Ilosc = 1;
            WybranyProdukt = null;
            LadujDane();
        }
    }
}