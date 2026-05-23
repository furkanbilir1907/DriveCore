namespace DriveCore.Models
{
    public class KuponKullanimi
    {
        public int Id { get; set; }
        public int KuponId { get; set; }
        public int KullaniciId { get; set; }
        public int KiralamaId { get; set; }
        public DateTime KullanildigiTarih { get; set; } = DateTime.Now;
    }
}
