using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.Controllers
{
    public class VaiTroController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VaiTroController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.VaiTros.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VaiTro vt)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vt);
        }
    }
}
