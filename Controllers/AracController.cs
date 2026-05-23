using Microsoft.Data.SqlClient;
using System.Data;
using System;

namespace DriveCore.Controllers
{
    public class AracController
    {
        public void AracEkle(DriveCore.Models.Arac arac)
        {
            try
            {
                using (SqlConnection conn = Veritabani.BaglantiAl())
                {
                    string sorgu = "INSERT INTO Araclar (Plaka, Marka, Model, Yil, GunlukFiyat, Durum) " +
                                   "VALUES (@plaka, @marka, @model, @yil, @fiyat, 'Musait')";

                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@plaka", arac.Plaka);
                    cmd.Parameters.AddWithValue("@marka", arac.Marka);
                    cmd.Parameters.AddWithValue("@model", arac.Model);
                    cmd.Parameters.AddWithValue("@yil", arac.Yil);
                    cmd.Parameters.AddWithValue("@fiyat", arac.GunlukFiyat);

                    conn.Open();
                    int sonuc = cmd.ExecuteNonQuery();

                    if (sonuc > 0)
                    {
                        System.Windows.Forms.MessageBox.Show("Veritabanına fiziksel olarak kayıt yazıldı!");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }

        public static bool AracGuncelle(int id, string plaka, string marka, string model, int yil, decimal gunlukFiyat, string durum)
        {
            try
            {
                using (SqlConnection conn = Veritabani.BaglantiAl())
                {
                    string sorgu = "UPDATE Araclar SET Plaka=@plaka, Marka=@marka, Model=@model, " +
                                   "Yil=@yil, GunlukFiyat=@fiyat, Durum=@durum WHERE AracId=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@plaka", plaka);
                    cmd.Parameters.AddWithValue("@marka", marka);
                    cmd.Parameters.AddWithValue("@model", model);
                    cmd.Parameters.AddWithValue("@yil", yil);
                    cmd.Parameters.AddWithValue("@fiyat", gunlukFiyat);
                    cmd.Parameters.AddWithValue("@durum", durum);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("SQL Hatası: " + ex.Message);
                return false;
            }
        }

        public static bool AracSil(int id)
        {
            try
            {
                using (SqlConnection conn = Veritabani.BaglantiAl())
                {
                    string sorgu = "DELETE FROM Araclar WHERE AracId = @id";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception) { return false; }
        }

        public static DataTable AracListesi()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = Veritabani.BaglantiAl())
            {
                string sorgu = "SELECT * FROM Araclar";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                da.Fill(dt);
            }
            return dt;
        }
    }
}