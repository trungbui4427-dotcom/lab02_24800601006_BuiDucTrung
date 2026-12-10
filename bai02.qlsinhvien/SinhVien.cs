using System;
using System.Collections.Generic;
using System.Text;

namespace bai02.qlsinhvien

{
    public class SinhVien
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "Nam";
        public string Khoa { get; set; } = string.Empty;
        public double? DiemTB { get; set; }

    }
}