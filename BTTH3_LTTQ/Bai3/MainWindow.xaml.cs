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

namespace Bai3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string[] cl = new string[] { "Red", "Blue", "Black", "White", "Yellow", "Green", "Gray", "Pink" };
            Random rd = new Random();
            string color = cl[rd.Next(0,cl.Length)];
            BG.Background = (SolidColorBrush)(new BrushConverter().ConvertFromString(color) ?? "Black");
        }
    }
}