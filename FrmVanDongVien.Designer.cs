namespace QuanLyHuyChuong
{
    partial class FrmVanDongVien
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.txtMaVDV = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTenVDV = new System.Windows.Forms.TextBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.radNam = new System.Windows.Forms.RadioButton();
            this.radNu = new System.Windows.Forms.RadioButton();
            this.lblQuocGia = new System.Windows.Forms.Label();
            this.cboQuocGia = new System.Windows.Forms.ComboBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvVanDongVien = new System.Windows.Forms.DataGridView();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVanDongVien)).BeginInit();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Location = new System.Drawing.Point(290, 15);
            this.lblTieuDe.Text = "Danh Sách Vận Động Viên";
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.Red;
            //
            // grpThongTin
            //
            this.grpThongTin.Controls.Add(this.lblMa);
            this.grpThongTin.Controls.Add(this.txtMaVDV);
            this.grpThongTin.Controls.Add(this.lblTen);
            this.grpThongTin.Controls.Add(this.txtTenVDV);
            this.grpThongTin.Controls.Add(this.lblGioiTinh);
            this.grpThongTin.Controls.Add(this.radNam);
            this.grpThongTin.Controls.Add(this.radNu);
            this.grpThongTin.Controls.Add(this.lblQuocGia);
            this.grpThongTin.Controls.Add(this.cboQuocGia);
            this.grpThongTin.Controls.Add(this.btnCapNhat);
            this.grpThongTin.Controls.Add(this.btnXoa);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Location = new System.Drawing.Point(12, 60);
            this.grpThongTin.Size = new System.Drawing.Size(320, 325);
            this.grpThongTin.Text = "Thông tin";
            //
            // lblMa
            //
            this.lblMa.Name = "lblMa";
            this.lblMa.Location = new System.Drawing.Point(15, 33);
            this.lblMa.Text = "Mã VĐV";
            this.lblMa.AutoSize = true;
            //
            // txtMaVDV
            //
            this.txtMaVDV.Name = "txtMaVDV";
            this.txtMaVDV.Location = new System.Drawing.Point(100, 30);
            this.txtMaVDV.Size = new System.Drawing.Size(110, 20);
            this.txtMaVDV.MaxLength = 10;
            //
            // lblTen
            //
            this.lblTen.Name = "lblTen";
            this.lblTen.Location = new System.Drawing.Point(15, 73);
            this.lblTen.Text = "Tên VĐV";
            this.lblTen.AutoSize = true;
            //
            // txtTenVDV
            //
            this.txtTenVDV.Name = "txtTenVDV";
            this.txtTenVDV.Location = new System.Drawing.Point(100, 70);
            this.txtTenVDV.Size = new System.Drawing.Size(200, 20);
            this.txtTenVDV.MaxLength = 100;
            //
            // lblGioiTinh
            //
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Location = new System.Drawing.Point(15, 112);
            this.lblGioiTinh.Text = "Giới tính";
            this.lblGioiTinh.AutoSize = true;
            //
            // radNam
            //
            this.radNam.Name = "radNam";
            this.radNam.Location = new System.Drawing.Point(100, 110);
            this.radNam.Size = new System.Drawing.Size(55, 17);
            this.radNam.Text = "Nam";
            this.radNam.AutoSize = true;
            //
            // radNu
            //
            this.radNu.Name = "radNu";
            this.radNu.Location = new System.Drawing.Point(175, 110);
            this.radNu.Size = new System.Drawing.Size(50, 17);
            this.radNu.Text = "Nữ";
            this.radNu.AutoSize = true;
            this.radNu.Checked = true;
            this.radNu.TabStop = true;
            //
            // lblQuocGia
            //
            this.lblQuocGia.Name = "lblQuocGia";
            this.lblQuocGia.Location = new System.Drawing.Point(15, 158);
            this.lblQuocGia.Text = "Quốc gia";
            this.lblQuocGia.AutoSize = true;
            //
            // cboQuocGia
            //
            this.cboQuocGia.Name = "cboQuocGia";
            this.cboQuocGia.Location = new System.Drawing.Point(100, 155);
            this.cboQuocGia.Size = new System.Drawing.Size(200, 21);
            this.cboQuocGia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // btnCapNhat
            //
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Location = new System.Drawing.Point(40, 205);
            this.btnCapNhat.Size = new System.Drawing.Size(90, 28);
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            //
            // btnXoa
            //
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(160, 205);
            this.btnXoa.Size = new System.Drawing.Size(90, 28);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // dgvVanDongVien
            //
            this.dgvVanDongVien.Name = "dgvVanDongVien";
            this.dgvVanDongVien.Location = new System.Drawing.Point(345, 66);
            this.dgvVanDongVien.Size = new System.Drawing.Size(463, 319);
            this.dgvVanDongVien.AllowUserToAddRows = false;
            this.dgvVanDongVien.AllowUserToDeleteRows = false;
            this.dgvVanDongVien.ReadOnly = true;
            this.dgvVanDongVien.MultiSelect = false;
            this.dgvVanDongVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVanDongVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVanDongVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVanDongVien_CellClick);
            //
            // FrmVanDongVien
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.ClientSize = new System.Drawing.Size(820, 400);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.dgvVanDongVien);
            this.Name = "FrmVanDongVien";
            this.Text = "Quản lý vận động viên";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Load += new System.EventHandler(this.FrmVanDongVien_Load);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVanDongVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaVDV;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenVDV;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.RadioButton radNam;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.Label lblQuocGia;
        private System.Windows.Forms.ComboBox cboQuocGia;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvVanDongVien;
    }
}
