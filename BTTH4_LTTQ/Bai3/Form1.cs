using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Bai3
{
    public partial class Form1 : Form
    {
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        public Form1()
        {
            InitializeComponent();
            timer.Interval = 1000;
            timer.Tick += timer_tick;
            timer.Start();
        }

        public void timer_tick(object? sender, EventArgs e)
        {
            DateTime cr = DateTime.Now;
            toolStripStatusLabel1.Text = "Hôm nay là ngày " + cr.ToString("d") + " - Bây giờ là " + cr.ToString("T");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var open = new OpenFileDialog
            {
                Filter = "Media Files|*.avi;*.mpeg;*.wav;*.midi;*.mp4;*.mp3"
            };
            if (open.ShowDialog() == DialogResult.OK)
            {
                var VideoPath = open.FileName;
                axWindowsMediaPlayer1.URL = VideoPath;
                axWindowsMediaPlayer1.Ctlcontrols.play();
            }
        }
    }
}
