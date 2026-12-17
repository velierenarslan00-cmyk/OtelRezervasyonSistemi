using System.Data;
using Microsoft.Data.SqlClient;

namespace OtelRezervasyon.Veri
{
    /// <summary>
    /// Veritabanı bağlantısı ve parametreli sorgu yardımcıları.
    /// Tüm sorgular SqlParameter ile çalışır; kullanıcı girdisi SQL metnine asla eklenmez (SQL Injection koruması).
    /// </summary>
    public static class VeriTabani
    {
        // Visual Studio ile gelen LocalDB. Farklı sunucu için yalnızca burayı değiştirin.
        public static string BaglantiCumlesi { get; set; } =
            @"Server=localhost;Database=OtelRezervasyonDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection BaglantiAc()
        {
            var baglanti = new SqlConnection(BaglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }

        /// <summary>Parametre oluşturur; null değerleri DBNull'a çevirir.</summary>
        public static SqlParameter Parametre(string ad, object deger)
        {
            return new SqlParameter(ad, deger ?? DBNull.Value);
        }

        /// <summary>SELECT sonucunu DataTable olarak döndürür.</summary>
        public static DataTable TabloGetir(string sql, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAc())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                var tablo = new DataTable();
                using (var adapter = new SqlDataAdapter(komut))
                    adapter.Fill(tablo);
                return tablo;
            }
        }

        /// <summary>INSERT / UPDATE / DELETE çalıştırır, etkilenen satır sayısını döndürür.</summary>
        public static int KomutCalistir(string sql, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAc())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                return komut.ExecuteNonQuery();
            }
        }

        /// <summary>Tek değer döndüren sorgular (COUNT, OUTPUT INSERTED.Id vb.).</summary>
        public static object TekDegerGetir(string sql, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAc())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                object sonuc = komut.ExecuteScalar();
                return sonuc == DBNull.Value ? null : sonuc;
            }
        }

        /// <summary>
        /// Birden çok komutu tek transaction içinde çalıştırır.
        /// Hata olursa tüm işlemler geri alınır (Rollback).
        /// </summary>
        public static T IslemIcindeCalistir<T>(Func<SqlConnection, SqlTransaction, T> islem)
        {
            using (SqlConnection baglanti = BaglantiAc())
            using (SqlTransaction transaction = baglanti.BeginTransaction())
            {
                try
                {
                    T sonuc = islem(baglanti, transaction);
                    transaction.Commit();
                    return sonuc;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>Transaction içinde kullanılacak parametreli komut hazırlar.</summary>
        public static SqlCommand Komut(string sql, SqlConnection baglanti, SqlTransaction transaction,
                                       params SqlParameter[] parametreler)
        {
            var komut = new SqlCommand(sql, baglanti, transaction);
            komut.Parameters.AddRange(parametreler);
            return komut;
        }

        public static bool BaglantiyiTestEt(out string hataMesaji)
        {
            try
            {
                using (BaglantiAc()) { }
                hataMesaji = null;
                return true;
            }
            catch (Exception ex)
            {
                hataMesaji = ex.Message;
                return false;
            }
        }
    }
}
