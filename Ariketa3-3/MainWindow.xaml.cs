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

namespace Ariketa3_3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        double total1 = 0;
        double total2 = 0;
        double kaEme = 0;
        double bidaia = 0;
        double total3 = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Sal(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void Limpia(object sender, RoutedEventArgs e)
        {
            gosaria.IsChecked = false;
            bazkaria.IsChecked = false;
            afaria.IsChecked = false;
            kaeme.Text = "0";
            bidaiak.Text = "0";
            orduak.Text = "0";

        }

        private void Gosari(object sender, RoutedEventArgs e)
        {
            if ((bool)gosaria.IsChecked)
            {
                total1 = total1 + 3;
            }
            else
            {
                total1 = total1 - 3;
            }
            Aldatu1();
        }
        private void Bazkari(object sender, RoutedEventArgs e)
        {
            if ((bool)bazkaria.IsChecked)
            {
                total1 = total1 + 9;
            }
            else
            {
                total1 = total1 - 9;
            }
            Aldatu1();
        }
        private void Afari(object sender, RoutedEventArgs e)
        {
            if ((bool)afaria.IsChecked)
            {
                total1 = total1 + 15.5;
            }
            else
            {
                total1 = total1 - 15.5;
            }
            Aldatu1();
        }

        private void Aldatu1()
        {
            textboxa1.Text = total1.ToString();
        }

        private void Km(object sender, TextChangedEventArgs e)
        {
            if (kaeme.Text == "")
            {
                kaeme.Text = "0";
            }
            kaEme = Double.Parse(kaeme.Text)*0.25;
            Aldatu2();
        }
        private void Bidai(object sender, TextChangedEventArgs e)
        {
            if (bidaiak.Text == "")
            {
                bidaiak.Text = "0";
            }
            bidaia = Double.Parse(bidaiak.Text)*18;
            Aldatu2();
        }
        private void Aldatu2()
        {
            total2 = kaEme + bidaia;
            textboxa2.Text = total2.ToString();
        }
        private void Ordu(object sender, TextChangedEventArgs e)
        {
            if (orduak.Text == "")
            {
                orduak.Text = "0";
            }
            total3 = Double.Parse(orduak.Text) * 42;
            textboxa3.Text = total3.ToString();


        }
        private void Totala(object sender, TextChangedEventArgs e)
        {
            double a = total1 + total2 + total3;
            Total.Text = a.ToString();
        }
        private void KeyDown1(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Enter)
            {
                switch (((CheckBox)sender).Name) {
                    case "gosaria":
                        bazkaria.Focus();
                        break;
                    case "bazkaria":
                        afaria.Focus();
                        break;
                    case "afaria":
                        kaeme.Focus();
                        break;
                }
                
            }

        }
        private void KeyDown2(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Enter)
            {
                switch (((TextBox)sender).Name)
                {
                    case "kaeme":
                        bidaiak.Focus();
                        break;
                    case "bidaiak":
                        orduak.Focus();
                        break;
                    case "orduak":
                        gosaria.Focus();
                        break;
                }

            }

        }
    }
}