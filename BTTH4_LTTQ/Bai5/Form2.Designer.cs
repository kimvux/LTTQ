namespace Bai5
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            l1 = new Label();
            l2 = new Label();
            l3 = new Label();
            l4 = new Label();
            mssv = new TextBox();
            ten = new TextBox();
            diemtb = new TextBox();
            khoa = new ComboBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 255, 128);
            button1.Location = new Point(303, 217);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "Thêm mới";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 128, 128);
            button2.Location = new Point(384, 217);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "Thoát";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // l1
            // 
            l1.AutoSize = true;
            l1.Font = new Font("Segoe UI", 10F);
            l1.Location = new Point(54, 37);
            l1.Name = "l1";
            l1.Size = new Size(105, 19);
            l1.TabIndex = 2;
            l1.Text = "Mã số sinh viên";
            // 
            // l2
            // 
            l2.AutoSize = true;
            l2.Font = new Font("Segoe UI", 10F);
            l2.Location = new Point(54, 77);
            l2.Name = "l2";
            l2.Size = new Size(88, 19);
            l2.TabIndex = 3;
            l2.Text = "Tên sinh viên";
            // 
            // l3
            // 
            l3.AutoSize = true;
            l3.Font = new Font("Segoe UI", 10F);
            l3.Location = new Point(54, 120);
            l3.Name = "l3";
            l3.Size = new Size(40, 19);
            l3.TabIndex = 4;
            l3.Text = "Khoa";
            // 
            // l4
            // 
            l4.AutoSize = true;
            l4.Font = new Font("Segoe UI", 10F);
            l4.Location = new Point(54, 160);
            l4.Name = "l4";
            l4.Size = new Size(60, 19);
            l4.TabIndex = 5;
            l4.Text = "Điểm TB";
            // 
            // mssv
            // 
            mssv.Location = new Point(167, 36);
            mssv.Name = "mssv";
            mssv.Size = new Size(292, 23);
            mssv.TabIndex = 6;
            // 
            // ten
            // 
            ten.Location = new Point(167, 76);
            ten.Name = "ten";
            ten.Size = new Size(292, 23);
            ten.TabIndex = 7;
            // 
            // diemtb
            // 
            diemtb.Location = new Point(167, 159);
            diemtb.Name = "diemtb";
            diemtb.Size = new Size(100, 23);
            diemtb.TabIndex = 9;
            // 
            // khoa
            // 
            khoa.DropDownStyle = ComboBoxStyle.DropDownList;
            khoa.FormattingEnabled = true;
            khoa.Items.AddRange(new object[] { "Hệ Thống Thông Tin", "Công Nghệ Thông Tin", "Khoa Học Máy Tính", "Kỹ Thuật Phần Mềm", "Kỹ Thuật Máy Tính", "Truyền Thông và Mạng Máy Tính", "Thương Mại Điện Tử" });
            khoa.Location = new Point(167, 119);
            khoa.Name = "khoa";
            khoa.Size = new Size(292, 23);
            khoa.TabIndex = 10;
            khoa.Tag = "";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(523, 253);
            Controls.Add(khoa);
            Controls.Add(diemtb);
            Controls.Add(ten);
            Controls.Add(mssv);
            Controls.Add(l4);
            Controls.Add(l3);
            Controls.Add(l2);
            Controls.Add(l1);
            Controls.Add(button2);
            Controls.Add(button1);
            MaximumSize = new Size(539, 292);
            MinimumSize = new Size(539, 292);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label l1;
        private Label l2;
        private Label l3;
        private Label l4;
        private TextBox mssv;
        private TextBox ten;
        private TextBox diemtb;
        private ComboBox khoa;
    }
}