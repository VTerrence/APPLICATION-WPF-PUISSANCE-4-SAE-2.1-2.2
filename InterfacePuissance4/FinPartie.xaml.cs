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
            var fenetre = new ParametresPartie();
            WindowHelper.OpenWindow(this, fenetre, fermerSource: true);
        }

        private void BtnQuitter_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = new MenuPrincipal();
            WindowHelper.OpenWindow(this, fenetre, fermerSource: true);
        }
    }
}
