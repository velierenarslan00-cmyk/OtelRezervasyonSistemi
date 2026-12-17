namespace OtelRezervasyon.Modeller
{
    /// <summary>Suit oda: kahvaltı ve transfer fiyata dahildir; 2 kişiden sonrası için ek ücret alınır.</summary>
    public class Suit : Oda
    {
        public const decimal EkKisiUcreti = 250m;
        public const int FiyataDahilKisi = 2;

        public Suit(string odaNo, int kat, decimal tabanFiyat, int kapasite = 4)
            : base(odaNo, kat, tabanFiyat, kapasite)
        {
            if (kapasite < 2)
                throw new ArgumentException("Suit oda kapasitesi en az 2 olmalıdır.");
        }

        public override string Tur => OdaTuru.Suit;
        public override string TurAdi => "Suit";

        public override decimal GecelikUcretHesapla(int kisiSayisi)
        {
            KisiKontrol(kisiSayisi);
            int ekKisi = Math.Max(0, kisiSayisi - FiyataDahilKisi);
            return TabanFiyat + ekKisi * EkKisiUcreti;
        }

        /// <summary>Suitte kahvaltı ve transfer dahildir, ek ücret yoktur.</summary>
        public override decimal EkHizmetUcreti(int geceSayisi, int kisiSayisi, bool kahvalti, bool transfer)
        {
            return 0m;
        }
    }
}
