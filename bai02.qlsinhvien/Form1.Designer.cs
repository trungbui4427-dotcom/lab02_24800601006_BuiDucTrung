using System.Xml.Linq;


namespace bai02.qlsinhvien

{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            grpThongTin = new GroupBox();
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            radNam = new RadioButton();
            radNu = new RadioButton();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            btnThem = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            dgvSinhVien = new DataGridView();
            lblTongSo = new Label();
            lblThongKeKhoa = new Label();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(radNu);
            grpThongTin.Controls.Add(radNam);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTin.Location = new Point(20, 15);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(760, 155);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sinh viên";
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblMaSV.Location = new Point(18, 34);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(54, 21);
            lblMaSV.Text = "Mã SV:";
            // 
            // txtMaSV
            // 
            txtMaSV.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtMaSV.Location = new Point(105, 31);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(165, 29);
            txtMaSV.TabIndex = 0;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblHoTen.Location = new Point(295, 34);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(80, 21);
            lblHoTen.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtHoTen.Location = new Point(385, 31);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(350, 29);
            txtHoTen.TabIndex = 1;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblNgaySinh.Location = new Point(18, 74);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(82, 21);
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(105, 70);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(165, 29);
            dtpNgaySinh.TabIndex = 2;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblGioiTinh.Location = new Point(295, 74);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(71, 21);
            lblGioiTinh.Text = "Giới tính:";
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Checked = true;
            radNam.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            radNam.Location = new Point(385, 72);
            radNam.Name = "radNam";
            radNam.Size = new Size(64, 25);
            radNam.TabIndex = 3;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            radNu.Location = new Point(460, 72);
            radNu.Name = "radNu";
            radNu.Size = new Size(51, 25);
            radNu.TabIndex = 4;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblDiemTB.Location = new Point(540, 74);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(70, 21);
            lblDiemTB.Text = "Điểm TB:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDiemTB.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtDiemTB.Location = new Point(620, 71);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(115, 29);
            txtDiemTB.TabIndex = 5;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblKhoa.Location = new Point(18, 114);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(46, 21);
            lblKhoa.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(105, 110);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(340, 29);
            cboKhoa.TabIndex = 6;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SeaGreen;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(20, 185);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(115, 36);
            btnThem.TabIndex = 1;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.DodgerBlue;
            btnCapNhat.FlatAppearance.BorderSize = 0;
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(148, 185);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(115, 36);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "✎ Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Crimson;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(276, 185);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 36);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "✕ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.SlateGray;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(404, 185);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(115, 36);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "↻ Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTimKiem.Location = new Point(20, 238);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(80, 21);
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtTimKiem.Location = new Point(108, 235);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập Mã SV, Họ tên hoặc Khoa...";
            txtTimKiem.Size = new Size(672, 29);
            txtTimKiem.TabIndex = 5;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            headerStyle.BackColor = Color.FromArgb(0, 120, 215);
            headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvSinhVien.ColumnHeadersHeight = 34;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.Location = new Point(20, 278);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(760, 220);
            dgvSinhVien.TabIndex = 6;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            dgvSinhVien.CellFormatting += dgvSinhVien_CellFormatting;
            // 
            // lblTongSo
            // 
            lblTongSo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongSo.AutoSize = true;
            lblTongSo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTongSo.ForeColor = Color.DodgerBlue;
            lblTongSo.Location = new Point(20, 510);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(155, 21);
            lblTongSo.Text = "Tổng số sinh viên: 0";
            // 
            // lblThongKeKhoa
            // 
            lblThongKeKhoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblThongKeKhoa.AutoSize = true;
            lblThongKeKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblThongKeKhoa.ForeColor = Color.DimGray;
            lblThongKeKhoa.Location = new Point(20, 535);
            lblThongKeKhoa.Name = "lblThongKeKhoa";
            lblThongKeKhoa.Size = new Size(140, 20);
            lblThongKeKhoa.Text = "Thống kê theo Khoa:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 570);
            Controls.Add(lblThongKeKhoa);
            Controls.Add(lblTongSo);
            Controls.Add(dgvSinhVien);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThem);
            Controls.Add(grpThongTin);
            MinimumSize = new Size(760, 520);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sinh Viên";
            Load += Form1_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private RadioButton radNam;
        private RadioButton radNu;
        private Label lblDiemTB;
        private TextBox txtDiemTB;
        private Label lblKhoa;
        private ComboBox cboKhoa;
        private Button btnThem;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvSinhVien;
        private Label lblTongSo;
        private Label lblThongKeKhoa;
    }
}