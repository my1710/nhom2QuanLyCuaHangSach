using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangSach.Models
{
    public class HoaDon
    {
        [Key]
        public int MaHoaDon { get; set; }

        public DateTime NgayLap { get; set; } = DateTime.Now;

        public int? MaKhachHang { get; set; }
        public int MaNguoiDung { get; set; }

        public string LoaiHoaDon { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }

        [ForeignKey("MaKhachHang")]
        public KhachHang KhachHang { get; set; }

        [ForeignKey("MaNguoiDung")]
        public NguoiDung NguoiDung { get; set; }

        public List<ChiTietHoaDon> ChiTietHoaDons { get; set; }

        public string HinhThucBan { get; set; } // Offline / Online
        public string TrangThaiGiaoHang { get; set; }
        public bool DaThanhToan { get; set; }


    }
}
