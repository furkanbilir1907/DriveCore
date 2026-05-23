using Microsoft.Data.SqlClient;
using System.Net;
using System.Net.Mail;

namespace DriveCore.Controllers
{
    public class AdminController
    {

        public bool GirisYap(string kadi, string sifre)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "SELECT * FROM Admin WHERE KullaniciAdi = @kadi AND Sifre = @sifre";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@kadi", kadi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                return dr.HasRows;
            }
        }

        public void AdminKaydet(string kadi, string sifre, string eposta)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "INSERT INTO Admin (KullaniciAdi, Sifre, Eposta) VALUES (@p1, @p2, @p3)";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@p1", kadi);
                cmd.Parameters.AddWithValue("@p2", sifre);
                cmd.Parameters.AddWithValue("@p3", eposta);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool KodGonder(string eposta, string kod)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "UPDATE Admin SET DogrulamaKodu = @kod WHERE Eposta = @eposta";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@kod", kod);
                cmd.Parameters.AddWithValue("@eposta", eposta);

                conn.Open();
                int sonuc = cmd.ExecuteNonQuery();
                return sonuc > 0;
            }
        }

        public bool SifreGuncelle(string eposta, string yeniSifre)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "UPDATE Admin SET Sifre = @sifre, DogrulamaKodu = NULL WHERE Eposta = @eposta";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@sifre", yeniSifre);
                cmd.Parameters.AddWithValue("@eposta", eposta);

                conn.Open();
                int sonuc = cmd.ExecuteNonQuery();
                return sonuc > 0;
            }
        }
        public void MailGonder(string aliciEmail, string kod)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("bilirf11@gmail.com");

            mail.To.Add(aliciEmail);

            mail.Subject = "Şifre Yenileme Kodu";
            mail.Body = "Doğrulama kodunuz: " + kod;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("bilirf11@gmail.com", "aasdshdyoskdkqgn");
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }
        public string RastgeleKodUret()
        {
            Random rnd = new Random();
            return rnd.Next(100000, 999999).ToString();
        }
        public bool AracSil(int id)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "DELETE FROM Araclar WHERE AracId = @id";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                int sonuc = cmd.ExecuteNonQuery();
                return sonuc > 0;
            }
        }
        public bool AracGuncelle(DriveCore.Models.Arac arac)
        {
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = @"UPDATE Araclar SET 
                        Plaka = @plaka, 
                        Marka = @marka, 
                        Model = @model, 
                        Yil = @yil, 
                        GunlukFiyat = @fiyat 
                        WHERE AracId = @id";

                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@plaka", arac.Plaka);
                cmd.Parameters.AddWithValue("@marka", arac.Marka);
                cmd.Parameters.AddWithValue("@model", arac.Model);
                cmd.Parameters.AddWithValue("@yil", arac.Yil);
                cmd.Parameters.AddWithValue("@fiyat", arac.GunlukFiyat);
                cmd.Parameters.AddWithValue("@id", arac.AracId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
