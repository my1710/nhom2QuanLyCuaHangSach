using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Data;
using System.Linq;

namespace QuanLyCuaHangSach.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string tenDangNhap, string matKhau)
        {
            var user = _context.NguoiDungs
                .FirstOrDefault(u => u.TenDangNhap == tenDangNhap && u.MatKhau == matKhau);

            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View();
            }

            HttpContext.Session.SetString("User", user.HoTen);
            HttpContext.Session.SetString("Role", user.VaiTro);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
