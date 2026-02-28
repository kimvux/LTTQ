namespace Bai5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = this.CreateGraphics();
            string text = "ĐH CNTT";
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            graphics.DrawString(text, new Font("Times New Roman", 30), Brushes.Orange, 10, 10);
            graphics.DrawString(text, new Font("Arial", 60), Brushes.DarkBlue, 10, 50);
            graphics.DrawString(text, new Font("Arial", 60, FontStyle.Italic), Brushes.MediumPurple, 10, 130);
            graphics.DrawString(text, new Font("Arial", 85, FontStyle.Bold), Brushes.DeepPink, 10, 200);
        }
    }
}
