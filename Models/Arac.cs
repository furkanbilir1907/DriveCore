namespace DriveCore.Models
{
    public class Arac
    {
        public int AracId { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Yil { get; set; }
        public decimal GunlukFiyat { get; set; }
        public string Durum { get; set; } = "Musait";
        public string FotoYolu { get; set; } = string.Empty;
        public string TamAd => $"{Plaka} - {Marka} {Model}";
    }
}
