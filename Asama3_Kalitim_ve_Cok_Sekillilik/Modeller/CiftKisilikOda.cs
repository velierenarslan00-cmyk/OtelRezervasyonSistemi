namespace OtelRezervasyon.Modeller
{
    /// <summary>Çift kişilik oda: ikinci kişi için gecelik ek ücret alınır.</summary>
    public class CiftKisilikOda : Oda
    {
        public const decimal IkinciKisiEkUcreti = 300m;

        public CiftKisilikOda(string odaNo, int kat, decimal tabanFiyat)
            : base(odaNo, kat, tabanFiyat, 2) { }

        public override string Tur => OdaTuru.CiftKisilik;
        public override string TurAdi => "Çift Kişilik";

        public override decimal GecelikUcretHesapla(int kisiSayisi)
        {
            KisiKontrol(kisiSayisi);
            // 1 kişi: taban fiyat, 2 kişi: taban fiyat + ikinci kişi ek ücreti
            return kisiSayisi == 2 ? TabanFiyat + IkinciKisiEkUcreti : TabanFiyat;
        }

        // EkHizmetUcreti: taban sınıftaki standart hesap (kahvaltı kişi başı + transfer) kullanılır.
    }
}
