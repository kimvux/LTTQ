namespace Bai4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            foreach (FontFamily font in FontFamily.Families)
            {
                this.font.Items.Add(font.Name);
            }
            font.SelectedItem = "Arial";
            size.SelectedItem = "14";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog color = new ColorDialog();
            if (color.ShowDialog() == DialogResult.OK)
            {
                textBox1.ForeColor = color.Color;
                button1.BackColor = color.Color;
            }
        }

        private void font_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (font.Text == "" || size.Text == "") return;
            textBox1.Font = new Font(font.Text, float.Parse(size.Text), textBox1.Font.Style);
        }

        private void bold_CheckedChanged(object sender, EventArgs e)
        {
            if (bold.CheckState == CheckState.Checked)
                textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style | FontStyle.Bold);
            else
                textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style & ~FontStyle.Bold);
        }

        private void italic_CheckedChanged(object sender, EventArgs e)
        {
            if (italic.CheckState == CheckState.Checked)
                textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style | FontStyle.Italic);
            else
                textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style & ~FontStyle.Italic);
        }

        private void underline_CheckedChanged(object sender, EventArgs e)
        {
            if (underline.CheckState == CheckState.Checked)
                textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style | FontStyle.Underline);
            else
                textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style & ~FontStyle.Underline);
        }

        private void Align_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            if (!radioButton.Checked) return;
            if (radioButton.Name == "left")
            {
                textBox1.TextAlign = HorizontalAlignment.Left;
            }
            else if (radioButton.Name == "center")
            {
                textBox1.TextAlign = HorizontalAlignment.Center;
            }
            else
            {
                textBox1.TextAlign = HorizontalAlignment.Right;
            }
        }
    }
}
