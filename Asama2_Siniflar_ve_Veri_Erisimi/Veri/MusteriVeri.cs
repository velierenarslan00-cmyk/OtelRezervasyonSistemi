using System.Data;
using OtelRezervasyon.Modeller;
using static OtelRezervasyon.Veri.VeriTabani;

namespace OtelRezervasyon.Veri
{
    /// <summary>Musteriler tablosu işlemleri.</summary>
    public static class MusteriVeri
    {
        public static int Ekle(Musteri musteri)
        {
            if (musteri.TcKimlikNo != null && TcVarMi(musteri.TcKimlikNo))
                throw new InvalidOperationException("Bu TC kimlik numarası ile kayıtlı bir müşteri zaten var.");

            const string sql = @"
                INSERT INTO dbo.Musteriler (AdSoyad, Telefon, TcKimlikNo, Eposta)
                OUTPUT INSERTED.MusteriId
                VALUES (@adSoyad, @telefon, @tc, @eposta)";

            musteri.MusteriId = Convert.ToInt32(TekDegerGetir(sql,
                Parametre("@adSoyad", musteri.AdSoyad),
                Parametre("@telefon", musteri.Telefon),
                Parametre("@tc", musteri.TcKimlikNo),
                Parametre("@eposta", musteri.Eposta)));

            return musteri.MusteriId;
        }

        public static bool TcVarMi(string tcKimlikNo)
        {
            object sonuc = TekDegerGetir("SELECT COUNT(*) FROM dbo.Musteriler WHERE TcKimlikNo = @tc",
                                         Parametre("@tc", tcKimlikNo));
            return Convert.ToInt32(sonuc) > 0;
        }

        public static DataTable Listele()
        {
            return TabloGetir(@"SELECT MusteriId, AdSoyad, Telefon, TcKimlikNo, Eposta, KayitTarihi
                                FROM dbo.Musteriler ORDER BY AdSoyad");
        }

        /// <summary>Müşterileri Musteri nesneleri olarak döndürür (rezervasyon formundaki ComboBox için).</summary>
        public static List<Musteri> TumMusteriler()
        {
            var liste = new List<Musteri>();
            foreach (DataRow satir in Listele().Rows)
            {
                // TC veya e-posta varsa 4 parametreli, yoksa 2 parametreli kurucu kullanılır
                string tc = satir["TcKimlikNo"] as string;
                string eposta = satir["Eposta"] as string;
                Musteri m = (tc == null && eposta == null)
                    ? new Musteri(satir["AdSoyad"].ToString(), satir["Telefon"].ToString())
                    : new Musteri(satir["AdSoyad"].ToString(), satir["Telefon"].ToString(), tc, eposta);

                m.MusteriId = Convert.ToInt32(satir["MusteriId"]);
                liste.Add(m);
            }
            return liste;
        }
    }
}
