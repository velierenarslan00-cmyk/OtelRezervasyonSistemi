# Aşama 1: Analiz ve Veritabanı Tasarımı

## Ne yapıldı?
- Roller (resepsiyon, yönetici) ve iş akışı belirlendi: müsait oda ara → rezervasyon → check-in → check-out.
- Sınıf diyagramı çizildi: `Oda` (taban), `TekKisilikOda`, `CiftKisilikOda`, `Suit`, `Musteri`, `Rezervasyon`, `Tutar`.
- ER diyagramı çizildi: `Musteriler`, `Odalar` (`Tur` sütunlu), `Rezervasyonlar`, `EkHizmetler`, `Odemeler`.
- Veritabanı scripti yazıldı ve örnek veri eklendi.
- Visual Studio çözüm iskeleti oluşturuldu (`OtelRezervasyon.sln`, `OtelRezervasyon.csproj`, `Program.cs`).

## Dosyalar
| Dosya | Açıklama |
|---|---|
| `Analiz.md` | Roller, iş akışı, ücret kuralları, sınıf ve ER diyagramları (Mermaid), çözüm iskeleti |
| `OtelRezervasyonDB.sql` | Tablolar, PK/FK/CHECK kısıtları, indeksler ve örnek veri |

## Örnek veri
| Tablo | Kayıt | Not |
|---|---:|---|
| Odalar | 15 | 5 tek kişilik, 6 çift kişilik, 4 suit; 2'si dolu, 1'i bakımda |
| Musteriler | 6 | 6. müşteri yalnızca ad + telefonla kayıtlı |
| Rezervasyonlar | 5 | 1 tamamlanmış, 2 check-in yapılmış, 2 gelecek tarihli |
| EkHizmetler | 5 | Suitte kahvaltı ve transfer 0 TL (dahil) |
| Odemeler | 4 | 2 tam ödeme, 2 kapora, 1 rezervasyon ödenmemiş |

Rezervasyon tarihleri `GETDATE()` ile bugüne göre üretilir; örnekler her zaman güncel kalır.

## Çalıştırma
SQL Server Management Studio → `localhost` → **New Query** → `OtelRezervasyonDB.sql` içeriğini çalıştırın.
Script tekrar çalıştırılabilir; tabloları silip yeniden kurar.
