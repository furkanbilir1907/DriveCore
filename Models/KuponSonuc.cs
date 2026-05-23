namespace DriveCore.Models
{
    public class KuponSonuc
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; } = string.Empty;
        public int? KuponId { get; set; }
        public decimal IndirimTutari { get; set; }
        public decimal IndirimliToplam { get; set; }
    }
}
