using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ariketa3_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window
    {
        string name;
        string surname;
        string surname2;
        string deni;
        Window wdn;
        public MainWindow()
        {
            
            InitializeComponent();
        }

        private void Acepta(object sender, RoutedEventArgs e)
        {
            name = nombrea.Text;
            surname = apellidoa1.Text;
            surname2 = apellidoa2.Text;
            deni = dnia.Text;
        }
        private void Carga(object sender, RoutedEventArgs e)
        {
            wdn = new SecondWindow(name,surname,surname2,deni);
            wdn.Show();
        }
        private void Sal(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

}