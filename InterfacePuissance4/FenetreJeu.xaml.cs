using System.Windows;
using BackEndPuissance4;

namespace InterfacePuissance4
{
    public partial class FenetreJeu : Window
    {
        private readonly Partie? partieEnCours;

        public FenetreJeu()
        {
            InitializeComponent();
            partieEnCours = UiState.PartieCourante;
            if (partieEnCours == null)
            {
                MessageBox.Show("Aucune partie active.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private void BtnSauvegarderQuitter_Click(object sender, RoutedEventArgs e)
        {
            var w = new MenuPrincipal();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }

        private void BtnAbandonner_Click(object sender, RoutedEventArgs e)
        {
            var w = new FinPartie();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }
    }
}
