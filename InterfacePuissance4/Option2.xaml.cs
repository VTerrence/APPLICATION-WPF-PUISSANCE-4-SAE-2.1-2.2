using System.Windows;
using System.Windows.Controls;

namespace InterfacePuissance4
{
    public partial class Option2 : Window
    {
        public Option2()
        {
            InitializeComponent();
            InitializeValues();
        }

        private void InitializeValues()
        {
            if (CheckRappelPauses != null)
            {
                CheckRappelPauses.IsChecked = UiState.RappelPausesActif;
            }
            if (SliderDureePause != null)
            {
                SliderDureePause.Value = UiState.DureePauseMinutes;
            }
            if (PanelDureePause != null)
            {
                PanelDureePause.Visibility = UiState.RappelPausesActif ? Visibility.Visible : Visibility.Collapsed;
            }
            UpdateDureeDisplay();
            UpdateThemeBorders();
        }

        private void CheckRappelPauses_Changed(object sender, RoutedEventArgs e)
        {
            UiState.RappelPausesActif = CheckRappelPauses?.IsChecked ?? false;
            if (PanelDureePause != null)
            {
                PanelDureePause.Visibility = UiState.RappelPausesActif ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void SliderDureePause_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UiState.DureePauseMinutes = (int)e.NewValue;
            UpdateDureeDisplay();
        }

        private void UpdateDureeDisplay()
        {
            if (TxtDureeValue != null)
            {
                TxtDureeValue.Text = $"{UiState.DureePauseMinutes} min";
            }
        }

        private void Theme_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is not Border bordure || ThemeClair == null) return;

            if (bordure == ThemeClair)
            {
                UiState.Theme = "Clair";
            }
            else if (bordure == ThemeSombre)
            {
                UiState.Theme = "Sombre";
            }
            else if (bordure == ThemeRetro)
            {
                UiState.Theme = "Retro";
            }
            else if (bordure == ThemeContraste)
            {
                UiState.Theme = "ContrasteEleve";
            }

            UpdateThemeBorders();
        }

        private void UpdateThemeBorders()
        {
            if (ThemeClair == null) return;

            var brosseSelection = Application.Current.Resources["SelectionBrush"] as System.Windows.Media.Brush 
                ?? System.Windows.Media.Brushes.Blue;
            var brosseSecondaire = Application.Current.Resources["TextSecondary"] as System.Windows.Media.Brush 
                ?? System.Windows.Media.Brushes.Gray;

            ThemeClair.BorderBrush = UiState.Theme == "Clair" ? brosseSelection : brosseSecondaire;
            ThemeSombre.BorderBrush = UiState.Theme == "Sombre" ? brosseSelection : brosseSecondaire;
            ThemeRetro.BorderBrush = UiState.Theme == "Retro" ? brosseSelection : brosseSecondaire;
            ThemeContraste.BorderBrush = UiState.Theme == "ContrasteEleve" ? brosseSelection : brosseSecondaire;
        }

        private void BtnPrecedent_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = new Option1();
            WindowHelper.OpenWindow(this, fenetre, fermerSource: true);
        }

        private void BtnSuivant_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = new Option3();
            WindowHelper.OpenWindow(this, fenetre, fermerSource: true);
        }
    }
}
