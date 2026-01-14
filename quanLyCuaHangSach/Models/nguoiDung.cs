using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangSach.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaNguoiDung { get; set; }

        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }

        public string VaiTro { get; set; }

        public string TrangThai { get; set; }

        [ForeignKey("VaiTro")]
        public VaiTro VaiTroObj { get; set; }

        public bool IsActive { get; set; } = true;


        public ICollection<PhieuNhap> PhieuNhaps { get; set; }
        public ICollection<HoaDon> HoaDons { get; set; }
    }
}
