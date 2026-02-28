using Microsoft.VisualBasic.ApplicationServices;
using System.Drawing.Design;
using System.Drawing.Drawing2D;

namespace Bai11
{
    public partial class Form1 : Form
    {
        bool isDrawing = false;
        Color CRcolor = Color.Black;
        PointF LSpoint, CRpoint;
        Bitmap bitmap;
        public Form1()
        {
            InitializeComponent();
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            pictureBox1.Image = bitmap;
            radioButton1.Checked = true;
            SolidBrush.Checked = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog color = new ColorDialog();
            if (color.ShowDialog() == DialogResult.OK)
            {
                CRcolor = color.Color;
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            LSpoint.X = e.X;
            LSpoint.Y = e.Y;
            isDrawing = true;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing == false) return;
            CRpoint.X = e.X;
            CRpoint.Y = e.Y;
            pictureBox1.Invalidate();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            Graphics graphics = Graphics.FromImage(bitmap);
            if (radioButton1.Checked)
            {
                graphics.DrawLine(new Pen(CRcolor, float.Parse(textBox1.Text)), LSpoint, CRpoint);
            }
            else if (radioButton2.Checked)
            {
                if (SolidBrush.Checked)
                {
                    graphics.FillRectangle(new SolidBrush(CRcolor), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
                }
                else if (radioButton5.Checked)
                {
                    graphics.FillRectangle(new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
                }
                else if (radioButton6.Checked)
                {
                    Image image = new Bitmap(bitmap,100,100);
                    graphics.FillRectangle(new TextureBrush(image), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
                }
                else if (radioButton7.Checked)
                {
                    Rectangle rectangle = new Rectangle(0, 0, 1000,pictureBox1.Height);
                    graphics.FillRectangle(new LinearGradientBrush(rectangle,Color.Red,Color.Green,LinearGradientMode.Vertical), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
                }
            }
            else if (radioButton3.Checked)
            {
                if (SolidBrush.Checked)
                {
                    graphics.FillEllipse(new SolidBrush(CRcolor), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
                }
                else if (radioButton5.Checked)
                {
                    graphics.FillEllipse(new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
                }
                else if (radioButton6.Checked)
                {
                    Image image = new Bitmap(bitmap, 100, 100);
                    graphics.FillEllipse(new TextureBrush(image), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
                }
                else if (radioButton7.Checked)
                {
                    Rectangle rectangle = new Rectangle(0, 0, 1000, pictureBox1.Height);
                    graphics.FillEllipse(new LinearGradientBrush(rectangle, Color.Red, Color.Green, LinearGradientMode.Vertical), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
                }
            }
            isDrawing = false;
            pictureBox1.Invalidate();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (isDrawing == false) return;
            Graphics graphics = pictureBox1.CreateGraphics();
            if (radioButton1.Checked)
            {
                graphics.DrawLine(new Pen(CRcolor, float.Parse(textBox1.Text)), LSpoint, CRpoint);
            }
            else if (radioButton2.Checked)
            {
                graphics.FillRectangle(new SolidBrush(CRcolor), Math.Min(LSpoint.X, CRpoint.X), Math.Min(LSpoint.Y, CRpoint.Y), Math.Abs(CRpoint.X - LSpoint.X), Math.Abs(CRpoint.Y - LSpoint.Y));
            }
            else if (radioButton3.Checked)
            {
                graphics.FillEllipse(new SolidBrush(CRcolor), LSpoint.X, LSpoint.Y, CRpoint.X - LSpoint.X, CRpoint.Y - LSpoint.Y);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int x = int.Parse(textBox1.Text);
            }
            catch (FormatException)
            {
                textBox1.Text = "1";
            }
            catch (OverflowException)
            {
                textBox1.Text = "1";
            }
        }
    }
}
