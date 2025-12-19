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

namespace Ariketa3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int lehengoSelect = 3;
        public MainWindow()
        {
            InitializeComponent();
            int i = 1;
            while (i != 4)
            {
                comboboxa.Items.Add("Imagen "+i);
                i++;
            }
            comboboxa.SelectedIndex = 0;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (lehengoSelect)
            {
                case 0:
                    argazki1.Visibility = Visibility.Hidden;
                    break;
                case 1:
                    argazki2.Visibility = Visibility.Hidden;
                    break;
                case 2:
                    argazki3.Visibility = Visibility.Hidden;
                    break;
            }
            lehengoSelect = comboboxa.SelectedIndex;
            switch (comboboxa.SelectedIndex)
            {
                case 0:
                    argazki1.Visibility = Visibility.Visible;
                    break;
                case 1:
                    argazki2.Visibility = Visibility.Visible;
                    break;
                case 2:
                    argazki3.Visibility = Visibility.Visible;
                    break;
            }
            
        }

        private void BoxChecked1(object sender, RoutedEventArgs e)
        {
            if ((bool)lau.IsChecked)
            {
                argazki4.Visibility = Visibility.Visible;
            }
            else
            {
                argazki4.Visibility = Visibility.Hidden;
            }
        }
        private void BoxChecked2(object sender, RoutedEventArgs e)
        {
            if ((bool)bost.IsChecked)
            {
                argazki5.Visibility = Visibility.Visible;
            }
            else
            {
                argazki5.Visibility = Visibility.Hidden;
            }
        }
        private void BoxChecked3(object sender, RoutedEventArgs e)
        {
            if ((bool)sei.IsChecked)
            {
                argazki6.Visibility = Visibility.Visible;
            }
            else
            {
                argazki6.Visibility = Visibility.Hidden;
            }
        }

        private void Sal(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}