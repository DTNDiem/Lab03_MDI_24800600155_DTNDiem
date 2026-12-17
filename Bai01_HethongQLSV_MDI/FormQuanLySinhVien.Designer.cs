
namespace Bai01_HethongQLSV_MDI
{
    partial class FormQuanLySinhVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            grpThongTinSV = new GroupBox();
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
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
            lblTongSoSV = new Label();
            grpThongTinSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            // grpThongTinSV
            grpThongTinSV.Controls.Add(lblMaSV);
            grpThongTinSV.Controls.Add(txtMaSV);
            grpThongTinSV.Controls.Add(lblHoTen);
            grpThongTinSV.Controls.Add(txtHoTen);
            grpThongTinSV.Controls.Add(lblNgaySinh);
            grpThongTinSV.Controls.Add(dtpNgaySinh);
            grpThongTinSV.Controls.Add(lblGioiTinh);
            grpThongTinSV.Controls.Add(radioButton1);
            grpThongTinSV.Controls.Add(radioButton2);
            grpThongTinSV.Controls.Add(lblDiemTB);
            grpThongTinSV.Controls.Add(txtDiemTB);
            grpThongTinSV.Controls.Add(lblKhoa);
            grpThongTinSV.Controls.Add(cboKhoa);
            grpThongTinSV.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThongTinSV.Location = new Point(25, 15);
            grpThongTinSV.Name = "grpThongTinSV";
            grpThongTinSV.Size = new Size(850, 160);
            grpThongTinSV.TabIndex = 0;
            grpThongTinSV.TabStop = false;
            grpThongTinSV.Text = "Thông tin sinh viên";

            // lblMaSV
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(20, 40);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(66, 23);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã SV:";

            // txtMaSV
            txtMaSV.Location = new Point(120, 37);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(250, 30);
            txtMaSV.TabIndex = 1;

            // lblHoTen
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(400, 40);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(92, 23);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ và tên:";

            // txtHoTen
            txtHoTen.Location = new Point(490, 37);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(330, 30);
            txtHoTen.TabIndex = 3;

            // lblNgaySinh
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(20, 90);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(94, 23);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";

            // dtpNgaySinh
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(120, 87);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(250, 30);
            dtpNgaySinh.TabIndex = 5;

            // lblGioiTinh
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(400, 90);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(85, 23);
            lblGioiTinh.TabIndex = 6;
            lblGioiTinh.Text = "Giới tính:";

            // radioButton1
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(490, 87);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(69, 27);
            radioButton1.TabIndex = 7;
            radioButton1.Text = "Nam";

            // radioButton2
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(565, 87);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(55, 27);
            radioButton2.TabIndex = 8;
            radioButton2.Text = "Nữ";

            // lblDiemTB
            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(640, 90);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(84, 23);
            lblDiemTB.TabIndex = 9;
            lblDiemTB.Text = "Điểm TB:";

            // txtDiemTB
            txtDiemTB.Location = new Point(723, 87);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(97, 30);
            txtDiemTB.TabIndex = 10;

            // lblKhoa
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(20, 130);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(55, 23);
            lblKhoa.TabIndex = 11;
            lblKhoa.Text = "Khoa:";

            // cboKhoa
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Location = new Point(120, 127);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(250, 31);
            cboKhoa.TabIndex = 12;

            // btnThem
            btnThem.BackColor = Color.Green;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(35, 195);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(130, 45);
            btnThem.TabIndex = 1;
            btnThem.Text = "✚ Thêm";
            btnThem.UseVisualStyleBackColor = false;

            // btnCapNhat
            btnCapNhat.BackColor = Color.Blue;
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(190, 195);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(140, 45);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "✎ Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = false;

            // btnXoa
            btnXoa.BackColor = Color.Firebrick;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(355, 195);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(130, 45);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "✖ Xóa";
            btnXoa.UseVisualStyleBackColor = false;

            // btnLamMoi
            btnLamMoi.BackColor = Color.DimGray;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(510, 195);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(140, 45);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "↻ Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = false;

            // lblTimKiem
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTimKiem.Location = new Point(35, 265);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(120, 23);
            lblTimKiem.TabIndex = 5;
            lblTimKiem.Text = "🔍 Tìm kiếm:";

            // txtTimKiem
            txtTimKiem.Location = new Point(155, 263);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã SV hoặc họ tên...";
            txtTimKiem.Size = new Size(400, 27);
            txtTimKiem.TabIndex = 6;

            // dgvSinhVien
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.RoyalBlue;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSinhVien.ColumnHeadersHeight = 35;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.Location = new Point(35, 310);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.RowTemplate.Height = 30;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(840, 190);
            dgvSinhVien.TabIndex = 7;

            // lblTongSoSV
            lblTongSoSV.AutoSize = true;
            lblTongSoSV.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongSoSV.ForeColor = Color.RoyalBlue;
            lblTongSoSV.Location = new Point(35, 515);
            lblTongSoSV.Name = "lblTongSoSV";
            lblTongSoSV.Size = new Size(188, 25);
            lblTongSoSV.TabIndex = 8;
            lblTongSoSV.Text = "Tổng số sinh viên: 0";

            // FormQuanLySinhVien
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(910, 560);
            Controls.Add(grpThongTinSV);
            Controls.Add(btnThem);
            Controls.Add(btnCapNhat);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(dgvSinhVien);
            Controls.Add(lblTongSoSV);
            Name = "FormQuanLySinhVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sinh Viên";
            grpThongTinSV.ResumeLayout(false);
            grpThongTinSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private GroupBox grpThongTinSV;
        private Label lblMaSV;
        private Label lblHoTen;
        private Label lblNgaySinh;
        private Label lblGioiTinh;
        private Label lblDiemTB;
        private Label lblKhoa;

        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private TextBox txtDiemTB;
        private DateTimePicker dtpNgaySinh;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private ComboBox cboKhoa;

        private Button btnThem;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnLamMoi;

        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvSinhVien;
        private Label lblTongSoSV;
    }
}
