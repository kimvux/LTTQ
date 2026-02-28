namespace Bai6
{
    public partial class Form1 : Form
    {
        int total;
        int current;
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var open = new FolderBrowserDialog();
            if (open.ShowDialog() == DialogResult.OK)
            {
                nguon.Text = open.SelectedPath;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var open = new FolderBrowserDialog();
            if (open.ShowDialog() == DialogResult.OK)
            {
                dich.Text = open.SelectedPath;
            }
        }
        int CountTotalFile(string source)
        {
            int sum = Directory.GetFiles(source).Length;
            foreach (var x in Directory.GetDirectories(source))
            {
                sum += CountTotalFile(x);
            }
            return sum;
        }
        private async Task CopyDirectory(string source, string dest)
        {
            Directory.CreateDirectory(dest);
            foreach (var x in Directory.GetFiles(source))
            {
                string filename = Path.GetFileName(x);
                string destfile = Path.Combine(dest, filename);
                File.Copy(x, destfile, true);
                current++;
                
                showCRcopy(x);
                toolTip1.SetToolTip(progressBar1, "Đang sao chép: " + filename);

                int percent = (int)((double)current / (double)total * 100);
                showCRprogress(percent);
                if (Directory.GetFiles(source).Length > 120) //giả sử folder con nó nhiều quá :3
                    await Task.Delay(0);
                else
                    await Task.Delay(1);
            }
            foreach (var x in Directory.GetDirectories(source))
            {
                string dirName = Path.GetFileName(x);
                string subDest = Path.Combine(dest, dirName);
                showCRcopy(x);
                await CopyDirectory(x, subDest);
            }
        }
        void showCRcopy(string x)
        {
            copying.Invoke(new Action(() =>
            {
                copying.Text = x;
            }));
        }
        void showCRprogress(int percent)
        {
            progressBar1.Invoke(new Action(() =>
            {
                progressBar1.Value = percent;
            }));
        }
        private async void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn chắc chứ", "", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                DialogResult anotherresult = MessageBox.Show("Chắc nha", "", MessageBoxButtons.YesNo);
                if (anotherresult == DialogResult.Yes)
                {
                    DialogResult andanotherresult = MessageBox.Show("Copy á...", "", MessageBoxButtons.YesNo);
                    if (andanotherresult == DialogResult.Yes)
                    {
                        //copy
                    }
                    else
                        return;
                }
                else
                    return;
            }
            else
                return;

            string source = nguon.Text;
            string dest = dich.Text;

            if (Directory.Exists(source) == false)
            {
                MessageBox.Show("Thư mục gốc không tồn tại");
                nguon.Text = "";
                return;
            }
            if (Directory.Exists(dest) == false)
            {
                Directory.CreateDirectory(dest);
            }

            total = CountTotalFile(source);
            current = 0;
            await CopyDirectory(source, dest);
            MessageBox.Show("finish");

        }
    }
}
