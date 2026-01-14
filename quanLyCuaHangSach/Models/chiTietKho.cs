using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangSach.Models
{
    public class ChiTietKho
    {
        [Key]
        public int MaChiTietKho { get; set; }

        public int MaKho { get; set; }
        public int MaSach { get; set; }

        public int SoLuong { get; set; }
        public string ViTri { get; set; }

        [ForeignKey("MaKho")]
        public Kho Kho { get; set; }

        [ForeignKey("MaSach")]
        public Sachh Sach { get; set; }
    }
}
