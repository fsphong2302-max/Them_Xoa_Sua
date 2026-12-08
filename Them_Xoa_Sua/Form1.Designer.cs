namespace Them_Xoa_Sua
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
            lblHo = new Label();
            lblTen = new Label();
            lblSDT = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            listView1 = new ListView();
            Ho = new ColumnHeader();
            Ten = new ColumnHeader();
            SDT = new ColumnHeader();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.CornflowerBlue;
            label1.Dock = DockStyle.Top;
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(800, 36);
            label1.TabIndex = 0;
            label1.Text = "(THÊM - XÓA - SỬA)";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHo
            // 
            lblHo.AutoSize = true;
            lblHo.Location = new Point(495, 112);
            lblHo.Name = "lblHo";
            lblHo.Size = new Size(36, 23);
            lblHo.TabIndex = 9;
            lblHo.Text = "Họ:";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(495, 163);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(40, 23);
            lblTen.TabIndex = 10;
            lblTen.Text = "Tên:";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(495, 218);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(44, 23);
            lblSDT.TabIndex = 11;
            lblSDT.Text = "SĐT:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(560, 109);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(200, 30);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(560, 160);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 30);
            textBox2.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(560, 215);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(200, 30);
            textBox3.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(495, 299);
            button1.Name = "button1";
            button1.Size = new Size(94, 32);
            button1.TabIndex = 5;
            button1.Text = "Thêm";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(595, 299);
            button2.Name = "button2";
            button2.Size = new Size(94, 32);
            button2.TabIndex = 6;
            button2.Text = "Xóa";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(695, 299);
            button3.Name = "button3";
            button3.Size = new Size(94, 32);
            button3.TabIndex = 7;
            button3.Text = "Sửa";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { Ho, Ten, SDT });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(12, 68);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(455, 305);
            listView1.TabIndex = 8;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // Ho
            // 
            Ho.Text = "Họ";
            Ho.Width = 140;
            // 
            // Ten
            // 
            Ten.Text = "Tên";
            Ten.Width = 140;
            // 
            // SDT
            // 
            SDT.Text = "SĐT";
            SDT.Width = 140;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 397);
            Controls.Add(lblSDT);
            Controls.Add(lblTen);
            Controls.Add(lblHo);
            Controls.Add(listView1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm - Xóa - Sửa";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblHo;
        private Label lblTen;
        private Label lblSDT;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button1;
        private Button button2;
        private Button button3;
        private ListView listView1;
        private ColumnHeader Ho;
        private ColumnHeader Ten;
        private ColumnHeader SDT;
    }
}
