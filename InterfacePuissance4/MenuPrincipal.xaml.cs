using System.IO;
using System.Windows;

namespace InterfacePuissance4
{
    public partial class MenuPrincipal : Window
    {
        public MenuPrincipal()
        {
            InitializeComponent();

            // Initialiser le thème et les styles au démarrage
            UiState.InitializeTheme();

            if (!File.Exists("slot1.json"))
            {
                BtnReprendre.IsEnabled = false;
                BtnReprendre.Opacity   = 0.4;
            }
        }

        private void BtnNouvellePartie_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new SelectionMode(), closeFrom: true);
        }

        private void BtnReprendre_Click(object sender, RoutedEventArgs e)
        {
            // TODO : charger slot1.json via GestionnaireSauvegarde et ouvrir FenetreJeu
        }

        private void BtnOptions_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new Option1(), closeFrom: true);
        }

        private void BtnQuitter_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
