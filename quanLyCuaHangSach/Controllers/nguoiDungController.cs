using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NguoiDungController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NguoiDungController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===============================
        // DANH SÁCH NGƯỜI DÙNG
        // ===============================
        public IActionResult Index()
        {
            var data = _context.NguoiDungs
                               .Include(n => n.VaiTroObj)
                               .ToList();
            return View(data);
        }

        // ===============================
        // TẠO NGƯỜI DÙNG
        // ===============================
        public IActionResult Create()
        {
            ViewData["VaiTro"] = new SelectList(
                _context.VaiTros,
                "TenVaiTro",
                "TenVaiTro"
            );
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NguoiDung nd)
        {
            if (ModelState.IsValid)
            {
                nd.IsActive = true;
                _context.Add(nd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["VaiTro"] = new SelectList(
                _context.VaiTros,
                "TenVaiTro",
                "TenVaiTro",
                nd.VaiTro
            );
            return View(nd);
        }

        // ===============================
        // KHÓA TÀI KHOẢN
        // ===============================
        public IActionResult Khoa(int id)
        {
            var user = _context.NguoiDungs.Find(id);
            if (user == null) return NotFound();

            user.IsActive = false;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ===============================
        // MỞ KHÓA TÀI KHOẢN
        // ===============================
        public IActionResult MoKhoa(int id)
        {
            var user = _context.NguoiDungs.Find(id);
            if (user == null) return NotFound();

            user.IsActive = true;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
