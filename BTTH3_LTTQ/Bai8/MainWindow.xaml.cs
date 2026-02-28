using System.Globalization;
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

namespace Bai8
{
    public class PlusOneConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value + 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class Thongtin
    {
        public string STK { get; set; } = "";
        public string Ten { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public double SoTien { get; set; }

    }
    public partial class MainWindow : Window
    {
        List<Thongtin> DanhSach = new List<Thongtin>();
        double sum = 0;
        public MainWindow()
        {
            InitializeComponent();
            Taikhoan.ItemsSource = DanhSach;
        }

        private void Them_Click(object sender, RoutedEventArgs e)
        {
            var index = DanhSach.FirstOrDefault(x => x.STK == SoTaiKhoan.Text);
            if (index == null)
            {
                try
                {
                    if (SoTaiKhoan is null || TenKH is null || DiaChiKH is null || SoTienKH is null)
                    {
                        throw new FormatException();
                    }
                    var a = new Thongtin
                    {
                        STK = SoTaiKhoan.Text,
                        Ten = TenKH.Text,
                        DiaChi = DiaChiKH.Text,
                        SoTien = double.Parse(SoTienKH.Text)
                    };
                    DanhSach.Add(a);
                    sum += a.SoTien;
                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                }
                catch (FormatException)
                {
                    MessageBox.Show("Hãy nhập đầy đủ thông tin");
                }

            }
            else
            {
                try
                {
                    if (SoTaiKhoan is null || TenKH is null || DiaChiKH is null || SoTienKH is null)
                    {
                        throw new FormatException();
                    }
                    sum -= index.SoTien;
                    index.Ten = TenKH.Text;
                    index.DiaChi = DiaChiKH.Text;
                    index.SoTien = double.Parse(SoTienKH.Text);
                    sum += index.SoTien;
                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }
                catch (FormatException)
                {
                    MessageBox.Show("Hãy nhập đầy đủ thông tin!");
                }
            }
            TongTien.Text = sum.ToString();
            Taikhoan.ItemsSource = null;
            Taikhoan.ItemsSource = DanhSach;
        }

        private void Xoa_Click(object sender, RoutedEventArgs e)
        {
            var index = DanhSach.FirstOrDefault(x => x.STK == SoTaiKhoan.Text);
            if (index != null)
            {
                MessageBoxResult x = MessageBox.Show("Bạn muốn xóa?","",MessageBoxButton.YesNo);
                if (x == MessageBoxResult.No) return;
                sum -= index.SoTien;
                DanhSach.Remove(index);
                MessageBox.Show("Xóa tài khoản thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa");
            }
            TongTien.Text = sum.ToString();
            Taikhoan.ItemsSource = null;
            Taikhoan.ItemsSource = DanhSach;
        }

        private void Thoat_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Taikhoan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var x = sender as ListView;
            if (x.SelectedItem is Thongtin thongtin)
            {
                SoTaiKhoan.Text = thongtin.STK;
                TenKH.Text = thongtin.Ten;
                DiaChiKH.Text = thongtin.DiaChi;
                SoTienKH.Text = thongtin.SoTien.ToString();
            }
        }
    }
}