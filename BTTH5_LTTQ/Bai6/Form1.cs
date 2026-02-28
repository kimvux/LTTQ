namespace Bai6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            listBox1.DrawMode = DrawMode.OwnerDrawVariable;
            listBox1.ItemHeight = 25;
            listBox1.DrawItem += ListBox1_DrawItem;
        }
        
        private void ListBox1_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();

            string text = listBox1.Items[e.Index].ToString() ?? "";

            Font font = new Font(text, 15);
            e.Graphics.DrawString(text, font, Brushes.Black, e.Bounds);
            e.DrawFocusRectangle();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                string x = font.Name;
                
                listBox1.Items.Add(x);
            }
        }
    }
}
