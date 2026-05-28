using System.Windows;
using BackEndPuissance4;

namespace InterfacePuissance4
{
    public partial class ParametresPartie : Window
    {
        public ParametresPartie()
        {
            InitializeComponent();
        }

        private void BtnJouer_Click(object sender, RoutedEventArgs e)
        {
            int tempsTour = 0;
            bool chronoActif = tempsTour > 0;
            int difficulte = UiState.ModeJeu == "JvsIA" ? 2 : 1;
            int tempsValide = chronoActif ? tempsTour : 1;

            Configuration config = new(7, 6, 4, tempsValide, chronoActif, difficulte)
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
            UiState.PartieCourante = partie;
            var w = new FenetreJeu();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }

        private void BtnPrecedent_Click(object sender, RoutedEventArgs e)
        {
            new SelectionMode().Show();
            Close();
        }
    }
}
