using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using P4.Data;
using P4.Models;
using System;
using System.Windows;

namespace P4.ViewModels
{
    public partial class DodajKlientaViewModel : ObservableObject
    {
        [ObservableProperty] private string _nazwa;
        [ObservableProperty] private string _nipPesel;
        [ObservableProperty] private string _miasto;
        [ObservableProperty] private string _ulica;
        [ObservableProperty] private string _telefon;
        [ObservableProperty] private string _email;
        [ObservableProperty] private string _kod;
        [ObservableProperty] private string _kraj = "Polska";

        public Action ZamknijOkno { get; set; }

        [RelayCommand]
        private void Zapisz()
        {
            // walidacja
            if (string.IsNullOrWhiteSpace(Nazwa))
            {
                MessageBox.Show("Nazwa klienta jest wymagana!", "Braki w danych", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            var nowyKlient = new Klient
            {
                Nazwa = Nazwa,
                NIP_PESEL = NipPesel,
                Kod = Kod,
                Miasto = Miasto,
                Ulica = Ulica,
                Kraj = Kraj,
                Telefon = Telefon,
                Email = Email
            };

            db.Klienci.Add(nowyKlient);
            db.SaveChanges();

            MessageBox.Show("Nowy klient został pomyślnie dodany do bazy.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);

            ZamknijOkno?.Invoke();
        }
    }
}