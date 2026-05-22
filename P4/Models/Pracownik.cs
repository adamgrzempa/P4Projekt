using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace P4.Models
{
    public class Pracownik
    {
        [Key]
        public int PracownikID { get; set; }

        [MaxLength(50)]
        public string Imie { get; set; }

        [MaxLength(50)]
        public string Nazwisko { get; set; }

        public DateTime DataZatrudnienia { get; set; }

        [MaxLength(20)]
        public string Telefon { get; set; }

        [MaxLength(20)]
        public string Status { get; set; }

        [MaxLength(50)]
        public string Stanowisko { get; set; }

        public ICollection<Zamowienie> Zamowienia { get; set; } = new List<Zamowienie>();
    }
}