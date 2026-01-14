using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyCuaHangSach.Models
{
    public class KhachHang
    {
        [Key]
        public int MaKhachHang { get; set; }

        public string TenKhach { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public int DiemTichLuy { get; set; }
        public string HangKhachHang { get; set; }

        public decimal ChietKhau { get; set; }


        public ICollection<HoaDon> HoaDons { get; set; }
    }
}
