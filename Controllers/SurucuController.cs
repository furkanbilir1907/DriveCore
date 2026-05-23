using DriveCore.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DriveCore.Controllers
{
    public class SurucuController
    {
        public DataTable SurucuListele()
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                conn.Open();
                Veritabani.DegerlendirmeAlanlariniHazirla(conn);

                string sorgu = @"
SELECT s.SurucuId, s.Ad, s.Soyad, s.TC, s.EhliyetNo, s.Telefon, s.FotoYolu,
       s.GunlukFiyat, COALESCE(p.OrtalamaPuan, s.PuanOrtalamasi, 0) AS PuanOrtalamasi,
       ISNULL(s.IsBusy, 0) AS IsBusy,
       ISNULL(p.YorumSayisi, 0) AS YorumSayisi,
       y.SonYorum,
       y.SonYorumSahibi
FROM Suruculer s
OUTER APPLY (
    SELECT AVG(CAST(k.VerilenPuan AS FLOAT)) AS OrtalamaPuan,
           COUNT(*) AS YorumSayisi
    FROM Kiralamalar k
    WHERE k.SurucuId = s.SurucuId
      AND k.VerilenPuan BETWEEN 1 AND 5
      AND ISNULL(k.Durum, '') <> 'IptalEdildi'
) p
OUTER APPLY (
    SELECT TOP 1 k.Yorum AS SonYorum,
           LTRIM(RTRIM(ISNULL(ku.Ad, '') + ' ' + ISNULL(ku.Soyad, ''))) AS SonYorumSahibi
    FROM Kiralamalar k
    LEFT JOIN Kullanicilar ku ON k.KullaniciId = ku.KullaniciId
    WHERE k.SurucuId = s.SurucuId
      AND NULLIF(LTRIM(RTRIM(ISNULL(k.Yorum, ''))), '') IS NOT NULL
      AND k.VerilenPuan BETWEEN 1 AND 5
      AND ISNULL(k.Durum, '') <> 'IptalEdildi'
    ORDER BY k.OlusturmaTarihi DESC
) y
ORDER BY s.Ad, s.Soyad";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void SurucuEkle(Surucu s)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "INSERT INTO Suruculer (Ad, Soyad, TC, EhliyetNo, Telefon, [FotoYolu], GunlukFiyat) VALUES (@ad, @soyad, @tc, @ehliyet, @tel, @foto, @fiyat)";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@ad", s.Ad);
                cmd.Parameters.AddWithValue("@soyad", s.Soyad);
                cmd.Parameters.AddWithValue("@tc", s.TC ?? "00000000000");
                cmd.Parameters.AddWithValue("@ehliyet", s.EhliyetNo);
                cmd.Parameters.AddWithValue("@tel", s.Telefon);
                cmd.Parameters.AddWithValue("@foto", s.FotoYolu ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@fiyat", s.GunlukFiyat);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SurucuSil(int id)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "DELETE FROM Suruculer WHERE SurucuId = @id";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SurucuGuncelle(Surucu s)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "UPDATE [Suruculer] SET [Ad]=@ad, [Soyad]=@soyad, [TC]=@tc, [EhliyetNo]=@ehliyet, [Telefon]=@tel, [FotoYolu]=@foto, [GunlukFiyat]=@fiyat WHERE [SurucuId]=@id";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@ad", s.Ad);
                cmd.Parameters.AddWithValue("@soyad", s.Soyad);
                cmd.Parameters.AddWithValue("@tc", s.TC ?? "00000000000");
                cmd.Parameters.AddWithValue("@ehliyet", s.EhliyetNo);
                cmd.Parameters.AddWithValue("@tel", s.Telefon);
                cmd.Parameters.AddWithValue("@foto", s.FotoYolu ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@fiyat", s.GunlukFiyat);
                cmd.Parameters.AddWithValue("@id", s.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable SurucuAra(string anahtar)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "SELECT * FROM Suruculer WHERE Ad LIKE @anahtar OR Soyad LIKE @anahtar OR EhliyetNo LIKE @anahtar";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                da.SelectCommand.Parameters.AddWithValue("@anahtar", "%" + anahtar + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
