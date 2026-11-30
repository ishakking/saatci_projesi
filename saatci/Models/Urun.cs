namespace saatci.Models
{
    public class Urun
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public int Stok { get; set; }
        public string ResimYolu { get; set; } = string.Empty;

        // Kategori ilişkisi
        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }
    }
}
