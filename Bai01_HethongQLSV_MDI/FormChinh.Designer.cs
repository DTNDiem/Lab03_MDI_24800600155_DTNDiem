
namespace Bai01_HethongQLSV_MDI
{
    partial class FormChinh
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
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuMoSinhVien = new ToolStripMenuItem();
            mnuMoKhoaHoc = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuCuaSo = new ToolStripMenuItem();
            mnuSapXepTang = new ToolStripMenuItem();
            mnuSapXepNgang = new ToolStripMenuItem();
            mnuSapXepDoc = new ToolStripMenuItem();
            mnuDongTatCa = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuCuaSo });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            // mnuHeThong
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuMoSinhVien, mnuMoKhoaHoc, new ToolStripSeparator(), mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(72, 20);
            mnuHeThong.Text = "Hệ thống";

            // mnuMoSinhVien
            mnuMoSinhVien.Name = "mnuMoSinhVien";
            mnuMoSinhVien.Size = new Size(180, 22);
            mnuMoSinhVien.Text = "Quản lý sinh viên";
            mnuMoSinhVien.Click += mnuMoSinhVien_Click;

            // mnuMoKhoaHoc
            mnuMoKhoaHoc.Name = "mnuMoKhoaHoc";
            mnuMoKhoaHoc.Size = new Size(180, 22);
            mnuMoKhoaHoc.Text = "Quản lý khóa học";
            mnuMoKhoaHoc.Click += mnuMoKhoaHoc_Click;

            // mnuThoat
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Shift | Keys.F4;
            mnuThoat.Size = new Size(180, 22);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;

            // mnuCuaSo
            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[] { mnuSapXepTang, mnuSapXepNgang, mnuSapXepDoc, new ToolStripSeparator(), mnuDongTatCa });
            mnuCuaSo.Name = "mnuCuaSo";
            mnuCuaSo.Size = new Size(56, 20);
            mnuCuaSo.Text = "Cửa sổ";

            // mnuSapXepTang
            mnuSapXepTang.Name = "mnuSapXepTang";
            mnuSapXepTang.Size = new Size(180, 22);
            mnuSapXepTang.Text = "Sắp xếp tầng";
            mnuSapXepTang.Click += mnuSapXepTang_Click;

            // mnuSapXepNgang
            mnuSapXepNgang.Name = "mnuSapXepNgang";
            mnuSapXepNgang.Size = new Size(180, 22);
            mnuSapXepNgang.Text = "Sắp xếp ngang";
            mnuSapXepNgang.Click += mnuSapXepNgang_Click;

            // mnuSapXepDoc
            mnuSapXepDoc.Name = "mnuSapXepDoc";
            mnuSapXepDoc.Size = new Size(180, 22);
            mnuSapXepDoc.Text = "Sắp xếp dọc";
            mnuSapXepDoc.Click += mnuSapXepDoc_Click;

            // mnuDongTatCa
            mnuDongTatCa.Name = "mnuDongTatCa";
            mnuDongTatCa.Size = new Size(180, 22);
            mnuDongTatCa.Text = "Đóng tất cả";
            mnuDongTatCa.Click += mnuDongTatCa_Click;

            // FormChinh
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý - HUTECH";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuMoSinhVien;
        private ToolStripMenuItem mnuMoKhoaHoc;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuCuaSo;
        private ToolStripMenuItem mnuSapXepTang;
        private ToolStripMenuItem mnuSapXepNgang;
        private ToolStripMenuItem mnuSapXepDoc;
        private ToolStripMenuItem mnuDongTatCa;
    }
}
