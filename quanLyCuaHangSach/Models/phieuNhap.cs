using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangSach.Models
{
    public class PhieuNhap
    {
        [Key]
        public int MaPhieuNhap { get; set; }

        public DateTime NgayNhap { get; set; }

        public int MaKho { get; set; }
        public int MaNguoiDung { get; set; }

        public string GhiChu { get; set; }

        [ForeignKey("MaKho")]
        public Kho Kho { get; set; }

        [ForeignKey("MaNguoiDung")]
        public NguoiDung NguoiDung { get; set; }

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}
