using System.Windows;

namespace InterfacePuissance4
{
    public static class WindowHelper
    {
        /// <summary>
        /// Ouvre la fenêtre "fenetreCible" à la même position que "fenetreSource" et ferme "fenetreSource" si demandé.
        /// </summary>
        public static void OpenWindow(Window fenetreSource, Window fenetreCible, bool fermerSource = true)
        {
            if (fenetreSource != null)
            {
                fenetreCible.WindowStartupLocation = WindowStartupLocation.Manual;
                fenetreCible.Left = fenetreSource.Left;
                fenetreCible.Top = fenetreSource.Top;
                fenetreCible.WindowState = fenetreSource.WindowState;
            }

            fenetreCible.Show();

            if (fermerSource && fenetreSource != null)
                fenetreSource.Close();
        }
    }
}