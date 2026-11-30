namespace saatci.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string? Eposta { get; set; }
        public string? Adres { get; set; }
    }
}
