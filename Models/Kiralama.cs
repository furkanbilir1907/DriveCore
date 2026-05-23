namespace DriveCore.Models
{
    public class Kiralama
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public int? AracId { get; set; }
        public int? SurucuId { get; set; }
        public int? KuponId { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public KiralamaTipi KiralamaTipi { get; set; } = KiralamaTipi.Arac;
        public KiralamaDurumu Durum { get; set; } = KiralamaDurumu.Beklemede;
        public decimal AracFiyati { get; set; }
        public decimal SurucuFiyati { get; set; }
        public decimal IndirimTutari { get; set; }
        public decimal ToplamFiyat { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime? IptalTarihi { get; set; }
        public string IptalNedeni { get; set; } = string.Empty;
        public string Yorum { get; set; } = string.Empty;
        public int VerilenPuan { get; set; }
    }
}
