using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Data;
using System.Linq;

namespace QuanLyCuaHangSach.Controllers
{
    public class BaoCaoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BaoCaoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Doanh thu
        public IActionResult DoanhThu()
        {
            var tongDoanhThu = _context.HoaDons.Sum(h => h.TongTien);
            ViewBag.TongDoanhThu = tongDoanhThu;
            return View();
        }

        // Tồn kho
        public IActionResult TonKho()
        {
            var data = _context.ChiTietKhos
                .Select(c => new
                {
                    c.Sach.TenSach,
                    c.SoLuong
                }).ToList();

            return View(data);
        }

        // Top sách bán chạy
        public IActionResult TopSach()
        {
            var data = _context.ChiTietHoaDons
                .GroupBy(c => c.Sach.TenSach)
                .Select(g => new
                {
                    TenSach = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(10)
                .ToList();

            return View(data);
        }
    }
}
