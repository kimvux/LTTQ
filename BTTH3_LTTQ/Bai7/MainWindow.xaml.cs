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

namespace Bai7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        double sum = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button.Background == Brushes.Yellow)
            {
                MessageBox.Show("Đã có người sờ hữu chỗ này!!!");
                return;
            }
            if (int.Parse(button.Content.ToString()??"") >= 1 && int.Parse(button.Content.ToString() ?? "") <= 5)
            {
                if (button.Background == Brushes.Cyan)
                {
                    sum -= 5000;
                    button.Background = Brushes.LightGray;
                }
                else
                {
                    button.Background = Brushes.Cyan;
                    sum += 5000;
                }
            }
            else if (int.Parse(button.Content.ToString() ?? "") >= 6 && int.Parse(button.Content.ToString() ?? "") <= 10)
            {
                if (button.Background == Brushes.Cyan)
                {
                    sum -= 6500;
                    button.Background = Brushes.LightGray;
                }
                else
                {
                    button.Background = Brushes.Cyan;
                    sum += 6500;
                }
            }
            else
            {
                if (button.Background == Brushes.Cyan)
                {
                    sum -= 8000;
                    button.Background = Brushes.LightGray;
                }
                else
                {
                    button.Background = Brushes.Cyan;
                    sum += 8000;
                }
            }
        }

        private void Chon_Click(object sender, RoutedEventArgs e)
        {
            foreach(var obj in LogicalTreeHelper.GetChildren(selection))
            {
                if (obj is StackPanel stackpanel)
                {
                    foreach (var c in stackpanel.Children)
                    {
                        if (c is Button button)
                        {
                            if (button.Background == Brushes.Cyan)
                            {
                                button.Background = Brushes.Yellow;
                            }
                        }
                    }
                }
            }
            thanhtien.Text = sum.ToString();
            sum = 0;
        }

        private void HuyBo_Click(object sender, RoutedEventArgs e)
        {
            foreach (var obj in LogicalTreeHelper.GetChildren(selection))
            {
                if (obj is StackPanel stackpanel)
                {
                    foreach (var c in stackpanel.Children)
                    {
                        if (c is Button button)
                        {
                            if (button.Background == Brushes.Cyan)
                            {
                                button.Background = Brushes.LightGray;
                            }
                        }
                    }
                }
            }
            sum = 0;
            thanhtien.Text = sum.ToString();
        }
    }
}