namespace Bai3
{
    public partial class Form1 : Form
    {
        float x = 50, y = 50, crx = 50, cry = 50, size = 50, crsize = 50; 
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Oemplus)
            {
                crsize += 10;
                Graphics graphics = this.CreateGraphics();
                graphics.Clear(BackColor);
                graphics.DrawEllipse(Pens.Black, crx, cry, crsize, crsize);
            }
            if (e.KeyCode == Keys.OemMinus)
            {
                if (crsize == 0) return;
                crsize -= 10;
                Graphics graphics = this.CreateGraphics();
                graphics.Clear(BackColor);
                graphics.DrawEllipse(Pens.Black, crx, cry, crsize, crsize);
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                crx = e.Location.X - 25;
                cry = e.Location.Y - 25;
                crsize = size;
                Graphics graphics = this.CreateGraphics();
                graphics.Clear(BackColor);
                graphics.DrawEllipse(Pens.Black, crx, cry, crsize, crsize);
            }
        }
    }
}
