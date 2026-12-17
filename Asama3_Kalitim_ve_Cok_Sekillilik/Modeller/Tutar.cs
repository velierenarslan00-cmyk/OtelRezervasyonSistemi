namespace OtelRezervasyon.Modeller
{
    /// <summary>
    /// Bir konaklamanın ücret dökümü. Oda nesnesinin virtual metotlarını çağırdığı için
    /// hangi alt sınıf gelirse gelsin doğru hesap yapılır (çok şekillilik).
    /// </summary>
    public class Tutar
    {
        public const decimal KdvOrani = 0.10m;

        public int GeceSayisi { get; }
        public decimal GecelikUcret { get; }
        public decimal EkHizmetTutari { get; }

        public decimal KonaklamaTutari => GecelikUcret * GeceSayisi;
        public decimal AraToplam => KonaklamaTutari + EkHizmetTutari;
        public decimal Kdv => Math.Round(AraToplam * KdvOrani, 2);
        public decimal GenelToplam => AraToplam + Kdv;

        public Tutar(Oda oda, DateTime giris, DateTime cikis, int kisiSayisi, bool kahvalti, bool transfer)
        {
            if (oda == null) throw new ArgumentNullException(nameof(oda));

            GeceSayisi = GeceSayisiHesapla(giris, cikis);
            GecelikUcret = oda.GecelikUcretHesapla(kisiSayisi);                                // virtual çağrı
            EkHizmetTutari = oda.EkHizmetUcreti(GeceSayisi, kisiSayisi, kahvalti, transfer);   // virtual çağrı
        }

        public static int GeceSayisiHesapla(DateTime giris, DateTime cikis)
        {
            int gece = (cikis.Date - giris.Date).Days;
            if (gece < 1)
                throw new ArgumentException("Çıkış tarihi giriş tarihinden en az 1 gün sonra olmalıdır.");
            return gece;
        }

        public string Ozet()
        {
            return $"Gece sayısı      : {GeceSayisi}\n" +
                   $"Gecelik ücret    : {GecelikUcret:N2} ₺\n" +
                   $"Konaklama        : {KonaklamaTutari:N2} ₺\n" +
                   $"Ek hizmet        : {EkHizmetTutari:N2} ₺\n" +
                   $"Ara toplam       : {AraToplam:N2} ₺\n" +
                   $"KDV (%{KdvOrani * 100:0})        : {Kdv:N2} ₺\n" +
                   $"GENEL TOPLAM     : {GenelToplam:N2} ₺";
        }
    }
}
