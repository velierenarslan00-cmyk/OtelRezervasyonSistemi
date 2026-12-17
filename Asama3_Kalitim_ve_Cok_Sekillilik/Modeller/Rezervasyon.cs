using OtelRezervasyon.Istisnalar;

namespace OtelRezervasyon.Modeller
{
    /// <summary>
    /// Rezervasyon. Kurucu; tarihleri, kapasiteyi ve odanın müsaitliğini kontrol eder,
    /// çakışma varsa OdaDoluException fırlatır. Geçerli nesne her zaman müsait bir odayı temsil eder.
    /// </summary>
    public class Rezervasyon
    {
        public int RezervasyonId { get; set; }
        public int MusteriId { get; private set; }
        public int OdaId { get; private set; }
        public Musteri Musteri { get; private set; }  // yeni oluşturulan rezervasyonda dolu
        public Oda Oda { get; private set; }          // yeni oluşturulan rezervasyonda dolu
        public DateTime GirisTarihi { get; private set; }
        public DateTime CikisTarihi { get; private set; }
        public int KisiSayisi { get; private set; }
        public bool Kahvalti { get; private set; }
        public bool Transfer { get; private set; }
        public string Durum { get; private set; }
        public Tutar Tutar { get; private set; }
        public decimal ToplamTutar { get; private set; }

        /// <summary>Oda bu rezervasyon yüzünden meşgul mü? (İptal ve check-out edilmişler meşgul etmez.)</summary>
        public bool OdayiMesgulEdiyor => Durum == RezervasyonDurumu.Aktif || Durum == RezervasyonDurumu.CheckIn;

        private Rezervasyon() { }

        /// <param name="mevcutRezervasyonlar">Odanın veritabanındaki rezervasyonları (çakışma kontrolü için).</param>
        public Rezervasyon(Musteri musteri, Oda oda, DateTime giris, DateTime cikis, int kisiSayisi,
                           bool kahvalti, bool transfer, IEnumerable<Rezervasyon> mevcutRezervasyonlar)
        {
            // 1) Zorunlu nesneler
            if (musteri == null) throw new ArgumentNullException(nameof(musteri), "Müşteri seçilmelidir.");
            if (oda == null) throw new ArgumentNullException(nameof(oda), "Oda seçilmelidir.");
            if (musteri.MusteriId <= 0) throw new ArgumentException("Müşteri önce kaydedilmelidir.");

            // 2) Tarih kontrolleri
            giris = giris.Date;
            cikis = cikis.Date;
            if (giris < DateTime.Today)
                throw new ArgumentException("Giriş tarihi geçmiş bir gün olamaz.");
            if (cikis <= giris)
                throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            // 3) Oda müsaitlik kontrolleri
            if (oda.Durum == OdaDurumu.Bakimda)
                throw new OdaDoluException(oda.OdaNo, $"{oda.OdaNo} numaralı oda bakımda, rezervasyon yapılamaz.");
            if (!oda.KisiSayisiUygunMu(kisiSayisi))
                throw new ArgumentOutOfRangeException(nameof(kisiSayisi),
                    $"{oda.OdaNo} numaralı oda en fazla {oda.Kapasite} kişiliktir.");

            Rezervasyon cakisan = (mevcutRezervasyonlar ?? Enumerable.Empty<Rezervasyon>())
                .FirstOrDefault(r => r.OdaId == oda.OdaId
                                  && r.OdayiMesgulEdiyor
                                  && TarihlerCakisiyorMu(giris, cikis, r.GirisTarihi, r.CikisTarihi));
            if (cakisan != null)
                throw new OdaDoluException(oda.OdaNo, cakisan.GirisTarihi, cakisan.CikisTarihi);

            // 4) Atamalar ve ücret hesabı (çok şekilli)
            Musteri = musteri;
            MusteriId = musteri.MusteriId;
            Oda = oda;
            OdaId = oda.OdaId;
            GirisTarihi = giris;
            CikisTarihi = cikis;
            KisiSayisi = kisiSayisi;
            Kahvalti = kahvalti;
            Transfer = transfer;
            Durum = RezervasyonDurumu.Aktif;
            Tutar = new Tutar(oda, giris, cikis, kisiSayisi, kahvalti, transfer);
            ToplamTutar = Tutar.GenelToplam;
        }

        /// <summary>
        /// İki tarih aralığı çakışıyor mu? Çıkış günü yeni girişe açıktır
        /// (ör. 10-12 ile 12-14 çakışmaz).
        /// </summary>
        public static bool TarihlerCakisiyorMu(DateTime giris1, DateTime cikis1, DateTime giris2, DateTime cikis2)
        {
            return giris1.Date < cikis2.Date && giris2.Date < cikis1.Date;
        }

        /// <summary>Veritabanından okunan kaydı nesneye çevirir (doğrulama yapılmaz, kayıt zaten geçerlidir).</summary>
        public static Rezervasyon VeritabanindanYukle(int rezervasyonId, int musteriId, int odaId,
            DateTime giris, DateTime cikis, int kisiSayisi, string durum, decimal toplamTutar)
        {
            return new Rezervasyon
            {
                RezervasyonId = rezervasyonId,
                MusteriId = musteriId,
                OdaId = odaId,
                GirisTarihi = giris.Date,
                CikisTarihi = cikis.Date,
                KisiSayisi = kisiSayisi,
                Durum = durum,
                ToplamTutar = toplamTutar
            };
        }
    }
}
