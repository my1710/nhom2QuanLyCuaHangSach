using BookStoreManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.Controllers
{
    public class SachController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SachController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================
        // TÌM KIẾM SÁCH
        // ============================
        public IActionResult TimKiemSach(TimKiem model)
        {
            var query = _context.Sachs.AsQueryable(); // 🔥 ĐÚNG DbSet

            if (!string.IsNullOrEmpty(model.TenSach))
                query = query.Where(s => s.TenSach.Contains(model.TenSach));

            if (!string.IsNullOrEmpty(model.TacGia))
                query = query.Where(s => s.TacGia.Contains(model.TacGia));

            if (model.GiaTu.HasValue)
                query = query.Where(s => s.GiaBan >= model.GiaTu.Value);

            if (model.GiaDen.HasValue)
                query = query.Where(s => s.GiaBan <= model.GiaDen.Value);

            return View(query.ToList());
        }
    }
}
