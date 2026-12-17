using Microsoft.Data.SqlClient;
using OtelRezervasyon.Istisnalar;

namespace OtelRezervasyon.Formlar
{
    /// <summary>Formlarda ortak kullanılan mesaj kutuları.</summary>
    public static class Mesaj
    {
        public static void Bilgi(string metin) =>
            MessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Uyari(string metin) =>
            MessageBox.Show(metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static bool Onay(string metin) =>
            MessageBox.Show(metin, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>Hata türüne göre uygun mesajı gösterir.</summary>
        public static void Hata(Exception ex)
        {
            switch (ex)
            {
                case OdaDoluException:
                    MessageBox.Show(ex.Message, "Oda Dolu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case ArgumentException:              // doğrulama hataları (ArgumentOutOfRange dahil)
                case InvalidOperationException:      // iş kuralı ihlalleri
                    Uyari(ex.Message);
                    break;
                case SqlException sql:
                    MessageBox.Show("Veritabanı hatası:\n" + sql.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                default:
                    MessageBox.Show("Beklenmeyen hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
    }
}
