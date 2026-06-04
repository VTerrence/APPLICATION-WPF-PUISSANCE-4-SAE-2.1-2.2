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
            var selectionBrush = TryFindResource("SelectionBrush") as Brush ?? Brushes.Blue;
            var textSecondary = (Brush)FindResource("TextSecondary");

            if (selectedMode == 0)
            {
                BorderJvJ.BorderBrush  = selectionBrush;
                BorderJvJ.BorderThickness = new Thickness(3);
                BorderJvIA.BorderBrush = textSecondary;
                BorderJvIA.BorderThickness = new Thickness(1);
            }
            else
            {
                BorderJvIA.BorderBrush = selectionBrush;
                BorderJvIA.BorderThickness = new Thickness(3);
                BorderJvJ.BorderBrush  = textSecondary;
                BorderJvJ.BorderThickness = new Thickness(1);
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
