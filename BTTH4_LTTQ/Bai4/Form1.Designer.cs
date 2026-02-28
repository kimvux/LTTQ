using System.Drawing.Text;

namespace Bai4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            tạoVănBảnMớiToolStripMenuItem = new ToolStripMenuItem();
            mởTậpTinToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripMenuItem2 = new ToolStripMenuItem();
            thoátToolStripMenuItem = new ToolStripMenuItem();
            địnhDạngToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            New = new ToolStripButton();
            Save = new ToolStripButton();
            font = new ToolStripComboBox();
            Size = new ToolStripComboBox();
            Bold = new ToolStripButton();
            Italic = new ToolStripButton();
            Underline = new ToolStripButton();
            Textbox = new RichTextBox();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { hệThốngToolStripMenuItem, địnhDạngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tạoVănBảnMớiToolStripMenuItem, mởTậpTinToolStripMenuItem, toolStripSeparator1, toolStripMenuItem2, thoátToolStripMenuItem });
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Size = new Size(69, 20);
            hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // tạoVănBảnMớiToolStripMenuItem
            // 
            tạoVănBảnMớiToolStripMenuItem.Image = Properties.Resources.icons8_new_file_50;
            tạoVănBảnMớiToolStripMenuItem.Name = "tạoVănBảnMớiToolStripMenuItem";
            tạoVănBảnMớiToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            tạoVănBảnMớiToolStripMenuItem.Size = new Size(230, 22);
            tạoVănBảnMớiToolStripMenuItem.Text = "Tạo văn bản mới";
            tạoVănBảnMớiToolStripMenuItem.Click += New_Click;
            // 
            // mởTậpTinToolStripMenuItem
            // 
            mởTậpTinToolStripMenuItem.Image = Properties.Resources.icons8_open_file_50;
            mởTậpTinToolStripMenuItem.Name = "mởTậpTinToolStripMenuItem";
            mởTậpTinToolStripMenuItem.Size = new Size(230, 22);
            mởTậpTinToolStripMenuItem.Text = "Mở tập tin‏";
            mởTậpTinToolStripMenuItem.Click += mởTậpTinToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(227, 6);
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Image = Properties.Resources.icons8_save_50;
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.ShortcutKeys = Keys.Control | Keys.S;
            toolStripMenuItem2.Size = new Size(230, 22);
            toolStripMenuItem2.Text = "‎Lưu nội dung văn bản";
            toolStripMenuItem2.Click += Save_Click;
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.Size = new Size(230, 22);
            thoátToolStripMenuItem.Text = "Thoát";
            thoátToolStripMenuItem.Click += thoátToolStripMenuItem_Click;
            // 
            // địnhDạngToolStripMenuItem
            // 
            địnhDạngToolStripMenuItem.Name = "địnhDạngToolStripMenuItem";
            địnhDạngToolStripMenuItem.Size = new Size(74, 20);
            địnhDạngToolStripMenuItem.Text = "Định dạng";
            địnhDạngToolStripMenuItem.Click += địnhDạngToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { New, Save, font, Size, Bold, Italic, Underline });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 27);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // New
            // 
            New.DisplayStyle = ToolStripItemDisplayStyle.Image;
            New.ForeColor = SystemColors.Control;
            New.Image = Properties.Resources.icons8_new_file_50;
            New.ImageTransparentColor = Color.Magenta;
            New.Name = "New";
            New.Size = new Size(24, 24);
            New.Text = "toolStripButton1";
            New.Click += New_Click;
            // 
            // Save
            // 
            Save.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Save.Image = Properties.Resources.icons8_save_50;
            Save.ImageTransparentColor = Color.Magenta;
            Save.Name = "Save";
            Save.Size = new Size(24, 24);
            Save.Text = "toolStripButton2";
            Save.Click += Save_Click;
            // 
            // font
            // 
            font.Name = "font";
            font.Size = new Size(148, 27);
            font.Text = "Tahoma";
            font.TextChanged += Font_TextChanged;
            font.VisibleChanged += Font_TextChanged;
            // 
            // Size
            // 
            Size.Items.AddRange(new object[] { "8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24", "26", "28", "36", "48", "72" });
            Size.Name = "Size";
            Size.Size = new Size(121, 27);
            Size.Text = "14";
            Size.TextChanged += Font_TextChanged;
            // 
            // Bold
            // 
            Bold.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Bold.Image = Properties.Resources.icons8_bold_64;
            Bold.ImageTransparentColor = Color.Magenta;
            Bold.Name = "Bold";
            Bold.Size = new Size(24, 24);
            Bold.Text = "toolStripButton3";
            Bold.Click += Bold_Click;
            // 
            // Italic
            // 
            Italic.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Italic.Image = Properties.Resources.icons8_italic_60;
            Italic.ImageTransparentColor = Color.Magenta;
            Italic.Name = "Italic";
            Italic.Size = new Size(24, 24);
            Italic.Text = "toolStripButton4";
            Italic.Click += Italic_Click;
            // 
            // Underline
            // 
            Underline.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Underline.Image = Properties.Resources.icons8_underline_48;
            Underline.ImageTransparentColor = Color.Magenta;
            Underline.Name = "Underline";
            Underline.Size = new Size(24, 24);
            Underline.Text = "toolStripButton5";
            Underline.Click += Underline_Click;
            // 
            // Textbox
            // 
            Textbox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Textbox.Location = new Point(0, 47);
            Textbox.Margin = new Padding(3, 2, 3, 2);
            Textbox.Name = "Textbox";
            Textbox.Size = new Size(800, 405);
            Textbox.TabIndex = 2;
            Textbox.Text = "";
            Textbox.TextChanged += Textbox_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Textbox);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Wỏd";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem địnhDạngToolStripMenuItem;
        private ToolStripMenuItem tạoVănBảnMớiToolStripMenuItem;
        private ToolStripMenuItem mởTậpTinToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem thoátToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton New;
        private ToolStripButton Save;
        private ToolStripComboBox font;
        private ToolStripComboBox Size;
        private ToolStripButton Bold;
        private ToolStripButton Italic;
        private ToolStripButton Underline;
        private RichTextBox Textbox;
    }
}
