using DriveCore.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DriveCore.Controllers
{
    public class KuponController
    {
        public int KuponEkle(Kupon kupon)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"INSERT INTO Kuponlar
                        (KuponKodu, IndirimOrani, AktifMi, BaslangicTarihi, BitisTarihi,
                         MinimumKiralamaTutari, MaksimumIndirimTutari, KullanimLimiti, KullanilanAdet, Aciklama)
                    OUTPUT INSERTED.KuponId
                    VALUES
                        (@kod, @oran, @aktif, @baslangic, @bitis, @minimum, @maksimum, @limit, 0, @aciklama)";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                KuponParametreleriniEkle(cmd, kupon);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool KuponGuncelle(Kupon kupon)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"UPDATE Kuponlar SET
                        KuponKodu = @kod,
                        IndirimOrani = @oran,
                        AktifMi = @aktif,
                        BaslangicTarihi = @baslangic,
                        BitisTarihi = @bitis,
                        MinimumKiralamaTutari = @minimum,
                        MaksimumIndirimTutari = @maksimum,
                        KullanimLimiti = @limit,
                        Aciklama = @aciklama
                    WHERE KuponId = @id";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@id", kupon.Id);
                KuponParametreleriniEkle(cmd, kupon);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool KuponSil(int kuponId)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "UPDATE Kuponlar SET AktifMi = 0 WHERE KuponId = @id";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@id", kuponId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable KuponListele()
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"SELECT KuponId, KuponKodu, IndirimOrani, AktifMi, BaslangicTarihi, BitisTarihi,
                                        MinimumKiralamaTutari, MaksimumIndirimTutari, KullanimLimiti,
                                        KullanilanAdet, Aciklama
                                 FROM Kuponlar
                                 ORDER BY KuponId DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public KuponSonuc KuponUygula(string kuponKodu, int kullaniciId, decimal araToplam)
        {
            if (string.IsNullOrWhiteSpace(kuponKodu))
            {
                return Basarisiz("Kupon kodu bos olamaz.", araToplam);
            }

            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                conn.Open();

                string sorgu = @"SELECT TOP 1 *
                                 FROM Kuponlar
                                 WHERE UPPER(KuponKodu) = UPPER(@kod)";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@kod", kuponKodu.Trim());

                using SqlDataReader dr = cmd.ExecuteReader();
                if (!dr.Read())
                {
                    return Basarisiz("Kupon bulunamadi.", araToplam);
                }

                Kupon kupon = KuponOku(dr);
                dr.Close();

                string hata = KuponGecerliMi(conn, kupon, kullaniciId, araToplam);
                if (!string.IsNullOrEmpty(hata))
                {
                    return Basarisiz(hata, araToplam);
                }

                decimal indirim = araToplam * kupon.IndirimOrani / 100m;
                if (kupon.MaksimumIndirimTutari.HasValue && indirim > kupon.MaksimumIndirimTutari.Value)
                {
                    indirim = kupon.MaksimumIndirimTutari.Value;
                }

                indirim = Math.Min(indirim, araToplam);

                return new KuponSonuc
                {
                    Basarili = true,
                    Mesaj = "Kupon uygulandi.",
                    KuponId = kupon.Id,
                    IndirimTutari = indirim,
                    IndirimliToplam = araToplam - indirim
                };
            }
        }

        private static string KuponGecerliMi(SqlConnection conn, Kupon kupon, int kullaniciId, decimal araToplam)
        {
            DateTime simdi = DateTime.Now;

            if (!kupon.AktifMi)
            {
                return "Kupon aktif degil.";
            }

            if (kupon.BaslangicTarihi.HasValue && kupon.BaslangicTarihi.Value > simdi)
            {
                return "Kupon henuz baslamadi.";
            }

            if (kupon.BitisTarihi.HasValue && kupon.BitisTarihi.Value < simdi)
            {
                return "Kuponun suresi dolmus.";
            }

            if (araToplam < kupon.MinimumKiralamaTutari)
            {
                return $"Bu kupon icin minimum tutar {kupon.MinimumKiralamaTutari:0.##} TL.";
            }

            if (kupon.KullanimLimiti.HasValue && kupon.KullanilanAdet >= kupon.KullanimLimiti.Value)
            {
                return "Kupon kullanim limiti dolmus.";
            }

            string kullanimSorgu = @"SELECT COUNT(*)
                                     FROM KuponKullanimlari
                                     WHERE KuponId = @kuponId AND KullaniciId = @kullaniciId";

            SqlCommand kullanimCmd = new SqlCommand(kullanimSorgu, conn);
            kullanimCmd.Parameters.AddWithValue("@kuponId", kupon.Id);
            kullanimCmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);

            return (int)kullanimCmd.ExecuteScalar() > 0
                ? "Bu kupon bu kullanici tarafindan daha once kullanilmis."
                : string.Empty;
        }

        private static Kupon KuponOku(SqlDataReader dr)
        {
            return new Kupon
            {
                Id = Convert.ToInt32(dr["KuponId"]),
                KuponKodu = dr["KuponKodu"].ToString() ?? string.Empty,
                IndirimOrani = Convert.ToInt32(dr["IndirimOrani"]),
                AktifMi = Convert.ToBoolean(dr["AktifMi"]),
                BaslangicTarihi = dr["BaslangicTarihi"] == DBNull.Value ? null : Convert.ToDateTime(dr["BaslangicTarihi"]),
                BitisTarihi = dr["BitisTarihi"] == DBNull.Value ? null : Convert.ToDateTime(dr["BitisTarihi"]),
                MinimumKiralamaTutari = Convert.ToDecimal(dr["MinimumKiralamaTutari"]),
                MaksimumIndirimTutari = dr["MaksimumIndirimTutari"] == DBNull.Value ? null : Convert.ToDecimal(dr["MaksimumIndirimTutari"]),
                KullanimLimiti = dr["KullanimLimiti"] == DBNull.Value ? null : Convert.ToInt32(dr["KullanimLimiti"]),
                KullanilanAdet = Convert.ToInt32(dr["KullanilanAdet"]),
                Aciklama = dr["Aciklama"] == DBNull.Value ? string.Empty : dr["Aciklama"].ToString() ?? string.Empty
            };
        }

        private static KuponSonuc Basarisiz(string mesaj, decimal araToplam)
        {
            return new KuponSonuc
            {
                Basarili = false,
                Mesaj = mesaj,
                IndirimliToplam = araToplam
            };
        }

        private static void KuponParametreleriniEkle(SqlCommand cmd, Kupon kupon)
        {
            cmd.Parameters.AddWithValue("@kod", kupon.KuponKodu.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@oran", kupon.IndirimOrani);
            cmd.Parameters.AddWithValue("@aktif", kupon.AktifMi);
            cmd.Parameters.AddWithValue("@baslangic", kupon.BaslangicTarihi.HasValue ? kupon.BaslangicTarihi.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@bitis", kupon.BitisTarihi.HasValue ? kupon.BitisTarihi.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@minimum", kupon.MinimumKiralamaTutari);
            cmd.Parameters.AddWithValue("@maksimum", kupon.MaksimumIndirimTutari.HasValue ? kupon.MaksimumIndirimTutari.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@limit", kupon.KullanimLimiti.HasValue ? kupon.KullanimLimiti.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@aciklama", string.IsNullOrWhiteSpace(kupon.Aciklama) ? DBNull.Value : kupon.Aciklama);
        }
    }
}
