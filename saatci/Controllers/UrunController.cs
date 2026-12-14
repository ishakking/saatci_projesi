using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using saatci.Models;

namespace saatci.Controllers
{
    public class UrunController : Controller
    {
        private readonly SaatciDbContext _context;
        private readonly IWebHostEnvironment _env;

        public UrunController(SaatciDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index(string? arama)
        {
            var sorgu = _context.Urunler
                .Include(u => u.Kategori)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var kelime = arama.Trim().ToLower();
                sorgu = sorgu.Where(u =>
                    (u.Ad != null && u.Ad.ToLower().Contains(kelime)) ||
                    (u.Marka != null && u.Marka.ToLower().Contains(kelime)) ||
                    (u.Kategori != null && u.Kategori.Ad != null && u.Kategori.Ad.ToLower().Contains(kelime)));
            }

            ViewBag.AramaKelimesi = arama;
            var urunler = sorgu.ToList();
            return View(urunler);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            ViewBag.HazirGorseller = HazirGorselleriGetir();
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Urun yeniUrun, IFormFile? gorselDosyasi)
        {
            if (gorselDosyasi != null && gorselDosyasi.Length > 0)
            {
                var uzanti = Path.GetExtension(gorselDosyasi.FileName);
                var dosyaAdi = $"{Guid.NewGuid()}{uzanti}";
                var kayitKlasoru = Path.Combine(_env.WebRootPath, "images");

                if (!Directory.Exists(kayitKlasoru))
                    Directory.CreateDirectory(kayitKlasoru);

                var tamYol = Path.Combine(kayitKlasoru, dosyaAdi);
                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    gorselDosyasi.CopyTo(stream);
                }

                yeniUrun.ResimYolu = $"/images/{dosyaAdi}";
            }

            if (string.IsNullOrWhiteSpace(yeniUrun.ResimYolu))
            {
                yeniUrun.ResimYolu = "/images/diesel.avif";
            }

            if (!string.IsNullOrWhiteSpace(yeniUrun.Ad))
            {
                _context.Urunler.Add(yeniUrun);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            ViewBag.HazirGorseller = HazirGorselleriGetir();
            return View(yeniUrun);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Silme(int id)
        {
            var urun = _context.Urunler.Find(id);
            if (urun != null)
            {
                var silinenSaat = $"{urun.Marka} - {urun.Ad}";
                _context.Urunler.Remove(urun);
                _context.SaveChanges();
                TempData["Bildirim"] = $"{silinenSaat} silindi.";
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Guncelle(int id)
        {
            var urun = _context.Urunler.Find(id);
            if (urun == null)
            {
                return NotFound();
            }

            ViewBag.Kategoriler = _context.Kategoriler.ToList();
            ViewBag.HazirGorseller = HazirGorselleriGetir();
            return View(urun);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(Urun guncelUrun, IFormFile? gorselDosyasi)
        {
            //hangi saat olugunu belirlemek için Id kullanılır
            var mevcutUrun = _context.Urunler.Find(guncelUrun.Id);
            if (mevcutUrun == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(guncelUrun.Ad))
            {
                ViewBag.Kategoriler = _context.Kategoriler.ToList();
                ViewBag.HazirGorseller = HazirGorselleriGetir();
                return View(guncelUrun);
            }

            mevcutUrun.Ad = guncelUrun.Ad;
            mevcutUrun.Marka = guncelUrun.Marka;
            mevcutUrun.Fiyat = guncelUrun.Fiyat;
            mevcutUrun.Stok = guncelUrun.Stok;
            mevcutUrun.KategoriId = guncelUrun.KategoriId;
            //Yeni foto vs. eski foto önceliğ
            if (gorselDosyasi != null && gorselDosyasi.Length > 0)
            {
                var uzanti = Path.GetExtension(gorselDosyasi.FileName);
                var dosyaAdi = $"{Guid.NewGuid()}{uzanti}";
                var kayitKlasoru = Path.Combine(_env.WebRootPath, "images");

                if (!Directory.Exists(kayitKlasoru))
                    Directory.CreateDirectory(kayitKlasoru);

                var tamYol = Path.Combine(kayitKlasoru, dosyaAdi);
                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    gorselDosyasi.CopyTo(stream);
                }

                mevcutUrun.ResimYolu = $"/images/{dosyaAdi}";
            }
            else if (!string.IsNullOrWhiteSpace(guncelUrun.ResimYolu))
            {
                mevcutUrun.ResimYolu = guncelUrun.ResimYolu;
            }
            else if (string.IsNullOrWhiteSpace(mevcutUrun.ResimYolu))
            {
                mevcutUrun.ResimYolu = "/images/diesel.avif";
            }
            //Veritabanına yazma ve bildirim
            _context.Urunler.Update(mevcutUrun);
            _context.SaveChanges();

            TempData["Bildirim"] = $"{mevcutUrun.Marka} - {mevcutUrun.Ad} güncellendi.";
            return RedirectToAction("Index");
        }

        private List<string> HazirGorselleriGetir()
        {
            var klasor = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(klasor))
                return new List<string>();

            var izinliUzantilar = new[] { ".jpg", ".jpeg", ".png", ".webp", ".avif" };
            return Directory.GetFiles(klasor)
                .Where(f => izinliUzantilar.Contains(Path.GetExtension(f).ToLower()))
                .Select(f => "/images/" + Path.GetFileName(f))
                .ToList();
        }
    }
}