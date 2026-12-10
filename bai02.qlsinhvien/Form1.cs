
using System.ComponentModel;
namespace bai02.qlsinhvien
{
    public partial class Form1 : Form
    {
        private List<SinhVien> danhSachSV = new List<SinhVien>();
        private SinhVien? sinhVienDangChon = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Khởi tạo danh sách Khoa
            cboKhoa.Items.AddRange(new string[]
            {
                "Công nghệ thông tin",
                "Quản trị kinh doanh",
                "Kỹ thuật Công trình",
                "Ngôn ngữ Anh",
                "Tài chính - Ngân hàng"
            });
            cboKhoa.SelectedIndex = 0;

            // Dữ liệu mẫu giống hình minh họa
            danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
            danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
            danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cương", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình", DiemTB = null });

            HienThiDanhSach(danhSachSV);
        }

        // 1. Hiển thị danh sách lên DataGridView bằng BindingList<SinhVien>
        private void HienThiDanhSach(List<SinhVien> ds)
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = new BindingList<SinhVien>(ds);

            dgvSinhVien.Columns["MaSV"].HeaderText = "Mã SV";
            dgvSinhVien.Columns["HoTen"].HeaderText = "Họ và Tên";
            dgvSinhVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvSinhVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvSinhVien.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvSinhVien.Columns["Khoa"].HeaderText = "Khoa";
            dgvSinhVien.Columns["DiemTB"].HeaderText = "Điểm TB";

            dgvSinhVien.ClearSelection();
            CapNhatThongKe();
        }

        // 6. Hiển thị "Chưa có" khi DiemTB == null
        private void dgvSinhVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSinhVien.Columns[e.ColumnIndex].Name == "DiemTB" && e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
        }

        // 7. Cập nhật tổng số và thống kê theo Khoa bằng LINQ GroupBy
        private void CapNhatThongKe()
        {
            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";

            if (danhSachSV.Count == 0)
            {
                lblThongKeKhoa.Text = "Thống kê theo Khoa: Chưa có dữ liệu";
                return;
            }

            var thongKe = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .Select(g => $"{g.Key}: {g.Count()}");

            lblThongKeKhoa.Text = "Thống kê theo Khoa: " + string.Join("  |  ", thongKe);
        }

        // Hàm kiểm tra dữ liệu đầu vào (dùng chung cho Thêm & Sửa)
        private bool KiemTraHopLe(bool kiemTraTrungMa, out double? diemTB)
        {
            diemTB = null;

            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Mã SV không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (kiemTraTrungMa && danhSachSV.Any(sv => sv.MaSV.Equals(txtMaSV.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã SV đã tồn tại trong danh sách!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Họ và tên không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (cboKhoa.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboKhoa.Text))
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng 0 đến 10!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }
                diemTB = diem;
            }

            return true;
        }

        private void LamMoiO()
        {
            txtMaSV.Clear();
            txtMaSV.ReadOnly = false;
            txtHoTen.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            radNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            txtDiemTB.Clear();
            sinhVienDangChon = null;
            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        // 2. Thêm sinh viên
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraHopLe(true, out double? diemTB)) return;

            SinhVien svMoi = new SinhVien
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = radNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.SelectedItem!.ToString()!,
                DiemTB = diemTB
            };

            danhSachSV.Add(svMoi);
            LocVaHienThi();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiO();
        }

        // 3a. Click chọn 1 dòng -> đổ ngược lên các ô nhập và khóa Mã SV
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is SinhVien sv)
            {
                sinhVienDangChon = sv;
                txtMaSV.Text = sv.MaSV;
                txtMaSV.ReadOnly = true; // Không cho sửa Mã SV
                txtHoTen.Text = sv.HoTen;
                dtpNgaySinh.Value = sv.NgaySinh;
                radNam.Checked = sv.GioiTinh == "Nam";
                radNu.Checked = sv.GioiTinh == "Nữ";
                cboKhoa.SelectedItem = sv.Khoa;
                txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "";
            }
        }

        // 3b. Cập nhật sinh viên
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (sinhVienDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraHopLe(false, out double? diemTB)) return;

            sinhVienDangChon.HoTen = txtHoTen.Text.Trim();
            sinhVienDangChon.NgaySinh = dtpNgaySinh.Value;
            sinhVienDangChon.GioiTinh = radNam.Checked ? "Nam" : "Nữ";
            sinhVienDangChon.Khoa = cboKhoa.SelectedItem!.ToString()!;
            sinhVienDangChon.DiemTB = diemTB;

            LocVaHienThi();
            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiO();
        }

        // 4. Xóa sinh viên
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (sinhVienDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{sinhVienDangChon.HoTen}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                danhSachSV.Remove(sinhVienDangChon);
                LocVaHienThi();
                LamMoiO();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiO();
        }

        // 5. Tìm kiếm theo thời gian thực (Mã SV, Họ tên hoặc Khoa)
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LocVaHienThi();
        }

        private void LocVaHienThi()
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                HienThiDanhSach(danhSachSV);
            }
            else
            {
                var ketQua = danhSachSV.Where(sv =>
                    sv.MaSV.ToLower().Contains(tuKhoa) ||
                    sv.HoTen.ToLower().Contains(tuKhoa) ||
                    sv.Khoa.ToLower().Contains(tuKhoa)
                ).ToList();

                HienThiDanhSach(ketQua);
            }
        }
    }
}