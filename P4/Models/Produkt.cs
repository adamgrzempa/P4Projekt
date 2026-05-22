using P4.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace P4.Models
{
    public class Produkt
    {
        [Key]
        [MaxLength(50)]
        public string SKUID { get; set; }

        public int KategoriaID { get; set; }
        public Kategoria Kategoria { get; set; }

        [MaxLength(100)]
        public string Nazwa { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CenaEwidencyjna { get; set; }

        [Column(TypeName = "decimal(4,2)")]
        public decimal VAT { get; set; }

        public int StanMagazynowy { get; set; }
    }
}