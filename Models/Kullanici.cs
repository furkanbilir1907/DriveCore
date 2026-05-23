namespace DriveCore.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string FotoYolu { get; set; } = string.Empty;
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public bool AktifMi { get; set; } = true;

        public string TamAd => $"{Ad} {Soyad}".Trim();
    }
}
