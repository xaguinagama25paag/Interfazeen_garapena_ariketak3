using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Ariketa3_2
{
    /// <summary>
    /// Interaction logic for SecondWindow.xaml
    /// </summary>
    public partial class SecondWindow : Window
    {
        public SecondWindow(String uno, String dos, String tres, String cuatro)
        {
            InitializeComponent();
            texto1.Text = uno;
            texto2.Text = dos;
            texto3.Text = tres;
            texto4.Text = cuatro;
        }
    }
}
