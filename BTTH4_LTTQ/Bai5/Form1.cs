using System.ComponentModel;
using System.Windows.Forms;

namespace Bai5
{
    public partial class Form1 : Form
    {
        public class SinhVien
        {
            public string? MSSV { get; set; }
            public string? TenSV { get; set; }
            public string? Khoa { get; set; }
            public double DiemTB { get; set; }
        }
        BindingList<SinhVien> Danhsach = new BindingList<SinhVien>();
        public Form1()
        {
            InitializeComponent();
            danhsach.DataSource = Danhsach;
        }

        private void thêmMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.ShowDialog();
            if (form.isSaved == false) return;
            foreach (SinhVien x in Danhsach)
            {
                if (x.MSSV == form.MSSV)
                {
                    MessageBox.Show("Mã số sinh viên đã tồn tại !");
                    return;
                }
            }

            danhsach.DataSource = null;
            Danhsach.Add(new SinhVien
            {
                MSSV = form.MSSV,
                TenSV = form.TenSV,
                Khoa = form.Khoa,
                DiemTB = form.DiemTB
            });
            danhsach.DataSource = Danhsach;
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            if (search.Text == "")
            {
                danhsach.DataSource = Danhsach;
            }
            else
            {
                BindingList<SinhVien> newDanhsach = new BindingList<SinhVien>();
                foreach (var x in Danhsach)
                {
                    if (x.TenSV.ToLower().Contains(search.Text.ToLower()))
                    {
                        newDanhsach.Add(x);
                    }
                }
                danhsach.DataSource = newDanhsach;
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
