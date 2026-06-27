using P4.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace P4.Views
{
    /// <summary>
    /// Interaction logic for DodajKlientaWindow.xaml
    /// </summary>
    public partial class DodajKlientaWindow : Window
    {
        public DodajKlientaWindow()
        {
            InitializeComponent();
            var vm = new DodajKlientaViewModel();
            vm.ZamknijOkno = this.Close;
            DataContext = vm;
        }
    }
}
