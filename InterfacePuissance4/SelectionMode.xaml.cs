using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace InterfacePuissance4
{
    public partial class SelectionMode : Window
    {
        private int selectedMode = 0; // 0 = JvJ, 1 = JvIA

        public SelectionMode()
        {
            InitializeComponent();
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            var accent  = (Brush)FindResource("AccentColor");
            var surface = (Brush)FindResource("SurfaceColor");
            var accentSec = (Brush)FindResource("AccentSecondary");

            if (selectedMode == 0)
            {
                BorderJvJ.BorderBrush  = accent;
                BorderJvJ.Background   = accentSec;
                BorderJvIA.BorderBrush = Brushes.Transparent;
                BorderJvIA.Background  = surface;
            }
            else
            {
                BorderJvIA.BorderBrush = accent;
                BorderJvIA.Background  = accentSec;
                BorderJvJ.BorderBrush  = Brushes.Transparent;
                BorderJvJ.Background   = surface;
            }
        }

        private void BorderJvJ_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            selectedMode = 0;
            UpdateSelection();
        }

        private void BorderJvIA_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            selectedMode = 1;
            UpdateSelection();
        }

        private void BtnSuivant_Click(object sender, RoutedEventArgs e)
        {
            UiState.ModeJeu = selectedMode == 0 ? "JvsJ" : "JvsIA";
            WindowHelper.OpenWindow(this, new ParametresPartie(), closeFrom: true);
        }

        private void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new MenuPrincipal(), closeFrom: true);
        }

        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new MenuPrincipal(), closeFrom: true);
        }
    }
}
