using System.Drawing.Drawing2D;

namespace Bai10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LineCap[] endCaps = (LineCap[])Enum.GetValues(typeof(LineCap));
            LineCap[] startCaps = (LineCap[])Enum.GetValues(typeof(LineCap));
            DashCap[] dashCaps = (DashCap[])Enum.GetValues(typeof(DashCap));
            DashStyle[] dashStyles = (DashStyle[])Enum.GetValues(typeof(DashStyle));
            LineJoin[] lineJoins = (LineJoin[])Enum.GetValues(typeof(LineJoin));
            startcap.DataSource = startCaps;
            endcap.DataSource = endCaps;
            dashcap.DataSource = dashCaps;
            dashstyle.DataSource = dashStyles;
            linejoin.DataSource = lineJoins;
            width.SelectedIndex = 0;
        }

        private void dashstyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (width.Text == "") return;
            Graphics graphics = this.CreateGraphics();
            graphics.Clear(BackColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Pen pen = new Pen(Color.Black, float.Parse(width.Text));
            pen.StartCap = (LineCap)startcap.SelectedItem;
            pen.EndCap = (LineCap)endcap.SelectedItem;
            pen.DashCap = (DashCap)dashcap.SelectedItem;
            pen.LineJoin = (LineJoin)linejoin.SelectedItem;
            pen.DashStyle = (DashStyle)dashstyle.SelectedItem;
            graphics.DrawLine(pen, 400, 50, 500, 200);
            GraphicsPath path = new GraphicsPath();
            path.AddLines(new Point[]
            {
                new Point(400, 300),
                new Point(550, 400),
                new Point(650, 350)
            });
            graphics.DrawPath(pen, path);
        }
    }
}
