namespace QuanLyHuyChuong
{
    partial class FrmMain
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNoiDung = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVanDongVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHuyChuong = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.dgvBangXepHang = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangXepHang)).BeginInit();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.Add(this.mnuChucNang);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(700, 24);
            //
            // mnuChucNang
            //
            this.mnuChucNang.DropDownItems.Add(this.mnuNoiDung);
            this.mnuChucNang.DropDownItems.Add(this.mnuVanDongVien);
            this.mnuChucNang.DropDownItems.Add(this.mnuHuyChuong);
            this.mnuChucNang.Name = "mnuChucNang";
            this.mnuChucNang.Text = "Chức năng";
            //
            // mnuNoiDung
            //
            this.mnuNoiDung.Name = "mnuNoiDung";
            this.mnuNoiDung.Text = "Thêm nội dung thi đấu";
            this.mnuNoiDung.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuNoiDung.Click += new System.EventHandler(this.mnuNoiDung_Click);
            //
            // mnuVanDongVien
            //
            this.mnuVanDongVien.Name = "mnuVanDongVien";
            this.mnuVanDongVien.Text = "Quản lý vận động viên";
            this.mnuVanDongVien.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.mnuVanDongVien.Click += new System.EventHandler(this.mnuVanDongVien_Click);
            //
            // mnuHuyChuong
            //
            this.mnuHuyChuong.Name = "mnuHuyChuong";
            this.mnuHuyChuong.Text = "Ghi nhận huy chương";
            this.mnuHuyChuong.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.mnuHuyChuong.Click += new System.EventHandler(this.mnuHuyChuong_Click);
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Location = new System.Drawing.Point(205, 45);
            this.lblTieuDe.Text = "Bảng tổng sắp Huy Chương";
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.Red;
            //
            // dgvBangXepHang
            //
            this.dgvBangXepHang.Name = "dgvBangXepHang";
            this.dgvBangXepHang.Location = new System.Drawing.Point(25, 95);
            this.dgvBangXepHang.Size = new System.Drawing.Size(650, 335);
            this.dgvBangXepHang.AllowUserToAddRows = false;
            this.dgvBangXepHang.AllowUserToDeleteRows = false;
            this.dgvBangXepHang.ReadOnly = true;
            this.dgvBangXepHang.MultiSelect = false;
            this.dgvBangXepHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBangXepHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBangXepHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            //
            // FrmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.dgvBangXepHang);
            this.Name = "FrmMain";
            this.Text = "Bảng xếp hạng";
            this.MainMenuStrip = this.menuStrip1;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangXepHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNang;
        private System.Windows.Forms.ToolStripMenuItem mnuNoiDung;
        private System.Windows.Forms.ToolStripMenuItem mnuVanDongVien;
        private System.Windows.Forms.ToolStripMenuItem mnuHuyChuong;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.DataGridView dgvBangXepHang;
    }
}
