using System.Windows;

namespace InterfacePuissance4
{
    public static class WindowHelper
    {
        /// <summary>
        /// Ouvre la fenêtre "to" à la même position que "from" et ferme "from" si demandé.
        /// </summary>
        public static void OpenWindow(Window from, Window to, bool closeFrom = true)
        {
            if (from != null)
            {
                to.WindowStartupLocation = WindowStartupLocation.Manual;
                to.Left = from.Left;
                to.Top = from.Top;
                to.WindowState = from.WindowState;
            }

            to.Show();

            if (closeFrom && from != null)
                from.Close();
        }
    }
}