namespace OtelRezervasyon.Istisnalar
{
    /// <summary>Seçilen oda istenen tarihlerde dolu veya kullanılamaz durumdaysa fırlatılır.</summary>
    public class OdaDoluException : Exception
    {
        public string OdaNo { get; }
        public DateTime? DoluBaslangic { get; }
        public DateTime? DoluBitis { get; }

        /// <summary>Tarih çakışması durumunda kullanılır.</summary>
        public OdaDoluException(string odaNo, DateTime doluBaslangic, DateTime doluBitis)
            : base($"{odaNo} numaralı oda {doluBaslangic:dd.MM.yyyy} - {doluBitis:dd.MM.yyyy} tarihleri arasında dolu.")
        {
            OdaNo = odaNo;
            DoluBaslangic = doluBaslangic;
            DoluBitis = doluBitis;
        }

        /// <summary>Bakım vb. diğer müsait olmama durumları için kullanılır.</summary>
        public OdaDoluException(string odaNo, string mesaj) : base(mesaj)
        {
            OdaNo = odaNo;
        }
    }
}
