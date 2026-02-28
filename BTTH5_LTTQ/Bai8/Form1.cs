using Microsoft.VisualBasic;

namespace Bai8
{
    public partial class Form1 : Form
    {
        Bitmap bitmap;
        public Form1()
        {
            InitializeComponent();
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            pictureBox1.Image = bitmap;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Graphics graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen s = new Pen(Color.Red, 2);
            Pen m = new Pen(Color.Black, 5);
            Pen h = new Pen(Color.DarkGray, 10);

            graphics.Clear(Color.Transparent);
            graphics.TranslateTransform(255, 255);

            var statehour = graphics.Save();
            graphics.RotateTransform(DateTime.Now.Hour * 30);
            graphics.DrawLine(h, 0, 0, 0, -90);
            graphics.Restore(statehour);

            var stateminute = graphics.Save();
            graphics.RotateTransform(DateTime.Now.Minute * 6);
            graphics.DrawLine(m, 0, 0, 0, -190);
            graphics.Restore(stateminute);

            var statesecond = graphics.Save();
            graphics.RotateTransform(DateTime.Now.Second * 6);
            graphics.DrawLine(s, 0, 0, 0, -200);
            graphics.Restore(statesecond);

            graphics.FillEllipse(Brushes.Black, -10, -10, 20, 20);

            pictureBox1.Refresh();
        }
    }
}
