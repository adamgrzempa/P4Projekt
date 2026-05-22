using P4.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace P4.Models
{
    public class Zamowienie
    {
        [Key]
        public int ZamowienieID { get; set; }

        public int KlientID { get; set; }
        public Klient Klient { get; set; }

        public int PracownikID { get; set; }
        public Pracownik Pracownik { get; set; }

        public DateTime DataZlozenia { get; set; }
        public DateTime? DataRealizacji { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal WartoscCalkowita { get; set; }

        public ICollection<PozycjaZamowienia> Pozycje { get; set; } = new List<PozycjaZamowienia>();
    }
}