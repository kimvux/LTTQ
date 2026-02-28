namespace Bai9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Graphics graphics = this.CreateGraphics();
            graphics.Clear(BackColor);
            if (comboBox1.Text == "Circle")
            {
                graphics.DrawEllipse(new Pen(Brushes.Black, 2), 100, 100, 300, 300);
            }
            else if (comboBox1.Text == "Ellipse")
            {
                graphics.DrawEllipse(new Pen(Brushes.Black, 2), 100, 100, 300, 200);
            }
            else if (comboBox1.Text == "Square")
            {
                graphics.DrawRectangle(new Pen(Brushes.Black, 2), 100, 100, 300, 300);
            }
            else if (comboBox1.Text == "Filled Circle")
            {
                graphics.FillEllipse(new SolidBrush(Color.Pink), 100, 100, 300, 300);
            }
            else if (comboBox1.Text == "Filled Ellipse")
            {
                graphics.FillEllipse(new SolidBrush(Color.Orange), 100, 100, 300, 200);
            }
            else if (comboBox1.Text == "Filled Square")
            {
                graphics.FillRectangle(new SolidBrush(Color.Green), 100, 100, 300, 300);
            }
        }
    }
}
