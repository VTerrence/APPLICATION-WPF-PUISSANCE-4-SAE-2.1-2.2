using System.Windows;

namespace InterfacePuissance4
{
    public partial class SelectionMode : Window
    {
        public SelectionMode()
        {
            InitializeComponent();
            UiState.ModeJeu = "JvsJ";
        }

        private void BtnJvsJ_Click(object sender, RoutedEventArgs e)
        {
            UiState.ModeJeu = "JvsJ";
        }

        private void BtnJvsIA_Click(object sender, RoutedEventArgs e)
        {
            UiState.ModeJeu = "JvsIA";
        }

        private void BtnSuivant_Click(object sender, RoutedEventArgs e)
        {
            var w = new ParametresPartie();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }

        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            var w = new MenuPrincipal();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }
    }
}
