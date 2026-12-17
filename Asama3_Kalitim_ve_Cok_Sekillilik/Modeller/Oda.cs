namespace OtelRezervasyon.Modeller
{
    /// <summary>
    /// Tüm oda türlerinin taban (soyut) sınıfı.
    /// Ücret hesabı virtual metotlarla yapılır; alt sınıflar override ederek kendi kurallarını uygular.
    /// </summary>
    public abstract class Oda
    {
        public const decimal KahvaltiKisiBasiGecelik = 150m; // kahvaltı: kişi başı / gece
        public const decimal TransferUcreti = 400m;          // havalimanı transferi: konaklama başına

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

        /// <summary>Bir gecelik oda ücreti. Varsayılan: taban fiyat.</summary>
        public virtual decimal GecelikUcretHesapla(int kisiSayisi)
        {
            KisiKontrol(kisiSayisi);
            return TabanFiyat;
        }

        /// <summary>Konaklama boyunca ek hizmetlerin toplam ücreti. Varsayılan: kahvaltı + transfer ücretli.</summary>
        public virtual decimal EkHizmetUcreti(int geceSayisi, int kisiSayisi, bool kahvalti, bool transfer)
        {
            decimal toplam = 0m;
            if (kahvalti) toplam += KahvaltiKisiBasiGecelik * kisiSayisi * geceSayisi;
            if (transfer) toplam += TransferUcreti;
            return toplam;
        }

        protected void KisiKontrol(int kisiSayisi)
        {
            if (!KisiSayisiUygunMu(kisiSayisi))
                throw new ArgumentOutOfRangeException(nameof(kisiSayisi),
                    $"{OdaNo} numaralı oda en fazla {Kapasite} kişiliktir.");
        }

        public override string ToString() => $"{OdaNo} - {TurAdi}";
    }
}
