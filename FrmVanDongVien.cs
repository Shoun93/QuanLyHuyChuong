using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    public partial class FrmVanDongVien : Form
    {
        public FrmVanDongVien()
        {
            InitializeComponent();
        }

        private void FrmVanDongVien_Load(object sender, EventArgs e)
        {
            cboQuocGia.Items.AddRange(DanhMuc.QuocGia);
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            using (var db = new QLContext())
            {
                dgvVanDongVien.DataSource = db.VanDongVien
                    .Select(v => new
                    {
                        v.MaVDV,
                        v.TenVDV,
                        GioiTinh = v.GioiTinh ? "Nam" : "Nữ",
                        v.QuocGia
                    })
                    .ToList();
            }
            dgvVanDongVien.Columns["MaVDV"].HeaderText = "Mã VĐV";
            dgvVanDongVien.Columns["TenVDV"].HeaderText = "Họ tên";
            dgvVanDongVien.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvVanDongVien.Columns["QuocGia"].HeaderText = "Quốc gia";
        }

        private void dgvVanDongVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = dgvVanDongVien.Rows[e.RowIndex];
            txtMaVDV.Text = dong.Cells[0].Value.ToString();
            txtTenVDV.Text = dong.Cells[1].Value.ToString();
            radNam.Checked = dong.Cells[2].Value.ToString() == "Nam";
            radNu.Checked = !radNam.Checked;
            cboQuocGia.SelectedItem = dong.Cells[3].Value.ToString();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string ma = txtMaVDV.Text.Trim();
            string ten = txtTenVDV.Text.Trim();
            if (ma == "") { MessageBox.Show("Mã VĐV không được để trống"); txtMaVDV.Focus(); return; }
            if (ten == "") { MessageBox.Show("Tên VĐV không được để trống"); txtTenVDV.Focus(); return; }
            // QuocGia là NOT NULL trong CSDL
            if (cboQuocGia.SelectedIndex < 0) { MessageBox.Show("Vui lòng chọn quốc gia"); return; }

            using (var db = new QLContext())
            {
                var vdv = db.VanDongVien.Find(ma);
                if (vdv == null)
                {
                    vdv = new VanDongVien { MaVDV = ma };
                    db.VanDongVien.Add(vdv);
                }
                vdv.TenVDV = ten;
                vdv.GioiTinh = radNam.Checked;
                vdv.QuocGia = cboQuocGia.Text;
                db.SaveChanges();
            }
            MessageBox.Show("Cập nhật vận động viên thành công!");
            TaiDanhSach();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaVDV.Text.Trim();
            using (var db = new QLContext())
            {
                var vdv = db.VanDongVien.Find(ma);
                if (vdv == null)
                {
                    MessageBox.Show("Không tìm thấy vận động viên cần xóa");
                    return;
                }
                var huyChuong = db.HuyChuong.Where(h => h.MaVDV == ma).ToList();
                if (huyChuong.Count > 0 &&
                    MessageBox.Show("Vận động viên đã có huy chương. Xóa cả huy chương?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                // Một lần SaveChanges là một transaction
                db.HuyChuong.RemoveRange(huyChuong);
                db.VanDongVien.Remove(vdv);
                db.SaveChanges();
            }
            MessageBox.Show("Xóa vận động viên thành công!");
            txtMaVDV.Clear();
            txtTenVDV.Clear();
            cboQuocGia.SelectedIndex = -1;
            TaiDanhSach();
        }
    }
}
