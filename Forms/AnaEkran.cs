using DriveCore.Controllers;
using DriveCore.Models;
using Microsoft.Web.WebView2.Core;
using Newtonsoft.Json.Linq;
using System.Data;

namespace DriveCore.Forms
{
    public partial class AnaEkran : Form
    {
        private int? aktifKullaniciId;

        public AnaEkran()
        {
            InitializeComponent();
            Load += AnaEkran_Load;
        }

        private async void AnaEkran_Load(object? sender, EventArgs e)
        {
            await Baslat();
        }

        private async Task Baslat()
        {
            await webView21.EnsureCoreWebView2Async();
            webView21.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

            string dosyaYolu = Path.Combine(Application.StartupPath, "index.html");
            webView21.CoreWebView2.Navigate(new Uri(dosyaYolu).AbsoluteUri);
        }

        private async void CoreWebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                string gelenVeri = e.TryGetWebMessageAsString();
                if (string.IsNullOrWhiteSpace(gelenVeri)) return;

                if (!gelenVeri.TrimStart().StartsWith("{"))
                {
                    await EskiMesajiIsle(gelenVeri);
                    return;
                }

                JObject data = JObject.Parse(gelenVeri);
                string islem = DegerAl(data, "Islem");

                switch (islem)
                {
                    case "ADMIN_GIRIS":
                        await AdminGirisYap(data);
                        break;
                    case "FILO_LISTELE":
                        await FiloyuYukle();
                        break;
                    case "ARAC_EKLE":
                        await AracEkle(data);
                        break;
                    case "ARAC_GUNCELLE":
                        await AracGuncelle(data);
                        break;
                    case "ARAC_SIL":
                        await AracSil(data);
                        break;
                    case "SURUCU_LISTELE":
                        await SuruculeriYukle();
                        break;
                    case "SURUCU_EKLE":
                        await SurucuEkle(data);
                        break;
                    case "SURUCU_GUNCELLE":
                        await SurucuGuncelle(data);
                        break;
                    case "SURUCU_SIL":
                        await SurucuSil(data);
                        break;
                    case "KUPON_LISTELE":
                        await KuponlariYukle();
                        break;
                    case "KUPON_EKLE":
                        await KuponEkle(data);
                        break;
                    case "KUPON_GUNCELLE":
                        await KuponGuncelle(data);
                        break;
                    case "KUPON_SIL":
                        await KuponSil(data);
                        break;
                    case "KULLANICI_KAYIT":
                        await KullaniciKayit(data);
                        break;
                    case "KULLANICI_GIRIS":
                        await KullaniciGiris(data);
                        break;
                    case "SIFRE_KOD_GONDER":
                        await SifreKoduGonder(data);
                        break;
                    case "SIFRE_YENILE":
                        await SifreYenile(data);
                        break;
                    case "KULLANICI_CIKIS":
                        aktifKullaniciId = null;
                        await JsCagir("oturumKapatildi", new { });
                        break;
                    case "PROFIL_GETIR":
                        await ProfilGetir();
                        break;
                    case "PROFIL_GUNCELLE":
                        await ProfilGuncelle(data);
                        break;
                    case "MUSAITLIK_ARA":
                        await MusaitlikAra(data);
                        break;
                    case "KUPON_UYGULA":
                        await KuponUygula(data);
                        break;
                    case "KIRALAMA_OLUSTUR":
                        await KiralamaOlustur(data);
                        break;
                    case "KIRALAMALARIM_LISTELE":
                        await KiralamalarimiYukle();
                        break;
                    case "KIRALAMALARIM_TEMIZLE":
                        await KiralamalarimiTemizle();
                        break;
                    case "KIRALAMA_IPTAL":
                        await KiralamaIptalEt(data);
                        break;
                    case "SURUCU_DEGERLENDIR":
                        await SurucuDegerlendir(data);
                        break;
                    default:
                        await BildirimGoster(false, "Bilinmeyen işlem: " + islem);
                        break;
                }
            }
            catch (Exception ex)
            {
                await BildirimGoster(false, "Bir hata oluştu: " + ex.Message);
            }
        }

        private async Task EskiMesajiIsle(string gelenVeri)
        {
            if (gelenVeri.Contains("GIRIS_YAP:"))
            {
                string sifre = gelenVeri.Split(':')[1];
                bool girisBasarili = await Task.Run(() => Veritabani.AdminGirisKontrol(sifre));
                if (girisBasarili)
                {
                    await JsCagir("yetkiVer", new { });
                }
                else
                {
                    await BildirimGoster(false, "Hatalı admin şifresi.");
                }
            }
        }

        private async Task AdminGirisYap(JObject data)
        {
            string sifre = DegerAl(data, "Sifre");
            bool girisBasarili = await Task.Run(() => Veritabani.AdminGirisKontrol(sifre));

            if (girisBasarili)
            {
                await JsCagir("yetkiVer", new { });
                await FiloyuYukle();
                await SuruculeriYukle();
                await KuponlariYukle();
                await BildirimGoster(true, "Admin girişi başarılı.");
            }
            else
            {
                await BildirimGoster(false, "Hatalı admin şifresi.");
            }
        }

        private async Task AracEkle(JObject data)
        {
            Arac yeniArac = new Arac
            {
                Plaka = DegerAl(data, "Plaka"),
                Marka = DegerAl(data, "Marka"),
                Model = DegerAl(data, "Model"),
                Yil = IntAl(data, "Yil"),
                GunlukFiyat = DecimalAl(data, "GunlukFiyat")
            };

            AracController controller = new AracController();
            controller.AracEkle(yeniArac);

            await FiloyuYukle();
            await BildirimGoster(true, "Araç eklendi.");
        }

        private async Task AracGuncelle(JObject data)
        {
            Arac guncelArac = new Arac
            {
                AracId = IntAl(data, "AracId"),
                Plaka = DegerAl(data, "Plaka"),
                Marka = DegerAl(data, "Marka"),
                Model = DegerAl(data, "Model"),
                Yil = IntAl(data, "Yil"),
                GunlukFiyat = DecimalAl(data, "GunlukFiyat")
            };

            AdminController adminCont = new AdminController();
            bool sonuc = adminCont.AracGuncelle(guncelArac);

            await FiloyuYukle();
            await BildirimGoster(sonuc, sonuc ? "Araç güncellendi." : "Araç güncellenemedi.");
        }

        private async Task AracSil(JObject data)
        {
            int silinecekId = IntAl(data, "Id");
            AdminController adminCont = new AdminController();
            bool sonuc = adminCont.AracSil(silinecekId);

            await FiloyuYukle();
            await BildirimGoster(sonuc, sonuc ? "Araç silindi." : "Araç silinemedi. Kiralama geçmişi olabilir.");
        }

        private async Task SurucuEkle(JObject data)
        {
            Surucu surucu = SurucuOku(data);
            SurucuController controller = new SurucuController();
            controller.SurucuEkle(surucu);

            await SuruculeriYukle();
            await BildirimGoster(true, "Sürücü eklendi.");
        }

        private async Task SurucuGuncelle(JObject data)
        {
            Surucu surucu = SurucuOku(data);
            surucu.Id = IntAl(data, "SurucuId");

            SurucuController controller = new SurucuController();
            controller.SurucuGuncelle(surucu);

            await SuruculeriYukle();
            await BildirimGoster(true, "Sürücü güncellendi.");
        }

        private async Task SurucuSil(JObject data)
        {
            int surucuId = IntAl(data, "Id");
            SurucuController controller = new SurucuController();
            controller.SurucuSil(surucuId);

            await SuruculeriYukle();
            await BildirimGoster(true, "Sürücü silindi.");
        }

        private async Task KuponEkle(JObject data)
        {
            Kupon kupon = KuponOku(data);
            KuponController controller = new KuponController();
            controller.KuponEkle(kupon);

            await KuponlariYukle();
            await BildirimGoster(true, "Kupon oluşturuldu.");
        }

        private async Task KuponGuncelle(JObject data)
        {
            Kupon kupon = KuponOku(data);
            kupon.Id = IntAl(data, "KuponId");

            KuponController controller = new KuponController();
            bool sonuc = controller.KuponGuncelle(kupon);

            await KuponlariYukle();
            await BildirimGoster(sonuc, sonuc ? "Kupon güncellendi." : "Kupon güncellenemedi.");
        }

        private async Task KuponSil(JObject data)
        {
            int kuponId = IntAl(data, "Id");
            KuponController controller = new KuponController();
            bool sonuc = controller.KuponSil(kuponId);

            await KuponlariYukle();
            await BildirimGoster(sonuc, sonuc ? "Kupon pasife alındı." : "Kupon güncellenemedi.");
        }

        private async Task KullaniciKayit(JObject data)
        {
            Kullanici kullanici = new Kullanici
            {
                Ad = DegerAl(data, "Ad"),
                Soyad = DegerAl(data, "Soyad"),
                Email = DegerAl(data, "Email"),
                Telefon = DegerAl(data, "Telefon"),
                Sifre = DegerAl(data, "Sifre"),
                FotoYolu = DegerAl(data, "FotoYolu")
            };

            KullaniciController controller = new KullaniciController();
            int kullaniciId = controller.KullaniciKaydet(kullanici);
            aktifKullaniciId = kullaniciId;

            Kullanici? kayitliKullanici = controller.KullaniciGetir(kullaniciId);
            await JsCagir("oturumBasarili", KullaniciPayload(kayitliKullanici));
            await BildirimGoster(true, "Hesap oluşturuldu.");
        }

        private async Task KullaniciGiris(JObject data)
        {
            KullaniciController controller = new KullaniciController();
            Kullanici? kullanici = controller.GirisYap(DegerAl(data, "Email"), DegerAl(data, "Sifre"));

            if (kullanici == null)
            {
                await BildirimGoster(false, "E-posta veya şifre hatalı.");
                return;
            }

            aktifKullaniciId = kullanici.Id;
            await JsCagir("oturumBasarili", KullaniciPayload(kullanici));
            await BildirimGoster(true, "Giriş başarılı.");
        }

        private async Task SifreKoduGonder(JObject data)
        {
            string email = DegerAl(data, "Email");
            KullaniciController controller = new KullaniciController();

            await Task.Run(() => controller.SifreSifirlamaKoduGonder(email));
            await JsCagir("sifreKodGonderildi", new { Email = email });
            await BildirimGoster(true, "Sifre yenileme kodu mail adresine gonderildi.");
        }

        private async Task SifreYenile(JObject data)
        {
            KullaniciController controller = new KullaniciController();
            bool sonuc = controller.SifreSifirla(
                DegerAl(data, "Email"),
                DegerAl(data, "Kod"),
                DegerAl(data, "YeniSifre"));

            if (sonuc)
            {
                await JsCagir("sifreYenilendi", new { });
            }

            await BildirimGoster(sonuc, sonuc ? "Sifre yenilendi. Yeni sifrenle giris yapabilirsin." : "Kod hatali veya suresi dolmus.");
        }

        private async Task ProfilGetir()
        {
            if (!aktifKullaniciId.HasValue)
            {
                await BildirimGoster(false, "Profil için önce giriş yapmalısın.");
                return;
            }

            KullaniciController controller = new KullaniciController();
            Kullanici? kullanici = controller.KullaniciGetir(aktifKullaniciId.Value);
            await JsCagir("profilYazdir", KullaniciPayload(kullanici));
        }

        private async Task ProfilGuncelle(JObject data)
        {
            if (!aktifKullaniciId.HasValue)
            {
                await BildirimGoster(false, "Profil güncellemek için önce giriş yapmalısın.");
                return;
            }

            string fotoYolu = ProfilFotografiniKaydet(DegerAl(data, "FotoYolu"), aktifKullaniciId.Value);

            Kullanici kullanici = new Kullanici
            {
                Id = aktifKullaniciId.Value,
                Ad = DegerAl(data, "Ad"),
                Soyad = DegerAl(data, "Soyad"),
                Email = DegerAl(data, "Email"),
                Telefon = DegerAl(data, "Telefon"),
                FotoYolu = fotoYolu
            };

            KullaniciController controller = new KullaniciController();
            bool sonuc = controller.ProfilGuncelle(kullanici);
            Kullanici? guncelKullanici = controller.KullaniciGetir(aktifKullaniciId.Value);

            await JsCagir("oturumBasarili", KullaniciPayload(guncelKullanici));
            await BildirimGoster(sonuc, sonuc ? "Profil güncellendi." : "Profil güncellenemedi.");
        }

        private async Task MusaitlikAra(JObject data)
        {
            DateTime baslangic = DateTimeAl(data, "Baslangic");
            DateTime bitis = DateTimeAl(data, "Bitis");

            KiralamaController controller = new KiralamaController();
            DataTable araclar = controller.MusaitAraclariGetir(baslangic, bitis);
            DataTable suruculer = controller.MusaitSuruculeriGetir(baslangic, bitis);

            await JsCagir("musaitlikYazdir", new
            {
                Araclar = DataTableListeyeCevir(araclar),
                Suruculer = DataTableListeyeCevir(suruculer)
            });
        }

        private async Task KuponUygula(JObject data)
        {
            if (!aktifKullaniciId.HasValue)
            {
                await BildirimGoster(false, "Kupon kullanmak için önce giriş yapmalısın.");
                return;
            }

            KuponController controller = new KuponController();
            KuponSonuc sonuc = controller.KuponUygula(DegerAl(data, "KuponKodu"), aktifKullaniciId.Value, DecimalAl(data, "AraToplam"));
            await JsCagir("kuponSonucuYazdir", sonuc);
        }

        private async Task KiralamaOlustur(JObject data)
        {
            if (!aktifKullaniciId.HasValue)
            {
                await BildirimGoster(false, "Kiralama yapmak için önce giriş yapmalısın.");
                return;
            }

            Kiralama kiralama = new Kiralama
            {
                KullaniciId = aktifKullaniciId.Value,
                AracId = NullableIntAl(data, "AracId"),
                SurucuId = NullableIntAl(data, "SurucuId"),
                KuponId = NullableIntAl(data, "KuponId"),
                BaslangicTarihi = DateTimeAl(data, "Baslangic"),
                BitisTarihi = DateTimeAl(data, "Bitis"),
                KiralamaTipi = KiralamaTipiAl(NullableIntAl(data, "AracId"), NullableIntAl(data, "SurucuId")),
                Durum = KiralamaDurumu.Beklemede,
                AracFiyati = DecimalAl(data, "AracFiyati"),
                SurucuFiyati = DecimalAl(data, "SurucuFiyati"),
                IndirimTutari = DecimalAl(data, "IndirimTutari"),
                ToplamFiyat = DecimalAl(data, "ToplamFiyat")
            };

            KiralamaController controller = new KiralamaController();
            int kiralamaId = controller.KiralamaEkle(kiralama);

            await KiralamalarimiYukle();
            await JsCagir("kiralamaOlustu", new { KiralamaId = kiralamaId });
            await BildirimGoster(true, "Kiralama oluşturuldu.");
        }

        private async Task KiralamaIptalEt(JObject data)
        {
            if (!aktifKullaniciId.HasValue)
            {
                await BildirimGoster(false, "İptal işlemi için önce giriş yapmalısın.");
                return;
            }

            KiralamaController controller = new KiralamaController();
            bool sonuc = controller.KiralamaIptalEt(IntAl(data, "KiralamaId"), aktifKullaniciId.Value, DegerAl(data, "IptalNedeni"));

            await KiralamalarimiYukle();
            await BildirimGoster(sonuc, sonuc ? "Kiralama iptal edildi." : "Bu kiralama iptal edilemiyor.");
        }

        private async Task SurucuDegerlendir(JObject data)
        {
            if (!aktifKullaniciId.HasValue)
            {
                await BildirimGoster(false, "Sürücü değerlendirmek için önce giriş yapmalısın.");
                return;
            }

            KiralamaController controller = new KiralamaController();
            bool sonuc = controller.SurucuDegerlendir(
                IntAl(data, "KiralamaId"),
                aktifKullaniciId.Value,
                IntAl(data, "Puan"),
                DegerAl(data, "Yorum"));

            await KiralamalarimiYukle();
            await SuruculeriYukle();
            await BildirimGoster(sonuc, sonuc ? "Sürücü değerlendirmen kaydedildi." : "Bu kiralama için sürücü değerlendirmesi yapılamıyor.");
        }

        private async Task KiralamalarimiTemizle()
        {
            if (!aktifKullaniciId.HasValue)
            {
                await BildirimGoster(false, "Kayitlari temizlemek icin once giris yapmalisin.");
                return;
            }

            KiralamaController controller = new KiralamaController();
            int silinenAdet = controller.KullaniciKiralamalariniTemizle(aktifKullaniciId.Value);

            await KiralamalarimiYukle();
            await BildirimGoster(true, $"{silinenAdet} kiralama kaydi temizlendi.");
        }

        public async Task FiloyuYukle()
        {
            DataTable dt = AracController.AracListesi();
            var aracListesi = DataTableListeyeCevir(dt);

            await JsCagir("listeyiYazdir", aracListesi);
            await JsCagir("adminTabloYazdir", aracListesi);
        }

        private async Task SuruculeriYukle()
        {
            SurucuController controller = new SurucuController();
            DataTable dt = controller.SurucuListele();
            var surucuListesi = DataTableListeyeCevir(dt);

            await JsCagir("suruculeriYazdir", surucuListesi);
            await JsCagir("adminSurucuYazdir", surucuListesi);
        }

        private async Task KuponlariYukle()
        {
            KuponController controller = new KuponController();
            DataTable dt = controller.KuponListele();
            await JsCagir("kuponlariYazdir", DataTableListeyeCevir(dt));
        }

        private async Task KiralamalarimiYukle()
        {
            if (!aktifKullaniciId.HasValue)
            {
                await JsCagir("kiralamalarimYazdir", Array.Empty<object>());
                return;
            }

            KiralamaController controller = new KiralamaController();
            DataTable dt = controller.KullaniciKiralamalariGetir(aktifKullaniciId.Value);
            await JsCagir("kiralamalarimYazdir", DataTableListeyeCevir(dt));
        }

        private async Task BildirimGoster(bool basarili, string mesaj)
        {
            await JsCagir("bildirimGoster", new { Basarili = basarili, Mesaj = mesaj });
        }

        private async Task JsCagir(string fonksiyonAdi, object payload)
        {
            string json = System.Text.Json.JsonSerializer.Serialize(payload);
            await webView21.CoreWebView2.ExecuteScriptAsync($"{fonksiyonAdi}({json})");
        }

        private static List<Dictionary<string, object?>> DataTableListeyeCevir(DataTable dt)
        {
            List<Dictionary<string, object?>> liste = new List<Dictionary<string, object?>>();

            foreach (DataRow row in dt.Rows)
            {
                Dictionary<string, object?> item = new Dictionary<string, object?>();
                foreach (DataColumn column in dt.Columns)
                {
                    object? value = row[column] == DBNull.Value ? null : row[column];
                    item[column.ColumnName] = value;
                }

                liste.Add(item);
            }

            return liste;
        }

        private static Surucu SurucuOku(JObject data)
        {
            return new Surucu
            {
                Ad = DegerAl(data, "Ad"),
                Soyad = DegerAl(data, "Soyad"),
                TC = DegerAl(data, "TC"),
                EhliyetNo = DegerAl(data, "EhliyetNo"),
                Telefon = DegerAl(data, "Telefon"),
                FotoYolu = DegerAl(data, "FotoYolu"),
                GunlukFiyat = DecimalAl(data, "GunlukFiyat")
            };
        }

        private static Kupon KuponOku(JObject data)
        {
            return new Kupon
            {
                KuponKodu = DegerAl(data, "KuponKodu"),
                IndirimOrani = IntAl(data, "IndirimOrani"),
                AktifMi = BoolAl(data, "AktifMi", true),
                BaslangicTarihi = NullableDateTimeAl(data, "BaslangicTarihi"),
                BitisTarihi = NullableDateTimeAl(data, "BitisTarihi"),
                MinimumKiralamaTutari = DecimalAl(data, "MinimumKiralamaTutari"),
                MaksimumIndirimTutari = NullableDecimalAl(data, "MaksimumIndirimTutari"),
                KullanimLimiti = NullableIntAl(data, "KullanimLimiti"),
                Aciklama = DegerAl(data, "Aciklama")
            };
        }

        private static object KullaniciPayload(Kullanici? kullanici)
        {
            if (kullanici == null) return new { };

            return new
            {
                KullaniciId = kullanici.Id,
                kullanici.Ad,
                kullanici.Soyad,
                kullanici.Email,
                kullanici.Telefon,
                kullanici.FotoYolu,
                kullanici.TamAd
            };
        }

        private static string ProfilFotografiniKaydet(string fotoYolu, int kullaniciId)
        {
            string temizFotoYolu = fotoYolu.Trim().Trim('"').Trim('\'');
            if (string.IsNullOrWhiteSpace(temizFotoYolu))
            {
                return string.Empty;
            }

            if (!temizFotoYolu.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
            {
                return temizFotoYolu;
            }

            int ayirac = temizFotoYolu.IndexOf(',');
            if (ayirac < 0)
            {
                throw new InvalidOperationException("Fotograf dosyasi okunamadi.");
            }

            string meta = temizFotoYolu[..ayirac];
            string base64 = temizFotoYolu[(ayirac + 1)..];
            byte[] bytes;

            try
            {
                bytes = Convert.FromBase64String(base64);
            }
            catch (FormatException ex)
            {
                throw new InvalidOperationException("Fotograf dosyasi okunamadi.", ex);
            }

            string klasor = Path.Combine(Application.StartupPath, "ProfilFotograflari");
            Directory.CreateDirectory(klasor);

            string dosyaYolu = Path.Combine(klasor, $"kullanici_{kullaniciId}{FotoUzantisiAl(meta)}");
            foreach (string mevcutDosya in Directory.GetFiles(klasor, $"kullanici_{kullaniciId}.*"))
            {
                if (!string.Equals(mevcutDosya, dosyaYolu, StringComparison.OrdinalIgnoreCase))
                {
                    File.Delete(mevcutDosya);
                }
            }

            File.WriteAllBytes(dosyaYolu, bytes);
            return new Uri(dosyaYolu).AbsoluteUri;
        }

        private static string FotoUzantisiAl(string dataUrlMeta)
        {
            if (dataUrlMeta.Contains("jpeg", StringComparison.OrdinalIgnoreCase) ||
                dataUrlMeta.Contains("jpg", StringComparison.OrdinalIgnoreCase))
            {
                return ".jpg";
            }

            if (dataUrlMeta.Contains("webp", StringComparison.OrdinalIgnoreCase))
            {
                return ".webp";
            }

            if (dataUrlMeta.Contains("gif", StringComparison.OrdinalIgnoreCase))
            {
                return ".gif";
            }

            if (dataUrlMeta.Contains("svg", StringComparison.OrdinalIgnoreCase))
            {
                return ".svg";
            }

            if (dataUrlMeta.Contains("bmp", StringComparison.OrdinalIgnoreCase))
            {
                return ".bmp";
            }

            return ".png";
        }

        private static KiralamaTipi KiralamaTipiAl(int? aracId, int? surucuId)
        {
            if (aracId.HasValue && surucuId.HasValue) return KiralamaTipi.AracVeSurucu;
            if (surucuId.HasValue) return KiralamaTipi.Surucu;
            return KiralamaTipi.Arac;
        }

        private static string DegerAl(JObject data, string alan)
        {
            return data[alan]?.ToString() ?? string.Empty;
        }

        private static int IntAl(JObject data, string alan)
        {
            return int.TryParse(data[alan]?.ToString(), out int sonuc) ? sonuc : 0;
        }

        private static int? NullableIntAl(JObject data, string alan)
        {
            string deger = data[alan]?.ToString() ?? string.Empty;
            return int.TryParse(deger, out int sonuc) && sonuc > 0 ? sonuc : null;
        }

        private static decimal DecimalAl(JObject data, string alan)
        {
            JToken? token = data[alan];
            if (token == null || token.Type == JTokenType.Null) return 0m;
            return token.Value<decimal>();
        }

        private static decimal? NullableDecimalAl(JObject data, string alan)
        {
            JToken? token = data[alan];
            if (token == null || token.Type == JTokenType.Null || string.IsNullOrWhiteSpace(token.ToString())) return null;
            return token.Value<decimal>();
        }

        private static bool BoolAl(JObject data, string alan, bool varsayilan)
        {
            JToken? token = data[alan];
            return token == null ? varsayilan : token.Value<bool>();
        }

        private static DateTime DateTimeAl(JObject data, string alan)
        {
            string deger = DegerAl(data, alan);
            return DateTime.TryParse(deger, out DateTime sonuc) ? sonuc : DateTime.Now;
        }

        private static DateTime? NullableDateTimeAl(JObject data, string alan)
        {
            string deger = DegerAl(data, alan);
            return DateTime.TryParse(deger, out DateTime sonuc) ? sonuc : null;
        }
    }
}
