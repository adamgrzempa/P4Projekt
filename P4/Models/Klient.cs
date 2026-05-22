using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace P4.Models
{
    public class Klient
    {
        [Key]
        public int KlientID { get; set; }

        [MaxLength(20)]
        public string NIP_PESEL { get; set; }

        [MaxLength(100)]
        public string Nazwa { get; set; }

        [MaxLength(100)]
        public string Ulica { get; set; }

        [MaxLength(10)]
        public string Kod { get; set; }

        [MaxLength(50)]
        public string Miasto { get; set; }

        [MaxLength(50)]
        public string Kraj { get; set; }

        [MaxLength(20)]
        public string Telefon { get; set; }

        [MaxLength(100)]
        public string Email { get; set; }

        // Relacja: Jeden klient może mieć wiele zamówień
        public ICollection<Zamowienie> Zamowienia { get; set; } = new List<Zamowienie>();
    }
}