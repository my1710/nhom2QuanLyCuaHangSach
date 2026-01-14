using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.Controllers
{
    public class ChiTietHoaDonController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChiTietHoaDonController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================
        // FORM THÊM CHI TIẾT HÓA ĐƠN
        // ============================
        public IActionResult Create()
        {
            ViewData["MaHoaDon"] = new SelectList(
                _context.HoaDons,
                "MaHoaDon",
                "MaHoaDon");

            ViewData["MaSach"] = new SelectList(
                _context.Sachs,      // 🔥 SỬA Ở ĐÂY
                "MaSach",
                "TenSach");

            return View();
        }

        // ============================
        // LƯU CHI TIẾT HÓA ĐƠN
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChiTietHoaDon ct)
        {
            if (!ModelState.IsValid)
            {
                return View(ct);
            }

            // 🔥 LẤY GIÁ BÁN TỪ SÁCH
            var sach = await _context.Sachs.FindAsync(ct.MaSach);
            if (sach == null)
            {
                ModelState.AddModelError("", "Sách không tồn tại");
                return View(ct);
            }

            ct.DonGia = sach.GiaBan;
            // ❌ KHÔNG gán ct.ThanhTien (vì là NotMapped)

            _context.ChiTietHoaDons.Add(ct);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "HoaDon");
        }
    }
}
