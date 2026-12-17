# 🏨 Otel Rezervasyon Sistemi

**Veli Eren Arslan, 363425028**
Proje 26: C# (Windows Forms), nesne yönelimli programlama ve ilişkisel veritabanı

**Hedef:** Resepsiyon ve yöneticinin müsait oda araması, rezervasyon, check-in ve check-out işlemlerini yapabildiği;
oda türüne göre ücreti çok şekillilikle hesaplayan bir otel rezervasyon uygulaması geliştirmek.

## Proje Aşamaları
Her aşama kendi klasöründedir. Klasörlerde o aşamanın kodu ve ne yapıldığını anlatan bir README bulunur.

| Klasör | Aşama | İçerik |
|---|---|---|
| [`Asama1_Analiz_ve_Veritabani/`](Asama1_Analiz_ve_Veritabani/) | 1. Analiz ve veritabanı | Roller, iş akışı, sınıf ve ER diyagramları, SQL scripti (15 oda, 6 müşteri, 5 rezervasyon), çözüm iskeleti |
| [`Asama2_Siniflar_ve_Veri_Erisimi/`](Asama2_Siniflar_ve_Veri_Erisimi/) | 2. Sınıflar ve veri erişimi | `VeriTabani` sınıfı ve parametreli sorgular, `Musteri` kurucuları, oda listeleme ve müşteri kayıt formları |
| [`Asama3_Kalitim_ve_Cok_Sekillilik/`](Asama3_Kalitim_ve_Cok_Sekillilik/) | 3. Kalıtım ve çok şekillilik | `Oda` → `TekKisilikOda`, `CiftKisilikOda`, `Suit`; virtual/override ücret hesabı, `OdaDoluException`, rezervasyon formu |

## Çalıştırma

1. Visual Studio 2026'da `OtelRezervasyon.sln` dosyasını açın.
2. SQL Server Management Studio'da `localhost` sunucusuna bağlanıp `Asama1_Analiz_ve_Veritabani/OtelRezervasyonDB.sql` scriptini çalıştırın.
3. F5 ile çalıştırın. Bağlantı ayarı `Asama2_Siniflar_ve_Veri_Erisimi/Veri/VeriTabani.cs` içindeki `BaglantiCumlesi` alanındadır.

## Teknolojiler
C# · .NET 10 · Windows Forms · SQL Server · Microsoft.Data.SqlClient
