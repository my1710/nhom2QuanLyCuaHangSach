using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Data;
using System.Security.Claims;

public class AuthController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuthController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string TenDangNhap, string MatKhau)
    {
        var user = _context.NguoiDungs
            .FirstOrDefault(u => u.TenDangNhap == TenDangNhap && u.MatKhau == MatKhau);

        if (user == null)
        {
            ViewBag.Error = "Sai thông tin đăng nhập";
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.TenDangNhap),
            new Claim(ClaimTypes.Role, user.VaiTro)
        };

        //var user = _context.NguoiDungs
    //.FirstOrDefault(u => u.TenDangNhap == model.Username
//                      && u.MatKhau == model.Password);

  //      if (user == null)
    //    {
      //      ModelState.AddModelError("", "Sai tài khoản hoặc mật khẩu");
        //    return View();
        //}

        //if (!user.IsActive)
     //   {
     //       return View("AccessDenied");
      //  }


        var identity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }


}


