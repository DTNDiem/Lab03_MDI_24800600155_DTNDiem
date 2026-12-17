
namespace Bai01_HethongQLSV_MDI
{
    partial class FormQuanLyKhoaHoc
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblMaKhoaHoc;
        private Label lblTenKhoaHoc;
        private Label lblSoTinChi;
        private Label lblDanhSach;

        private TextBox txtMaKhoaHoc;
        private TextBox txtTenKhoaHoc;

        private NumericUpDown nudSoTinChi;
        private Button btnThem;
        private ListBox lstDanhSachKhoaHoc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMaKhoaHoc = new Label();
            lblTenKhoaHoc = new Label();
            lblSoTinChi = new Label();
            lblDanhSach = new Label();
            txtMaKhoaHoc = new TextBox();
            txtTenKhoaHoc = new TextBox();
            nudSoTinChi = new NumericUpDown();
            btnThem = new Button();
            lstDanhSachKhoaHoc = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            SuspendLayout();
            // 
            // lblMaKhoaHoc
            // 
            lblMaKhoaHoc.AutoSize = true;
            lblMaKhoaHoc.Location = new Point(30, 30);
            lblMaKhoaHoc.Name = "lblMaKhoaHoc";
            lblMaKhoaHoc.Size = new Size(76, 15);
            lblMaKhoaHoc.TabIndex = 0;
            lblMaKhoaHoc.Text = "Mã khóa học";
            // 
            // lblTenKhoaHoc
            // 
            lblTenKhoaHoc.AutoSize = true;
            lblTenKhoaHoc.Location = new Point(30, 75);
            lblTenKhoaHoc.Name = "lblTenKhoaHoc";
            lblTenKhoaHoc.Size = new Size(78, 15);
            lblTenKhoaHoc.TabIndex = 2;
            lblTenKhoaHoc.Text = "Tên khóa học";
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(30, 120);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(56, 15);
            lblSoTinChi.TabIndex = 4;
            lblSoTinChi.Text = "Số tín chỉ";
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDanhSach.Location = new Point(30, 180);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(136, 17);
            lblDanhSach.TabIndex = 7;
            lblDanhSach.Text = "Danh sách khóa học:";
            // 
            // txtMaKhoaHoc
            // 
            txtMaKhoaHoc.Location = new Point(150, 27);
            txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            txtMaKhoaHoc.Size = new Size(350, 23);
            txtMaKhoaHoc.TabIndex = 1;
            // 
            // txtTenKhoaHoc
            // 
            txtTenKhoaHoc.Location = new Point(150, 72);
            txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            txtTenKhoaHoc.Size = new Size(350, 23);
            txtTenKhoaHoc.TabIndex = 3;
            // 
            // nudSoTinChi
            // 
            nudSoTinChi.Location = new Point(150, 117);
            nudSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(120, 23);
            nudSoTinChi.TabIndex = 5;
            nudSoTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Lime;
            btnThem.Location = new Point(300, 115);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(120, 35);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // lstDanhSachKhoaHoc
            // 
            lstDanhSachKhoaHoc.Location = new Point(30, 215);
            lstDanhSachKhoaHoc.Name = "lstDanhSachKhoaHoc";
            lstDanhSachKhoaHoc.Size = new Size(510, 199);
            lstDanhSachKhoaHoc.TabIndex = 8;
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 480);
            Controls.Add(lblMaKhoaHoc);
            Controls.Add(txtMaKhoaHoc);
            Controls.Add(lblTenKhoaHoc);
            Controls.Add(txtTenKhoaHoc);
            Controls.Add(lblSoTinChi);
            Controls.Add(nudSoTinChi);
            Controls.Add(btnThem);
            Controls.Add(lblDanhSach);
            Controls.Add(lstDanhSachKhoaHoc);
            Name = "FormQuanLyKhoaHoc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khóa học";
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
