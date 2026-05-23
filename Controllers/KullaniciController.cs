using DriveCore.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace DriveCore.Controllers
{
    public class KullaniciController
    {
        private const string GonderenEmail = "bilirf11@gmail.com";
        private const string GonderenSifre = "aasdshdyoskdkqgn";

        public int KullaniciKaydet(Kullanici kullanici)
        {
            if (EmailVarMi(kullanici.Email))
            {
                throw new InvalidOperationException("Bu e-posta adresi ile daha once hesap acilmis.");
            }

            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"INSERT INTO Kullanicilar
                        (Ad, Soyad, Email, Telefon, SifreHash, FotoYolu, KayitTarihi, AktifMi)
                    OUTPUT INSERTED.KullaniciId
                    VALUES
                        (@ad, @soyad, @email, @telefon, @sifreHash, @foto, @kayitTarihi, 1)";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@ad", kullanici.Ad);
                cmd.Parameters.AddWithValue("@soyad", kullanici.Soyad);
                cmd.Parameters.AddWithValue("@email", kullanici.Email);
                cmd.Parameters.AddWithValue("@telefon", kullanici.Telefon);
                cmd.Parameters.AddWithValue("@sifreHash", SifreHashle(kullanici.Sifre));
                cmd.Parameters.AddWithValue("@foto", string.IsNullOrWhiteSpace(kullanici.FotoYolu) ? DBNull.Value : kullanici.FotoYolu);
                cmd.Parameters.AddWithValue("@kayitTarihi", DateTime.Now);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public Kullanici? GirisYap(string email, string sifre)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"SELECT TOP 1 KullaniciId, Ad, Soyad, Email, Telefon, FotoYolu, KayitTarihi, AktifMi
                                 FROM Kullanicilar
                                 WHERE Email = @email AND SifreHash = @sifreHash AND AktifMi = 1";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@sifreHash", SifreHashle(sifre));

                conn.Open();
                using SqlDataReader dr = cmd.ExecuteReader();
                return dr.Read() ? KullaniciOku(dr) : null;
            }
        }

        public Kullanici? KullaniciGetir(int kullaniciId)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"SELECT KullaniciId, Ad, Soyad, Email, Telefon, FotoYolu, KayitTarihi, AktifMi
                                 FROM Kullanicilar
                                 WHERE KullaniciId = @id";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@id", kullaniciId);

                conn.Open();
                using SqlDataReader dr = cmd.ExecuteReader();
                return dr.Read() ? KullaniciOku(dr) : null;
            }
        }

        public bool ProfilGuncelle(Kullanici kullanici)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"UPDATE Kullanicilar SET
                        Ad = @ad,
                        Soyad = @soyad,
                        Email = @email,
                        Telefon = @telefon,
                        FotoYolu = @foto
                    WHERE KullaniciId = @id AND AktifMi = 1";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@id", kullanici.Id);
                cmd.Parameters.AddWithValue("@ad", kullanici.Ad);
                cmd.Parameters.AddWithValue("@soyad", kullanici.Soyad);
                cmd.Parameters.AddWithValue("@email", kullanici.Email);
                cmd.Parameters.AddWithValue("@telefon", kullanici.Telefon);
                cmd.Parameters.AddWithValue("@foto", string.IsNullOrWhiteSpace(kullanici.FotoYolu) ? DBNull.Value : kullanici.FotoYolu);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SifreDegistir(int kullaniciId, string eskiSifre, string yeniSifre)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"UPDATE Kullanicilar
                                 SET SifreHash = @yeniSifreHash
                                 WHERE KullaniciId = @id AND SifreHash = @eskiSifreHash AND AktifMi = 1";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@id", kullaniciId);
                cmd.Parameters.AddWithValue("@eskiSifreHash", SifreHashle(eskiSifre));
                cmd.Parameters.AddWithValue("@yeniSifreHash", SifreHashle(yeniSifre));

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public void SifreSifirlamaKoduGonder(string email)
        {
            if (!EmailVarMi(email))
            {
                throw new InvalidOperationException("Bu e-posta adresi ile kayitli kullanici bulunamadi.");
            }

            string kod = RastgeleKodUret();
            DateTime sonGecerlilik = DateTime.Now.AddMinutes(10);

            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"UPDATE Kullanicilar SET
                        SifreSifirlamaKodu = @kod,
                        SifreSifirlamaKoduSonGecerlilik = @sonGecerlilik
                    WHERE Email = @email AND AktifMi = 1";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@kod", kod);
                cmd.Parameters.AddWithValue("@sonGecerlilik", sonGecerlilik);
                cmd.Parameters.AddWithValue("@email", email);

                conn.Open();
                if (cmd.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("Kod olusturulamadi.");
                }
            }

            SifreSifirlamaMailiGonder(email, kod);
        }

        public bool SifreSifirla(string email, string kod, string yeniSifre)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"UPDATE Kullanicilar SET
                        SifreHash = @sifreHash,
                        SifreSifirlamaKodu = NULL,
                        SifreSifirlamaKoduSonGecerlilik = NULL
                    WHERE Email = @email
                      AND SifreSifirlamaKodu = @kod
                      AND SifreSifirlamaKoduSonGecerlilik >= @simdi
                      AND AktifMi = 1";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@sifreHash", SifreHashle(yeniSifre));
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@kod", kod);
                cmd.Parameters.AddWithValue("@simdi", DateTime.Now);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EmailVarMi(string email)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "SELECT COUNT(*) FROM Kullanicilar WHERE Email = @email";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@email", email);

                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        private static Kullanici KullaniciOku(SqlDataReader dr)
        {
            return new Kullanici
            {
                Id = Convert.ToInt32(dr["KullaniciId"]),
                Ad = dr["Ad"].ToString() ?? string.Empty,
                Soyad = dr["Soyad"].ToString() ?? string.Empty,
                Email = dr["Email"].ToString() ?? string.Empty,
                Telefon = dr["Telefon"].ToString() ?? string.Empty,
                FotoYolu = dr["FotoYolu"] == DBNull.Value ? string.Empty : dr["FotoYolu"].ToString() ?? string.Empty,
                KayitTarihi = Convert.ToDateTime(dr["KayitTarihi"]),
                AktifMi = Convert.ToBoolean(dr["AktifMi"])
            };
        }

        private static string SifreHashle(string sifre)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
            return Convert.ToHexString(bytes);
        }

        private static string RastgeleKodUret()
        {
            return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        }

        private static void SifreSifirlamaMailiGonder(string aliciEmail, string kod)
        {
            using MailMessage mail = new MailMessage();
            mail.From = new MailAddress(GonderenEmail);
            mail.To.Add(aliciEmail);
            mail.Subject = "DriveCore Sifre Yenileme Kodu";
            mail.Body = $"DriveCore sifre yenileme kodunuz: {kod}\n\nBu kod 10 dakika gecerlidir.";

            using SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(GonderenEmail, GonderenSifre);
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }
    }
}
