using P4.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace P4.Models
{
    public class PozycjaZamowienia
    {
        public int ZamowienieID { get; set; }
        public Zamowienie Zamowienie { get; set; }

        public string SKUID { get; set; }

        [ForeignKey("SKUID")] 
        public Produkt Produkt { get; set; }

        public int Ilosc { get; set; }
        public decimal CenaJednostkowa { get; set; }
    }
}