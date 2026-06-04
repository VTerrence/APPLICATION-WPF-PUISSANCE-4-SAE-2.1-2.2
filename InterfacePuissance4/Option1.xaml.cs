using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace InterfacePuissance4
{
    public partial class Option1 : Window
    {
        public Option1()
        {
            InitializeComponent();
            InitializeValues();
        }

        private void InitializeValues()
        {
            if (SliderTailleTexte != null) SliderTailleTexte.Value = UiState.TailleTexte;
            if (CheckContraste != null) CheckContraste.IsChecked = UiState.ContrasteEleve;
            UpdateTailleTexteDisplay();
            UpdateCouleurBorders();
            UpdateFormeBorders();
        }

        private void SliderTailleTexte_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UiState.TailleTexte = (int)e.NewValue;
            UpdateTailleTexteDisplay();
        }

        private void CheckContraste_Checked(object sender, RoutedEventArgs e)
        {
            UiState.ContrasteEleve = true;
        }

        private void CheckContraste_Unchecked(object sender, RoutedEventArgs e)
        {
            UiState.ContrasteEleve = false;
        }

        private void UpdateTailleTexteDisplay()
        {
            if (TxtTailleValue != null)
                TxtTailleValue.Text = $"{UiState.TailleTexte} pt";
        }

        private void CouleurJ1_Rouge_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetCouleurJ1("Rouge"); }
        private void CouleurJ1_Cyan_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetCouleurJ1("Cyan"); }
        private void CouleurJ1_Vert_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetCouleurJ1("Vert"); }
        private void CouleurJ1_Gris_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetCouleurJ1("Gris"); }

        private void SetCouleurJ1(string couleur)
        {
            UiState.CouleurJoueur1 = couleur;
            UpdateCouleurBorders();
            ApplyColorPreview(1);
        }

        private void CouleurJ2_Jaune_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetCouleurJ2("Jaune"); }
        private void CouleurJ2_Violet_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetCouleurJ2("Violet"); }
        private void CouleurJ2_Orange_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetCouleurJ2("Orange"); }
        private void CouleurJ2_Rose_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetCouleurJ2("Rose"); }

        private void SetCouleurJ2(string couleur)
        {
            UiState.CouleurJoueur2 = couleur;
            UpdateCouleurBorders();
            ApplyColorPreview(2);
        }

        private void FormeJeton_Cercle_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetFormeJeton("Cercle"); }
        private void FormeJeton_Losange_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetFormeJeton("Losange"); }
        private void FormeJeton_Carre_Click(object sender, System.Windows.Input.MouseButtonEventArgs e) { SetFormeJeton("Carre"); }

        private void SetFormeJeton(string forme)
        {
            UiState.FormeJeton = forme;
            UpdateFormeBorders();
        }

        private void UpdateCouleurBorders()
        {
            if (CouleurJ1_Rouge == null) return;

            var selectionBrush = Application.Current.Resources["SelectionBrush"] as Brush ?? Brushes.Blue;
            var thickness = new Thickness(2);
            var none = new Thickness(0);

            CouleurJ1_Rouge.BorderBrush  = Brushes.Transparent; CouleurJ1_Rouge.BorderThickness  = none;
            CouleurJ1_Cyan.BorderBrush   = Brushes.Transparent; CouleurJ1_Cyan.BorderThickness   = none;
            CouleurJ1_Vert.BorderBrush   = Brushes.Transparent; CouleurJ1_Vert.BorderThickness   = none;
            CouleurJ1_Gris.BorderBrush   = Brushes.Transparent; CouleurJ1_Gris.BorderThickness   = none;
            CouleurJ2_Jaune.BorderBrush  = Brushes.Transparent; CouleurJ2_Jaune.BorderThickness  = none;
            CouleurJ2_Violet.BorderBrush = Brushes.Transparent; CouleurJ2_Violet.BorderThickness = none;
            CouleurJ2_Orange.BorderBrush = Brushes.Transparent; CouleurJ2_Orange.BorderThickness = none;
            CouleurJ2_Rose.BorderBrush   = Brushes.Transparent; CouleurJ2_Rose.BorderThickness   = none;

            if (UiState.CouleurJoueur1 == "Rouge")  { CouleurJ1_Rouge.BorderBrush  = selectionBrush; CouleurJ1_Rouge.BorderThickness  = thickness; }
            else if (UiState.CouleurJoueur1 == "Cyan")  { CouleurJ1_Cyan.BorderBrush   = selectionBrush; CouleurJ1_Cyan.BorderThickness   = thickness; }
            else if (UiState.CouleurJoueur1 == "Vert")  { CouleurJ1_Vert.BorderBrush   = selectionBrush; CouleurJ1_Vert.BorderThickness   = thickness; }
            else if (UiState.CouleurJoueur1 == "Gris")  { CouleurJ1_Gris.BorderBrush   = selectionBrush; CouleurJ1_Gris.BorderThickness   = thickness; }

            if (UiState.CouleurJoueur2 == "Jaune")  { CouleurJ2_Jaune.BorderBrush  = selectionBrush; CouleurJ2_Jaune.BorderThickness  = thickness; }
            else if (UiState.CouleurJoueur2 == "Violet") { CouleurJ2_Violet.BorderBrush = selectionBrush; CouleurJ2_Violet.BorderThickness = thickness; }
            else if (UiState.CouleurJoueur2 == "Orange") { CouleurJ2_Orange.BorderBrush = selectionBrush; CouleurJ2_Orange.BorderThickness = thickness; }
            else if (UiState.CouleurJoueur2 == "Rose")   { CouleurJ2_Rose.BorderBrush   = selectionBrush; CouleurJ2_Rose.BorderThickness   = thickness; }
        }

        private void UpdateFormeBorders()
        {
            if (FormeJeton_Cercle == null) return;

            var selectionBrush = Application.Current.Resources["SelectionBrush"] as Brush ?? Brushes.Blue;
            var thickness = new Thickness(2);
            var none = new Thickness(0);

            FormeJeton_Cercle.BorderBrush  = Brushes.Transparent; FormeJeton_Cercle.BorderThickness  = none;
            FormeJeton_Losange.BorderBrush = Brushes.Transparent; FormeJeton_Losange.BorderThickness = none;
            FormeJeton_Carre.BorderBrush   = Brushes.Transparent; FormeJeton_Carre.BorderThickness   = none;

            if (UiState.FormeJeton == "Cercle")       { FormeJeton_Cercle.BorderBrush  = selectionBrush; FormeJeton_Cercle.BorderThickness  = thickness; }
            else if (UiState.FormeJeton == "Losange") { FormeJeton_Losange.BorderBrush = selectionBrush; FormeJeton_Losange.BorderThickness = thickness; }
            else if (UiState.FormeJeton == "Carre")   { FormeJeton_Carre.BorderBrush   = selectionBrush; FormeJeton_Carre.BorderThickness   = thickness; }
        }

        private void ApplyColorPreview(int playerNum)
        {
            // Récupérer la couleur et l'appliquer
            var color = UiState.GetColorForPlayer(playerNum);
            var brush = new SolidColorBrush(color);

            if (playerNum == 1)
                Application.Current.Resources["Player1Color"] = brush;
            else
                Application.Current.Resources["Player2Color"] = brush;
        }

        private void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            var w = new MenuPrincipal();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }

        private void BtnSuivant_Click(object sender, RoutedEventArgs e)
        {
            var w = new Option2();
            WindowHelper.OpenWindow(this, w, closeFrom: true);
        }
    }
}
