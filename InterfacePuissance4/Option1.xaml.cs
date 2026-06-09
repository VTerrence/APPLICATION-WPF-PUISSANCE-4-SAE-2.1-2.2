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

            // Couleur de contour adaptée au thème (noir en mode clair, blanc sinon)
            var brosseContour = Application.Current.Resources["SelectionBorderBrush"] as Brush ?? Brushes.White;
            var epaisseur = new Thickness(3);
            var aucune = new Thickness(0);

            CouleurJ1_Rouge.BorderBrush  = Brushes.Transparent; CouleurJ1_Rouge.BorderThickness  = aucune;
            CouleurJ1_Cyan.BorderBrush   = Brushes.Transparent; CouleurJ1_Cyan.BorderThickness   = aucune;
            CouleurJ1_Vert.BorderBrush   = Brushes.Transparent; CouleurJ1_Vert.BorderThickness   = aucune;
            CouleurJ1_Gris.BorderBrush   = Brushes.Transparent; CouleurJ1_Gris.BorderThickness   = aucune;
            CouleurJ2_Jaune.BorderBrush  = Brushes.Transparent; CouleurJ2_Jaune.BorderThickness  = aucune;
            CouleurJ2_Violet.BorderBrush = Brushes.Transparent; CouleurJ2_Violet.BorderThickness = aucune;
            CouleurJ2_Orange.BorderBrush = Brushes.Transparent; CouleurJ2_Orange.BorderThickness = aucune;
            CouleurJ2_Rose.BorderBrush   = Brushes.Transparent; CouleurJ2_Rose.BorderThickness   = aucune;

            if (UiState.CouleurJoueur1 == "Rouge")       { CouleurJ1_Rouge.BorderBrush  = brosseContour; CouleurJ1_Rouge.BorderThickness  = epaisseur; }
            else if (UiState.CouleurJoueur1 == "Cyan")   { CouleurJ1_Cyan.BorderBrush   = brosseContour; CouleurJ1_Cyan.BorderThickness   = epaisseur; }
            else if (UiState.CouleurJoueur1 == "Vert")   { CouleurJ1_Vert.BorderBrush   = brosseContour; CouleurJ1_Vert.BorderThickness   = epaisseur; }
            else if (UiState.CouleurJoueur1 == "Gris")   { CouleurJ1_Gris.BorderBrush   = brosseContour; CouleurJ1_Gris.BorderThickness   = epaisseur; }

            if (UiState.CouleurJoueur2 == "Jaune")       { CouleurJ2_Jaune.BorderBrush  = brosseContour; CouleurJ2_Jaune.BorderThickness  = epaisseur; }
            else if (UiState.CouleurJoueur2 == "Violet") { CouleurJ2_Violet.BorderBrush = brosseContour; CouleurJ2_Violet.BorderThickness = epaisseur; }
            else if (UiState.CouleurJoueur2 == "Orange") { CouleurJ2_Orange.BorderBrush = brosseContour; CouleurJ2_Orange.BorderThickness = epaisseur; }
            else if (UiState.CouleurJoueur2 == "Rose")   { CouleurJ2_Rose.BorderBrush   = brosseContour; CouleurJ2_Rose.BorderThickness   = epaisseur; }
        }

        private void UpdateFormeBorders()
        {
            if (FormeJeton_Cercle == null) return;

            // Couleur de contour adaptée au thème (noir en mode clair, blanc sinon)
            var brosseContour = Application.Current.Resources["SelectionBorderBrush"] as Brush ?? Brushes.White;
            var epaisseur = new Thickness(3);
            var aucune = new Thickness(0);

            FormeJeton_Cercle.BorderBrush  = Brushes.Transparent; FormeJeton_Cercle.BorderThickness  = aucune;
            FormeJeton_Losange.BorderBrush = Brushes.Transparent; FormeJeton_Losange.BorderThickness = aucune;
            FormeJeton_Carre.BorderBrush   = Brushes.Transparent; FormeJeton_Carre.BorderThickness   = aucune;

            if (UiState.FormeJeton == "Cercle")       { FormeJeton_Cercle.BorderBrush  = brosseContour; FormeJeton_Cercle.BorderThickness  = epaisseur; }
            else if (UiState.FormeJeton == "Losange") { FormeJeton_Losange.BorderBrush = brosseContour; FormeJeton_Losange.BorderThickness = epaisseur; }
            else if (UiState.FormeJeton == "Carre")   { FormeJeton_Carre.BorderBrush   = brosseContour; FormeJeton_Carre.BorderThickness   = epaisseur; }
        }

        private void ApplyColorPreview(int numeroJoueur)
        {
            // Récupérer la couleur et l'appliquer
            var couleur = UiState.GetColorForPlayer(numeroJoueur);
            var brosse = new SolidColorBrush(couleur);

            if (numeroJoueur == 1)
                Application.Current.Resources["Player1Color"] = brosse;
            else
                Application.Current.Resources["Player2Color"] = brosse;
        }

        private void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = new MenuPrincipal();
            WindowHelper.OpenWindow(this, fenetre, fermerSource: true);
        }

        private void BtnSuivant_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = new Option2();
            WindowHelper.OpenWindow(this, fenetre, fermerSource: true);
        }
    }
}
