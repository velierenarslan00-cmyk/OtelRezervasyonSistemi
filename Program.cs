using System.Globalization;
using OtelRezervasyon.Formlar;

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

            // Yakalanmamış bir hata uygulamayı kapatmasın, mesajla gösterilsin
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => Mesaj.Hata(e.Exception);

            ApplicationConfiguration.Initialize();
            Application.Run(new AnaForm());
        }
    }
}
