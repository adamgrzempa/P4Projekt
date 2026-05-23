using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using P4.Data;
using P4.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace P4.ViewModels
{
    public partial class ZamowieniaViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Zamowienie> _listaZamowien = new();

        public ZamowieniaViewModel()
        {
            LadujZamowienia();
        }

        private void LadujZamowienia()
        {
            using (var db = new AppDbContext())
            {
                var zamowieniaZBazy = db.Zamowienia
                    .Include(z => z.Klient)
                    .Include(z => z.Pracownik)
                    .OrderByDescending(z => z.DataZlozenia)
                    .ToList();

                ListaZamowien = new ObservableCollection<Zamowienie>(zamowieniaZBazy);
            }
        }

        [ObservableProperty]
        private Zamowienie _wybraneZamowienie;

        [RelayCommand]
        private void OtworzSzczegoly()
        {
            if (WybraneZamowienie == null) return;

            var okno = new Views.SzczegolyZamowieniaWindow(WybraneZamowienie.ZamowienieID);
            okno.ShowDialog();

            LadujZamowienia();
        }

        [RelayCommand]
        private void OtworzFormularz()
        {
            var okno = new Views.DodajZamowienieWindow();

            okno.ShowDialog();

            LadujZamowienia();
        }
    }
}