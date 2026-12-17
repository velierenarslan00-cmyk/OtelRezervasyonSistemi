using System.Data;
using Microsoft.Data.SqlClient;
using OtelRezervasyon.Istisnalar;
using OtelRezervasyon.Modeller;
using static OtelRezervasyon.Veri.VeriTabani;

namespace OtelRezervasyon.Veri
{
    /// <summary>Rezervasyonlar, EkHizmetler ve Odemeler tabloları işlemleri.</summary>
    public static class RezervasyonVeri
    {
        /// <summary>Odanın oda meşgul eden (Aktif / CheckIn) rezervasyonları — çakışma kontrolü için.</summary>
        public static List<Rezervasyon> OdaninAktifRezervasyonlari(int odaId)
        {
            DataTable tablo = TabloGetir(@"
                SELECT RezervasyonId, MusteriId, OdaId, GirisTarihi, CikisTarihi, KisiSayisi, Durum, ToplamTutar
                FROM dbo.Rezervasyonlar
                WHERE OdaId = @odaId AND Durum IN (@aktif, @checkIn)",
                Parametre("@odaId", odaId),
                Parametre("@aktif", RezervasyonDurumu.Aktif),
                Parametre("@checkIn", RezervasyonDurumu.CheckIn));

            var liste = new List<Rezervasyon>();
            foreach (DataRow s in tablo.Rows)
            {
                liste.Add(Rezervasyon.VeritabanindanYukle(
                    Convert.ToInt32(s["RezervasyonId"]),
                    Convert.ToInt32(s["MusteriId"]),
                    Convert.ToInt32(s["OdaId"]),
                    Convert.ToDateTime(s["GirisTarihi"]),
                    Convert.ToDateTime(s["CikisTarihi"]),
                    Convert.ToInt32(s["KisiSayisi"]),
                    s["Durum"].ToString(),
                    Convert.ToDecimal(s["ToplamTutar"])));
            }
            return liste;
        }

        /// <summary>
        /// Rezervasyonu ve ek hizmetlerini tek transaction içinde kaydeder.
        /// Kayıt anında çakışma veritabanında kilitli olarak tekrar kontrol edilir
        /// (iki resepsiyonist aynı anda aynı odayı ayırmaya çalışırsa).
        /// </summary>
        public static int Ekle(Rezervasyon r)
        {
            return IslemIcindeCalistir((baglanti, tx) =>
            {
                // 1) Kilitli çakışma kontrolü
                object cakisma = Komut(@"
                    SELECT TOP 1 CONVERT(varchar(10), GirisTarihi, 104) + ' - ' + CONVERT(varchar(10), CikisTarihi, 104)
                    FROM dbo.Rezervasyonlar WITH (UPDLOCK, HOLDLOCK)
                    WHERE OdaId = @odaId AND Durum IN (@aktif, @checkIn)
                      AND GirisTarihi < @cikis AND CikisTarihi > @giris",
                    baglanti, tx,
                    Parametre("@odaId", r.OdaId),
                    Parametre("@aktif", RezervasyonDurumu.Aktif),
                    Parametre("@checkIn", RezervasyonDurumu.CheckIn),
                    Parametre("@giris", r.GirisTarihi),
                    Parametre("@cikis", r.CikisTarihi)).ExecuteScalar();

                if (cakisma != null && cakisma != DBNull.Value)
                    throw new OdaDoluException(r.Oda?.OdaNo,
                        $"{r.Oda?.OdaNo} numaralı oda az önce başka bir rezervasyonla doldu ({cakisma}).");

                // 2) Rezervasyon kaydı
                int rezervasyonId = Convert.ToInt32(Komut(@"
                    INSERT INTO dbo.Rezervasyonlar (MusteriId, OdaId, GirisTarihi, CikisTarihi, KisiSayisi, Durum, ToplamTutar)
                    OUTPUT INSERTED.RezervasyonId
                    VALUES (@musteriId, @odaId, @giris, @cikis, @kisi, @durum, @toplam)",
                    baglanti, tx,
                    Parametre("@musteriId", r.MusteriId),
                    Parametre("@odaId", r.OdaId),
                    Parametre("@giris", r.GirisTarihi),
                    Parametre("@cikis", r.CikisTarihi),
                    Parametre("@kisi", r.KisiSayisi),
                    Parametre("@durum", r.Durum),
                    Parametre("@toplam", r.ToplamTutar)).ExecuteScalar());

                // 3) Ek hizmetler: her hizmetin ücreti yine odanın virtual metoduyla ayrı ayrı hesaplanır
                int gece = r.Tutar.GeceSayisi;
                if (r.Kahvalti)
                    EkHizmetEkle(baglanti, tx, rezervasyonId, "Kahvaltı",
                                 r.Oda.EkHizmetUcreti(gece, r.KisiSayisi, true, false));
                if (r.Transfer)
                    EkHizmetEkle(baglanti, tx, rezervasyonId, "Transfer",
                                 r.Oda.EkHizmetUcreti(gece, r.KisiSayisi, false, true));

                r.RezervasyonId = rezervasyonId;
                return rezervasyonId;
            });
        }

        private static void EkHizmetEkle(SqlConnection baglanti, SqlTransaction tx, int rezervasyonId,
                                         string hizmetAdi, decimal ucret)
        {
            // Suit gibi ücretsiz (dahil) hizmetler 0 TL ve "(dahil)" etiketiyle kaydedilir
            string ad = ucret == 0 ? hizmetAdi + " (dahil)" : hizmetAdi;
            Komut("INSERT INTO dbo.EkHizmetler (RezervasyonId, HizmetAdi, Ucret) VALUES (@rezId, @ad, @ucret)",
                  baglanti, tx,
                  Parametre("@rezId", rezervasyonId),
                  Parametre("@ad", ad),
                  Parametre("@ucret", ucret)).ExecuteNonQuery();
        }

        /// <summary>Rezervasyon listesi (müşteri, oda, ödenen ve kalan tutarla birlikte).</summary>
        public static DataTable Listele()
        {
            return TabloGetir(@"
                SELECT r.RezervasyonId, m.AdSoyad AS Musteri, o.OdaNo, o.Tur,
                       r.GirisTarihi, r.CikisTarihi, r.KisiSayisi, r.Durum, r.ToplamTutar,
                       ISNULL(p.Odenen, 0) AS Odenen,
                       r.ToplamTutar - ISNULL(p.Odenen, 0) AS Kalan,
                       ISNULL(STUFF((SELECT ', ' + e.HizmetAdi FROM dbo.EkHizmetler e
                                     WHERE e.RezervasyonId = r.RezervasyonId
                                     FOR XML PATH('')), 1, 2, ''), '') AS EkHizmetler
                FROM dbo.Rezervasyonlar r
                JOIN dbo.Musteriler m ON m.MusteriId = r.MusteriId
                JOIN dbo.Odalar     o ON o.OdaId     = r.OdaId
                OUTER APPLY (SELECT SUM(Tutar) AS Odenen FROM dbo.Odemeler WHERE RezervasyonId = r.RezervasyonId) p
                ORDER BY CASE r.Durum WHEN 'CheckIn' THEN 0 WHEN 'Aktif' THEN 1 ELSE 2 END, r.GirisTarihi");
        }

        /// <summary>Check-in: rezervasyon CheckIn, oda Dolu olur.</summary>
        public static void CheckIn(int rezervasyonId)
        {
            IslemIcindeCalistir((baglanti, tx) =>
            {
                DataRow r = RezervasyonOku(baglanti, tx, rezervasyonId);

                if (r["Durum"].ToString() != RezervasyonDurumu.Aktif)
                    throw new InvalidOperationException("Yalnızca 'Aktif' durumdaki rezervasyona check-in yapılabilir.");
                if (Convert.ToDateTime(r["GirisTarihi"]).Date > DateTime.Today)
                    throw new InvalidOperationException("Giriş tarihi henüz gelmedi; erken check-in yapılamaz.");
                if (Convert.ToDateTime(r["CikisTarihi"]).Date <= DateTime.Today)
                    throw new InvalidOperationException("Rezervasyonun çıkış tarihi geçmiş.");
                if (r["OdaDurum"].ToString() != OdaDurumu.Bos)
                    throw new OdaDoluException(r["OdaNo"].ToString(),
                        $"{r["OdaNo"]} numaralı oda şu an '{r["OdaDurum"]}' durumunda, check-in yapılamaz.");

                DurumlariGuncelle(baglanti, tx, rezervasyonId, RezervasyonDurumu.CheckIn,
                                  Convert.ToInt32(r["OdaId"]), OdaDurumu.Dolu);
                return 0;
            });
        }

        /// <summary>Check-out: kalan borç tahsil edilir, rezervasyon CheckOut, oda Bos olur. Tahsil edilen tutarı döndürür.</summary>
        public static decimal CheckOut(int rezervasyonId, string odemeTuru)
        {
            return IslemIcindeCalistir((baglanti, tx) =>
            {
                DataRow r = RezervasyonOku(baglanti, tx, rezervasyonId);

                if (r["Durum"].ToString() != RezervasyonDurumu.CheckIn)
                    throw new InvalidOperationException("Yalnızca check-in yapılmış rezervasyondan check-out yapılabilir.");

                decimal kalan = Convert.ToDecimal(r["ToplamTutar"]) - Convert.ToDecimal(r["Odenen"]);
                if (kalan > 0)
                {
                    Komut("INSERT INTO dbo.Odemeler (RezervasyonId, Tutar, OdemeTuru) VALUES (@rezId, @tutar, @tur)",
                          baglanti, tx,
                          Parametre("@rezId", rezervasyonId),
                          Parametre("@tutar", kalan),
                          Parametre("@tur", odemeTuru)).ExecuteNonQuery();
                }

                DurumlariGuncelle(baglanti, tx, rezervasyonId, RezervasyonDurumu.CheckOut,
                                  Convert.ToInt32(r["OdaId"]), OdaDurumu.Bos);
                return Math.Max(kalan, 0);
            });
        }

        /// <summary>İptal: yalnızca check-in yapılmamış (Aktif) rezervasyon iptal edilebilir. Oda durumu değişmez.</summary>
        public static void Iptal(int rezervasyonId)
        {
            IslemIcindeCalistir((baglanti, tx) =>
            {
                DataRow r = RezervasyonOku(baglanti, tx, rezervasyonId);

                if (r["Durum"].ToString() != RezervasyonDurumu.Aktif)
                    throw new InvalidOperationException(
                        "Yalnızca check-in yapılmamış ('Aktif') rezervasyon iptal edilebilir. Konaklayan misafir için check-out yapın.");

                Komut("UPDATE dbo.Rezervasyonlar SET Durum = @durum WHERE RezervasyonId = @rezId",
                      baglanti, tx, Parametre("@durum", RezervasyonDurumu.Iptal), Parametre("@rezId", rezervasyonId))
                    .ExecuteNonQuery();
                return 0;
            });
        }

        private static DataRow RezervasyonOku(SqlConnection baglanti, SqlTransaction tx, int rezervasyonId)
        {
            SqlCommand komut = Komut(@"
                SELECT r.RezervasyonId, r.OdaId, r.GirisTarihi, r.CikisTarihi, r.Durum, r.ToplamTutar,
                       o.OdaNo, o.Durum AS OdaDurum,
                       ISNULL((SELECT SUM(Tutar) FROM dbo.Odemeler WHERE RezervasyonId = r.RezervasyonId), 0) AS Odenen
                FROM dbo.Rezervasyonlar r WITH (UPDLOCK)
                JOIN dbo.Odalar o ON o.OdaId = r.OdaId
                WHERE r.RezervasyonId = @rezId",
                baglanti, tx, Parametre("@rezId", rezervasyonId));

            var tablo = new DataTable();
            using (var adapter = new SqlDataAdapter(komut))
                adapter.Fill(tablo);

            if (tablo.Rows.Count == 0)
                throw new InvalidOperationException("Rezervasyon bulunamadı.");
            return tablo.Rows[0];
        }

        private static void DurumlariGuncelle(SqlConnection baglanti, SqlTransaction tx,
                                              int rezervasyonId, string rezervasyonDurumu,
                                              int odaId, string odaDurumu)
        {
            Komut("UPDATE dbo.Rezervasyonlar SET Durum = @durum WHERE RezervasyonId = @rezId",
                  baglanti, tx, Parametre("@durum", rezervasyonDurumu), Parametre("@rezId", rezervasyonId))
                .ExecuteNonQuery();
            Komut("UPDATE dbo.Odalar SET Durum = @durum WHERE OdaId = @odaId",
                  baglanti, tx, Parametre("@durum", odaDurumu), Parametre("@odaId", odaId))
                .ExecuteNonQuery();
        }
    }
}
