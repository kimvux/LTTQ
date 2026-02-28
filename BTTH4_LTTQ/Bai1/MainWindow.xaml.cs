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

namespace Bai1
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
        public void mouse(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                string a = "Left click";
                box.Text = a + " [" + e.GetPosition(surface).X + "," + e.GetPosition(surface).Y + "]";
            }
            if (e.RightButton == MouseButtonState.Pressed)
            {
                string a = "Right click";
                box.Text = a + " [" + e.GetPosition(surface).X + "," + e.GetPosition(surface).Y + "]";
            }
            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                string a = "Middle click";
                box.Text = a + " [" + e.GetPosition(surface).X + "," + e.GetPosition(surface).Y + "]";
            }
        }
        public void keyboard(object sender, KeyEventArgs e)
        {
            box.Text = "Key: " + e.Key.ToString() + "\n Virtual Key: " + KeyInterop.VirtualKeyFromKey(e.Key);
        }
    }
}