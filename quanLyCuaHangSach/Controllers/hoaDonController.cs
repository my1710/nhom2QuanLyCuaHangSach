using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.Controllers
{
    public class HoaDonController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HoaDonController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoaDons = _context.HoaDons
                .Include(h => h.KhachHang)
                .Include(h => h.NguoiDung);

            return View(await hoaDons.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["MaKhachHang"] = new SelectList(_context.KhachHangs, "MaKhachHang", "TenKhach");
            ViewData["MaNguoiDung"] = new SelectList(_context.NguoiDungs, "MaNguoiDung", "HoTen");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HoaDon hoaDon)
        {
            if (ModelState.IsValid)
            {
                hoaDon.NgayLap = DateTime.Now;
                _context.Add(hoaDon);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(hoaDon);
        }

        [Authorize]
        public class hoaDonController : Controller
        {
            private readonly ApplicationDbContext _context;

            public hoaDonController(ApplicationDbContext context)
            {
                _context = context;
            }

            public IActionResult Create()
            {
                ViewBag.Sachs = _context.Sachs.ToList();
                return View();
            }

            [HttpPost]
            public IActionResult Create(int maSach, int soLuong)
            {
                var sach = _context.Sachs.Find(maSach);

                if (sach == null || sach.SoLuongTon < soLuong)
                {
                    ViewBag.Error = "Không đủ hàng trong kho";
                    return View();
                }

                var hoaDon = new HoaDon();
                var chiTiet = new ChiTietHoaDon
                {
                    MaSach = sach.MaSach,
                    SoLuong = soLuong,
                    DonGia = sach.GiaBan
                };

                hoaDon.TongTien = chiTiet.ThanhTien;

                // 🔥 TRỪ KHO
                sach.SoLuongTon -= soLuong;

                _context.HoaDons.Add(hoaDon);
                _context.ChiTietHoaDons.Add(chiTiet);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }
        }


    }


}
