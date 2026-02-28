using System.Runtime.Intrinsics.Arm;

namespace Bai4
{
    public partial class Form1 : Form
    {
        string FilePath = "";
        bool isSave = true;
        bool isBold = false;
        bool isUnderline = false;
        bool isItalic = false;
        public Form1()
        {
            InitializeComponent();
            foreach (FontFamily font in FontFamily.Families)
            {
                this.font.Items.Add(font.Name);
            }
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var format = new FontDialog();
            if (format.ShowDialog() == DialogResult.OK)
            {
                Textbox.SelectionFont = format.Font;
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isSave == false)
            {
                DialogResult result = MessageBox.Show("Do you want to save?", "", MessageBoxButtons.YesNoCancel);
                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.Yes) Save_Click(sender, e);
            }
            Application.Exit();
        }

        private void New_Click(object sender, EventArgs e)
        {
            Textbox.Text = "";
            font.SelectedItem = "Tahoma";
            Size.SelectedItem = "14";
            FilePath = "";
            isSave = true;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (FilePath == "")
            {
                var save = new SaveFileDialog
                {
                    Filter = "Text Files|*.txt|Rich Text Format|*.rtf"
                };
                if (save.ShowDialog() == DialogResult.OK)
                {
                    if(Path.GetExtension(save.FileName).ToLower() == ".rtf")
                        Textbox.SaveFile(save.FileName, RichTextBoxStreamType.RichText);
                    else
                        Textbox.SaveFile(save.FileName, RichTextBoxStreamType.UnicodePlainText);
                    FilePath = save.FileName;
                }
            }
            else
            {
                MessageBox.Show("Lưu thành công");
                if (Path.GetExtension(FilePath).ToLower() == ".rtf")
                    Textbox.SaveFile(FilePath, RichTextBoxStreamType.RichText);
                else
                    Textbox.SaveFile(FilePath, RichTextBoxStreamType.UnicodePlainText);
            }
            isSave = true;
        }

        private void Bold_Click(object sender, EventArgs e)
        {
            if (isBold == false)
            {
                Textbox.SelectionFont = new Font(Textbox.SelectionFont, Textbox.SelectionFont.Style | FontStyle.Bold);
                isBold = true;
            }
            else
            {
                Textbox.SelectionFont = new Font(Textbox.SelectionFont, Textbox.SelectionFont.Style & ~FontStyle.Bold);
                isBold = false;
            }
        }

        private void Italic_Click(object sender, EventArgs e)
        {
            if (isItalic == false)
            {
                Textbox.SelectionFont = new Font(Textbox.SelectionFont, Textbox.SelectionFont.Style | FontStyle.Italic);
                isItalic = true;
            }
            else
            {
                Textbox.SelectionFont = new Font(Textbox.SelectionFont, Textbox.SelectionFont.Style & ~FontStyle.Italic);
                isItalic = false;
            }
        }

        private void Underline_Click(object sender, EventArgs e)
        {
            if (isUnderline == false)
            {
                Textbox.SelectionFont = new Font(Textbox.SelectionFont, Textbox.SelectionFont.Style | FontStyle.Underline);
                isUnderline = true;
            }
            else
            {
                Textbox.SelectionFont = new Font(Textbox.SelectionFont, Textbox.SelectionFont.Style & ~FontStyle.Underline);
                isUnderline = false;
            }
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isSave == false)
            {
                DialogResult result = MessageBox.Show("Do you want to save?", "", MessageBoxButtons.YesNoCancel);
                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.Yes) Save_Click(sender, e);
            }
            var open = new OpenFileDialog
            {
                Filter = "Text Files|*.txt|Rich Text Format|*.rtf"
            };
            if (open.ShowDialog() == DialogResult.OK)
            {
                if (Path.GetExtension(open.FileName).ToLower() == ".rtf")
                    Textbox.LoadFile(open.FileName, RichTextBoxStreamType.RichText);
                else
                    Textbox.LoadFile(open.FileName, RichTextBoxStreamType.UnicodePlainText);
                FilePath = open.FileName;
                isSave = true;
            }
        }

        private void Textbox_TextChanged(object sender, EventArgs e)
        {
            isSave = false;
        }

        private void Font_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Textbox.SelectionFont = new Font(font.Text, float.Parse(Size.Text));
            }
            catch (FormatException)
            {
                Size.Text = "14";
            }
        }
    }
}
