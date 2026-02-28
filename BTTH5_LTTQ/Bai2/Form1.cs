namespace Bai2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(Pens.Black, 200, 200, 50, 50);
        }
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {

            Graphics graphics = this.CreateGraphics();
            graphics.Clear(BackColor);
            graphics.DrawRectangle(Pens.Black, e.X - 25, e.Y - 25, 50, 50);
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Graphics graphics = this.CreateGraphics();
                graphics.Clear(BackColor);
                graphics.DrawRectangle(Pens.Black, e.X - 25, e.Y - 25, 50, 50);
            }
        }
    }
}
