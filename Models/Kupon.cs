namespace DriveCore.Models
{
    public class Kupon
    {
        public int Id { get; set; }
        public string KuponKodu { get; set; } = string.Empty;
        public int IndirimOrani { get; set; }
        public bool AktifMi { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public decimal MinimumKiralamaTutari { get; set; }
        public decimal? MaksimumIndirimTutari { get; set; }
        public int? KullanimLimiti { get; set; }
        public int KullanilanAdet { get; set; }
        public string Aciklama { get; set; } = string.Empty;
    }
}
