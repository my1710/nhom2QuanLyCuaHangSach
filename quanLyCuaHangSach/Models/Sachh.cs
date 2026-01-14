using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangSach.Models
{
    [Table("Sachh")]   // 🔥 MAP VỚI BẢNG Sachh
    public class Sachh
    {
        [Key]
        public int MaSach { get; set; }

        [Required]
        public string TenSach { get; set; }

        public string TheLoai { get; set; }
        public string TacGia { get; set; }
        public string NhaXuatBan { get; set; }

        // 👉 GIÁ BÁN
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaBan { get; set; }

        // 👉 SỐ LƯỢNG TỒN
        public int SoLuongTon { get; set; }

        public string TrangThai { get; set; } = " Đang bán"; // Ngừng bán

        public string FileDocThu { get; set; }   // link pdf đọc thử
        public bool HienThiOnline { get; set; }


        public ICollection<ChiTietKho> ChiTietKhos { get; set; }
        public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}
