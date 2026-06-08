using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BackEndPuissance4;

namespace InterfacePuissance4
{
    public partial class ParametresPartie : Window
    {
        private string difficulteSelectee = "Normal";

        public ParametresPartie()
        {
            InitializeComponent();

            PanelDifficulte.Visibility = UiState.ModeJeu == "JvsIA"
                ? Visibility.Visible
                : Visibility.Collapsed;

            LblColonnes.Text = ((int)SliderColonnes.Value).ToString();
            LblLignes.Text   = ((int)SliderLignes.Value).ToString();
            LblAligner.Text  = ((int)SliderAligner.Value).ToString();
            int temps = (int)SliderTemps.Value;
            LblTemps.Text    = temps == 0 ? "∞" : temps + "s";

            UpdateDifficulte(BtnNormal);
        }

        private void UpdateDifficulte(object sender)
        {
            var surface = (Brush)FindResource("SurfaceColor");
            var brosseSelection = TryFindResource("SelectionBrush") as Brush
                              ?? TryFindResource("AccentColor") as Brush
                              ?? Brushes.Blue;

            BtnFacile.Background    = surface;
            BtnNormal.Background    = surface;
            BtnDifficile.Background = surface;
            BtnExpert.Background    = surface;

            var bouton = (Button)sender;
            bouton.Background     = brosseSelection;
            difficulteSelectee = (string)bouton.Content;
        }

        private void BtnDifficulte_Click(object sender, RoutedEventArgs e)
        {
            UpdateDifficulte(sender);
        }

        private void SliderColonnes_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblColonnes != null)
                LblColonnes.Text = ((int)e.NewValue).ToString();
        }

        private void SliderLignes_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblLignes != null)
                LblLignes.Text = ((int)e.NewValue).ToString();
        }

        private void SliderAligner_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblAligner != null)
                LblAligner.Text = ((int)e.NewValue).ToString();
        }

        private void SliderTemps_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblTemps == null)
                return;
            int valeur = (int)e.NewValue;
            LblTemps.Text = valeur == 0 ? "∞" : valeur + "s";
        }

        private void BtnJouer_Click(object sender, RoutedEventArgs e)
        {
            int nbColonnes = (int)SliderColonnes.Value;
            int nbLignes   = (int)SliderLignes.Value;
            int nbAligner  = (int)SliderAligner.Value;
            int temps      = (int)SliderTemps.Value;

            bool chronoActif = temps > 0;
            int tempsValide  = chronoActif ? temps : 1;

            int difficulte = difficulteSelectee switch
            {
                "Facile"    => 1,
                "Normal"    => 2,
                "Difficile" => 3,
                "Expert"    => 4,
                _           => 2
            };

            Configuration config = new(nbLignes, nbColonnes, nbAligner, tempsValide, chronoActif, difficulte)
            {
                TypeJoueur1 = TypeJoueur.Humain,
                TypeJoueur2 = UiState.ModeJeu == "JvsIA" ? TypeJoueur.IA : TypeJoueur.Humain
            };

            if (!config.ValiderParametres())
            {
                MessageBox.Show("Paramètres incohérents.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Partie partie = new(config);
            partie.LancerSession();

            UiState.ConfigurationPartie = config;
            UiState.PartieCourante      = partie;

            WindowHelper.OpenWindow(this, new FenetreJeu(), fermerSource: true);
        }


        private void BtnPrecedent_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new SelectionMode(), fermerSource: true);
        }

        private void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new MenuPrincipal(), fermerSource: true);
        }
    }
}
