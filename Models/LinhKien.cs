using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BT_Code_First.Models
{
    public class LinhKien
    {
        [Key]
        [Display(Name = "Mã Linh Kiện")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên linh kiện không được để trống")]
        [StringLength(100, ErrorMessage = "Tên không được quá 100 ký tự")]
        [Display(Name = "Tên Linh Kiện")]
        public string TenLinhKien { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập hãng sản xuất")]
        [StringLength(50)]
        [Display(Name = "Hãng Sản Xuất")]
        public string HangSanXuat { get; set; } = "";

        [Range(1000, 100000000, ErrorMessage = "Giá phải từ 1.000đ đến 100.000.000đ")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá Bán")]
        public decimal GiaBan { get; set; }

        [Range(0, 1000, ErrorMessage = "Số lượng tồn kho từ 0 đến 1000")]
        [Display(Name = "Số Lượng Tồn")]
        public int SoLuong { get; set; }

        [Display(Name = "Ngày Nhập Kho")]
        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [Display(Name = "Ghi Chú")]
        public string? GhiChu { get; set; }
    }
}