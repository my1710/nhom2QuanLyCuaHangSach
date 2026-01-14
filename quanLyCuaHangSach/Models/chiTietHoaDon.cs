using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangSach.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public int MaChiTietHoaDon { get; set; }

        // ====== FK ======
        public int MaHoaDon { get; set; }
        public int MaSach { get; set; }

        // ====== DỮ LIỆU ======
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        // ====== TÍNH TOÁN (KHÔNG LƯU DB) ======
        [NotMapped]
        public decimal ThanhTien => SoLuong * DonGia;

        // ====== NAVIGATION ======
        [ForeignKey(nameof(MaHoaDon))]
        public HoaDon HoaDon { get; set; }

        [ForeignKey(nameof(MaSach))]
        public Sachh Sach { get; set; }
    }
}
