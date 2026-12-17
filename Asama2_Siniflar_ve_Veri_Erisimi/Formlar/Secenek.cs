namespace OtelRezervasyon.Formlar
{
    /// <summary>ComboBox öğesi: veritabanı kodu + ekranda görünen ad.</summary>
    public class Secenek
    {
        public string Kod { get; }
        public string Ad { get; }

        public Secenek(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        public override string ToString() => Ad;

        /// <summary>ComboBox'ta koda göre öğe seçer.</summary>
        public static void Sec(ComboBox combo, string kod)
        {
            foreach (object oge in combo.Items)
            {
                if (oge is Secenek s && s.Kod == kod)
                {
                    combo.SelectedItem = oge;
                    return;
                }
            }
        }
    }
}
