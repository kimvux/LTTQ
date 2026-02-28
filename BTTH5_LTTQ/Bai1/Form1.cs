namespace Bai1
{
    public partial class Form1 : Form
    {
        float x = 300f;
        float y = 300f;
        string text = "Random thing";
        Font font = new Font("Arial", 30);
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            Graphics graphics = this.CreateGraphics();
            graphics.Clear(BackColor);
            if (e.KeyCode == Keys.Up)
            {
                y -= 10;
            }
            if (e.KeyCode == Keys.Down)
            {
                y += 10;
            }
            if (e.KeyCode == Keys.Left)
            {
                x -= 10;
            }
            if (e.KeyCode == Keys.Right)
            {
                x += 10;
            }
            graphics.DrawString(text, font, Brushes.Black, x, y);
        }
    }
}
