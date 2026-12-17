
using System;
using System.Linq;
using System.Windows.Forms;

namespace Bai01_HethongQLSV_MDI
{
    public partial class FormChinh : Form
    {
        public FormChinh()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.MdiChildActivate += FormChinh_MdiChildActivate;
            this.FormClosing += FormChinh_FormClosing;
            this.menuStrip1.MdiWindowListItem = this.mnuCuaSo;
        }

        private void MoFormKhongTrung<T>() where T : Form, new()
        {
            foreach (Form formCon in this.MdiChildren)
            {
                if (formCon is T)
                {
                    formCon.Activate();
                    return;
                }
            }
            T formMoi = new T();
            formMoi.MdiParent = this;
            formMoi.Show();
        }

        private void mnuMoSinhVien_Click(object? sender, EventArgs e)
        {
            MoFormKhongTrung<FormQuanLySinhVien>();
        }

        private void mnuMoKhoaHoc_Click(object? sender, EventArgs e)
        {
            MoFormKhongTrung<FormQuanLyKhoaHoc>();
        }

        private bool KiemTraCoCuaSoDangMo()
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("Chưa có cửa sổ nào để sắp xếp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void mnuSapXepTang_Click(object? sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuSapXepNgang_Click(object? sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuSapXepDoc_Click(object? sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuDongTatCa_Click(object? sender, EventArgs e)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("Không có cửa sổ nào đang mở!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn đóng tất cả {this.MdiChildren.Length} cửa sổ đang mở?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                foreach (Form formCon in this.MdiChildren.ToList())
                {
                    formCon.Close();
                }
            }
        }

        private void mnuThoat_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void FormChinh_MdiChildActivate(object? sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
                this.Text = "Hệ Thống Quản Lý - HUTECH | Đang xem: " + this.ActiveMdiChild.Text;
            else
                this.Text = "Hệ Thống Quản Lý - HUTECH";
        }

        private void FormChinh_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (this.MdiChildren.Length > 0)
            {
                DialogResult ketQua = MessageBox.Show(
                    "Vẫn còn cửa sổ đang mở. Bạn có chắc muốn thoát ứng dụng?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (ketQua == DialogResult.No)
                    e.Cancel = true;
            }
        }
    }
}
