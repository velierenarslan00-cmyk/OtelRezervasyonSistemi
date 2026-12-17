namespace OtelRezervasyon.Modeller
{
    /// <summary>Tek kişilik oda: kapasite her zaman 1.</summary>
    public class TekKisilikOda : Oda
    {
        public TekKisilikOda(string odaNo, int kat, decimal tabanFiyat)
            : base(odaNo, kat, tabanFiyat, 1) { }

        public override string Tur => OdaTuru.TekKisilik;
        public override string TurAdi => "Tek Kişilik";
    }
}
