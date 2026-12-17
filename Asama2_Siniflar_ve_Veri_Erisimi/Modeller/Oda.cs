namespace OtelRezervasyon.Modeller
{
    /// <summary>
    /// Tüm oda türlerinin taban (soyut) sınıfı.
    /// </summary>
    public abstract class Oda
    {
        public int OdaId { get; set; }
        public string OdaNo { get; set; }
        public int Kat { get; set; }
        public decimal TabanFiyat { get; set; }
        public int Kapasite { get; protected set; }
        public string Durum { get; set; } = OdaDurumu.Bos;

        /// <summary>Veritabanındaki Tur değeri (TekKisilik, CiftKisilik, Suit).</summary>
        public abstract string Tur { get; }

        /// <summary>Ekranda gösterilecek tür adı.</summary>
        public abstract string TurAdi { get; }

        protected Oda(string odaNo, int kat, decimal tabanFiyat, int kapasite)
        {
            if (string.IsNullOrWhiteSpace(odaNo))
                throw new ArgumentException("Oda numarası boş olamaz.");
            if (tabanFiyat <= 0)
                throw new ArgumentException("Taban fiyat sıfırdan büyük olmalıdır.");
            if (kapasite < 1 || kapasite > 6)
                throw new ArgumentException("Kapasite 1 ile 6 arasında olmalıdır.");

            OdaNo = odaNo.Trim();
            Kat = kat;
            TabanFiyat = tabanFiyat;
            Kapasite = kapasite;
        }

        public bool KisiSayisiUygunMu(int kisiSayisi) => kisiSayisi >= 1 && kisiSayisi <= Kapasite;

        protected void KisiKontrol(int kisiSayisi)
        {
            if (!KisiSayisiUygunMu(kisiSayisi))
                throw new ArgumentOutOfRangeException(nameof(kisiSayisi),
                    $"{OdaNo} numaralı oda en fazla {Kapasite} kişiliktir.");
        }

        public override string ToString() => $"{OdaNo} - {TurAdi}";
    }
}
