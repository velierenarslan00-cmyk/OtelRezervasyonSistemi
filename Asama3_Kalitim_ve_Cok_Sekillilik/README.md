# Aşama 3: Kalıtım ve Çok Şekillilik

## Ne yapıldı?
- `Oda` soyut taban sınıfından `TekKisilikOda`, `CiftKisilikOda` ve `Suit` türetildi.
- `virtual GecelikUcretHesapla()` ve `virtual EkHizmetUcreti()` metotları alt sınıflarda `override` edildi.
- `Tutar` sınıfı ücret dökümünü çıkarır (konaklama, ek hizmet, %10 KDV, genel toplam).
- `Rezervasyon` kurucusu tarihleri, kapasiteyi ve odanın müsaitliğini kontrol eder; çakışma varsa `OdaDoluException` fırlatır.
- Rezervasyon formu: müsait oda arama, `List<Oda>` ile çok şekilli ücret hesabı, rezervasyon, check-in, check-out ve iptal.

## Ücret kuralları
| Oda | Gecelik ücret | Ek hizmet |
|---|---|---|
| `TekKisilikOda` | Taban fiyat | Kahvaltı 150 ₺/kişi/gece, transfer 400 ₺ (her zaman 1 kişi üzerinden) |
| `CiftKisilikOda` | Taban fiyat + **ikinci kişi 300 ₺/gece** | Kahvaltı 150 ₺/kişi/gece, transfer 400 ₺ |
| `Suit` | Taban fiyat + 2 kişiden sonra kişi başı 250 ₺/gece | **Kahvaltı ve transfer dahil (0 ₺)** |

## Çok şekillilik
```csharp
foreach (Oda oda in _musaitOdalar)          // her eleman Tek, Çift veya Suit
{
    var tutar = new Tutar(oda, giris, cikis, kisi, kahvalti, transfer);
    // Tutar içinde oda.GecelikUcretHesapla() ve oda.EkHizmetUcreti() çağrılır;
    // nesnenin gerçek türündeki override metot çalışır, if/switch ile tür kontrolü yoktur.
}
```

## Dosyalar
| Dosya | Açıklama |
|---|---|
| `Modeller/Oda.cs` | Soyut taban sınıf, virtual ücret metotları |
| `Modeller/TekKisilikOda.cs`, `CiftKisilikOda.cs`, `Suit.cs` | Alt sınıflar ve override metotlar |
| `Modeller/OdaFabrikasi.cs` | Veritabanındaki `Tur` sütunundan doğru alt sınıfı üretir |
| `Modeller/Tutar.cs` | Ücret dökümü |
| `Modeller/Rezervasyon.cs` | Kurucuda tarih çakışması ve müsaitlik kontrolü |
| `Istisnalar/OdaDoluException.cs` | Özel istisna sınıfı |
| `Veri/RezervasyonVeri.cs` | Rezervasyon kaydı (transaction), check-in, check-out, ödeme ve iptal |
| `Formlar/RezervasyonForm.cs` | Rezervasyon, check-in ve check-out ekranı |

## Önceki aşamalarda yapılan değişiklikler
- Oda sınıfları `Asama2_Siniflar_ve_Veri_Erisimi` klasöründen buraya taşındı ve ücret metotları eklendi.
- `OdaVeri.MusaitOdalar()`: tarih aralığında boş odaları getiren sorgu eklendi.
- `Mesaj.Hata()`: `OdaDoluException` için ayrı uyarı eklendi.
- `AnaForm`: Rezervasyon butonu eklendi.
