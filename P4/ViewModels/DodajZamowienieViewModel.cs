using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using P4.Data;
using P4.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace P4.ViewModels
{
    public partial class DodajZamowienieViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Klient> _klienci;

        [ObservableProperty]
        private ObservableCollection<Pracownik> _pracownicy;

        [ObservableProperty]
        private Klient _wybranyKlient;

        [ObservableProperty]
        private Pracownik _wybranyPracownik;

        [ObservableProperty]
        private decimal _wartosc;

        public Action ZamknijOkno { get; set; }

        public DodajZamowienieViewModel()
        {
            using var db = new AppDbContext();
            Klienci = new ObservableCollection<Klient>(db.Klienci.ToList());
            Pracownicy = new ObservableCollection<Pracownik>(db.Pracownicy.ToList());
        }

        [RelayCommand]
        private void Zapisz()
        {
            if (WybranyKlient == null || WybranyPracownik == null)
                MessageBox.Show("Wybierz klienta i pracownika!", "Braki w danych", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            

            using var db = new AppDbContext();

            var noweZamowienie = new Zamowienie
            {
                KlientID = WybranyKlient.KlientID,
                PracownikID = WybranyPracownik.PracownikID,
                DataZlozenia = DateTime.Now,
                Status = "Nowe",
                WartoscCalkowita = Wartosc
            };

            db.Zamowienia.Add(noweZamowienie);
            db.SaveChanges();

            MessageBox.Show("Zamówienie zostało pomyślnie zapisane!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
            ZamknijOkno?.Invoke();
        }
    }
}