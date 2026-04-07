using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BT_Code_First.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateV4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LinhKiens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLinhKien = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HangSanXuat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GiaBan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    NgayNhap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhKiens", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "LinhKiens",
                columns: new[] { "Id", "GhiChu", "GiaBan", "HangSanXuat", "NgayNhap", "SoLuong", "TenLinhKien" },
                values: new object[,]
                {
                    { 1, "Hàng nhập khẩu chính hãng", 6500000m, "ASUS", new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, "Mainboard ASUS ROG Strix" },
                    { 2, "Bản giới hạn", 18500000m, "NVIDIA", new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, "VGA NVIDIA RTX 4070" },
                    { 3, "Thế hệ mới nhất", 14200000m, "Intel", new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, "CPU Intel Core i9-14900K" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LinhKiens");
        }
    }
}
