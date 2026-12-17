namespace OtelRezervasyon.Modeller
{
    /// <summary>Suit oda: kapasite 2-6 arası.</summary>
    public class Suit : Oda
    {
        public Suit(string odaNo, int kat, decimal tabanFiyat, int kapasite = 4)
            : base(odaNo, kat, tabanFiyat, kapasite)
        {
            if (kapasite < 2)
                throw new ArgumentException("Suit oda kapasitesi en az 2 olmalıdır.");
        }

        public override string Tur => OdaTuru.Suit;
        public override string TurAdi => "Suit";
    }
}
