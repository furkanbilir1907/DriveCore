# DriveCore USB Tasima Notlari

Bu klasor USB'ye alinip baska bilgisayarda Visual Studio ile acilabilir.

## USB'ye kopyalanacak klasor

Asagidaki klasoru komple kopyala:

`DriveCore`

Sadece `.exe` dosyasini kopyalama. Su dosyalar proje klasorunde kalmali:

- `DriveCore.sln`
- `DriveCore.csproj`
- `DriveCoreDB.mdf`
- `DriveCoreDB_log.ldf`
- `index.html`
- `Controllers/`
- `Models/`
- `Forms/`
- `Database/`

## Diger bilgisayarda gerekli olanlar

- Visual Studio 2022
- `.NET desktop development` is yuku
- .NET 8 SDK veya runtime
- SQL Server Express LocalDB
- Microsoft Edge WebView2 Runtime

Visual Studio kurulumunda `.NET desktop development` secilirse WinForms tarafi hazir olur. LocalDB yoksa SQL Server Express LocalDB de kurulmalidir.

## Calistirma

1. USB'deki `DriveCore.sln` dosyasini ac.
2. NuGet paketleri otomatik yuklenmezse Visual Studio'da `Restore NuGet Packages` calistir.
3. Projeyi `Debug` modda baslat.
4. Uygulama veritabani dosyasini once calisma klasorunde, sonra proje klasorunde arar.

## Not

Veritabani yolu artik bilgisayara ozel `C:\Users\...` yolu kullanmaz. Bu sayede proje baska bilgisayara tasindiginda `DriveCoreDB.mdf` dosyasi klasorde oldugu surece baglanti kurabilir.
