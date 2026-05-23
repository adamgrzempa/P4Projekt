using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using P4.Data;
using P4.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace P4.ViewModels
{
    public partial class ProduktyViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Produkt> _listaProduktow = new();

        public ProduktyViewModel()
        {
            LadujProdukty();
        }

        private void LadujProdukty()
        {
            using var db = new AppDbContext();

            var produktyZBazy = db.Produkty
                .Include(p => p.Kategoria)
                .OrderBy(p => p.Nazwa)
                .ToList();

            ListaProduktow = new ObservableCollection<Produkt>(produktyZBazy);
        }
    }
}