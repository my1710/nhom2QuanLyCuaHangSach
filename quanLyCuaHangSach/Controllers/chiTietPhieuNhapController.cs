using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.Controllers
{
    public class ChiTietPhieuNhapController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChiTietPhieuNhapController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            ViewData["MaPhieuNhap"] = new SelectList(_context.PhieuNhaps, "MaPhieuNhap", "MaPhieuNhap");
            ViewData["MaSach"] = new SelectList(_context.Sachs, "MaSach", "TenSach");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChiTietPhieuNhap ct)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ct);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "PhieuNhap");
            }
            return View(ct);
        }
    }
}
