using System.Windows;
using MiniLan.ViewModels;

namespace MiniLan
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Initialisation du ViewModel ici
            DataContext = new MainViewModel();
        }
    }
}
