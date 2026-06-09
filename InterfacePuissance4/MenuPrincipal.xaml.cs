using System.IO;
using System.Windows;
using BackEndPuissance4;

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
            WindowHelper.OpenWindow(this, new SelectionMode(), fermerSource: true);
        }

        private void BtnReprendre_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var gestionnaire = new GestionnaireSauvegarde();
                Partie partie = gestionnaire.Charger("slot1.json");

                UiState.ModeJeu             = partie.LePlateau.Config.TypeJoueur2 == TypeJoueur.IA ? "JvsIA" : "JvsJ";
                UiState.ConfigurationPartie = partie.LePlateau.Config;
                UiState.PartieCourante      = partie;
                UiState.EstReprise          = true;

                WindowHelper.OpenWindow(this, new FenetreJeu(), fermerSource: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Impossible de reprendre la partie : {ex.Message}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnOptions_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new Option1(), fermerSource: true);
        }

        private void BtnQuitter_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
