using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.Data;
using QuanLyCuaHangSach.Models;

public class SachController : Controller
{
    private readonly ApplicationDbContext _context;

    public SachController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(_context.Sachs.ToList());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Sachh sach)
    {
        if (ModelState.IsValid)
        {
            _context.Sachs.Add(sach);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(sach);
    }

    public IActionResult Edit(int id)
    {
        var sach = _context.Sachs.Find(id);
        return View(sach);
    }

    [HttpPost]
    public IActionResult Edit(Sachh sach)
    {
        _context.Sachs.Update(sach);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var sach = _context.Sachs.Find(id);
        return View(sach);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var sach = _context.Sachs.Find(id);
        _context.Sachs.Remove(sach);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    // ============================
    // TRA CỨU / TÌM KIẾM SÁCH
    // ============================
    public IActionResult TraCuu(string key)
    {
        var data = _context.Sachs
            .Where(s => string.IsNullOrEmpty(key)
                     || s.TenSach.Contains(key))
            .ToList();

        return View(data);
    }
}
