namespace Bai10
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            dashstyle = new ComboBox();
            width = new ComboBox();
            linejoin = new ComboBox();
            dashcap = new ComboBox();
            startcap = new ComboBox();
            endcap = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 54);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "Dash style:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 105);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 1;
            label2.Text = "Width:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(67, 164);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "Line join:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(67, 229);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 3;
            label4.Text = "Dash cap:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(67, 291);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 4;
            label5.Text = "Start cap:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(67, 362);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 5;
            label6.Text = "End cap:";
            // 
            // dashstyle
            // 
            dashstyle.DropDownStyle = ComboBoxStyle.DropDownList;
            dashstyle.FormattingEnabled = true;
            dashstyle.Location = new Point(186, 51);
            dashstyle.Name = "dashstyle";
            dashstyle.Size = new Size(121, 23);
            dashstyle.TabIndex = 6;
            dashstyle.SelectedIndexChanged += dashstyle_SelectedIndexChanged;
            // 
            // width
            // 
            width.DropDownStyle = ComboBoxStyle.DropDownList;
            width.FormattingEnabled = true;
            width.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "10", "12", "14", "16", "18", "20", "22", "24", "26", "28", "36", "48", "72" });
            width.Location = new Point(186, 102);
            width.Name = "width";
            width.Size = new Size(121, 23);
            width.TabIndex = 7;
            width.SelectedIndexChanged += dashstyle_SelectedIndexChanged;
            // 
            // linejoin
            // 
            linejoin.DropDownStyle = ComboBoxStyle.DropDownList;
            linejoin.FormattingEnabled = true;
            linejoin.Location = new Point(186, 161);
            linejoin.Name = "linejoin";
            linejoin.Size = new Size(121, 23);
            linejoin.TabIndex = 8;
            linejoin.SelectedIndexChanged += dashstyle_SelectedIndexChanged;
            // 
            // dashcap
            // 
            dashcap.DropDownStyle = ComboBoxStyle.DropDownList;
            dashcap.FormattingEnabled = true;
            dashcap.Location = new Point(186, 226);
            dashcap.Name = "dashcap";
            dashcap.Size = new Size(121, 23);
            dashcap.TabIndex = 9;
            dashcap.SelectedIndexChanged += dashstyle_SelectedIndexChanged;
            // 
            // startcap
            // 
            startcap.DropDownStyle = ComboBoxStyle.DropDownList;
            startcap.FormattingEnabled = true;
            startcap.Location = new Point(186, 288);
            startcap.Name = "startcap";
            startcap.Size = new Size(121, 23);
            startcap.TabIndex = 10;
            startcap.SelectedIndexChanged += dashstyle_SelectedIndexChanged;
            // 
            // endcap
            // 
            endcap.DropDownStyle = ComboBoxStyle.DropDownList;
            endcap.FormattingEnabled = true;
            endcap.Location = new Point(186, 359);
            endcap.Name = "endcap";
            endcap.Size = new Size(121, 23);
            endcap.TabIndex = 11;
            endcap.SelectedIndexChanged += dashstyle_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(endcap);
            Controls.Add(startcap);
            Controls.Add(dashcap);
            Controls.Add(linejoin);
            Controls.Add(width);
            Controls.Add(dashstyle);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximumSize = new Size(816, 489);
            MinimumSize = new Size(816, 489);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox dashstyle;
        private ComboBox width;
        private ComboBox linejoin;
        private ComboBox dashcap;
        private ComboBox startcap;
        private ComboBox endcap;
    }
}
