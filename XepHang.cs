using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace QuanLyHuyChuong
{
    public class DongXepHang
    {
        public int Hang { get; set; }
        public string QuocGia { get; set; }
        public int Vang { get; set; }
        public int Bac { get; set; }
        public int Dong { get; set; }
        public int Tong { get { return Vang + Bac + Dong; } }
    }

    public static class XepHang
    {
        // Xếp theo Vàng, Bạc, Đồng. Bằng cả ba thì đồng hạng; hạng sau bị nhảy (1, 2, 2, 4).
        public static List<DongXepHang> TinhHang(IEnumerable<DongXepHang> ds)
        {
            var kq = ds.OrderByDescending(x => x.Vang)
                       .ThenByDescending(x => x.Bac)
                       .ThenByDescending(x => x.Dong)
                       .ToList();
            for (int i = 0; i < kq.Count; i++)
            {
                bool bangNhau = i > 0 && kq[i].Vang == kq[i - 1].Vang
                    && kq[i].Bac == kq[i - 1].Bac && kq[i].Dong == kq[i - 1].Dong;
                kq[i].Hang = bangNhau ? kq[i - 1].Hang : i + 1;
            }
            return kq;
        }

        [Conditional("DEBUG")]
        public static void TuKiemTra()
        {
            var kq = TinhHang(new[]
            {
                new DongXepHang { QuocGia = "A", Bac = 5 },
                new DongXepHang { QuocGia = "B", Vang = 1 },
                new DongXepHang { QuocGia = "C", Bac = 5 },
                new DongXepHang { QuocGia = "D" }
            });
            Debug.Assert(string.Join(",", kq.Select(x => x.QuocGia + x.Hang)) == "B1,A2,C2,D4");
        }
    }
}
