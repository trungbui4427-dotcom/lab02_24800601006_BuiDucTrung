namespace bai01_maytinh4pheptinh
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
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoaLichSu = new Button();
            lstLichSu = new ListBox();
            lblKetQua = new Label();
            lblLichSu = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 45);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Số thứ 1:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 80);
            label2.Name = "label2";
            label2.Size = new Size(50, 15);
            label2.TabIndex = 1;
            label2.Text = "Số thứ 2";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(165, 42);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(224, 23);
            txtSo1.TabIndex = 2;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(165, 72);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(224, 23);
            txtSo2.TabIndex = 2;
            // 
            // btnCong
            // 
            btnCong.Location = new Point(55, 131);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(70, 38);
            btnCong.TabIndex = 3;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPhepTinh_Click;
            // 
            // btnTru
            // 
            btnTru.Location = new Point(144, 131);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(70, 38);
            btnTru.TabIndex = 3;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPhepTinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Location = new Point(233, 131);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(70, 38);
            btnNhan.TabIndex = 3;
            btnNhan.Text = "*";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPhepTinh_Click;
            // 
            // btnChia
            // 
            btnChia.Location = new Point(319, 131);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(70, 38);
            btnChia.TabIndex = 3;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPhepTinh_Click;
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(339, 234);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(90, 23);
            btnXoaLichSu.TabIndex = 4;
            btnXoaLichSu.Text = "Xóa Lịch Sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(55, 264);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(312, 109);
            lstLichSu.TabIndex = 5;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.ForeColor = SystemColors.Highlight;
            lblKetQua.Location = new Point(55, 215);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(50, 15);
            lblKetQua.TabIndex = 1;
            lblKetQua.Text = "Kết quả:";
            // 
            // lblLichSu
            // 
            lblLichSu.AutoSize = true;
            lblLichSu.Location = new Point(55, 246);
            lblLichSu.Name = "lblLichSu";
            lblLichSu.Size = new Size(104, 15);
            lblLichSu.TabIndex = 1;
            lblLichSu.Text = "Lịch Sử Tính Toán:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(441, 395);
            Controls.Add(lstLichSu);
            Controls.Add(btnXoaLichSu);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Controls.Add(lblLichSu);
            Controls.Add(lblKetQua);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtSo1;
        private TextBox txtSo2;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Button btnXoaLichSu;
        private ListBox lstLichSu;
        private Label lblKetQua;
        private Label lblLichSu;
    }
}
