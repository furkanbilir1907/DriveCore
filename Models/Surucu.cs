namespace DriveCore.Models
{
    public class Surucu
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string EhliyetNo { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string FotoYolu { get; set; } = string.Empty;
        public string TC { get; set; } = string.Empty;
        public decimal GunlukFiyat { get; set; }
        public double PuanOrtalamasi { get; set; }
        public bool IsBusy { get; set; }
    }
}
