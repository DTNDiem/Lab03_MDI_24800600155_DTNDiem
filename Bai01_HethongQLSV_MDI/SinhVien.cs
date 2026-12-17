
using System;

namespace Bai01_HethongQLSV_MDI
{
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public double? DiemTB { get; set; }
        public string Khoa { get; set; }

        public SinhVien(string maSV, string hoTen, DateTime ngaySinh,
            string gioiTinh, double? diemTB, string khoa)
        {
            MaSV = maSV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            DiemTB = diemTB;
            Khoa = khoa;
        }
    }
}
