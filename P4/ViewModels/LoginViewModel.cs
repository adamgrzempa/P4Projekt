using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using P4.Data;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace P4.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty] private string _login;

        public Action InicjujMainWindow { get; set; }
        public Action ZamknijOkno { get; set; }

        [RelayCommand]
        private void Zaloguj(object passwordBoxObj)
        {
            if (passwordBoxObj is not PasswordBox passwordBox) return;
            string password = passwordBox.Password;

            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Wprowadź login i hasło!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string hash = HashPassword(password);

            using var db = new AppDbContext();
            var uzytkownik = db.Uzytkownicy.FirstOrDefault(u => u.Login == Login && u.HasloHash == hash);

            if (uzytkownik != null)
            {
                InicjujMainWindow?.Invoke();
                ZamknijOkno?.Invoke();
            }
            else
            {
                MessageBox.Show("Niepoprawny login lub hasło.", "Błąd logowania", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}