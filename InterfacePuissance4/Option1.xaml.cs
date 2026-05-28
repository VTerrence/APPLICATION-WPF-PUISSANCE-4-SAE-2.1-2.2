using System.Windows;

namespace InterfacePuissance4
{
    public partial class Option1 : Window
    {
        public Option1()
        {
            InitializeComponent();
        }

        private void BtnRetour_Click(object sender, RoutedEventArgs e)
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
