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
            if (sender is not Border border || ThemeClair == null) return;

            if (border == ThemeClair)
            {
                UiState.Theme = "Clair";
            }
            else if (border == ThemeSombre)
            {
                UiState.Theme = "Sombre";
            }
            else if (border == ThemeRetro)
            {
                UiState.Theme = "Retro";
            }
            else if (border == ThemeContraste)
            {
                UiState.Theme = "ContrasteEleve";
            }

            UpdateThemeBorders();
        }

        private void UpdateThemeBorders()
        {
            if (ThemeClair == null) return;

            var selectionBrush = Application.Current.Resources["SelectionBrush"] as System.Windows.Media.Brush 
                ?? System.Windows.Media.Brushes.Blue;
            var secondaryBrush = Application.Current.Resources["TextSecondary"] as System.Windows.Media.Brush 
                ?? System.Windows.Media.Brushes.Gray;

            ThemeClair.BorderBrush = UiState.Theme == "Clair" ? selectionBrush : secondaryBrush;
            ThemeSombre.BorderBrush = UiState.Theme == "Sombre" ? selectionBrush : secondaryBrush;
            ThemeRetro.BorderBrush = UiState.Theme == "Retro" ? selectionBrush : secondaryBrush;
            ThemeContraste.BorderBrush = UiState.Theme == "ContrasteEleve" ? selectionBrush : secondaryBrush;
        }

        private void BtnPrecedent_Click(object sender, RoutedEventArgs e)
        {
            var w = new Option1();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }

        private void BtnSuivant_Click(object sender, RoutedEventArgs e)
        {
            var w = new Option3();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }
    }
}
