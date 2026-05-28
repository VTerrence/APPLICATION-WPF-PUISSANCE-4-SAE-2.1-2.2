using System.IO;
using System.Windows;

namespace InterfacePuissance4
{
    public partial class MenuPrincipal : Window
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            btnReprendrePartie.IsEnabled = File.Exists("slot1.json");
        }

        private void btnReprendrePartie_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("La reprise de partie sera branchée dans la prochaine étape.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnNouvellePartie_Click(object sender, RoutedEventArgs e)
        {
            var w = new SelectionMode();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }

        private void btnOptions_Click(object sender, RoutedEventArgs e)
        {
            var w = new Option1();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }

        private void btnQuitter_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}