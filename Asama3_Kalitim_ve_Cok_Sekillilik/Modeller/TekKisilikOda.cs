namespace OtelRezervasyon.Modeller
{
    /// <summary>Tek kişilik oda: kapasite her zaman 1.</summary>
    public class TekKisilikOda : Oda
    {
        public TekKisilikOda(string odaNo, int kat, decimal tabanFiyat)
            : base(odaNo, kat, tabanFiyat, 1) { }

        public override string Tur => OdaTuru.TekKisilik;
        public override string TurAdi => "Tek Kişilik";

        /// <summary>Tek kişilik odada gecelik ücret = taban fiyat (fazla kişi kabul edilmez).</summary>
        public override decimal GecelikUcretHesapla(int kisiSayisi)
        {
            KisiKontrol(kisiSayisi);
            return TabanFiyat;
        }

        /// <summary>Ek hizmet her zaman 1 kişi üzerinden hesaplanır.</summary>
        public override decimal EkHizmetUcreti(int geceSayisi, int kisiSayisi, bool kahvalti, bool transfer)
        {
            return base.EkHizmetUcreti(geceSayisi, 1, kahvalti, transfer);
        }
    }
}
