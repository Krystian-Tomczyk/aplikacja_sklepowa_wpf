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
using aplikacja_sklepowa.VIews;

namespace aplikacja_sklepowa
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

        private void EditMode_Click(object sender, RoutedEventArgs e)
        {
            new EditWindow().Show();
        }

        private void CashMode_Click(object sender, RoutedEventArgs e)
        {
            new CashWindow().Show();
        }
    }
}