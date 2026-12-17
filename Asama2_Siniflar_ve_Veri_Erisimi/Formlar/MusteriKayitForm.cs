using System.ComponentModel;
using System.Data;
using OtelRezervasyon.Modeller;
using OtelRezervasyon.Veri;

namespace OtelRezervasyon.Formlar
{
    /// <summary>
    /// Müşteri kayıt formu. TC ve e-posta boşsa Musteri(ad, telefon),
    /// doluysa Musteri(ad, telefon, tc, eposta) kurucusu kullanılır.
    /// </summary>
    [DesignerCategory("Code")]
    public class MusteriKayitForm : Form
    {
        private TextBox txtAdSoyad, txtTelefon, txtTc, txtEposta, txtAra;
        private Button btnKaydet, btnTemizle;
        private DataGridView dgvMusteriler;
        private DataTable _musteriTablosu;

        /// <summary>Son kaydedilen müşteri (rezervasyon formu bu bilgiyi kullanır).</summary>
        public Musteri KaydedilenMusteri { get; private set; }

        public MusteriKayitForm()
        {
            BilesenleriOlustur();
            Load += (s, e) => Listele();
        }

        private void BilesenleriOlustur()
        {
            SuspendLayout();
            Text = "Müşteri Kayıt";
            ClientSize = new Size(900, 500);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);

            var grpKayit = new GroupBox { Text = "Yeni Müşteri", Location = new Point(12, 12), Size = new Size(300, 260) };
            txtAdSoyad = new TextBox { MaxLength = 100 };
            txtTelefon = new TextBox { MaxLength = 15, PlaceholderText = "05321234567" };
            txtTc = new TextBox { MaxLength = 11, PlaceholderText = "isteğe bağlı" };
            txtEposta = new TextBox { MaxLength = 100, PlaceholderText = "isteğe bağlı" };

            int y = 30;
            void Satir(string etiket, Control kontrol)
            {
                grpKayit.Controls.Add(new Label { Text = etiket, Location = new Point(12, y + 3), AutoSize = true });
                kontrol.Location = new Point(100, y);
                kontrol.Width = 185;
                grpKayit.Controls.Add(kontrol);
                y += 36;
            }
            Satir("Ad Soyad *", txtAdSoyad);
            Satir("Telefon *", txtTelefon);
            Satir("TC Kimlik", txtTc);
            Satir("E-posta", txtEposta);

            // TC kutusuna sadece rakam girilsin
            txtTc.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; };

            btnKaydet = new Button { Text = "Kaydet", Location = new Point(100, y + 8), Size = new Size(90, 34) };
            btnTemizle = new Button { Text = "Temizle", Location = new Point(195, y + 8), Size = new Size(90, 34) };
            btnKaydet.Click += (s, e) => Kaydet();
            btnTemizle.Click += (s, e) => Temizle();
            grpKayit.Controls.AddRange(new Control[] { btnKaydet, btnTemizle });

            var lblNot = new Label
            {
                Text = "* zorunlu alan.\nTC ve e-posta boş bırakılırsa hızlı kayıt yapılır.",
                Location = new Point(12, 282),
                Size = new Size(300, 50),
                ForeColor = Color.DimGray
            };

            var lblAra = new Label { Text = "Ara:", Location = new Point(330, 15), AutoSize = true };
            txtAra = new TextBox { Location = new Point(370, 12), Width = 250, PlaceholderText = "ad, telefon veya TC" };
            txtAra.TextChanged += (s, e) => Filtrele();

            dgvMusteriler = new DataGridView
            {
                Location = new Point(330, 45),
                Size = new Size(558, 443),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Controls.AddRange(new Control[] { grpKayit, lblNot, lblAra, txtAra, dgvMusteriler });
            AcceptButton = btnKaydet;

            // Yüksek DPI (%125, %150) ekranlarda form ve kontroller orantılı büyüsün
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ResumeLayout(false);
            PerformLayout();
        }

        private void Listele()
        {
            try
            {
                _musteriTablosu = MusteriVeri.Listele();
                dgvMusteriler.DataSource = _musteriTablosu;
                dgvMusteriler.Columns["MusteriId"].HeaderText = "No";
                dgvMusteriler.Columns["MusteriId"].FillWeight = 30;
                dgvMusteriler.Columns["AdSoyad"].HeaderText = "Ad Soyad";
                dgvMusteriler.Columns["TcKimlikNo"].HeaderText = "TC Kimlik";
                dgvMusteriler.Columns["Eposta"].HeaderText = "E-posta";
                dgvMusteriler.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
                dgvMusteriler.Columns["KayitTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                Filtrele();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        /// <summary>Bellekteki tabloyu filtreler (veritabanına gitmez).</summary>
        private void Filtrele()
        {
            if (_musteriTablosu == null) return;

            // RowFilter özel karakterlerini temizle
            string aranan = new string(txtAra.Text.Where(c => c != '[' && c != ']' && c != '*' && c != '%').ToArray())
                                .Replace("'", "''").Trim();

            _musteriTablosu.DefaultView.RowFilter = aranan.Length == 0
                ? ""
                : $"AdSoyad LIKE '%{aranan}%' OR Telefon LIKE '%{aranan}%' OR TcKimlikNo LIKE '%{aranan}%'";
        }

        private void Kaydet()
        {
            try
            {
                bool hizliKayit = string.IsNullOrWhiteSpace(txtTc.Text) && string.IsNullOrWhiteSpace(txtEposta.Text);

                // Kurucu aşırı yüklemesi (constructor overloading)
                Musteri musteri = hizliKayit
                    ? new Musteri(txtAdSoyad.Text, txtTelefon.Text)
                    : new Musteri(txtAdSoyad.Text, txtTelefon.Text, txtTc.Text, txtEposta.Text);

                MusteriVeri.Ekle(musteri);
                KaydedilenMusteri = musteri;

                Mesaj.Bilgi($"{musteri.AdSoyad} kaydedildi (No: {musteri.MusteriId}).");
                Temizle();
                Listele();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void Temizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtTc.Clear();
            txtEposta.Clear();
            txtAdSoyad.Focus();
        }
    }
}
