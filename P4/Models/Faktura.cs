using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace P4.Models
{
    public class Faktura
    {
        [Key]
        [MaxLength(50)]
        public string FakturaNumer { get; set; }

        public int ZamowienieID { get; set; }
        public Zamowienie Zamowienie { get; set; }

        public DateTime DataWystawienia { get; set; }
        public DateTime TerminPlatnosci { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Kwota { get; set; }

        [MaxLength(50)]
        public string FormaPlatnosci { get; set; }

        public bool CzyZaplacona { get; set; }
    }
}