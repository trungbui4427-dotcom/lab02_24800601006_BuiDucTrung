namespace bai00_thongtinsinhvien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnXacNhan = new Button();
            txtHoTen = new TextBox();
            chkDocSach = new CheckBox();
            dtpNgaySinh = new DateTimePicker();
            rdoNam = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblKetQua = new Label();
            chkTheThao = new CheckBox();
            chkAmNhac = new CheckBox();
            rdoNu = new RadioButton();
            SuspendLayout();
            // 
            // btnXacNhan
            // 
            btnXacNhan.Location = new Point(136, 250);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(94, 36);
            btnXacNhan.TabIndex = 0;
            btnXacNhan.Text = "Xác Nhận";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += button1_Click;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(98, 34);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(265, 23);
            txtHoTen.TabIndex = 1;
            // 
            // chkDocSach
            // 
            chkDocSach.AutoSize = true;
            chkDocSach.Location = new Point(98, 157);
            chkDocSach.Name = "chkDocSach";
            chkDocSach.Size = new Size(75, 19);
            chkDocSach.TabIndex = 2;
            chkDocSach.Text = "Đọc Sách";
            chkDocSach.UseVisualStyleBackColor = true;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(98, 115);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(265, 23);
            dtpNgaySinh.TabIndex = 3;
            dtpNgaySinh.Value = new DateTime(2003, 1, 1, 0, 0, 0, 0);
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Location = new Point(98, 79);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 4;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 37);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 5;
            label1.Text = "Họ Và Tên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 81);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 5;
            label2.Text = "Giới Tính:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 121);
            label3.Name = "label3";
            label3.Size = new Size(64, 15);
            label3.TabIndex = 5;
            label3.Text = "Ngày Sinh:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 160);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 5;
            label4.Text = "Sở Thích:";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.ForeColor = SystemColors.Highlight;
            lblKetQua.Location = new Point(66, 317);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(0, 15);
            lblKetQua.TabIndex = 5;
            // 
            // chkTheThao
            // 
            chkTheThao.AutoSize = true;
            chkTheThao.Location = new Point(98, 182);
            chkTheThao.Name = "chkTheThao";
            chkTheThao.Size = new Size(76, 19);
            chkTheThao.TabIndex = 2;
            chkTheThao.Text = "Thể Thao";
            chkTheThao.UseVisualStyleBackColor = true;
            // 
            // chkAmNhac
            // 
            chkAmNhac.AutoSize = true;
            chkAmNhac.Location = new Point(98, 207);
            chkAmNhac.Name = "chkAmNhac";
            chkAmNhac.Size = new Size(76, 19);
            chkAmNhac.TabIndex = 2;
            chkAmNhac.Text = "Âm Nhạc";
            chkAmNhac.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(218, 79);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 4;
            rdoNu.Text = "Nữ\r\n";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(397, 351);
            Controls.Add(lblKetQua);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(dtpNgaySinh);
            Controls.Add(chkAmNhac);
            Controls.Add(chkTheThao);
            Controls.Add(chkDocSach);
            Controls.Add(txtHoTen);
            Controls.Add(btnXacNhan);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "THÔNG TIN CÁ NHÂN";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnXacNhan;
        private TextBox txtHoTen;
        private CheckBox chkDocSach;
        private DateTimePicker dtpNgaySinh;
        private RadioButton rdoNam;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblKetQua;
        private CheckBox chkTheThao;
        private CheckBox chkAmNhac;
        private RadioButton rdoNu;
    }
}
