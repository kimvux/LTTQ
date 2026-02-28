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
            label1 = new Label();
            font = new ComboBox();
            label2 = new Label();
            size = new ComboBox();
            bold = new CheckBox();
            italic = new CheckBox();
            underline = new CheckBox();
            groupBox1 = new GroupBox();
            right = new RadioButton();
            center = new RadioButton();
            left = new RadioButton();
            textBox1 = new TextBox();
            label3 = new Label();
            button1 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(92, 80);
            label1.Name = "label1";
            label1.Size = new Size(52, 28);
            label1.TabIndex = 0;
            label1.Text = "Font";
            // 
            // font
            // 
            font.DropDownStyle = ComboBoxStyle.DropDownList;
            font.FormattingEnabled = true;
            font.Location = new Point(150, 85);
            font.Name = "font";
            font.Size = new Size(223, 23);
            font.TabIndex = 1;
            font.SelectedIndexChanged += font_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(433, 80);
            label2.Name = "label2";
            label2.Size = new Size(47, 28);
            label2.TabIndex = 2;
            label2.Text = "Size";
            // 
            // size
            // 
            size.DropDownStyle = ComboBoxStyle.DropDownList;
            size.FormattingEnabled = true;
            size.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "10", "12", "14", "16", "18", "20", "22", "24", "26", "28", "36", "48", "72" });
            size.Location = new Point(486, 85);
            size.Name = "size";
            size.Size = new Size(121, 23);
            size.TabIndex = 4;
            size.SelectedIndexChanged += font_SelectedIndexChanged;
            // 
            // bold
            // 
            bold.AutoSize = true;
            bold.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            bold.Location = new Point(94, 137);
            bold.Name = "bold";
            bold.Size = new Size(43, 29);
            bold.TabIndex = 5;
            bold.Text = "B";
            bold.UseVisualStyleBackColor = true;
            bold.CheckedChanged += bold_CheckedChanged;
            // 
            // italic
            // 
            italic.AutoSize = true;
            italic.Font = new Font("Segoe UI", 14F, FontStyle.Italic);
            italic.Location = new Point(152, 137);
            italic.Name = "italic";
            italic.Size = new Size(36, 29);
            italic.TabIndex = 6;
            italic.Text = "I";
            italic.UseVisualStyleBackColor = true;
            italic.CheckedChanged += italic_CheckedChanged;
            // 
            // underline
            // 
            underline.AutoSize = true;
            underline.Font = new Font("Segoe UI", 14F, FontStyle.Underline);
            underline.Location = new Point(200, 137);
            underline.Name = "underline";
            underline.Size = new Size(44, 29);
            underline.TabIndex = 7;
            underline.Text = "U";
            underline.UseVisualStyleBackColor = true;
            underline.CheckedChanged += underline_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(right);
            groupBox1.Controls.Add(center);
            groupBox1.Controls.Add(left);
            groupBox1.Location = new Point(92, 225);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(141, 104);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Align Text";
            // 
            // right
            // 
            right.AutoSize = true;
            right.Location = new Point(14, 72);
            right.Name = "right";
            right.Size = new Size(53, 19);
            right.TabIndex = 2;
            right.TabStop = true;
            right.Text = "Right";
            right.UseVisualStyleBackColor = true;
            right.CheckedChanged += Align_CheckedChanged;
            // 
            // center
            // 
            center.AutoSize = true;
            center.Location = new Point(14, 47);
            center.Name = "center";
            center.Size = new Size(60, 19);
            center.TabIndex = 1;
            center.TabStop = true;
            center.Text = "Center";
            center.UseVisualStyleBackColor = true;
            center.CheckedChanged += Align_CheckedChanged;
            // 
            // left
            // 
            left.AutoSize = true;
            left.Location = new Point(14, 22);
            left.Name = "left";
            left.Size = new Size(45, 19);
            left.TabIndex = 0;
            left.TabStop = true;
            left.Text = "Left";
            left.UseVisualStyleBackColor = true;
            left.CheckedChanged += Align_CheckedChanged;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 5F);
            textBox1.Location = new Point(239, 225);
            textBox1.MaximumSize = new Size(400, 150);
            textBox1.MinimumSize = new Size(400, 150);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(400, 150);
            textBox1.TabIndex = 9;
            textBox1.Text = "Hello";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(438, 135);
            label3.Name = "label3";
            label3.Size = new Size(60, 28);
            label3.TabIndex = 10;
            label3.Text = "Color";
            // 
            // button1
            // 
            button1.BackColor = Color.Black;
            button1.Location = new Point(504, 140);
            button1.Name = "button1";
            button1.Size = new Size(103, 23);
            button1.TabIndex = 11;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(704, 411);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(groupBox1);
            Controls.Add(underline);
            Controls.Add(italic);
            Controls.Add(bold);
            Controls.Add(size);
            Controls.Add(label2);
            Controls.Add(font);
            Controls.Add(label1);
            MaximumSize = new Size(720, 450);
            MinimumSize = new Size(720, 450);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox font;
        private Label label2;
        private ComboBox size;
        private CheckBox bold;
        private CheckBox italic;
        private CheckBox underline;
        private GroupBox groupBox1;
        private RadioButton right;
        private RadioButton center;
        private RadioButton left;
        private TextBox textBox1;
        private Label label3;
        private Button button1;
    }
}
