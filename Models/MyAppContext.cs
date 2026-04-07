using Microsoft.EntityFrameworkCore;

namespace BT_Code_First.Models
{
    public class MyAppContext : DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options) : base(options) { }

        public DbSet<LinhKien> LinhKiens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LinhKien>().HasData(
                new LinhKien
                {
                    Id = 1,
                    TenLinhKien = "Mainboard ASUS ROG Strix",
                    HangSanXuat = "ASUS",
                    GiaBan = 6500000,
                    SoLuong = 15,
                    NgayNhap = new DateTime(2026, 4, 7),
                    GhiChu = "Hàng nhập khẩu chính hãng"
                },
                new LinhKien
                {
                    Id = 2,
                    TenLinhKien = "VGA NVIDIA RTX 4070",
                    HangSanXuat = "NVIDIA",
                    GiaBan = 18500000,
                    SoLuong = 8,
                    NgayNhap = new DateTime(2026, 4, 7),
                    GhiChu = "Bản giới hạn"
                },
                new LinhKien
                {
                    Id = 3,
                    TenLinhKien = "CPU Intel Core i9-14900K",
                    HangSanXuat = "Intel",
                    GiaBan = 14200000,
                    SoLuong = 12,
                    NgayNhap = new DateTime(2026, 4, 7),
                    GhiChu = "Thế hệ mới nhất"
                }
            );
        }
    }
}