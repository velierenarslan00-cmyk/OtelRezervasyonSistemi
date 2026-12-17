namespace OtelRezervasyon.Modeller
{
    /// <summary>Odalar.Tur sütununda kullanılan değerler.</summary>
    public static class OdaTuru
    {
        public const string TekKisilik = "TekKisilik";
        public const string CiftKisilik = "CiftKisilik";
        public const string Suit = "Suit";
    }

    /// <summary>Odalar.Durum sütununda kullanılan değerler.</summary>
    public static class OdaDurumu
    {
        public const string Bos = "Bos";
        public const string Dolu = "Dolu";
        public const string Bakimda = "Bakimda";
    }

    /// <summary>Rezervasyonlar.Durum sütununda kullanılan değerler.</summary>
    public static class RezervasyonDurumu
    {
        public const string Aktif = "Aktif";
        public const string CheckIn = "CheckIn";
        public const string CheckOut = "CheckOut";
        public const string Iptal = "Iptal";
    }

    /// <summary>Odemeler.OdemeTuru sütununda kullanılan değerler.</summary>
    public static class OdemeTuru
    {
        public const string Nakit = "Nakit";
        public const string KrediKarti = "KrediKarti";
        public const string Havale = "Havale";
    }
}
