using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            TaiBangXepHang();
        }

        private void TaiBangXepHang()
        {
            Dictionary<string, DongXepHang> dem;
            using (var db = new QLContext())
            {
                dem = db.HuyChuong
                    .GroupBy(h => h.VanDongVien.QuocGia)
                    .Select(g => new DongXepHang
                    {
                        QuocGia = g.Key,
                        Vang = g.Count(h => h.LoaiHuyChuong == "Vàng"),
                        Bac = g.Count(h => h.LoaiHuyChuong == "Bạc"),
                        Dong = g.Count(h => h.LoaiHuyChuong == "Đồng")
                    })
                    .ToDictionary(x => x.QuocGia);
            }

            // Đủ 11 quốc gia, kể cả nước chưa có huy chương
            var ds = DanhMuc.QuocGia.Select(qg =>
                dem.ContainsKey(qg) ? dem[qg] : new DongXepHang { QuocGia = qg });

            dgvBangXepHang.DataSource = XepHang.TinhHang(ds);
            dgvBangXepHang.Columns["Hang"].HeaderText = "Hạng";
            dgvBangXepHang.Columns["QuocGia"].HeaderText = "Quốc gia";
            dgvBangXepHang.Columns["Vang"].HeaderText = "Vàng";
            dgvBangXepHang.Columns["Bac"].HeaderText = "Bạc";
            dgvBangXepHang.Columns["Dong"].HeaderText = "Đồng";
            dgvBangXepHang.Columns["Tong"].HeaderText = "Tổng";
        }

        private void MoForm(Form form)
        {
            using (form) form.ShowDialog(this);
            TaiBangXepHang();
        }

        private void mnuNoiDung_Click(object sender, EventArgs e)
        {
            MoForm(new FrmNoiDung());
        }

        private void mnuVanDongVien_Click(object sender, EventArgs e)
        {
            MoForm(new FrmVanDongVien());
        }

        private void mnuHuyChuong_Click(object sender, EventArgs e)
        {
            MoForm(new FrmHuyChuong());
        }
    }
}
