
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyCuaHangSach.Models
{
    public class Kho
    {
        [Key]
        public int MaKho { get; set; }

        public string TenKho { get; set; }
        public string DiaChi { get; set; }
        public string GhiChu { get; set; }

        public ICollection<PhieuNhap> PhieuNhaps { get; set; }
        public ICollection<ChiTietKho> ChiTietKhos { get; set; }
    }
}

