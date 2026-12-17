# 26. Otel Rezervasyon Sistemi – 1. Hafta: Analiz ve Veritabanı Tasarımı

**Öğrenci:** VELİ EREN ARSLAN – 363425028
**Ortam:** Visual Studio 2026, C# (.NET 10, Windows Forms), SQL Server (LocalDB)

> Diyagramlar Mermaid ile yazıldı. VS Code (Markdown Preview Mermaid eklentisi), GitHub veya https://mermaid.live üzerinde görüntülenip PNG olarak dışa aktarılabilir.

---

## 1. Roller

| Rol | Yetkiler |
|---|---|
| **Resepsiyon** | Odaları görüntüler (dolu/boş), müşteri kaydeder, müsait oda arar, rezervasyon oluşturur, check-in ve check-out yapar, ödeme alır. Oda ekleyemez/silemez. |
| **Yönetici** | Resepsiyonun tüm yetkileri + oda ekleme, güncelleme, silme, fiyat ve bakım durumunu değiştirme. |

Uygulamada rol, ana ekrandaki **Rol** seçimiyle belirlenir; resepsiyon rolünde oda formu salt okunur açılır.

## 2. İş Akışı

```mermaid
flowchart LR
    A[Müşteri gelir / arar] --> B{Kayıtlı mı?}
    B -- Hayır --> C[Müşteri Kayıt Formu]
    B -- Evet --> D
    C --> D[Müsait oda ara<br/>giriş-çıkış tarihi, kişi sayısı]
    D --> E[Ücret hesabı<br/>List&lt;Oda&gt; + çok şekillilik]
    E --> F[Rezervasyon oluştur<br/>çakışma kontrolü / OdaDoluException]
    F --> G[Check-in<br/>oda durumu: Dolu]
    G --> H[Check-out<br/>kalan tutar ödenir, oda: Boş]
```

1. **Müsait oda ara:** Tarih aralığı ve kişi sayısı girilir; bakımda olmayan, kapasitesi yeten ve bu tarihlerde aktif rezervasyonu olmayan odalar listelenir.
2. **Rezervasyon:** Müşteri ve oda seçilir; `Rezervasyon` kurucusu tarih ve müsaitliği kontrol eder, çakışma varsa `OdaDoluException` fırlatır. Tutar, odanın türüne göre (çok şekilli) hesaplanır; ek hizmetler `EkHizmetler` tablosuna yazılır.
3. **Check-in:** Giriş günü geldiğinde rezervasyon `CheckIn` olur, oda `Dolu` olur.
4. **Check-out:** Kalan borç `Odemeler` tablosuna yazılır, rezervasyon `CheckOut`, oda `Bos` olur.

## 3. Ücretlendirme Kuralları

| Oda türü | Gecelik ücret | Ek hizmet |
|---|---|---|
| Tek kişilik (kapasite 1) | Taban fiyat | Kahvaltı 150 ₺/kişi/gece, transfer 400 ₺ |
| Çift kişilik (kapasite 2) | Taban fiyat + **ikinci kişi için 300 ₺/gece** | Kahvaltı 150 ₺/kişi/gece, transfer 400 ₺ |
| Suit (kapasite 2–6) | Taban fiyat + 2 kişiden sonraki her kişi için 250 ₺/gece | **Kahvaltı ve transfer dahil (0 ₺)** |

Genel toplam = (gecelik × gece sayısı + ek hizmet) + %10 KDV

## 4. Sınıf Diyagramı

```mermaid
classDiagram
    direction TB
    class Oda {
        <<abstract>>
        +int OdaId
        +string OdaNo
        +int Kat
        +decimal TabanFiyat
        +int Kapasite
        +string Durum
        +string Tur*
        +string TurAdi*
        +KisiSayisiUygunMu(int kisi) bool
        +GecelikUcretHesapla(int kisi) decimal virtual
        +EkHizmetUcreti(int gece, int kisi, bool kahvalti, bool transfer) decimal virtual
    }
    class TekKisilikOda {
        +GecelikUcretHesapla(int kisi) decimal override
        +EkHizmetUcreti(...) decimal override
    }
    class CiftKisilikOda {
        +const decimal IkinciKisiEkUcreti = 300
        +GecelikUcretHesapla(int kisi) decimal override
    }
    class Suit {
        +const decimal EkKisiUcreti = 250
        +GecelikUcretHesapla(int kisi) decimal override
        +EkHizmetUcreti(...) decimal override
    }
    class Musteri {
        +int MusteriId
        +string AdSoyad
        +string Telefon
        +string TcKimlikNo
        +string Eposta
        +Musteri(ad, telefon)
        +Musteri(ad, telefon, tc, eposta)
    }
    class Rezervasyon {
        +int RezervasyonId
        +int MusteriId
        +int OdaId
        +DateTime GirisTarihi
        +DateTime CikisTarihi
        +int KisiSayisi
        +bool Kahvalti
        +bool Transfer
        +string Durum
        +decimal ToplamTutar
        +Rezervasyon(musteri, oda, giris, cikis, kisi, kahvalti, transfer, mevcutRezervasyonlar)
        +TarihlerCakisiyorMu(...) bool$
    }
    class Tutar {
        +const decimal KdvOrani = 0.10
        +int GeceSayisi
        +decimal GecelikUcret
        +decimal KonaklamaTutari
        +decimal EkHizmetTutari
        +decimal AraToplam
        +decimal Kdv
        +decimal GenelToplam
        +Tutar(oda, giris, cikis, kisi, kahvalti, transfer)
        +GeceSayisiHesapla(giris, cikis) int$
    }
    class OdaDoluException {
        +string OdaNo
    }

    Oda <|-- TekKisilikOda
    Oda <|-- CiftKisilikOda
    Oda <|-- Suit
    Musteri "1" --> "0..*" Rezervasyon : yapar
    Oda "1" --> "0..*" Rezervasyon : ayrılır
    Rezervasyon "1" *-- "1" Tutar : hesaplar
    Rezervasyon ..> OdaDoluException : fırlatır
    Exception <|-- OdaDoluException
```

## 5. ER Diyagramı

```mermaid
erDiagram
    Musteriler ||--o{ Rezervasyonlar : "yapar"
    Odalar ||--o{ Rezervasyonlar : "ayrılır"
    Rezervasyonlar ||--o{ EkHizmetler : "içerir"
    Rezervasyonlar ||--o{ Odemeler : "ödenir"

    Musteriler {
        int MusteriId PK
        nvarchar AdSoyad
        nvarchar Telefon
        char TcKimlikNo "NULL, UNIQUE"
        nvarchar Eposta "NULL"
        datetime2 KayitTarihi
    }
    Odalar {
        int OdaId PK
        nvarchar OdaNo "UNIQUE"
        nvarchar Tur "TekKisilik | CiftKisilik | Suit"
        int Kat
        decimal TabanFiyat
        int Kapasite
        nvarchar Durum "Bos | Dolu | Bakimda"
    }
    Rezervasyonlar {
        int RezervasyonId PK
        int MusteriId FK
        int OdaId FK
        date GirisTarihi
        date CikisTarihi
        int KisiSayisi
        nvarchar Durum "Aktif | CheckIn | CheckOut | Iptal"
        decimal ToplamTutar
        datetime2 OlusturmaTarihi
    }
    EkHizmetler {
        int EkHizmetId PK
        int RezervasyonId FK
        nvarchar HizmetAdi
        decimal Ucret
        datetime2 Tarih
    }
    Odemeler {
        int OdemeId PK
        int RezervasyonId FK
        decimal Tutar
        nvarchar OdemeTuru "Nakit | KrediKarti | Havale"
        datetime2 OdemeTarihi
    }
```

**İlişkiler:** Bir müşterinin ve bir odanın birden çok rezervasyonu olabilir (1–N). Her rezervasyonun birden çok ek hizmeti ve ödemesi olabilir (1–N, rezervasyon silinirse cascade). Odalar tek tabloda tutulur, `Tur` sütunu hangi C# alt sınıfının üretileceğini belirler (Table-per-Hierarchy).

## 6. Çözüm İskeleti (Visual Studio)

Her aşama kendi klasöründedir. Tek bir Windows Forms projesi (`OtelRezervasyon.csproj`) kök klasördedir ve
aşama klasörlerindeki tüm `.cs` dosyalarını otomatik olarak derler; Solution Explorer'da klasörler aynen görünür.

```
OtelRezervasyonSistemi/
├── OtelRezervasyon.sln
├── OtelRezervasyon.csproj
├── Program.cs
├── README.md
├── Asama1_Analiz_ve_Veritabani/
│   ├── README.md
│   ├── Analiz.md                     ← roller, akış, sınıf ve ER diyagramları
│   └── OtelRezervasyonDB.sql         ← tablolar + örnek veri
├── Asama2_Siniflar_ve_Veri_Erisimi/
│   ├── README.md
│   ├── Modeller/   Sabitler.cs, Musteri.cs
│   ├── Veri/       VeriTabani.cs, OdaVeri.cs, MusteriVeri.cs
│   └── Formlar/    AnaForm.cs, OdaListeForm.cs, MusteriKayitForm.cs, Mesaj.cs, Secenek.cs
└── Asama3_Kalitim_ve_Cok_Sekillilik/
    ├── README.md
    ├── Modeller/   Oda.cs, TekKisilikOda.cs, CiftKisilikOda.cs, Suit.cs, OdaFabrikasi.cs, Tutar.cs, Rezervasyon.cs
    ├── Istisnalar/ OdaDoluException.cs
    ├── Veri/       RezervasyonVeri.cs
    └── Formlar/    RezervasyonForm.cs
```
