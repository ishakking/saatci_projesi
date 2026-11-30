using Microsoft.EntityFrameworkCore;

namespace saatci.Models
{
    public class SaatciDbContext : DbContext
    {
        public SaatciDbContext()
        {
        }

        public SaatciDbContext(DbContextOptions<SaatciDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql("Server=localhost;Database=SaatciDb;uid=root;pwd=;", new MySqlServerVersion(new Version(8, 0, 0)));
            }
        }

        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
    }
}