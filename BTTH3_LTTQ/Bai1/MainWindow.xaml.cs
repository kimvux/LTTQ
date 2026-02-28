using Microsoft.Win32;
using System.ComponentModel;
using System.Diagnostics;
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
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Initialized += (_, __) => Log("Initialized");
            this.Loaded += (_, __) => Log("Loaded");
            this.ContentRendered += (_, __) => Log("ContentRendered");
            this.Activated += (_, __) => Log("Activated");
            this.Deactivated += (_, __) => Log("Deactivated");
            this.Closing += (_, __) => Log("Closing");
            this.Closed += (_, __) => Log("Closed");
        }
        void Log(string msg)
        {
            LogBox.Items.Add($"{DateTime.Now:HH:mm:ss}: {msg}");
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("hi");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}