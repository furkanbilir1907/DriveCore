-- DriveCore temel veritabani semasi ve gelistirme migrasyonu.
-- SQL Server LocalDB uzerinde DriveCoreDB.mdf veritabaninda calistirilmalidir.

IF OBJECT_ID('dbo.Kullanicilar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kullanicilar
    (
        KullaniciId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Ad NVARCHAR(80) NOT NULL,
        Soyad NVARCHAR(80) NOT NULL,
        Email NVARCHAR(150) NOT NULL UNIQUE,
        Telefon NVARCHAR(30) NULL,
        SifreHash NVARCHAR(128) NOT NULL,
        FotoYolu NVARCHAR(500) NULL,
        SifreSifirlamaKodu NVARCHAR(10) NULL,
        SifreSifirlamaKoduSonGecerlilik DATETIME2 NULL,
        KayitTarihi DATETIME2 NOT NULL CONSTRAINT DF_Kullanicilar_KayitTarihi DEFAULT SYSDATETIME(),
        AktifMi BIT NOT NULL CONSTRAINT DF_Kullanicilar_AktifMi DEFAULT 1
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.Kullanicilar', 'SifreSifirlamaKodu') IS NULL
        ALTER TABLE dbo.Kullanicilar ADD SifreSifirlamaKodu NVARCHAR(10) NULL;

    IF COL_LENGTH('dbo.Kullanicilar', 'SifreSifirlamaKoduSonGecerlilik') IS NULL
        ALTER TABLE dbo.Kullanicilar ADD SifreSifirlamaKoduSonGecerlilik DATETIME2 NULL;
END;

IF OBJECT_ID('dbo.Araclar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Araclar
    (
        AracId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Plaka NVARCHAR(20) NOT NULL UNIQUE,
        Marka NVARCHAR(80) NOT NULL,
        Model NVARCHAR(80) NOT NULL,
        Yil INT NOT NULL,
        GunlukFiyat DECIMAL(18,2) NOT NULL,
        Durum NVARCHAR(30) NOT NULL CONSTRAINT DF_Araclar_Durum DEFAULT 'Musait',
        FotoYolu NVARCHAR(500) NULL
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.Araclar', 'FotoYolu') IS NULL
        ALTER TABLE dbo.Araclar ADD FotoYolu NVARCHAR(500) NULL;
END;

IF OBJECT_ID('dbo.Suruculer', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suruculer
    (
        SurucuId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Ad NVARCHAR(80) NOT NULL,
        Soyad NVARCHAR(80) NOT NULL,
        TC NVARCHAR(11) NULL,
        EhliyetNo NVARCHAR(50) NOT NULL,
        Telefon NVARCHAR(30) NULL,
        FotoYolu NVARCHAR(500) NULL,
        GunlukFiyat DECIMAL(18,2) NOT NULL CONSTRAINT DF_Suruculer_GunlukFiyat DEFAULT 0,
        PuanOrtalamasi FLOAT NOT NULL CONSTRAINT DF_Suruculer_Puan DEFAULT 0,
        IsBusy BIT NOT NULL CONSTRAINT DF_Suruculer_IsBusy DEFAULT 0
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.Suruculer', 'GunlukFiyat') IS NULL
        ALTER TABLE dbo.Suruculer ADD GunlukFiyat DECIMAL(18,2) NOT NULL CONSTRAINT DF_Suruculer_GunlukFiyat DEFAULT 0;

    IF COL_LENGTH('dbo.Suruculer', 'PuanOrtalamasi') IS NULL
        ALTER TABLE dbo.Suruculer ADD PuanOrtalamasi FLOAT NOT NULL CONSTRAINT DF_Suruculer_Puan DEFAULT 0;

    IF COL_LENGTH('dbo.Suruculer', 'IsBusy') IS NULL
        ALTER TABLE dbo.Suruculer ADD IsBusy BIT NOT NULL CONSTRAINT DF_Suruculer_IsBusy DEFAULT 0;

    ALTER TABLE dbo.Suruculer ALTER COLUMN FotoYolu NVARCHAR(MAX) NULL;
END;

IF OBJECT_ID('dbo.Kuponlar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kuponlar
    (
        KuponId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        KuponKodu NVARCHAR(50) NOT NULL UNIQUE,
        IndirimOrani INT NOT NULL,
        AktifMi BIT NOT NULL CONSTRAINT DF_Kuponlar_AktifMi DEFAULT 1,
        BaslangicTarihi DATETIME2 NULL,
        BitisTarihi DATETIME2 NULL,
        MinimumKiralamaTutari DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kuponlar_Minimum DEFAULT 0,
        MaksimumIndirimTutari DECIMAL(18,2) NULL,
        KullanimLimiti INT NULL,
        KullanilanAdet INT NOT NULL CONSTRAINT DF_Kuponlar_Kullanilan DEFAULT 0,
        Aciklama NVARCHAR(300) NULL
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.Kuponlar', 'KuponId') IS NULL AND COL_LENGTH('dbo.Kuponlar', 'Id') IS NOT NULL
        EXEC sp_rename 'dbo.Kuponlar.Id', 'KuponId', 'COLUMN';

    IF COL_LENGTH('dbo.Kuponlar', 'BaslangicTarihi') IS NULL
        ALTER TABLE dbo.Kuponlar ADD BaslangicTarihi DATETIME2 NULL;

    IF COL_LENGTH('dbo.Kuponlar', 'BitisTarihi') IS NULL
        ALTER TABLE dbo.Kuponlar ADD BitisTarihi DATETIME2 NULL;

    IF COL_LENGTH('dbo.Kuponlar', 'MinimumKiralamaTutari') IS NULL
        ALTER TABLE dbo.Kuponlar ADD MinimumKiralamaTutari DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kuponlar_Minimum DEFAULT 0;

    IF COL_LENGTH('dbo.Kuponlar', 'MaksimumIndirimTutari') IS NULL
        ALTER TABLE dbo.Kuponlar ADD MaksimumIndirimTutari DECIMAL(18,2) NULL;

    IF COL_LENGTH('dbo.Kuponlar', 'KullanimLimiti') IS NULL
        ALTER TABLE dbo.Kuponlar ADD KullanimLimiti INT NULL;

    IF COL_LENGTH('dbo.Kuponlar', 'KullanilanAdet') IS NULL
        ALTER TABLE dbo.Kuponlar ADD KullanilanAdet INT NOT NULL CONSTRAINT DF_Kuponlar_Kullanilan DEFAULT 0;

    IF COL_LENGTH('dbo.Kuponlar', 'Aciklama') IS NULL
        ALTER TABLE dbo.Kuponlar ADD Aciklama NVARCHAR(300) NULL;
END;

IF OBJECT_ID('dbo.Kiralamalar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kiralamalar
    (
        KiralamaId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        KullaniciId INT NOT NULL,
        AracId INT NULL,
        SurucuId INT NULL,
        KuponId INT NULL,
        BaslangicTarihi DATETIME2 NOT NULL,
        BitisTarihi DATETIME2 NOT NULL,
        KiralamaTipi NVARCHAR(30) NOT NULL,
        Durum NVARCHAR(30) NOT NULL CONSTRAINT DF_Kiralamalar_Durum DEFAULT 'Beklemede',
        AracFiyati DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kiralamalar_AracFiyati DEFAULT 0,
        SurucuFiyati DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kiralamalar_SurucuFiyati DEFAULT 0,
        IndirimTutari DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kiralamalar_Indirim DEFAULT 0,
        ToplamFiyat DECIMAL(18,2) NOT NULL,
        OlusturmaTarihi DATETIME2 NOT NULL CONSTRAINT DF_Kiralamalar_Olusturma DEFAULT SYSDATETIME(),
        IptalTarihi DATETIME2 NULL,
        IptalNedeni NVARCHAR(300) NULL,
        Yorum NVARCHAR(1000) NULL,
        VerilenPuan INT NOT NULL CONSTRAINT DF_Kiralamalar_Puan DEFAULT 0
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.Kiralamalar', 'KiralamaId') IS NULL AND COL_LENGTH('dbo.Kiralamalar', 'Id') IS NOT NULL
        EXEC sp_rename 'dbo.Kiralamalar.Id', 'KiralamaId', 'COLUMN';

    IF COL_LENGTH('dbo.Kiralamalar', 'KullaniciId') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD KullaniciId INT NOT NULL CONSTRAINT DF_Kiralamalar_Kullanici DEFAULT 1;

    IF COL_LENGTH('dbo.Kiralamalar', 'KuponId') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD KuponId INT NULL;

    IF COL_LENGTH('dbo.Kiralamalar', 'KiralamaTipi') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD KiralamaTipi NVARCHAR(30) NOT NULL CONSTRAINT DF_Kiralamalar_Tip DEFAULT 'Arac';

    IF COL_LENGTH('dbo.Kiralamalar', 'Durum') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD Durum NVARCHAR(30) NOT NULL CONSTRAINT DF_Kiralamalar_Durum DEFAULT 'Beklemede';

    IF COL_LENGTH('dbo.Kiralamalar', 'AracFiyati') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD AracFiyati DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kiralamalar_AracFiyati DEFAULT 0;

    IF COL_LENGTH('dbo.Kiralamalar', 'SurucuFiyati') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD SurucuFiyati DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kiralamalar_SurucuFiyati DEFAULT 0;

    IF COL_LENGTH('dbo.Kiralamalar', 'IndirimTutari') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD IndirimTutari DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kiralamalar_Indirim DEFAULT 0;

    IF COL_LENGTH('dbo.Kiralamalar', 'OlusturmaTarihi') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD OlusturmaTarihi DATETIME2 NOT NULL CONSTRAINT DF_Kiralamalar_Olusturma DEFAULT SYSDATETIME();

    IF COL_LENGTH('dbo.Kiralamalar', 'IptalTarihi') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD IptalTarihi DATETIME2 NULL;

    IF COL_LENGTH('dbo.Kiralamalar', 'IptalNedeni') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD IptalNedeni NVARCHAR(300) NULL;

    IF COL_LENGTH('dbo.Kiralamalar', 'Yorum') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD Yorum NVARCHAR(1000) NULL;

    IF COL_LENGTH('dbo.Kiralamalar', 'VerilenPuan') IS NULL
        ALTER TABLE dbo.Kiralamalar ADD VerilenPuan INT NOT NULL CONSTRAINT DF_Kiralamalar_Puan DEFAULT 0;

    ALTER TABLE dbo.Kiralamalar ALTER COLUMN AracId INT NULL;
    ALTER TABLE dbo.Kiralamalar ALTER COLUMN SurucuId INT NULL;
END;

IF OBJECT_ID('dbo.KuponKullanimlari', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.KuponKullanimlari
    (
        KuponKullanimId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        KuponId INT NOT NULL,
        KullaniciId INT NOT NULL,
        KiralamaId INT NOT NULL,
        KullanildigiTarih DATETIME2 NOT NULL CONSTRAINT DF_KuponKullanimlari_Tarih DEFAULT SYSDATETIME()
    );
END;

IF OBJECT_ID('dbo.IletisimMesajlari', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.IletisimMesajlari
    (
        IletisimMesajId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        AdSoyad NVARCHAR(160) NOT NULL,
        Email NVARCHAR(150) NULL,
        Telefon NVARCHAR(30) NULL,
        Mesaj NVARCHAR(1000) NOT NULL,
        OlusturmaTarihi DATETIME2 NOT NULL CONSTRAINT DF_IletisimMesajlari_Tarih DEFAULT SYSDATETIME(),
        OkunduMu BIT NOT NULL CONSTRAINT DF_IletisimMesajlari_Okundu DEFAULT 0
    );
END;
