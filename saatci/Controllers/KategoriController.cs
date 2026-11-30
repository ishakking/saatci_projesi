using Microsoft.AspNetCore.Mvc;
using saatci.Models;

namespace saatci.Controllers
{
    public class KategoriController:Controller
    {
        private readonly SaatciDbContext _context;

        public KategoriController(SaatciDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var kategoriler = _context.Kategoriler.ToList();
            return View(kategoriler);
        }

        [HttpPost]
        public IActionResult Ekle(Kategori yeniKategori)
        {
            if (!string.IsNullOrWhiteSpace(yeniKategori.Ad))
            {
                _context.Kategoriler.Add(yeniKategori);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
