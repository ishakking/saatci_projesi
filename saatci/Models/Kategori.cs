namespace saatci.Models
{
    public class Kategori
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;

        // Bir kategoride birden fazla ürün olabilir
        public ICollection<Urun> Urunler { get; set; } = new List<Urun>();
    }
}
