using System.Data;
using System.IO.Packaging;
using System.Reflection.Metadata;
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

namespace Bai6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string S1 = "";
        string S2 = "";
        string op = "";
        string prvop = "";
        string tmp = "";
        string storage = "0";
        public MainWindow()
        {
            InitializeComponent();
        }
        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            if (item == null) return;
            MessageBox.Show("Không có gì cả :3");
        }
        private void Nums_Click(object sender, RoutedEventArgs e)
        {
            if (op == "=") S1 = S2 = tmp = op = "";
            Button button = sender as Button;
            if (button == null) return;
            S2 += button.Content.ToString();
            monitor.Text = S2;
            crnum.Text = tmp;
        }

        private void Functions_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;
            
            
            
            
            //Clear
            if (button.Content.ToString() == "C")
            {
                S1 = S2 = op = "";
                crnum.Text = S1;
                tmp = "";
                monitor.Text = tmp;
            }
            else if (monitor.Text == "Math ERROR")
            {
                return;
            }
            else if (button.Content.ToString() == "CE")
            {
                S2 = "";
                monitor.Text = S2;
            }
            else if (button.Content.ToString() == "Backspace")
            {
                if (S2 == "") return;
                S2 = S2.Remove(S2.Length - 1, 1);
                monitor.Text = S2;
            }
            
            
            
            
            //Memory call
            else if (button.Content.ToString() == "MC")
            {
                storage = "0";
            }
            else if (button.Content.ToString() == "MR")
            {
                S2 = storage;
                monitor.Text = S2;
            }
            else if (button.Content.ToString() == "MS")
            {
                storage = monitor.Text;
            }
            else if (button.Content.ToString() == "M+")
            {
                storage = (double.Parse(storage) + double.Parse(monitor.Text)).ToString();
            }
            
            
            
            
            //operator
            else if (button.Content.ToString() == "+")
            {
                if (op == "=")
                {
                    tmp = S1 + " +";
                    op = "+";
                    S2 = "";
                }
                else if (op != "" && op != "=")
                {
                    if (S2 == "") return;
                    var result = new DataTable().Compute(S1 + op + S2, "");
                    S1 = result.ToString();
                    S2 = "";
                    op = "+";
                    tmp = S1 + " +";
                }
                else
                {
                    tmp = S2 + " +";
                    S1 = S2;
                    S2 = "";
                    op = "+";
                }
                crnum.Text = tmp;
                monitor.Text = S2;
            }
            else if (button.Content.ToString() == "-")
            {
                if (op == "=")
                {
                    tmp = S1 + " -";
                    op = "-";
                    S2 = "";
                }
                else if (op != "" && op != "=")
                {
                    if (S2 == "") return;
                    var result = new DataTable().Compute(S1 + op + S2, "");
                    S1 = result.ToString();
                    S2 = "";
                    op = "-";
                    tmp = S1 + " -";
                }
                else
                {
                    tmp = S2 + " -";
                    S1 = S2;
                    S2 = "";
                    op = "-";
                }
                crnum.Text = tmp;
                monitor.Text = S2;
            }
            else if (button.Content.ToString() == "*")
            {
                if (op == "=")
                {
                    tmp = S1 + " *";
                    op = "*";
                    S2 = "";
                }
                else if (op != "" && op != "=")
                {
                    if (S2 == "") return;
                    var result = new DataTable().Compute(S1 + op + S2, "");
                    S1 = result.ToString();
                    S2 = "";
                    op = "*";
                    tmp = S1 + " *";
                }
                else
                {
                    tmp = S2 + " *";
                    S1 = S2;
                    S2 = "";
                    op = "*";
                }
                crnum.Text = tmp;
                monitor.Text = S2;
            }
            else if (button.Content.ToString() == "/")
            {
                if (op == "=")
                {
                    tmp = S1 + " /";
                    op = "/";
                    S2 = "";
                }
                else if (op != "" && op != "=")
                {
                    if (S2 == "") return;
                    var result = new DataTable().Compute(S1 + op + S2, "");
                    S1 = result.ToString();
                    S2 = "";
                    op = "/";
                    tmp = S1 + " /";
                }
                else
                {
                    tmp = S2 + " /";
                    S1 = S2;
                    S2 = "";
                    op = "/";
                }
                crnum.Text = tmp;
                monitor.Text = S2;
            }
            else if (button.Content.ToString() == "=")
            {
                if (op == "=")
                {
                    if (prvop == "") return;
                    crnum.Text = S1 + " " + prvop + " " + S2;
                    cal(ref S1, S2, prvop);
                    tmp = S1 + " " + prvop;
                    monitor.Text = S1;
                    return;
                }
                crnum.Text = S1 + " " + op + " " + S2;
                if (op == "/" && double.Parse(S2) == 0)
                {
                    monitor.Text = "Math ERROR";
                    crnum.Text = "C or Nums to reset";
                    op = "=";
                    prvop = "";
                    return;
                }
                cal(ref S1, S2, op);
                prvop = op;
                op = "=";
                monitor.Text = S1;
            }
            
            
            
            
            //Chức năng khác
            else if (button.Content.ToString() == "+/-")
            {
                if (S2 == "") return;
                if (S2[0] == '-')
                {
                    S2 = S2.Substring(1);
                }
                else
                {
                    S2 = "-" + S2;
                }
                monitor.Text = S2;
            }
            else if (button.Content.ToString() == ".")
            {
                if (S2 == "") return;
                if (S2.Contains('.') == false)
                    S2 += ".";
                op = prvop;
                monitor.Text = S2;
            }
            else if (button.Content.ToString() == "sqrt")
            {
                if (S2 == "") return;
                if (op == "=")
                {
                    if (monitor.Text.Contains('√') == false)
                    {
                        monitor.Text = '√' + S1;
                        S1 = (Math.Sqrt(double.Parse(S1))).ToString();
                    }
                    else
                    {
                        S1 = monitor.Text.Substring(1);
                        monitor.Text = S1;
                    }
                    return;
                }
                if (monitor.Text.Contains('√') == false)
                {
                    monitor.Text = '√' + S2;
                    S2 = (Math.Sqrt(double.Parse(S2))).ToString();
                }
                else
                {
                    S2 = monitor.Text.Substring(1);
                    monitor.Text = S2;
                }
            }
            else if (button.Content.ToString() == "%")
            {
                if (S2 == "") return;
                if (op == "=")
                {
                    if (monitor.Text.Contains('%') == false)
                    {
                        monitor.Text = (double.Parse(monitor.Text) * 100).ToString() + "%";
                    }
                    else
                    {
                        monitor.Text = (double.Parse(monitor.Text.Remove(monitor.Text.Length - 1)) / 100).ToString();
                    }
                    return;
                }
                if (monitor.Text.Contains('%') == false)
                {
                    monitor.Text = S2 + "%";
                    S2 = (double.Parse(S2) / 100).ToString();
                }
                else
                {
                    S2 = (double.Parse(S2) * 100).ToString();
                    monitor.Text = S2;
                }
            }
            else if (button.Content.ToString() == "1/x")
            {
                if (S2 == "") return;
                if (op == "=")
                {
                    S1 = (1 / double.Parse(S1)).ToString();
                    monitor.Text = S1;
                    return;
                }
                S2 = (1 / double.Parse(S2)).ToString();
                monitor.Text = S2;
            }
        }
        public void cal(ref string S1, string S2, string op)
        {

            if (op == "+")
            {
                S1 = (double.Parse(S1 == "" ? "0" : S1) + double.Parse(S2 == "" ? "0" : S2)).ToString();
            }
            else if (op == "-")
            {
                S1 = (double.Parse(S1 == "" ? "0" : S1) - double.Parse(S2 == "" ? "0" : S2)).ToString();
            }
            else if (op == "*")
            {
                S1 = (double.Parse(S1 == "" ? "0" : S1) * double.Parse(S2 == "" ? "0" : S2)).ToString();
            }
            else if (op == "/")
            {
                S1 = (double.Parse(S1 == "" ? "0" : S1) / double.Parse(S2 == "" ? "0" : S2)).ToString();
            }
            else
            {
                S1 = S2;
            }
        }
    }
}