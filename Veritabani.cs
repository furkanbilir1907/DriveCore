using Microsoft.Data.SqlClient;

namespace DriveCore
{
    public static class Veritabani
    {
        private const string VeritabaniDosyaAdi = "DriveCoreDB.mdf";

        public static string baglantiCumlesi
        {
            get
            {
                string veritabaniYolu = VeritabaniYolunuBul();
                return $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={veritabaniYolu};Integrated Security=True;Connect Timeout=30;";
            }
        }

        public static SqlConnection BaglantiAl()
        {
            return new SqlConnection(baglantiCumlesi);
        }

        public static void DegerlendirmeAlanlariniHazirla(SqlConnection conn, SqlTransaction? transaction = null)
        {
            string sorgu = @"
IF OBJECT_ID('dbo.Suruculer', 'U') IS NOT NULL AND COL_LENGTH('dbo.Suruculer', 'PuanOrtalamasi') IS NULL
    ALTER TABLE dbo.Suruculer ADD PuanOrtalamasi FLOAT NOT NULL CONSTRAINT DF_Suruculer_Puan DEFAULT 0;

IF OBJECT_ID('dbo.Suruculer', 'U') IS NOT NULL AND COL_LENGTH('dbo.Suruculer', 'GunlukFiyat') IS NULL
    ALTER TABLE dbo.Suruculer ADD GunlukFiyat DECIMAL(18,2) NOT NULL CONSTRAINT DF_Suruculer_GunlukFiyat DEFAULT 0;

IF OBJECT_ID('dbo.Suruculer', 'U') IS NOT NULL AND COL_LENGTH('dbo.Suruculer', 'IsBusy') IS NULL
    ALTER TABLE dbo.Suruculer ADD IsBusy BIT NOT NULL CONSTRAINT DF_Suruculer_IsBusy DEFAULT 0;

IF OBJECT_ID('dbo.Kiralamalar', 'U') IS NOT NULL AND COL_LENGTH('dbo.Kiralamalar', 'Durum') IS NULL
    ALTER TABLE dbo.Kiralamalar ADD Durum NVARCHAR(30) NOT NULL CONSTRAINT DF_Kiralamalar_Durum DEFAULT 'Beklemede';

IF OBJECT_ID('dbo.Kiralamalar', 'U') IS NOT NULL AND COL_LENGTH('dbo.Kiralamalar', 'OlusturmaTarihi') IS NULL
    ALTER TABLE dbo.Kiralamalar ADD OlusturmaTarihi DATETIME2 NOT NULL CONSTRAINT DF_Kiralamalar_Olusturma DEFAULT SYSDATETIME();

IF OBJECT_ID('dbo.Kiralamalar', 'U') IS NOT NULL AND COL_LENGTH('dbo.Kiralamalar', 'Yorum') IS NULL
    ALTER TABLE dbo.Kiralamalar ADD Yorum NVARCHAR(1000) NULL;

IF OBJECT_ID('dbo.Kiralamalar', 'U') IS NOT NULL AND COL_LENGTH('dbo.Kiralamalar', 'VerilenPuan') IS NULL
    ALTER TABLE dbo.Kiralamalar ADD VerilenPuan INT NOT NULL CONSTRAINT DF_Kiralamalar_Puan DEFAULT 0;";

            SqlCommand cmd = transaction == null
                ? new SqlCommand(sorgu, conn)
                : new SqlCommand(sorgu, conn, transaction);

            cmd.ExecuteNonQuery();
        }

        public static bool AdminGirisKontrol(string sifre)
        {
            using (SqlConnection conn = BaglantiAl())
            {
                string query = "SELECT COUNT(*) FROM Admin WHERE Sifre = @sifre";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@sifre", sifre);
                conn.Open();
                int sonuc = (int)cmd.ExecuteScalar();
                return sonuc > 0;
            }
        }

        private static string VeritabaniYolunuBul()
        {
            string calismaDiziniDb = Path.Combine(AppContext.BaseDirectory, VeritabaniDosyaAdi);
            if (File.Exists(calismaDiziniDb))
            {
                return calismaDiziniDb;
            }

            DirectoryInfo? dizin = new DirectoryInfo(AppContext.BaseDirectory);
            while (dizin != null)
            {
                string adayYol = Path.Combine(dizin.FullName, VeritabaniDosyaAdi);
                if (File.Exists(adayYol))
                {
                    return adayYol;
                }

                dizin = dizin.Parent;
            }

            throw new FileNotFoundException($"{VeritabaniDosyaAdi} bulunamadi. Proje klasorunu USB'ye alirken MDF dosyasini da kopyaladigindan emin ol.", VeritabaniDosyaAdi);
        }
    }
}
