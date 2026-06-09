using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace InterfacePuissance4
{
    public partial class SelectionMode : Window
    {
        private int modeSelectionne = 0; // 0 = JvJ, 1 = JvIA

        public SelectionMode()
        {
            InitializeComponent();
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            var brosseSelection = TryFindResource("SelectionBrush") as Brush ?? Brushes.Blue;
            var brosseSecondaire = (Brush)FindResource("TextSecondary");

            if (modeSelectionne == 0)
            {
                BorderJvJ.BorderBrush  = brosseSelection;
                BorderJvJ.BorderThickness = new Thickness(3);
                BorderJvIA.BorderBrush = brosseSecondaire;
                BorderJvIA.BorderThickness = new Thickness(1);
            }
            else
            {
                BorderJvIA.BorderBrush = brosseSelection;
                BorderJvIA.BorderThickness = new Thickness(3);
                BorderJvJ.BorderBrush  = brosseSecondaire;
                BorderJvJ.BorderThickness = new Thickness(1);
            }
        }

        private void BorderJvJ_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            modeSelectionne = 0;
            UpdateSelection();
        }

        private void BorderJvIA_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            modeSelectionne = 1;
            UpdateSelection();
        }

        private void BtnSuivant_Click(object sender, RoutedEventArgs e)
        {
            UiState.ModeJeu = modeSelectionne == 0 ? "JvsJ" : "JvsIA";
            WindowHelper.OpenWindow(this, new ParametresPartie(), fermerSource: true);
        }

        private void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new MenuPrincipal(), fermerSource: true);
        }

        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            WindowHelper.OpenWindow(this, new MenuPrincipal(), fermerSource: true);
        }
    }
}
