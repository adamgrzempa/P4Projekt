using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using P4.Data;
using P4.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace P4.ViewModels
{
    public partial class KlienciViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Klient> _listaKlientow = new();

        public KlienciViewModel()
        {
            LadujKlientow();
        }

        private void LadujKlientow()
        {
            using var db = new AppDbContext();

            var klienciZBazy = db.Klienci
                .OrderBy(k => k.Nazwa)
                .ToList();

            ListaKlientow = new ObservableCollection<Klient>(klienciZBazy);
        }

        [RelayCommand]
        private void OtworzFormularz()
        {
            var okno = new Views.DodajKlientaWindow();
            okno.ShowDialog();

            LadujKlientow();
        }
    }
}