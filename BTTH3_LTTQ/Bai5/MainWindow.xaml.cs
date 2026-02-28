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

namespace Bai5
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double n1 = double.Parse(num1.Text);
                double n2 = double.Parse(num2.Text);
                double res = n1 + n2;
                ans.Text = res.ToString();
            }
            catch (FormatException)
            {
                ans.Text = "Error";
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                double n1 = double.Parse(num1.Text);
                double n2 = double.Parse(num2.Text);
                double res = n1 - n2;
                ans.Text = res.ToString();
            }
            catch (FormatException)
            {
                ans.Text = "Error";
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                double n1 = double.Parse(num1.Text);
                double n2 = double.Parse(num2.Text);
                double res = n1 * n2;
                ans.Text = res.ToString();
            }
            catch (FormatException)
            {
                ans.Text = "Error";
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            try
            {
                double n1 = double.Parse(num1.Text);
                double n2 = double.Parse(num2.Text);
                double res = n1 / n2;
                ans.Text = res.ToString();
            }
            catch (FormatException)
            {
                ans.Text = "Error";
            }
        }
    }
}