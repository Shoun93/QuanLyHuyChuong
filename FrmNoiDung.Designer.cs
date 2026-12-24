namespace QuanLyHuyChuong
{
    partial class FrmNoiDung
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
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTenNoiDung = new System.Windows.Forms.TextBox();
            this.lblMon = new System.Windows.Forms.Label();
            this.txtMonThi = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Location = new System.Drawing.Point(110, 20);
            this.lblTieuDe.Text = "Nội dung thi đấu";
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.Red;
            //
            // lblTen
            //
            this.lblTen.Name = "lblTen";
            this.lblTen.Location = new System.Drawing.Point(20, 78);
            this.lblTen.Text = "Tên nội dung";
            this.lblTen.AutoSize = true;
            //
            // txtTenNoiDung
            //
            this.txtTenNoiDung.Name = "txtTenNoiDung";
            this.txtTenNoiDung.Location = new System.Drawing.Point(120, 75);
            this.txtTenNoiDung.Size = new System.Drawing.Size(270, 20);
            this.txtTenNoiDung.MaxLength = 100;
            //
            // lblMon
            //
            this.lblMon.Name = "lblMon";
            this.lblMon.Location = new System.Drawing.Point(20, 123);
            this.lblMon.Text = "Môn thi";
            this.lblMon.AutoSize = true;
            //
            // txtMonThi
            //
            this.txtMonThi.Name = "txtMonThi";
            this.txtMonThi.Location = new System.Drawing.Point(120, 120);
            this.txtMonThi.Size = new System.Drawing.Size(270, 20);
            this.txtMonThi.MaxLength = 50;
            //
            // btnThem
            //
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(120, 165);
            this.btnThem.Size = new System.Drawing.Size(95, 30);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // FrmNoiDung
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.ClientSize = new System.Drawing.Size(420, 220);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtTenNoiDung);
            this.Controls.Add(this.lblMon);
            this.Controls.Add(this.txtMonThi);
            this.Controls.Add(this.btnThem);
            this.Name = "FrmNoiDung";
            this.Text = "Thêm mới nội dung thi đấu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnThem;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenNoiDung;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.TextBox txtMonThi;
        private System.Windows.Forms.Button btnThem;
    }
}
