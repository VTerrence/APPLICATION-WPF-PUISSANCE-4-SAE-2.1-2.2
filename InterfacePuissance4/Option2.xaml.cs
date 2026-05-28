using System.Windows;

namespace InterfacePuissance4
{
    public partial class Option2 : Window
    {
        public Option2()
        {
            InitializeComponent();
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
