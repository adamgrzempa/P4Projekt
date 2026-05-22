using P4.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace P4.Models
{
    public class PozycjaZamowienia
    {
        public int ZamowienieID { get; set; }
        public Zamowienie Zamowienie { get; set; }

        [MaxLength(50)]
        public string SKUID { get; set; }
        public Produkt Produkt { get; set; }

        public int IloscSprzedana { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CenaSprzedazy { get; set; }
    }
}