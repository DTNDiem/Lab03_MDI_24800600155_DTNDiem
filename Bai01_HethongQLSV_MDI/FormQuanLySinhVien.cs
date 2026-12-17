
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Bai01_HethongQLSV_MDI
{
    public partial class FormQuanLySinhVien : Form
    {
        private List<SinhVien> danhSachSV = new List<SinhVien>();

        public FormQuanLySinhVien()
        {
            InitializeComponent();

            btnThem.Click += btnThem_Click;
            btnCapNhat.Click += btnCapNhat_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

            cboKhoa.Items.AddRange(new object[]
            {
                "Công nghệ thông tin",
                "Quản trị kinh doanh",
                "Kế toán",
                "Ngôn ngữ Anh"
            });

            radioButton1.Checked = true;

            HienThiDanhSach();
        }

        private void HienThiDanhSach()
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = danhSachSV.ToList();

            lblTongSoSV.Text = "Tổng số sinh viên: " + danhSachSV.Count;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên và họ tên!");
                return;
            }

            if (danhSachSV.Any(sv => sv.MaSV == txtMaSV.Text.Trim()))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!");
                return;
            }

            double diem;
            double? diemTB = null;

            if (txtDiemTB.Text.Trim() != "")
            {
                if (!double.TryParse(txtDiemTB.Text, out diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm trung bình phải từ 0 đến 10!");
                    return;
                }

                diemTB = diem;
            }

            string gioiTinh = radioButton1.Checked ? "Nam" : "Nữ";

            SinhVien sv = new SinhVien(
                txtMaSV.Text.Trim(),
                txtHoTen.Text.Trim(),
                dtpNgaySinh.Value,
                gioiTinh,
                diemTB,
                cboKhoa.Text
            );

            danhSachSV.Add(sv);
            HienThiDanhSach();
            LamMoi();

            MessageBox.Show("Thêm sinh viên thành công!");
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();

            SinhVien? sv = danhSachSV.FirstOrDefault(x => x.MaSV == maSV);

            if (sv == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật!");
                return;
            }

            double diem;
            double? diemTB = null;

            if (txtDiemTB.Text.Trim() != "")
            {
                if (!double.TryParse(txtDiemTB.Text, out diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm trung bình phải từ 0 đến 10!");
                    return;
                }

                diemTB = diem;
            }

            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value;
            sv.GioiTinh = radioButton1.Checked ? "Nam" : "Nữ";
            sv.DiemTB = diemTB;
            sv.Khoa = cboKhoa.Text;

            HienThiDanhSach();
            LamMoi();

            MessageBox.Show("Cập nhật sinh viên thành công!");
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();

            SinhVien? sv = danhSachSV.FirstOrDefault(x => x.MaSV == maSV);

            if (sv == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                danhSachSV.Remove(sv);
                HienThiDanhSach();
                LamMoi();
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();

            dtpNgaySinh.Value = DateTime.Today;

            radioButton1.Checked = true;
            radioButton2.Checked = false;

            cboKhoa.SelectedIndex = -1;

            txtTimKiem.Clear();

            dgvSinhVien.ClearSelection();

            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            var ketQua = danhSachSV
                .Where(sv => sv.MaSV.ToLower().Contains(tuKhoa)
                || sv.HoTen.ToLower().Contains(tuKhoa))
                .ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = ketQua;
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            SinhVien? sv = dgvSinhVien.Rows[e.RowIndex].DataBoundItem as SinhVien;

            if (sv == null)
                return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;

            radioButton1.Checked = sv.GioiTinh == "Nam";
            radioButton2.Checked = sv.GioiTinh == "Nữ";

            txtDiemTB.Text = sv.DiemTB?.ToString() ?? "";
            cboKhoa.Text = sv.Khoa;
        }
    }
}
