using System;
using System.Collections.Generic;
using System.Text;

namespace P4.Models
{
    public class Uzytkownik
    {
        public int UzytkownikID { get; set; }
        public string Login { get; set; }
        public string HasloHash { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
    }
}
