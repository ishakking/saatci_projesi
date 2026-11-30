using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using saatci.Models;
using System.Diagnostics;

namespace saatci.Controllers
{
    public class HomeController : Controller
    {
        private readonly SaatciDbContext _context;

        public HomeController(SaatciDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var saatler = _context.Urunler
                .Include(u => u.Kategori)
                .OrderByDescending(u => u.Id)
                .ToList();

            return View(saatler);
        }
        public IActionResult Detay(int id)
        {
            var saat = _context.Urunler
                .Include(u => u.Kategori)
                .FirstOrDefault(u => u.Id == id);

            if (saat == null)
            {
                return NotFound();
            }

            return View(saat);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}