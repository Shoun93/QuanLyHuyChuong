using System;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            XepHang.TuKiemTra();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Lỗi SQL (sai chuỗi kết nối, trùng khóa...) hiện MessageBox thay vì crash
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
                MessageBox.Show(e.Exception.GetBaseException().Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Run(new FrmMain());
        }
    }
}
