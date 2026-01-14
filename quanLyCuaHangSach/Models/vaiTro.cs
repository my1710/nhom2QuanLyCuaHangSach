using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyCuaHangSach.Models
{
    public class VaiTro
    {
        [Key]
        public string TenVaiTro { get; set; }

        public string MoTa { get; set; }

        public ICollection<NguoiDung> NguoiDungs { get; set; }
    }
}
