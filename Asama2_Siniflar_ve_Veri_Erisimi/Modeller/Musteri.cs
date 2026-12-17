using System.Text.RegularExpressions;

namespace OtelRezervasyon.Modeller
{
    /// <summary>Otel müşterisi. Hızlı kayıt (ad, telefon) veya tam kayıt (ad, telefon, TC, e-posta) yapılabilir.</summary>
    public class Musteri
    {
        public int MusteriId { get; set; }
        public string AdSoyad { get; private set; }
        public string Telefon { get; private set; }
        public string TcKimlikNo { get; private set; }  // boş olabilir
        public string Eposta { get; private set; }      // boş olabilir

        /// <summary>Hızlı kayıt kurucusu.</summary>
        public Musteri(string adSoyad, string telefon)
        {
            if (string.IsNullOrWhiteSpace(adSoyad))
                throw new ArgumentException("Ad soyad boş olamaz.");

            string temizTelefon = Regex.Replace(telefon ?? "", @"[\s\-\(\)]", "");
            if (!Regex.IsMatch(temizTelefon, @"^\d{10,11}$"))
                throw new ArgumentException("Telefon 10 veya 11 haneli olmalıdır (ör. 05321234567).");

            AdSoyad = adSoyad.Trim();
            Telefon = temizTelefon;
        }

        /// <summary>Tam kayıt kurucusu. Hızlı kayıt kurucusunu çağırır (this), ardından TC ve e-postayı doğrular.</summary>
        public Musteri(string adSoyad, string telefon, string tcKimlikNo, string eposta)
            : this(adSoyad, telefon)
        {
            if (!string.IsNullOrWhiteSpace(tcKimlikNo))
            {
                tcKimlikNo = tcKimlikNo.Trim();
                if (!Regex.IsMatch(tcKimlikNo, @"^[1-9]\d{10}$"))
                    throw new ArgumentException("TC kimlik no 11 haneli olmalı ve 0 ile başlamamalıdır.");
                TcKimlikNo = tcKimlikNo;
            }

            if (!string.IsNullOrWhiteSpace(eposta))
            {
                eposta = eposta.Trim();
                if (!Regex.IsMatch(eposta, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new ArgumentException("Geçerli bir e-posta adresi girin.");
                Eposta = eposta;
            }
        }

        private Musteri() { }

        /// <summary>
        /// Veritabanındaki kaydı nesneye çevirir. Kayıt zaten kaydedilmiş olduğu için yeniden doğrulanmaz;
        /// böylece elle girilmiş tek bir hatalı satır tüm müşteri listesinin açılmasını engellemez.
        /// </summary>
        public static Musteri VeritabanindanYukle(int musteriId, string adSoyad, string telefon, string tcKimlikNo, string eposta)
        {
            return new Musteri
            {
                MusteriId = musteriId,
                AdSoyad = adSoyad,
                Telefon = telefon,
                TcKimlikNo = string.IsNullOrWhiteSpace(tcKimlikNo) ? null : tcKimlikNo.Trim(),
                Eposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim()
            };
        }

        public override string ToString() => $"{AdSoyad} ({Telefon})";
    }
}
