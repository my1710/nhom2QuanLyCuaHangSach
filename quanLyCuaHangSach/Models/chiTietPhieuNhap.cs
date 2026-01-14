using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangSach.Models
{
    public class ChiTietPhieuNhap
    {
        [Key]
        public int MaChiTietNhap { get; set; }

        public int MaPhieuNhap { get; set; }
        public int MaSach { get; set; }

        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        [ForeignKey("MaPhieuNhap")]
        public PhieuNhap PhieuNhap { get; set; }

        [ForeignKey("MaSach")]
        public Sachh Sach { get; set; }
    }
}
