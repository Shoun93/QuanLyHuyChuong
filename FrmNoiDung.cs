using System;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    public partial class FrmNoiDung : Form
    {
        public FrmNoiDung()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ten = txtTenNoiDung.Text.Trim();
            string mon = txtMonThi.Text.Trim();
            if (ten == "")
            {
                MessageBox.Show("Tên nội dung không được để trống");
                txtTenNoiDung.Focus();
                return;
            }
            using (var db = new QLContext())
            {
                db.NoiDungThiDau.Add(new NoiDungThiDau { TenNoiDung = ten, MonThi = mon == "" ? null : mon });
                db.SaveChanges();
            }
            MessageBox.Show("Thêm môn thi đấu thành công!");
            Close();
        }
    }
}
