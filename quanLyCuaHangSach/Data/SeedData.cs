using System.Linq;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        // Seed Sách
        if (!context.Sachs.Any())
        {
            context.Sachs.AddRange(
                new Sachh
                {
                    TenSach = "Lập trình C#",
                    GiaBan = 50000,
                    SoLuongTon = 20,
                    TrangThai = "Đang bán"
                },
                new Sachh
                {
                    TenSach = "ASP.NET Core MVC",
                    GiaBan = 75000,
                    SoLuongTon = 15,
                    TrangThai = "Đang bán"
                }
            );
        }

        // Seed Người dùng
        if (!context.NguoiDungs.Any())
        {
            context.NguoiDungs.AddRange(
                new NguoiDung
                {
                    TenDangNhap = "admin",
                    MatKhau = "123",
                    VaiTro = "Admin"
                },
                new NguoiDung
                {
                    TenDangNhap = "nv01",
                    MatKhau = "123",
                    VaiTro = "NhanVien"
                }
            );
        }

        context.SaveChanges();
    }
}
