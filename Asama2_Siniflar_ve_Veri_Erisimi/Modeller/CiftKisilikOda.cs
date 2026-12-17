namespace OtelRezervasyon.Modeller
{
    /// <summary>Çift kişilik oda: kapasite 2.</summary>
    public class CiftKisilikOda : Oda
    {
        public CiftKisilikOda(string odaNo, int kat, decimal tabanFiyat)
            : base(odaNo, kat, tabanFiyat, 2) { }

        public override string Tur => OdaTuru.CiftKisilik;
        public override string TurAdi => "Çift Kişilik";
    }
}
