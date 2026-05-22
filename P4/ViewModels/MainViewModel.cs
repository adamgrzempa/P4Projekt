using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input; 

namespace P4.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _tytulOkna = "System Obsługi Zamówień - Dashboard";

        [ObservableProperty]
        private ObservableObject _aktualnyWidok;

        public MainViewModel()
        {
            AktualnyWidok = new DashboardViewModel();
        }

        [RelayCommand]
        private void OtworzDashboard()
        {
            AktualnyWidok = new DashboardViewModel();
            TytulOkna = "System Obsługi Zamówień - Dashboard";
        }

        [RelayCommand]
        private void OtworzZamowienia()
        {
            AktualnyWidok = new ZamowieniaViewModel();
            TytulOkna = "System Obsługi Zamówień - Zamówienia";
        }
    }
}