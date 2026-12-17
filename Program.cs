using System.Globalization;

namespace OtelRezervasyon
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Tarih ve para birimi biçimleri Türkçe olsun
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("tr-TR");

            ApplicationConfiguration.Initialize();

            // 1. hafta: proje iskeleti. Formlar 2. haftada eklenecek.
            Application.Run(new Form { Text = "Otel Rezervasyon Sistemi - VELİ EREN ARSLAN - 363425028" });
        }
    }
}
