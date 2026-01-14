using Microsoft.AspNetCore.Authorization;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.Controllers
{
    public class KhoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KhoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Khos.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Kho")]
        public IActionResult NhapKho(int maSach, int soLuong)
        {
            var sach = _context.Sachs.Find(maSach);
            sach.SoLuongTon += soLuong;
            _context.SaveChanges();
            return RedirectToAction("TonKho");
        }

        public IActionResult CanhBao()
        {
            var thieuHang = _context.Sachs
                .Where(s => s.SoLuongTon < 5)
                .ToList();
            return View(thieuHang);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kho kho)
        {
            if (ModelState.IsValid)
            {
                _context.Add(kho);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kho);
        }
    }
}
