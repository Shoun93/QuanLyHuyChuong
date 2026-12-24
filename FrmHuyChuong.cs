using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    public partial class FrmHuyChuong : Form
    {
        public FrmHuyChuong()
        {
            InitializeComponent();
        }

        private void FrmHuyChuong_Load(object sender, EventArgs e)
        {
            using (var db = new QLContext())
            {
                Nap(cboVanDongVien, db.VanDongVien.ToList(), "TenVDV", "MaVDV");
                Nap(cboNoiDung, db.NoiDungThiDau.ToList(), "TenNoiDung", "MaNoiDung");
            }
            cboHuyChuong.Items.AddRange(new object[] { "Vàng", "Bạc", "Đồng" });
        }

        private static void Nap(ComboBox cbo, object duLieu, string hienThi, string giaTri)
        {
            cbo.DisplayMember = hienThi;
            cbo.ValueMember = giaTri;
            cbo.DataSource = duLieu;
            cbo.SelectedIndex = -1;
        }

        private void cboVanDongVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            var vdv = cboVanDongVien.SelectedItem as VanDongVien;
            txtQuocTich.Text = vdv == null ? "" : vdv.QuocGia;
        }

        private void cboNoiDung_SelectedIndexChanged(object sender, EventArgs e)
        {
            var noiDung = cboNoiDung.SelectedItem as NoiDungThiDau;
            txtMonThi.Text = noiDung == null ? "" : noiDung.MonThi;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboVanDongVien.SelectedIndex < 0 || cboNoiDung.SelectedIndex < 0 || cboHuyChuong.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn đủ vận động viên, nội dung thi đấu và huy chương");
                return;
            }
            string ma = (string)cboVanDongVien.SelectedValue;
            int noiDung = (int)cboNoiDung.SelectedValue;
            using (var db = new QLContext())
            {
                if (db.HuyChuong.Any(h => h.MaVDV == ma && h.MaNoiDung == noiDung))
                {
                    MessageBox.Show("Vận động viên này đã có huy chương ở nội dung thi đấu này");
                    return;
                }
                db.HuyChuong.Add(new HuyChuong { MaVDV = ma, MaNoiDung = noiDung, LoaiHuyChuong = cboHuyChuong.Text });
                db.SaveChanges();
            }
            MessageBox.Show("Thêm mới thành công!");
        }
    }
}
