using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
using Microsoft.EntityFrameworkCore;

namespace QuanLyHuyChuong
{
    [Table("VanDongVien")]
    public class VanDongVien
    {
        [Key, StringLength(10)]
        public string MaVDV { get; set; }
        public string TenVDV { get; set; }
        public bool GioiTinh { get; set; }
        public string QuocGia { get; set; }
        public virtual ICollection<HuyChuong> HuyChuongs { get; set; }
    }

    [Table("NoiDungThiDau")]
    public class NoiDungThiDau
    {
        [Key]
        public int MaNoiDung { get; set; }
        public string TenNoiDung { get; set; }
        public string MonThi { get; set; }
    }

    [Table("HuyChuong")]
    public class HuyChuong
    {
        [Key]
        public int MaHuyChuong { get; set; }
        public string MaVDV { get; set; }
        public int MaNoiDung { get; set; }
        public string LoaiHuyChuong { get; set; }

        [ForeignKey("MaVDV")]
        public virtual VanDongVien VanDongVien { get; set; }
    }

    public class QLContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(ConfigurationManager.ConnectionStrings["QLHC"].ConnectionString);
        }

        public DbSet<VanDongVien> VanDongVien { get; set; }
        public DbSet<NoiDungThiDau> NoiDungThiDau { get; set; }
        public DbSet<HuyChuong> HuyChuong { get; set; }
    }

    static class DanhMuc
    {
        public static readonly string[] QuocGia =
        {
            "Thái Lan", "Indonesia", "Việt Nam", "Philippines", "Singapore", "Malaysia",
            "Myanmar", "Lào", "Brunei", "Đông Timor", "Campuchia"
        };
    }
}
