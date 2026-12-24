namespace QuanLyHuyChuong
{
    partial class FrmHuyChuong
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
            this.grpGhiNhan = new System.Windows.Forms.GroupBox();
            this.lblVDV = new System.Windows.Forms.Label();
            this.cboVanDongVien = new System.Windows.Forms.ComboBox();
            this.lblQuocTich = new System.Windows.Forms.Label();
            this.txtQuocTich = new System.Windows.Forms.TextBox();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.cboNoiDung = new System.Windows.Forms.ComboBox();
            this.lblMonThi = new System.Windows.Forms.Label();
            this.txtMonThi = new System.Windows.Forms.TextBox();
            this.lblHuyChuong = new System.Windows.Forms.Label();
            this.cboHuyChuong = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.grpGhiNhan.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Location = new System.Drawing.Point(200, 15);
            this.lblTieuDe.Text = "Thành tích Huy Chương";
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.Red;
            //
            // grpGhiNhan
            //
            this.grpGhiNhan.Controls.Add(this.lblVDV);
            this.grpGhiNhan.Controls.Add(this.cboVanDongVien);
            this.grpGhiNhan.Controls.Add(this.lblQuocTich);
            this.grpGhiNhan.Controls.Add(this.txtQuocTich);
            this.grpGhiNhan.Controls.Add(this.lblNoiDung);
            this.grpGhiNhan.Controls.Add(this.cboNoiDung);
            this.grpGhiNhan.Controls.Add(this.lblMonThi);
            this.grpGhiNhan.Controls.Add(this.txtMonThi);
            this.grpGhiNhan.Controls.Add(this.lblHuyChuong);
            this.grpGhiNhan.Controls.Add(this.cboHuyChuong);
            this.grpGhiNhan.Name = "grpGhiNhan";
            this.grpGhiNhan.Location = new System.Drawing.Point(20, 60);
            this.grpGhiNhan.Size = new System.Drawing.Size(600, 190);
            this.grpGhiNhan.Text = "Ghi nhận huy chương";
            //
            // lblVDV
            //
            this.lblVDV.Name = "lblVDV";
            this.lblVDV.Location = new System.Drawing.Point(15, 38);
            this.lblVDV.Text = "Vận động viên";
            this.lblVDV.AutoSize = true;
            //
            // cboVanDongVien
            //
            this.cboVanDongVien.Name = "cboVanDongVien";
            this.cboVanDongVien.Location = new System.Drawing.Point(125, 35);
            this.cboVanDongVien.Size = new System.Drawing.Size(200, 21);
            this.cboVanDongVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVanDongVien.SelectedIndexChanged += new System.EventHandler(this.cboVanDongVien_SelectedIndexChanged);
            //
            // lblQuocTich
            //
            this.lblQuocTich.Name = "lblQuocTich";
            this.lblQuocTich.Location = new System.Drawing.Point(340, 38);
            this.lblQuocTich.Text = "Quốc tịch";
            this.lblQuocTich.AutoSize = true;
            //
            // txtQuocTich
            //
            this.txtQuocTich.Name = "txtQuocTich";
            this.txtQuocTich.Location = new System.Drawing.Point(410, 35);
            this.txtQuocTich.Size = new System.Drawing.Size(170, 20);
            this.txtQuocTich.ReadOnly = true;
            //
            // lblNoiDung
            //
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Location = new System.Drawing.Point(15, 88);
            this.lblNoiDung.Text = "Nội dung thi đấu";
            this.lblNoiDung.AutoSize = true;
            //
            // cboNoiDung
            //
            this.cboNoiDung.Name = "cboNoiDung";
            this.cboNoiDung.Location = new System.Drawing.Point(125, 85);
            this.cboNoiDung.Size = new System.Drawing.Size(200, 21);
            this.cboNoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNoiDung.SelectedIndexChanged += new System.EventHandler(this.cboNoiDung_SelectedIndexChanged);
            //
            // lblMonThi
            //
            this.lblMonThi.Name = "lblMonThi";
            this.lblMonThi.Location = new System.Drawing.Point(340, 88);
            this.lblMonThi.Text = "Môn thi";
            this.lblMonThi.AutoSize = true;
            //
            // txtMonThi
            //
            this.txtMonThi.Name = "txtMonThi";
            this.txtMonThi.Location = new System.Drawing.Point(410, 85);
            this.txtMonThi.Size = new System.Drawing.Size(170, 20);
            this.txtMonThi.ReadOnly = true;
            //
            // lblHuyChuong
            //
            this.lblHuyChuong.Name = "lblHuyChuong";
            this.lblHuyChuong.Location = new System.Drawing.Point(15, 138);
            this.lblHuyChuong.Text = "Huy chương";
            this.lblHuyChuong.AutoSize = true;
            //
            // cboHuyChuong
            //
            this.cboHuyChuong.Name = "cboHuyChuong";
            this.cboHuyChuong.Location = new System.Drawing.Point(125, 135);
            this.cboHuyChuong.Size = new System.Drawing.Size(200, 21);
            this.cboHuyChuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // btnThem
            //
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(270, 265);
            this.btnThem.Size = new System.Drawing.Size(100, 32);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // FrmHuyChuong
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.ClientSize = new System.Drawing.Size(640, 320);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpGhiNhan);
            this.Controls.Add(this.btnThem);
            this.Name = "FrmHuyChuong";
            this.Text = "Ghi nhận huy chương";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Load += new System.EventHandler(this.FrmHuyChuong_Load);
            this.grpGhiNhan.ResumeLayout(false);
            this.grpGhiNhan.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpGhiNhan;
        private System.Windows.Forms.Label lblVDV;
        private System.Windows.Forms.ComboBox cboVanDongVien;
        private System.Windows.Forms.Label lblQuocTich;
        private System.Windows.Forms.TextBox txtQuocTich;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.ComboBox cboNoiDung;
        private System.Windows.Forms.Label lblMonThi;
        private System.Windows.Forms.TextBox txtMonThi;
        private System.Windows.Forms.Label lblHuyChuong;
        private System.Windows.Forms.ComboBox cboHuyChuong;
        private System.Windows.Forms.Button btnThem;
    }
}
