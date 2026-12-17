using System.Data;
using Microsoft.Data.SqlClient;
using OtelRezervasyon.Modeller;
using static OtelRezervasyon.Veri.VeriTabani;

namespace OtelRezervasyon.Veri
{
    /// <summary>Odalar tablosu işlemleri.</summary>
    public static class OdaVeri
    {
        private const string SecimSql =
            "SELECT o.OdaId, o.OdaNo, o.Tur, o.Kat, o.TabanFiyat, o.Kapasite, o.Durum FROM dbo.Odalar o";

        /// <summary>Tüm odaları grid için DataTable olarak döndürür.</summary>
        public static DataTable Listele()
        {
            return TabloGetir(SecimSql + " ORDER BY o.OdaNo");
        }

        /// <summary>Tüm odaları Oda nesneleri (alt sınıflar) olarak döndürür.</summary>
        public static List<Oda> TumOdalar()
        {
            return NesneyeCevir(Listele());
        }

        /// <summary>
        /// Verilen tarih aralığında boş, bakımda olmayan ve kapasitesi yeten odalar.
        /// Çakışma kuralı: mevcut.Giris &lt; yeni.Cikis VE mevcut.Cikis &gt; yeni.Giris
        /// </summary>
        public static List<Oda> MusaitOdalar(DateTime giris, DateTime cikis, int kisiSayisi)
        {
            string sql = SecimSql + @"
                WHERE o.Durum <> @bakimda
                  AND o.Kapasite >= @kisi
                  AND NOT EXISTS (SELECT 1 FROM dbo.Rezervasyonlar r
                                  WHERE r.OdaId = o.OdaId
                                    AND r.Durum IN (@aktif, @checkIn)
                                    AND r.GirisTarihi < @cikis
                                    AND r.CikisTarihi > @giris)
                ORDER BY o.TabanFiyat, o.OdaNo";

            DataTable tablo = TabloGetir(sql,
                Parametre("@bakimda", OdaDurumu.Bakimda),
                Parametre("@kisi", kisiSayisi),
                Parametre("@aktif", RezervasyonDurumu.Aktif),
                Parametre("@checkIn", RezervasyonDurumu.CheckIn),
                Parametre("@giris", giris.Date),
                Parametre("@cikis", cikis.Date));

            return NesneyeCevir(tablo);
        }

        public static int Ekle(Oda oda)
        {
            const string sql = @"
                INSERT INTO dbo.Odalar (OdaNo, Tur, Kat, TabanFiyat, Kapasite, Durum)
                OUTPUT INSERTED.OdaId
                VALUES (@odaNo, @tur, @kat, @fiyat, @kapasite, @durum)";

            oda.OdaId = Convert.ToInt32(TekDegerGetir(sql, OdaParametreleri(oda)));
            return oda.OdaId;
        }

        public static void Guncelle(Oda oda)
        {
            const string sql = @"
                UPDATE dbo.Odalar
                SET OdaNo = @odaNo, Tur = @tur, Kat = @kat, TabanFiyat = @fiyat, Kapasite = @kapasite, Durum = @durum
                WHERE OdaId = @odaId";

            var parametreler = OdaParametreleri(oda).Append(Parametre("@odaId", oda.OdaId)).ToArray();
            if (KomutCalistir(sql, parametreler) == 0)
                throw new InvalidOperationException("Güncellenecek oda bulunamadı.");
        }

        public static void Sil(int odaId)
        {
            int rezervasyonSayisi = Convert.ToInt32(TekDegerGetir(
                "SELECT COUNT(*) FROM dbo.Rezervasyonlar WHERE OdaId = @odaId",
                Parametre("@odaId", odaId)));

            if (rezervasyonSayisi > 0)
                throw new InvalidOperationException(
                    "Bu odaya ait rezervasyon kaydı olduğu için silinemez. Odayı 'Bakımda' durumuna alabilirsiniz.");

            KomutCalistir("DELETE FROM dbo.Odalar WHERE OdaId = @odaId", Parametre("@odaId", odaId));
        }

        /// <summary>Aynı oda numarası başka bir kayıtta var mı? (güncellemede kendi kaydı hariç)</summary>
        public static bool OdaNoVarMi(string odaNo, int haricOdaId)
        {
            object sonuc = TekDegerGetir(
                "SELECT COUNT(*) FROM dbo.Odalar WHERE OdaNo = @odaNo AND OdaId <> @odaId",
                Parametre("@odaNo", odaNo),
                Parametre("@odaId", haricOdaId));
            return Convert.ToInt32(sonuc) > 0;
        }

        private static SqlParameter[] OdaParametreleri(Oda oda) => new[]
        {
            Parametre("@odaNo", oda.OdaNo),
            Parametre("@tur", oda.Tur),
            Parametre("@kat", oda.Kat),
            Parametre("@fiyat", oda.TabanFiyat),
            Parametre("@kapasite", oda.Kapasite),
            Parametre("@durum", oda.Durum)
        };

        private static List<Oda> NesneyeCevir(DataTable tablo)
        {
            var liste = new List<Oda>();
            foreach (DataRow satir in tablo.Rows)
                liste.Add(OdaFabrikasi.SatirdanOlustur(satir));
            return liste;
        }
    }
}
