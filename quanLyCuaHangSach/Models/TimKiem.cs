namespace BookStoreManagement.Models
{
    public class TimKiem
    {
        // Từ khóa chung
        public string TuKhoa { get; set; }

        // Tìm theo sách
        public string TenSach { get; set; }
        public string TacGia { get; set; }
        public string TheLoai { get; set; }

        // Khoảng giá
        public decimal? GiaTu { get; set; }
        public decimal? GiaDen { get; set; }

        // Trạng thái (Đang bán, Ngừng bán…)
        public string TrangThai { get; set; }

        // Tìm theo kho
        public int? MaKho { get; set; }

        // Tìm theo khách hàng
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }

        // Khoảng thời gian (dùng cho hóa đơn / báo cáo)
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
    }
}
