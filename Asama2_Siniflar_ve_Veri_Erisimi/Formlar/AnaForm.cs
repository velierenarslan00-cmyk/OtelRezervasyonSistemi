using System.ComponentModel;
using OtelRezervasyon.Veri;

namespace OtelRezervasyon.Formlar
{
    /// <summary>Ana menü: rol seçimi ve diğer formlara geçiş.</summary>
    [DesignerCategory("Code")]
    public class AnaForm : Form
    {
        private ComboBox cmbRol;

        private bool YoneticiMi => cmbRol.SelectedIndex == 1;

        public AnaForm()
        {
            SuspendLayout();
            Text = "Otel Rezervasyon Sistemi";
            ClientSize = new Size(420, 340);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10F);

            var lblBaslik = new Label
            {
                Text = "Otel Rezervasyon Sistemi",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 20)
            };

            var lblRol = new Label { Text = "Rol:", AutoSize = true, Location = new Point(30, 75) };
            cmbRol = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(80, 72),
                Width = 150
            };
            cmbRol.Items.AddRange(new object[] { "Resepsiyon", "Yönetici" });
            cmbRol.SelectedIndex = 0;

            Button btnOda = Buton("Oda Yönetimi", 115);
            btnOda.Click += (s, e) => { using (var f = new OdaListeForm(YoneticiMi)) f.ShowDialog(this); };

            Button btnMusteri = Buton("Müşteri Kayıt", 165);
            btnMusteri.Click += (s, e) => { using (var f = new MusteriKayitForm()) f.ShowDialog(this); };

            Button btnRezervasyon = Buton("Rezervasyon / Check-in / Check-out", 215);
            btnRezervasyon.Click += (s, e) => { using (var f = new RezervasyonForm()) f.ShowDialog(this); };

            

            Controls.AddRange(new Control[] { lblBaslik, lblRol, cmbRol, btnOda, btnMusteri, btnRezervasyon });

            // Yüksek DPI (%125, %150) ekranlarda form ve kontroller orantılı büyüsün
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ResumeLayout(false);
            PerformLayout();

            Shown += (s, e) =>
            {
                if (!VeriTabani.BaglantiyiTestEt(out string hata))
                    Mesaj.Uyari("Veritabanına bağlanılamadı. Önce Asama1_Analiz_ve_Veritabani\\OtelRezervasyonDB.sql scriptini çalıştırın.\n\n" + hata);
            };
        }

        private Button Buton(string metin, int y)
        {
            return new Button { Text = metin, Location = new Point(30, y), Size = new Size(360, 40) };
        }
    }
}
