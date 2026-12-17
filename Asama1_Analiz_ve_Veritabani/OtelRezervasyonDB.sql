/* =====================================================================
   26. Otel Rezervasyon Sistemi - Veritabanı Scripti
   Öğrenci : VELİ EREN ARSLAN - 363425028
   Sunucu  : (localdb)\MSSQLLocalDB  (Visual Studio > SQL Server Object Explorer)
   Not     : Script tekrar çalıştırılabilir; tabloları silip yeniden kurar.
             Rezervasyon tarihleri bugüne göre (GETDATE) üretilir, böylece
             check-in / check-out örnekleri her zaman güncel kalır.
   ===================================================================== */

IF DB_ID(N'OtelRezervasyonDB') IS NULL
    CREATE DATABASE OtelRezervasyonDB;
GO

USE OtelRezervasyonDB;
GO

/* ---------- Eski tabloları bağımlılık sırasına göre sil ---------- */
IF OBJECT_ID(N'dbo.Odemeler',       N'U') IS NOT NULL DROP TABLE dbo.Odemeler;
IF OBJECT_ID(N'dbo.EkHizmetler',    N'U') IS NOT NULL DROP TABLE dbo.EkHizmetler;
IF OBJECT_ID(N'dbo.Rezervasyonlar', N'U') IS NOT NULL DROP TABLE dbo.Rezervasyonlar;
IF OBJECT_ID(N'dbo.Odalar',         N'U') IS NOT NULL DROP TABLE dbo.Odalar;
IF OBJECT_ID(N'dbo.Musteriler',     N'U') IS NOT NULL DROP TABLE dbo.Musteriler;
GO

/* ============================ TABLOLAR ============================ */

CREATE TABLE dbo.Musteriler
(
    MusteriId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Musteriler PRIMARY KEY,
    AdSoyad      NVARCHAR(100)     NOT NULL,
    Telefon      NVARCHAR(20)      NOT NULL,
    TcKimlikNo   CHAR(11)          NULL,
    Eposta       NVARCHAR(100)     NULL,
    KayitTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_Musteriler_KayitTarihi DEFAULT SYSDATETIME()
);
-- TC boş bırakılabilir ama girildiyse tekil olmalı
CREATE UNIQUE INDEX UX_Musteriler_TcKimlikNo ON dbo.Musteriler(TcKimlikNo) WHERE TcKimlikNo IS NOT NULL;
GO

CREATE TABLE dbo.Odalar
(
    OdaId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Odalar PRIMARY KEY,
    OdaNo       NVARCHAR(10)      NOT NULL CONSTRAINT UQ_Odalar_OdaNo UNIQUE,
    Tur         NVARCHAR(20)      NOT NULL CONSTRAINT CK_Odalar_Tur   CHECK (Tur IN (N'TekKisilik', N'CiftKisilik', N'Suit')),
    Kat         INT               NOT NULL CONSTRAINT CK_Odalar_Kat   CHECK (Kat BETWEEN 0 AND 50),
    TabanFiyat  DECIMAL(10,2)     NOT NULL CONSTRAINT CK_Odalar_Fiyat CHECK (TabanFiyat > 0),
    Kapasite    INT               NOT NULL CONSTRAINT CK_Odalar_Kapasite CHECK (Kapasite BETWEEN 1 AND 6),
    Durum       NVARCHAR(10)      NOT NULL CONSTRAINT DF_Odalar_Durum DEFAULT N'Bos'
                                           CONSTRAINT CK_Odalar_Durum CHECK (Durum IN (N'Bos', N'Dolu', N'Bakimda')),
    -- Tür ile kapasite tutarlı olmalı (C# sınıflarıyla aynı kural)
    CONSTRAINT CK_Odalar_TurKapasite CHECK (
        (Tur = N'TekKisilik'  AND Kapasite = 1) OR
        (Tur = N'CiftKisilik' AND Kapasite = 2) OR
        (Tur = N'Suit'        AND Kapasite BETWEEN 2 AND 6))
);
GO

CREATE TABLE dbo.Rezervasyonlar
(
    RezervasyonId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Rezervasyonlar PRIMARY KEY,
    MusteriId       INT               NOT NULL CONSTRAINT FK_Rezervasyonlar_Musteriler REFERENCES dbo.Musteriler(MusteriId),
    OdaId           INT               NOT NULL CONSTRAINT FK_Rezervasyonlar_Odalar     REFERENCES dbo.Odalar(OdaId),
    GirisTarihi     DATE              NOT NULL,
    CikisTarihi     DATE              NOT NULL,
    KisiSayisi      INT               NOT NULL CONSTRAINT CK_Rezervasyonlar_Kisi CHECK (KisiSayisi BETWEEN 1 AND 6),
    Durum           NVARCHAR(10)      NOT NULL CONSTRAINT DF_Rezervasyonlar_Durum DEFAULT N'Aktif'
                                               CONSTRAINT CK_Rezervasyonlar_Durum CHECK (Durum IN (N'Aktif', N'CheckIn', N'CheckOut', N'Iptal')),
    ToplamTutar     DECIMAL(12,2)     NOT NULL CONSTRAINT CK_Rezervasyonlar_Tutar CHECK (ToplamTutar >= 0),
    OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_Rezervasyonlar_Olusturma DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Rezervasyonlar_Tarih CHECK (CikisTarihi > GirisTarihi)
);
CREATE INDEX IX_Rezervasyonlar_Oda_Tarih ON dbo.Rezervasyonlar(OdaId, GirisTarihi, CikisTarihi);
GO

CREATE TABLE dbo.EkHizmetler
(
    EkHizmetId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EkHizmetler PRIMARY KEY,
    RezervasyonId  INT               NOT NULL CONSTRAINT FK_EkHizmetler_Rezervasyonlar
                                              REFERENCES dbo.Rezervasyonlar(RezervasyonId) ON DELETE CASCADE,
    HizmetAdi      NVARCHAR(50)      NOT NULL,
    Ucret          DECIMAL(10,2)     NOT NULL CONSTRAINT CK_EkHizmetler_Ucret CHECK (Ucret >= 0),
    Tarih          DATETIME2(0)      NOT NULL CONSTRAINT DF_EkHizmetler_Tarih DEFAULT SYSDATETIME()
);
GO

CREATE TABLE dbo.Odemeler
(
    OdemeId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Odemeler PRIMARY KEY,
    RezervasyonId  INT               NOT NULL CONSTRAINT FK_Odemeler_Rezervasyonlar
                                              REFERENCES dbo.Rezervasyonlar(RezervasyonId) ON DELETE CASCADE,
    Tutar          DECIMAL(12,2)     NOT NULL CONSTRAINT CK_Odemeler_Tutar CHECK (Tutar > 0),
    OdemeTuru      NVARCHAR(15)      NOT NULL CONSTRAINT CK_Odemeler_Tur CHECK (OdemeTuru IN (N'Nakit', N'KrediKarti', N'Havale')),
    OdemeTarihi    DATETIME2(0)      NOT NULL CONSTRAINT DF_Odemeler_Tarih DEFAULT SYSDATETIME()
);
GO

/* ============================ ÖRNEK VERİ ============================ */

/* ---- 15 oda: 5 tek kişilik, 6 çift kişilik, 4 suit ---- */
INSERT INTO dbo.Odalar (OdaNo, Tur, Kat, TabanFiyat, Kapasite, Durum) VALUES
(N'101', N'TekKisilik',  1, 1200.00, 1, N'Bos'),
(N'102', N'TekKisilik',  1, 1200.00, 1, N'Bos'),
(N'103', N'TekKisilik',  1, 1200.00, 1, N'Bos'),
(N'104', N'TekKisilik',  1, 1300.00, 1, N'Bos'),
(N'105', N'TekKisilik',  1, 1300.00, 1, N'Bakimda'),
(N'201', N'CiftKisilik', 2, 1800.00, 2, N'Dolu'),     -- rezervasyon 2 (check-in)
(N'202', N'CiftKisilik', 2, 1800.00, 2, N'Bos'),
(N'203', N'CiftKisilik', 2, 1800.00, 2, N'Bos'),
(N'204', N'CiftKisilik', 2, 1800.00, 2, N'Bos'),
(N'205', N'CiftKisilik', 2, 2000.00, 2, N'Bos'),      -- deniz manzaralı
(N'206', N'CiftKisilik', 2, 2000.00, 2, N'Bos'),      -- deniz manzaralı
(N'301', N'Suit',        3, 4000.00, 4, N'Dolu'),     -- rezervasyon 3 (check-in)
(N'302', N'Suit',        3, 4000.00, 4, N'Bos'),
(N'303', N'Suit',        3, 5000.00, 6, N'Bos'),      -- aile suiti
(N'304', N'Suit',        3, 5000.00, 6, N'Bos');
GO

/* ---- 6 müşteri (6. müşteri yalnızca ad+telefon ile kayıtlı) ---- */
INSERT INTO dbo.Musteriler (AdSoyad, Telefon, TcKimlikNo, Eposta) VALUES
(N'Ahmet Yılmaz',   N'05321112233', '10000000146', N'ahmet.yilmaz@ornek.com'),
(N'Ayşe Demir',     N'05332223344', '10000000278', N'ayse.demir@ornek.com'),
(N'Mehmet Kaya',    N'05443334455', '10000000310', N'mehmet.kaya@ornek.com'),
(N'Zeynep Çelik',   N'05054445566', '10000000452', N'zeynep.celik@ornek.com'),
(N'Can Öztürk',     N'05365556677', '10000000584', N'can.ozturk@ornek.com'),
(N'Elif Arslan',    N'05426667788', NULL,          NULL);
GO

/* ---- 5 rezervasyon ----
   Tutar = (gecelik x gece + ek hizmet) x 1,10 (KDV)
   1) 101 Tek , 3 gece, 1 kişi, kahvaltı         : 3600 + 450        = 4050 -> 4455,00
   2) 201 Çift, 3 gece, 2 kişi, transfer          : (1800+300)x3=6300 + 400 = 6700 -> 7370,00
   3) 301 Suit, 2 gece, 3 kişi, kahvaltı+transfer : (4000+250)x2=8500 + 0 (dahil) -> 9350,00
   4) 102 Tek , 3 gece, 1 kişi, ek hizmet yok     : 3600               -> 3960,00
   5) 202 Çift, 2 gece, 2 kişi, kahvaltı          : 4200 + 600 = 4800  -> 5280,00            */
DECLARE @Bugun DATE = CAST(GETDATE() AS DATE);

INSERT INTO dbo.Rezervasyonlar (MusteriId, OdaId, GirisTarihi, CikisTarihi, KisiSayisi, Durum, ToplamTutar) VALUES
(1, (SELECT OdaId FROM dbo.Odalar WHERE OdaNo = N'101'), DATEADD(DAY,-10,@Bugun), DATEADD(DAY,-7,@Bugun), 1, N'CheckOut', 4455.00),
(2, (SELECT OdaId FROM dbo.Odalar WHERE OdaNo = N'201'), DATEADD(DAY, -1,@Bugun), DATEADD(DAY, 2,@Bugun), 2, N'CheckIn',  7370.00),
(3, (SELECT OdaId FROM dbo.Odalar WHERE OdaNo = N'301'), @Bugun,                  DATEADD(DAY, 2,@Bugun), 3, N'CheckIn',  9350.00),
(4, (SELECT OdaId FROM dbo.Odalar WHERE OdaNo = N'102'), DATEADD(DAY,  5,@Bugun), DATEADD(DAY, 8,@Bugun), 1, N'Aktif',    3960.00),
(5, (SELECT OdaId FROM dbo.Odalar WHERE OdaNo = N'202'), DATEADD(DAY,  3,@Bugun), DATEADD(DAY, 5,@Bugun), 2, N'Aktif',    5280.00);
GO

/* ---- Ek hizmetler (suitte dahil olduğu için 0 TL) ---- */
INSERT INTO dbo.EkHizmetler (RezervasyonId, HizmetAdi, Ucret) VALUES
(1, N'Kahvaltı',         450.00),
(2, N'Transfer',         400.00),
(3, N'Kahvaltı (dahil)',   0.00),
(3, N'Transfer (dahil)',   0.00),
(5, N'Kahvaltı',         600.00);
GO

/* ---- Ödemeler: 1 ve 3 tamamen ödendi, 2 ve 4 kapora, 5 ödenmedi ---- */
INSERT INTO dbo.Odemeler (RezervasyonId, Tutar, OdemeTuru) VALUES
(1, 4455.00, N'KrediKarti'),
(2, 3000.00, N'Nakit'),
(3, 9350.00, N'Havale'),
(4, 1000.00, N'KrediKarti');
GO

/* ---- Kontrol sorgusu: rezervasyon, ödenen ve kalan tutar ---- */
SELECT r.RezervasyonId, m.AdSoyad, o.OdaNo, o.Tur, r.GirisTarihi, r.CikisTarihi, r.Durum, r.ToplamTutar,
       ISNULL((SELECT SUM(p.Tutar) FROM dbo.Odemeler p WHERE p.RezervasyonId = r.RezervasyonId), 0) AS Odenen
FROM dbo.Rezervasyonlar r
JOIN dbo.Musteriler m ON m.MusteriId = r.MusteriId
JOIN dbo.Odalar     o ON o.OdaId     = r.OdaId
ORDER BY r.RezervasyonId;
GO
