using CommunityToolkit.Mvvm.ComponentModel;
using System.Linq;
using P4.Data;

namespace P4.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _liczbaKlientow;

        [ObservableProperty]
        private int _liczbaZamowien;

        [ObservableProperty]
        private decimal _sumaZamowien;

        public DashboardViewModel()
        {
            LadujStatystyki();
        }

        private void LadujStatystyki()
        {
            using (var db = new AppDbContext())
            {
                LiczbaKlientow = db.Klienci.Count();

                LiczbaZamowien = db.Zamowienia.Count();

                SumaZamowien = db.Zamowienia.Select(z => z.WartoscCalkowita).Sum();
            }
        }
    }
}