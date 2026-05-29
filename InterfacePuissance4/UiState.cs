using System.Windows;
using System.Windows.Media;
using BackEndPuissance4;

namespace InterfacePuissance4
{
    public static class UiState
    {
        public static string ModeJeu { get; set; } = "JvsJ";
        public static int TailleTexte { get; set; } = 16;
        public static bool ContrasteEleve { get; set; } = false;
        public static string CouleurJoueur1 { get; set; } = "Rouge";
        public static string CouleurJoueur2 { get; set; } = "Jaune";
        public static string FormeJeton { get; set; } = "Cercle";
        public static string Theme { get; set; } = "Clair";
        public static bool RappelPausesActif { get; set; } = false;
        public static int DureePauseMinutes { get; set; } = 15;
        public static bool AfficherRegles { get; set; } = true;
        public static bool AfficherTutoriel { get; set; } = true;
        public static Configuration? ConfigurationPartie { get; set; }
        public static Partie? PartieCourante { get; set; }

        public static Brush Player1Color =>
            (Brush)Application.Current.FindResource("Player1Color");
        public static Brush Player2Color =>
            (Brush)Application.Current.FindResource("Player2Color");
    }
}