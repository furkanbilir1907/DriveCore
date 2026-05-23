using DriveCore.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DriveCore.Controllers
{
    public class KiralamaController
    {
        private static readonly string[] AktifDurumlar = { "Beklemede", "Aktif" };

        public int KiralamaEkle(Kiralama kiralama)
        {
            KiralamaDogrula(kiralama);

            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                conn.Open();
                using SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    if (kiralama.AracId.HasValue && !AracMusaitMi(conn, transaction, kiralama.AracId.Value, kiralama.BaslangicTarihi, kiralama.BitisTarihi))
                    {
                        throw new InvalidOperationException("Secilen arac bu tarih araliginda musait degil.");
                    }

                    if (kiralama.SurucuId.HasValue && !SurucuMusaitMi(conn, transaction, kiralama.SurucuId.Value, kiralama.BaslangicTarihi, kiralama.BitisTarihi))
                    {
                        throw new InvalidOperationException("Secilen surucu bu tarih araliginda musait degil.");
                    }

                    string sorgu = @"INSERT INTO Kiralamalar
                            (KullaniciId, AracId, SurucuId, KuponId, BaslangicTarihi, BitisTarihi,
                             KiralamaTipi, Durum, AracFiyati, SurucuFiyati, IndirimTutari,
                             ToplamFiyat, OlusturmaTarihi)
                        OUTPUT INSERTED.KiralamaId
                        VALUES
                            (@kullaniciId, @aracId, @surucuId, @kuponId, @baslangic, @bitis,
                             @tip, @durum, @aracFiyati, @surucuFiyati, @indirim,
                             @toplam, @olusturma)";

                    SqlCommand cmd = new SqlCommand(sorgu, conn, transaction);
                    cmd.Parameters.AddWithValue("@kullaniciId", kiralama.KullaniciId);
                    cmd.Parameters.AddWithValue("@aracId", kiralama.AracId.HasValue ? kiralama.AracId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@surucuId", kiralama.SurucuId.HasValue ? kiralama.SurucuId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@kuponId", kiralama.KuponId.HasValue ? kiralama.KuponId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@baslangic", kiralama.BaslangicTarihi);
                    cmd.Parameters.AddWithValue("@bitis", kiralama.BitisTarihi);
                    cmd.Parameters.AddWithValue("@tip", kiralama.KiralamaTipi.ToString());
                    cmd.Parameters.AddWithValue("@durum", kiralama.Durum.ToString());
                    cmd.Parameters.AddWithValue("@aracFiyati", kiralama.AracFiyati);
                    cmd.Parameters.AddWithValue("@surucuFiyati", kiralama.SurucuFiyati);
                    cmd.Parameters.AddWithValue("@indirim", kiralama.IndirimTutari);
                    cmd.Parameters.AddWithValue("@toplam", kiralama.ToplamFiyat);
                    cmd.Parameters.AddWithValue("@olusturma", DateTime.Now);

                    int kiralamaId = (int)cmd.ExecuteScalar();

                    if (kiralama.KuponId.HasValue)
                    {
                        KuponKullanimKaydet(conn, transaction, kiralama.KuponId.Value, kiralama.KullaniciId, kiralamaId);
                    }

                    transaction.Commit();
                    return kiralamaId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public DataTable MusaitAraclariGetir(DateTime baslangic, DateTime bitis)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"SELECT *
                                 FROM Araclar a
                                 WHERE ISNULL(a.Durum, 'Musait') IN ('Musait', 'Müsait')
                                   AND NOT EXISTS (
                                        SELECT 1
                                        FROM Kiralamalar k
                                        WHERE k.AracId = a.AracId
                                          AND k.Durum IN ('Beklemede', 'Aktif')
                                          AND k.BaslangicTarihi < @bitis
                                          AND k.BitisTarihi > @baslangic
                                   )
                                 ORDER BY a.Marka, a.Model";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                da.SelectCommand.Parameters.AddWithValue("@baslangic", baslangic);
                da.SelectCommand.Parameters.AddWithValue("@bitis", bitis);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable MusaitSuruculeriGetir(DateTime baslangic, DateTime bitis)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                conn.Open();
                Veritabani.DegerlendirmeAlanlariniHazirla(conn);

                string sorgu = @"SELECT s.SurucuId, s.Ad, s.Soyad, s.TC, s.EhliyetNo, s.Telefon, s.FotoYolu,
                                        s.GunlukFiyat, COALESCE(p.OrtalamaPuan, s.PuanOrtalamasi, 0) AS PuanOrtalamasi,
                                        ISNULL(s.IsBusy, 0) AS IsBusy,
                                        ISNULL(p.YorumSayisi, 0) AS YorumSayisi
                                 FROM Suruculer s
                                 OUTER APPLY (
                                    SELECT AVG(CAST(k.VerilenPuan AS FLOAT)) AS OrtalamaPuan,
                                           COUNT(*) AS YorumSayisi
                                    FROM Kiralamalar k
                                    WHERE k.SurucuId = s.SurucuId
                                      AND k.VerilenPuan BETWEEN 1 AND 5
                                      AND ISNULL(k.Durum, '') <> 'IptalEdildi'
                                 ) p
                                 WHERE ISNULL(s.IsBusy, 0) = 0
                                   AND NOT EXISTS (
                                        SELECT 1
                                        FROM Kiralamalar k
                                        WHERE k.SurucuId = s.SurucuId
                                          AND k.Durum IN ('Beklemede', 'Aktif')
                                          AND k.BaslangicTarihi < @bitis
                                          AND k.BitisTarihi > @baslangic
                                   )
                                 ORDER BY s.Ad, s.Soyad";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                da.SelectCommand.Parameters.AddWithValue("@baslangic", baslangic);
                da.SelectCommand.Parameters.AddWithValue("@bitis", bitis);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable KullaniciKiralamalariGetir(int kullaniciId)
        {
            KiralamaKontrolEt();

            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                conn.Open();
                Veritabani.DegerlendirmeAlanlariniHazirla(conn);

                string sorgu = @"SELECT k.KiralamaId, k.BaslangicTarihi, k.BitisTarihi, k.KiralamaTipi,
                                        k.Durum, k.ToplamFiyat, k.IndirimTutari,
                                        k.SurucuId, k.VerilenPuan, k.Yorum,
                                        a.Plaka, a.Marka, a.Model,
                                        s.Ad AS SurucuAd, s.Soyad AS SurucuSoyad,
                                        kp.KuponKodu
                                 FROM Kiralamalar k
                                 LEFT JOIN Araclar a ON k.AracId = a.AracId
                                 LEFT JOIN Suruculer s ON k.SurucuId = s.SurucuId
                                 LEFT JOIN Kuponlar kp ON k.KuponId = kp.KuponId
                                 WHERE k.KullaniciId = @kullaniciId
                                 ORDER BY k.BaslangicTarihi DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                da.SelectCommand.Parameters.AddWithValue("@kullaniciId", kullaniciId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool SurucuDegerlendir(int kiralamaId, int kullaniciId, int puan, string yorum)
        {
            if (puan < 1 || puan > 5)
            {
                throw new ArgumentException("Puan 1 ile 5 arasinda olmalidir.");
            }

            string temizYorum = (yorum ?? string.Empty).Trim();
            if (temizYorum.Length > 1000)
            {
                throw new ArgumentException("Yorum en fazla 1000 karakter olabilir.");
            }

            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                conn.Open();
                using SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    Veritabani.DegerlendirmeAlanlariniHazirla(conn, transaction);

                    int? surucuId = KiralamaSurucuIdGetir(conn, transaction, kiralamaId, kullaniciId);
                    if (!surucuId.HasValue)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    string sorgu = @"UPDATE Kiralamalar SET
                                            VerilenPuan = @puan,
                                            Yorum = @yorum
                                     WHERE KiralamaId = @kiralamaId
                                       AND KullaniciId = @kullaniciId
                                       AND SurucuId IS NOT NULL
                                       AND ISNULL(Durum, '') <> 'IptalEdildi'";

                    SqlCommand cmd = new SqlCommand(sorgu, conn, transaction);
                    cmd.Parameters.AddWithValue("@puan", puan);
                    cmd.Parameters.AddWithValue("@yorum", string.IsNullOrWhiteSpace(temizYorum) ? DBNull.Value : temizYorum);
                    cmd.Parameters.AddWithValue("@kiralamaId", kiralamaId);
                    cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);

                    bool sonuc = cmd.ExecuteNonQuery() > 0;
                    if (sonuc)
                    {
                        SurucuPuaniniGuncelle(conn, transaction, surucuId.Value);
                    }

                    transaction.Commit();
                    return sonuc;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public DataTable TumKiralamalariGetir()
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"SELECT k.KiralamaId, ku.Ad + ' ' + ku.Soyad AS Kullanici,
                                        a.Plaka, a.Marka + ' ' + a.Model AS Arac,
                                        s.Ad + ' ' + s.Soyad AS Surucu,
                                        k.BaslangicTarihi, k.BitisTarihi, k.KiralamaTipi,
                                        k.Durum, k.ToplamFiyat, kp.KuponKodu
                                 FROM Kiralamalar k
                                 LEFT JOIN Kullanicilar ku ON k.KullaniciId = ku.KullaniciId
                                 LEFT JOIN Araclar a ON k.AracId = a.AracId
                                 LEFT JOIN Suruculer s ON k.SurucuId = s.SurucuId
                                 LEFT JOIN Kuponlar kp ON k.KuponId = kp.KuponId
                                 ORDER BY k.OlusturmaTarihi DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool KiralamaIptalEt(int kiralamaId, int kullaniciId, string iptalNedeni)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                conn.Open();
                Veritabani.DegerlendirmeAlanlariniHazirla(conn);
                int? surucuId = KiralamaSurucuIdGetir(conn, null, kiralamaId, kullaniciId);

                string sorgu = @"UPDATE Kiralamalar SET
                        Durum = @durum,
                        IptalTarihi = @iptalTarihi,
                        IptalNedeni = @iptalNedeni
                    WHERE KiralamaId = @kiralamaId
                      AND KullaniciId = @kullaniciId
                      AND Durum IN ('Beklemede', 'Aktif')
                      AND BaslangicTarihi > GETDATE()";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@durum", KiralamaDurumu.IptalEdildi.ToString());
                cmd.Parameters.AddWithValue("@iptalTarihi", DateTime.Now);
                cmd.Parameters.AddWithValue("@iptalNedeni", string.IsNullOrWhiteSpace(iptalNedeni) ? DBNull.Value : iptalNedeni);
                cmd.Parameters.AddWithValue("@kiralamaId", kiralamaId);
                cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);

                bool sonuc = cmd.ExecuteNonQuery() > 0;
                if (sonuc && surucuId.HasValue)
                {
                    SurucuPuaniniGuncelle(conn, null, surucuId.Value);
                }

                return sonuc;
            }
        }

        public int KullaniciKiralamalariniTemizle(int kullaniciId)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                conn.Open();
                using SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    Veritabani.DegerlendirmeAlanlariniHazirla(conn, transaction);
                    List<int> etkilenenSurucuIdleri = new List<int>();

                    SqlCommand surucuCmd = new SqlCommand(
                        @"SELECT DISTINCT SurucuId
                          FROM Kiralamalar
                          WHERE KullaniciId = @kullaniciId
                            AND SurucuId IS NOT NULL",
                        conn,
                        transaction);
                    surucuCmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);

                    using (SqlDataReader dr = surucuCmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            etkilenenSurucuIdleri.Add(Convert.ToInt32(dr["SurucuId"]));
                        }
                    }

                    string kuponSorgu = @"DELETE kk
                                          FROM KuponKullanimlari kk
                                          INNER JOIN Kiralamalar k ON kk.KiralamaId = k.KiralamaId
                                          WHERE k.KullaniciId = @kullaniciId";

                    SqlCommand kuponCmd = new SqlCommand(kuponSorgu, conn, transaction);
                    kuponCmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                    kuponCmd.ExecuteNonQuery();

                    string kiralamaSorgu = "DELETE FROM Kiralamalar WHERE KullaniciId = @kullaniciId";
                    SqlCommand kiralamaCmd = new SqlCommand(kiralamaSorgu, conn, transaction);
                    kiralamaCmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                    int silinenAdet = kiralamaCmd.ExecuteNonQuery();

                    foreach (int surucuId in etkilenenSurucuIdleri)
                    {
                        SurucuPuaniniGuncelle(conn, transaction, surucuId);
                    }

                    transaction.Commit();
                    return silinenAdet;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public decimal ToplamFiyatHesapla(int? aracId, int? surucuId, DateTime baslangic, DateTime bitis)
        {
            if (bitis <= baslangic)
            {
                throw new ArgumentException("Bitis tarihi baslangic tarihinden sonra olmalidir.");
            }

            int gunSayisi = Math.Max(1, (int)Math.Ceiling((bitis - baslangic).TotalDays));
            decimal aracFiyati = aracId.HasValue ? GunlukFiyatGetir("Araclar", "AracId", "GunlukFiyat", aracId.Value) : 0m;
            decimal surucuFiyati = surucuId.HasValue ? GunlukFiyatGetir("Suruculer", "SurucuId", "GunlukFiyat", surucuId.Value) : 0m;

            return (aracFiyati + surucuFiyati) * gunSayisi;
        }

        public void KiralamaKontrolEt()
        {
            using (SqlConnection baglanti = Veritabani.BaglantiAl())
            {
                baglanti.Open();

                string sorgu = @"UPDATE Kiralamalar
                                 SET Durum = @tamamlandi
                                 WHERE BitisTarihi < GETDATE()
                                   AND Durum IN ('Beklemede', 'Aktif')";

                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@tamamlandi", KiralamaDurumu.Tamamlandi.ToString());
                cmd.ExecuteNonQuery();
            }
        }

        public void DurumlariGuncelle()
        {
            KiralamaKontrolEt();
        }

        private static void KiralamaDogrula(Kiralama kiralama)
        {
            if (kiralama.KullaniciId <= 0)
            {
                throw new ArgumentException("Kiralama icin kullanici bilgisi zorunludur.");
            }

            if (kiralama.BitisTarihi <= kiralama.BaslangicTarihi)
            {
                throw new ArgumentException("Bitis tarihi baslangic tarihinden sonra olmalidir.");
            }

            if (!kiralama.AracId.HasValue && !kiralama.SurucuId.HasValue)
            {
                throw new ArgumentException("Kiralama icin arac veya surucu secilmelidir.");
            }
        }

        private static bool AracMusaitMi(SqlConnection conn, SqlTransaction transaction, int aracId, DateTime baslangic, DateTime bitis)
        {
            string sorgu = @"SELECT COUNT(*)
                             FROM Kiralamalar
                             WHERE AracId = @aracId
                               AND Durum IN ('Beklemede', 'Aktif')
                               AND BaslangicTarihi < @bitis
                               AND BitisTarihi > @baslangic";

            SqlCommand cmd = new SqlCommand(sorgu, conn, transaction);
            cmd.Parameters.AddWithValue("@aracId", aracId);
            cmd.Parameters.AddWithValue("@baslangic", baslangic);
            cmd.Parameters.AddWithValue("@bitis", bitis);

            return (int)cmd.ExecuteScalar() == 0;
        }

        private static bool SurucuMusaitMi(SqlConnection conn, SqlTransaction transaction, int surucuId, DateTime baslangic, DateTime bitis)
        {
            string sorgu = @"SELECT COUNT(*)
                             FROM Kiralamalar
                             WHERE SurucuId = @surucuId
                               AND Durum IN ('Beklemede', 'Aktif')
                               AND BaslangicTarihi < @bitis
                               AND BitisTarihi > @baslangic";

            SqlCommand cmd = new SqlCommand(sorgu, conn, transaction);
            cmd.Parameters.AddWithValue("@surucuId", surucuId);
            cmd.Parameters.AddWithValue("@baslangic", baslangic);
            cmd.Parameters.AddWithValue("@bitis", bitis);

            return (int)cmd.ExecuteScalar() == 0;
        }

        private static void KuponKullanimKaydet(SqlConnection conn, SqlTransaction transaction, int kuponId, int kullaniciId, int kiralamaId)
        {
            string kullanimSorgu = @"INSERT INTO KuponKullanimlari (KuponId, KullaniciId, KiralamaId, KullanildigiTarih)
                                     VALUES (@kuponId, @kullaniciId, @kiralamaId, @tarih)";

            SqlCommand kullanimCmd = new SqlCommand(kullanimSorgu, conn, transaction);
            kullanimCmd.Parameters.AddWithValue("@kuponId", kuponId);
            kullanimCmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
            kullanimCmd.Parameters.AddWithValue("@kiralamaId", kiralamaId);
            kullanimCmd.Parameters.AddWithValue("@tarih", DateTime.Now);
            kullanimCmd.ExecuteNonQuery();

            string kuponSorgu = "UPDATE Kuponlar SET KullanilanAdet = KullanilanAdet + 1 WHERE KuponId = @kuponId";
            SqlCommand kuponCmd = new SqlCommand(kuponSorgu, conn, transaction);
            kuponCmd.Parameters.AddWithValue("@kuponId", kuponId);
            kuponCmd.ExecuteNonQuery();
        }

        private static int? KiralamaSurucuIdGetir(SqlConnection conn, SqlTransaction? transaction, int kiralamaId, int kullaniciId)
        {
            string sorgu = @"SELECT SurucuId
                             FROM Kiralamalar
                             WHERE KiralamaId = @kiralamaId
                               AND KullaniciId = @kullaniciId
                               AND SurucuId IS NOT NULL";

            SqlCommand cmd = transaction == null
                ? new SqlCommand(sorgu, conn)
                : new SqlCommand(sorgu, conn, transaction);

            cmd.Parameters.AddWithValue("@kiralamaId", kiralamaId);
            cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);

            object? sonuc = cmd.ExecuteScalar();
            return sonuc == null || sonuc == DBNull.Value ? null : Convert.ToInt32(sonuc);
        }

        private static void SurucuPuaniniGuncelle(SqlConnection conn, SqlTransaction? transaction, int surucuId)
        {
            string sorgu = @"UPDATE Suruculer
                             SET PuanOrtalamasi = ISNULL((
                                SELECT AVG(CAST(k.VerilenPuan AS FLOAT))
                                FROM Kiralamalar k
                                WHERE k.SurucuId = @surucuId
                                  AND k.VerilenPuan BETWEEN 1 AND 5
                                  AND ISNULL(k.Durum, '') <> 'IptalEdildi'
                             ), 0)
                             WHERE SurucuId = @surucuId";

            SqlCommand cmd = transaction == null
                ? new SqlCommand(sorgu, conn)
                : new SqlCommand(sorgu, conn, transaction);

            cmd.Parameters.AddWithValue("@surucuId", surucuId);
            cmd.ExecuteNonQuery();
        }

        private static decimal GunlukFiyatGetir(string tabloAdi, string idKolonu, string fiyatKolonu, int id)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = $"SELECT {fiyatKolonu} FROM {tabloAdi} WHERE {idKolonu} = @id";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                object? sonuc = cmd.ExecuteScalar();
                return sonuc == null || sonuc == DBNull.Value ? 0m : Convert.ToDecimal(sonuc);
            }
        }
    }
}
