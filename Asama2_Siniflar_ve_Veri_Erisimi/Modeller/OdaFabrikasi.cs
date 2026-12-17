using System.Data;

namespace OtelRezervasyon.Modeller
{
    /// <summary>Tur değerine göre doğru Oda alt sınıfını üretir (veritabanı satırı → nesne).</summary>
    public static class OdaFabrikasi
    {
        public static Oda Olustur(string tur, string odaNo, int kat, decimal tabanFiyat, int kapasite)
        {
            switch (tur)
            {
                case OdaTuru.TekKisilik: return new TekKisilikOda(odaNo, kat, tabanFiyat);
                case OdaTuru.CiftKisilik: return new CiftKisilikOda(odaNo, kat, tabanFiyat);
                case OdaTuru.Suit: return new Suit(odaNo, kat, tabanFiyat, kapasite);
                default: throw new ArgumentException($"Bilinmeyen oda türü: {tur}");
            }
        }

        public static Oda SatirdanOlustur(DataRow satir)
        {
            Oda oda = Olustur(
                satir["Tur"].ToString(),
                satir["OdaNo"].ToString(),
                Convert.ToInt32(satir["Kat"]),
                Convert.ToDecimal(satir["TabanFiyat"]),
                Convert.ToInt32(satir["Kapasite"]));

            oda.OdaId = Convert.ToInt32(satir["OdaId"]);
            oda.Durum = satir["Durum"].ToString();
            return oda;
        }
    }
}
