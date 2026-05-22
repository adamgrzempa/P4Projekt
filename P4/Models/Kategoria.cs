using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace P4.Models
{
    public class Kategoria
    {
        [Key]
        public int KategoriaID { get; set; }

        [MaxLength(50)]
        public string NazwaKategorii { get; set; }

        public ICollection<Produkt> Produkty { get; set; } = new List<Produkt>();
    }
}