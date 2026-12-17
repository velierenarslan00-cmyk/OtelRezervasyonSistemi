# Aşama 2: Sınıflar, Kurucular ve Veri Erişimi

## Ne yapıldı?
- `VeriTabani` sınıfı yazıldı: bağlantı, `TabloGetir`, `KomutCalistir`, `TekDegerGetir` ve transaction yardımcıları.
  Tüm sorgular `SqlParameter` ile çalışır; kullanıcı girdisi SQL metnine eklenmez (SQL Injection koruması).
- `Musteri` sınıfına iki kurucu yazıldı. Dört parametreli kurucu `: this(ad, telefon)` ile ikiliyi çağırır.
- Oda listeleme formu: DataGridView, ekle / güncelle / sil, satırlar duruma göre renkli (boş, dolu, bakımda).
- Müşteri kayıt formu: kayıt, doğrulama ve arama.
- Ana menü ve rol seçimi: resepsiyon odaları yalnızca görüntüler, yönetici düzenleyebilir.

## Dosyalar
| Dosya | Açıklama |
|---|---|
| `Veri/VeriTabani.cs` | Bağlantı ve parametreli sorgu yardımcıları |
| `Veri/OdaVeri.cs` | Odalar tablosu: listele, ekle, güncelle, sil |
| `Veri/MusteriVeri.cs` | Musteriler tablosu: ekle, listele, TC kontrolü |
| `Modeller/Musteri.cs` | `Musteri(ad, telefon)` ve `Musteri(ad, telefon, tc, eposta)` kurucuları |
| `Modeller/Oda.cs`, `TekKisilikOda.cs`, `CiftKisilikOda.cs`, `Suit.cs`, `OdaFabrikasi.cs` | Oda sınıfları (henüz ücret hesabı yok) |
| `Modeller/Sabitler.cs` | Oda türü, oda durumu, rezervasyon durumu, ödeme türü sabitleri |
| `Formlar/AnaForm.cs` | Ana menü ve rol seçimi |
| `Formlar/OdaListeForm.cs` | Oda listeleme ve yönetimi |
| `Formlar/MusteriKayitForm.cs` | Müşteri kayıt formu |
| `Formlar/Mesaj.cs`, `Formlar/Secenek.cs` | Ortak mesaj kutuları ve ComboBox öğesi |

## Kurucu aşırı yükleme
```csharp
Musteri hizli = new Musteri("Elif Arslan", "05426667788");
Musteri tam   = new Musteri("Ahmet Yılmaz", "05321112233", "10000000146", "ahmet@ornek.com");
```
TC ve e-posta boş bırakılırsa formda iki parametreli kurucu kullanılır.

## Parametreli sorgu
```csharp
TekDegerGetir("SELECT COUNT(*) FROM dbo.Musteriler WHERE TcKimlikNo = @tc",
              Parametre("@tc", tcKimlikNo));
```

> Bu aşamada `Oda` sınıfları yalnızca oda bilgilerini tutar; ücret hesabı Aşama 3'te eklenir.
> Oda sınıfları Aşama 3'te kalıtım konusuyla birlikte o klasöre taşınır.
