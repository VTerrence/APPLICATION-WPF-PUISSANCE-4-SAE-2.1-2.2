using System.Windows;
using System.Windows.Media;
using BackEndPuissance4;

namespace InterfacePuissance4
{
    public static class UiState
    {
        private static string _modeJeu = "JvsJ";
        private static int _tailleTexte = 16;
        private static bool _contrasteEleve = false;
        private static string _couleurJoueur1 = "Rouge";
        private static string _couleurJoueur2 = "Jaune";
        private static string _formeJeton = "Cercle";
        private static string _theme = "Clair";
        private static string _themePrecedent = "Clair";
        private static bool _rappelPausesActif = false;
        private static int _dureePauseMinutes = 15;

        public static string ModeJeu 
        { 
            get => _modeJeu; 
            set => _modeJeu = value; 
        }

        public static int TailleTexte 
        { 
            get => _tailleTexte; 
            set 
            { 
                _tailleTexte = value;
                ApplyFontSize();
                RefreshAllWindowsUI();
            } 
        }

        public static bool ContrasteEleve 
        { 
            get => _contrasteEleve; 
            set 
            { 
                _contrasteEleve = value;
                if (value)
                {
                    _themePrecedent = _theme;
                    _theme = "ContrasteEleve";
                    ApplyHighContrast();
                }
                else
                {
                    _theme = _themePrecedent;
                    ApplyTheme();
                }
                RefreshAllWindowsUI();
            } 
        }

        public static string CouleurJoueur1 
        { 
            get => _couleurJoueur1; 
            set => _couleurJoueur1 = value; 
        }

        public static string CouleurJoueur2 
        { 
            get => _couleurJoueur2; 
            set => _couleurJoueur2 = value; 
        }

        public static string FormeJeton 
        { 
            get => _formeJeton; 
            set => _formeJeton = value; 
        }

        public static string Theme 
        { 
            get => _theme; 
            set 
            { 
                _theme = value;
                ApplyTheme();
                RefreshAllWindowsUI();
            } 
        }

        public static bool RappelPausesActif 
        { 
            get => _rappelPausesActif; 
            set => _rappelPausesActif = value; 
        }

        public static int DureePauseMinutes 
        { 
            get => _dureePauseMinutes; 
            set => _dureePauseMinutes = value; 
        }

        public static bool AfficherRegles { get; set; } = true;
        public static bool AfficherTutoriel { get; set; } = true;
        public static bool EstReprise { get; set; } = false;
        public static Configuration? ConfigurationPartie { get; set; }
        public static Partie? PartieCourante { get; set; }

        public static Brush Player1Color =>
            (Brush)Application.Current.FindResource("Player1Color");
        public static Brush Player2Color =>
            (Brush)Application.Current.FindResource("Player2Color");

        // ── Méthodes d'application des paramètres ────────────────────────
        private static void ApplyFontSize()
        {
            Application.Current.Resources["FontSizeBase"] = (double)_tailleTexte;
        }

        private static void ApplyHighContrast()
        {
            SetThemeResources(contrasteEleve: true);
        }

        private static void ApplyTheme()
        {
            SetThemeResources();
        }

        private static void SetThemeResources(bool contrasteEleve = false)
        {
            var ressources = Application.Current.Resources;

            if (contrasteEleve || _theme == "ContrasteEleve")
            {
                // Thème haute visibilité
                ressources["BackgroundColor"]      = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                ressources["SurfaceColor"]         = new SolidColorBrush(Color.FromRgb(30, 30, 30));
                ressources["TextPrimary"]          = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                ressources["TextSecondary"]        = new SolidColorBrush(Color.FromRgb(200, 200, 200));
                ressources["AccentColor"]          = new SolidColorBrush(Color.FromRgb(220, 200, 90));
                ressources["SelectionBrush"]       = new SolidColorBrush(Color.FromRgb(220, 200, 90));
                ressources["AccentSecondary"]      = new SolidColorBrush(Color.FromRgb(90, 80, 30));
                ressources["SelectionBorderBrush"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
            }
            else if (_theme == "Sombre")
            {
                // Thème sombre
                ressources["BackgroundColor"]      = new SolidColorBrush(Color.FromRgb(26, 26, 46));
                ressources["SurfaceColor"]         = new SolidColorBrush(Color.FromRgb(40, 40, 60));
                ressources["TextPrimary"]          = new SolidColorBrush(Color.FromRgb(230, 230, 240));
                ressources["TextSecondary"]        = new SolidColorBrush(Color.FromRgb(180, 180, 205)); // était 150/150/170 → contraste trop faible sur fond sombre
                ressources["AccentColor"]          = new SolidColorBrush(Color.FromRgb(100, 200, 255));
                ressources["SelectionBrush"]       = new SolidColorBrush(Color.FromRgb(150, 220, 255));
                ressources["AccentSecondary"]      = new SolidColorBrush(Color.FromRgb(60, 100, 140));
                ressources["SelectionBorderBrush"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
            }
            else if (_theme == "Retro")
            {
                // Thème rétro
                ressources["BackgroundColor"]      = new SolidColorBrush(Color.FromRgb(20, 20, 20));
                ressources["SurfaceColor"]         = new SolidColorBrush(Color.FromRgb(255, 215, 0));
                ressources["TextPrimary"]          = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                ressources["TextSecondary"]        = new SolidColorBrush(Color.FromRgb(200, 170, 60)); // était 50/50/50 → quasi invisible sur fond #141414
                ressources["AccentColor"]          = new SolidColorBrush(Color.FromRgb(255, 140, 0));
                ressources["SelectionBrush"]       = new SolidColorBrush(Color.FromRgb(255, 100, 0));
                ressources["AccentSecondary"]      = new SolidColorBrush(Color.FromRgb(200, 100, 0));
                ressources["SelectionBorderBrush"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
            }
            else // Clair (défaut)
            {
                ressources["BackgroundColor"]      = new SolidColorBrush(Color.FromRgb(245, 245, 250));
                ressources["SurfaceColor"]         = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                ressources["TextPrimary"]          = new SolidColorBrush(Color.FromRgb(26, 26, 46));
                ressources["TextSecondary"]        = new SolidColorBrush(Color.FromRgb(100, 100, 128));
                ressources["AccentColor"]          = new SolidColorBrush(Color.FromRgb(70, 130, 255));
                ressources["SelectionBrush"]       = new SolidColorBrush(Color.FromRgb(100, 150, 255));
                ressources["AccentSecondary"]      = new SolidColorBrush(Color.FromRgb(224, 232, 255));
                ressources["SelectionBorderBrush"] = new SolidColorBrush(Color.FromRgb(0, 0, 0));   // noir en mode clair
            }
        }

        // ── Récupérer les couleurs des joueurs ────────────────────────
        public static Color GetColorForPlayer(int numeroJoueur)
        {
            string nomCouleur = numeroJoueur == 1 ? CouleurJoueur1 : CouleurJoueur2;
            return nomCouleur switch
            {
                "Rouge" => Color.FromRgb(233, 69, 96),
                "Cyan" => Color.FromRgb(0, 188, 212),
                "Vert" => Color.FromRgb(76, 175, 80),
                "Gris" => Color.FromRgb(128, 128, 128),
                "Jaune" => Color.FromRgb(245, 166, 35),
                "Violet" => Color.FromRgb(156, 39, 176),
                "Orange" => Color.FromRgb(255, 152, 0),
                "Rose" => Color.FromRgb(233, 30, 99),
                _ => Color.FromRgb(100, 100, 100)
            };
        }

        // ── Initialiser les ressources au démarrage ────────────────────────
        public static void InitializeTheme()
        {
            SetThemeResources();
            ApplyFontSize();
        }

        // ── Rafraîchir tous les Windows pour appliquer les changements ────────────────────────
        public static void RefreshAllWindowsUI()
        {
            try
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window != null)
                    {
                        InvalidateVisualTree(window);
                    }
                }
            }
            catch { }
        }

        private static void InvalidateVisualTree(DependencyObject element)
        {
            if (element is FrameworkElement elementGraphique)
            {
                elementGraphique.InvalidateMeasure();
                elementGraphique.InvalidateArrange();
                elementGraphique.InvalidateVisual();
            }

            int nombreEnfants = VisualTreeHelper.GetChildrenCount(element);
            for (int i = 0; i < nombreEnfants; i++)
            {
                DependencyObject enfant = VisualTreeHelper.GetChild(element, i);
                InvalidateVisualTree(enfant);
            }
        }
    }
}