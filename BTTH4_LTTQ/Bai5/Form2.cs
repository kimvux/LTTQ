using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5
{
    public partial class Form2 : Form
    {
        public string MSSV = "";
        public string TenSV = "";
        public string Khoa = "";
        public double DiemTB = 0;
        public bool isSaved = false;
        public Form2()
        {
            InitializeComponent();
            khoa.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (mssv.Text == "")
            {
                MessageBox.Show("Hãy nhập mã số sinh viên");
                return;
            }
            MSSV = mssv.Text;
            TenSV = ten.Text;
            Khoa = khoa.SelectedItem?.ToString() ?? "";
            try
            {
                DiemTB = double.Parse(diemtb.Text);
                if (DiemTB < 0 || DiemTB > 10) throw new FormatException();
            }
            catch (FormatException)
            {
                MessageBox.Show("Hãy nhập đúng định dạng điểm TB !");
                diemtb.Text = "";
                return;
            }
            isSaved = true;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
