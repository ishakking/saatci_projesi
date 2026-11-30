using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using saatci.Models;

namespace saatci.Controllers
{
    public class UrunController : Controller
    {
        private readonly SaatciDbContext _context;

        public UrunController(SaatciDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var urunler = _context.Urunler.Include(u => u.Kategori).ToList();
            return View(urunler);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Urun yeniUrun)
        {
            if (!string.IsNullOrWhiteSpace(yeniUrun.Ad))
            {
                _context.Urunler.Add(yeniUrun);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            return View(yeniUrun);
        }
    }
}