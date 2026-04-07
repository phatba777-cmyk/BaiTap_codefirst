using Microsoft.EntityFrameworkCore;

namespace BT_Code_First.Models
{
    public class MyAppContext : DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options) : base(options) { }

        public DbSet<LinhKien> LinhKiens { get; set; }

        // Phần này làm code dài và chuyên nghiệp hơn nè Phát
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tự động thêm dữ liệu mẫu khi tạo Database
            modelBuilder.Entity<LinhKien>().HasData(
                new LinhKien { Id = 1, TenLinhKien = "Mainboard ASUS ROG", HangSanXuat = "ASUS", GiaBan = 5500000, SoLuong = 10, NgayNhap = DateTime.Now },
                new LinhKien { Id = 2, TenLinhKien = "VGA RTX 4060Ti", HangSanXuat = "Gigabyte", GiaBan = 12000000, SoLuong = 5, NgayNhap = DateTime.Now },
                new LinhKien { Id = 3, TenLinhKien = "RAM Corsair Vengeance 16GB", HangSanXuat = "Corsair", GiaBan = 1500000, SoLuong = 20, NgayNhap = DateTime.Now }
            );
        }
    }
}