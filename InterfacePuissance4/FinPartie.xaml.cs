using System.Windows;

namespace InterfacePuissance4
{
    public partial class FinPartie : Window
    {
        public FinPartie()
        {
            InitializeComponent();
        }

        private void BtnRejouer_Click(object sender, RoutedEventArgs e)
        {
            var w = new ParametresPartie();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }

        private void BtnQuitter_Click(object sender, RoutedEventArgs e)
        {
            var w = new MenuPrincipal();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }
    }
}
