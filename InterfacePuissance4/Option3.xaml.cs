using System.Windows;

namespace InterfacePuissance4
{
    public partial class Option3 : Window
    {
        public Option3()
        {
            InitializeComponent();
        }

        private void BtnPrecedent_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = new Option2();
            WindowHelper.OpenWindow(this, fenetre, fermerSource: true);
        }

        private void BtnSauvegarderFermer_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = new MenuPrincipal();
            WindowHelper.OpenWindow(this, fenetre, fermerSource: true);
        }
    }
}
