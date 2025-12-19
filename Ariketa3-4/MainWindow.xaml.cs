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

namespace Ariketa3_4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Archivo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (archivo.SelectedIndex) {
                case 1:
                    this.Close();
                    break;
            }
                archivo.SelectedIndex = 0;
        }
        private void Editar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (editar.SelectedIndex)
            {
                case 1:
                    Clipboard.SetText(textukaxa.SelectedText);
                    textukaxa.SelectedText = "";
                    break;
                case 2:
                    Clipboard.SetText(textukaxa.SelectedText);
                    break;
                case 3:
                    textukaxa.Text = textukaxa.Text.Insert(textukaxa.SelectionStart,Clipboard.GetText());
                    break;
                case 4:
                    textukaxa.SelectedText = "";
                    break;
            }
            editar.SelectedIndex = 0;
        }
        private void Fuente_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (fuente.SelectedIndex)
            {
                case 1:
                    textukaxa.FontFamily = new FontFamily("Arial");
                    break;
                case 2:
                    textukaxa.FontFamily = new FontFamily("Courier");
                    break;
                case 3:
                    textukaxa.FontFamily = new FontFamily("Impact");
                    break;
                case 4:
                    textukaxa.FontFamily = new FontFamily("Symbol");
                    break;
            }
        fuente.SelectedIndex = 0;
        }
    }
}