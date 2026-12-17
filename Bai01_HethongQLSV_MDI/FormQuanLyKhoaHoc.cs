
using System;
using System.Windows.Forms;

namespace Bai01_HethongQLSV_MDI
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaKhoaHoc.Text.Trim();
            string ten = txtTenKhoaHoc.Text.Trim();

            if (ma == "" || ten == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            lstDanhSachKhoaHoc.Items.Add(
                ma + " - " + ten + " - " +
                nudSoTinChi.Value + " tín chỉ"
            );

            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            nudSoTinChi.Value = 1;
            txtMaKhoaHoc.Focus();
        }
    }
}
