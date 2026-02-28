using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bai9
{
    public class Sinhvien
    {
        public string MSSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string ChuyenNganh { get; set; } = "";
        public string GioiTinh { get; set; } = "";
        public int SoMon { get; set; }
        public List<string>? MonDK { get; set; }
    }
    public partial class MainWindow : Window
    {
        List<string> DSCN = new List<string>() 
        { 
            "Hệ Thống Thông Tin", 
            "Công Nghệ Thông Tin", 
            "Khoa Học Máy Tính", 
            "Kỹ Thuật Phần Mềm",
            "Kỹ Thuật Máy Tính",
            "Truyền Thông và Mạng Máy Tính",
            "Thương Mại Điện Tử"
        };
        List<Sinhvien> DanhSach = new List<Sinhvien>();
        string CRGioiTinh = "";
        public MainWindow()
        {
            InitializeComponent();
            danhsach.ItemsSource = DanhSach;
            chuyennganh.ItemsSource = DSCN;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var index = DanhSach.FirstOrDefault(x => x.MSSV == masv.Text);
            if (index == null)
            {
                List<string> mon = new List<string>();
                foreach (var x in selected.Items)
                {
                    mon.Add(x.ToString() ?? "");
                }
                Sinhvien sv1 = new Sinhvien
                {
                    MSSV = masv.Text ?? "",
                    HoTen = hoten.Text,
                    ChuyenNganh = (string)chuyennganh.SelectedItem,
                    GioiTinh = CRGioiTinh,
                    SoMon = selected.Items.Count,
                    MonDK = mon
                };
                DanhSach.Add(sv1);
            }
            else
            {
                index.HoTen = hoten.Text;
                index.ChuyenNganh = (string)chuyennganh.SelectedItem;
                index.GioiTinh = CRGioiTinh;
                index.SoMon = selected.Items.Count;
                index.MonDK?.Clear();
                foreach (var x in selected.Items)
                {
                    index.MonDK?.Add(x.ToString() ?? "");
                }
            }
            danhsach.ItemsSource = null;
            danhsach.ItemsSource = DanhSach;
        }
        private void Xoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult ms = MessageBox.Show("Bạn có muốn xóa hay không?","",MessageBoxButton.YesNo);
            if (ms == MessageBoxResult.No) return;
            DanhSach.Remove(DanhSach.FirstOrDefault(x => x.MSSV == masv.Text));
            masv.Text = null;
            hoten.Text = null;
            chuyennganh.SelectedItem = null;
            nam.IsChecked = false;
            nu.IsChecked = false;
            selected.Items.Clear();
            danhsach.ItemsSource = null;
            danhsach.ItemsSource = DanhSach;
        }
        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            var obj = sender as RadioButton;
            CRGioiTinh = obj?.Content.ToString() ?? "";
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            foreach (var x in choices.SelectedItems)
            {
                if (selected.Items.Contains(((ListBoxItem)x).Content)) continue;
                selected.Items.Add(((ListBoxItem)x).Content);
            }
            choices.SelectedItem = null;
        }

        private void del_Click(object sender, RoutedEventArgs e)
        {
            List<int> index = new List<int>();
            foreach (var x in selected.SelectedItems)
            {
                index.Add(selected.Items.IndexOf(x));
            }
            index.Sort();
            index.Reverse();
            foreach (var x in index)
            {
                selected.Items.RemoveAt(x);
            }
            selected.SelectedItem = null;
        }

        private void danhsach_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var x = sender as ListView;
            if (x?.SelectedItem is Sinhvien sv)
            {
                masv.Text = sv.MSSV;
                hoten.Text = sv.HoTen;
                chuyennganh.SelectedItem = sv.ChuyenNganh;
                nam.IsChecked = false;
                nu.IsChecked = false;
                if (sv.GioiTinh == "Nam")
                    nam.IsChecked = true;
                if (sv.GioiTinh == "Nữ")
                    nu.IsChecked = true;
                selected.Items.Clear();
                foreach (string mon in sv.MonDK)
                {
                    selected.Items.Add(mon);
                }
            }
        }
    }
}