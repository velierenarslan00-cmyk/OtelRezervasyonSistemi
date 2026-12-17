using System.ComponentModel;
using System.Data;
using OtelRezervasyon.Modeller;
using OtelRezervasyon.Veri;

namespace OtelRezervasyon.Formlar
{
    /// <summary>Oda listeleme, ekleme, güncelleme, silme. Dolu/boş/bakımda durumları renkle gösterilir.</summary>
    [DesignerCategory("Code")]
    public class OdaListeForm : Form
    {
        private readonly bool _yonetici;
        private int _seciliOdaId;

        private DataGridView dgvOdalar;
        private TextBox txtOdaNo;
        private ComboBox cmbTur, cmbDurum;
        private NumericUpDown nudKat, nudFiyat, nudKapasite;
        private Button btnEkle, btnGuncelle, btnSil, btnTemizle;
        private Label lblOzet;

        public OdaListeForm(bool yonetici)
        {
            _yonetici = yonetici;
            BilesenleriOlustur();
            Load += (s, e) => Listele();
        }

        // ------------------------------------------------------------ arayüz
        private void BilesenleriOlustur()
        {
            SuspendLayout();
            Text = _yonetici ? "Oda Yönetimi (Yönetici)" : "Oda Listesi (Resepsiyon - salt okunur)";
            ClientSize = new Size(940, 560);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(900, 500);

            dgvOdalar = new DataGridView
            {
                Location = new Point(12, 12),
                Size = new Size(620, 500),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvOdalar.SelectionChanged += (s, e) => SecileniFormaDoldur();
            dgvOdalar.CellFormatting += DgvOdalar_CellFormatting;

            lblOzet = new Label
            {
                Location = new Point(12, 522),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            int x = 650, y = 15;
            var panel = new Panel { Location = new Point(x, 0), Size = new Size(280, 560), Anchor = AnchorStyles.Top | AnchorStyles.Right };

            txtOdaNo = new TextBox { MaxLength = 10 };
            cmbTur = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur.Items.AddRange(new object[]
            {
                new Secenek(OdaTuru.TekKisilik, "Tek Kişilik"),
                new Secenek(OdaTuru.CiftKisilik, "Çift Kişilik"),
                new Secenek(OdaTuru.Suit, "Suit")
            });
            cmbTur.SelectedIndexChanged += (s, e) => KapasiteyiTureGoreAyarla();

            nudKat = new NumericUpDown { Minimum = 0, Maximum = 50, Value = 1 };
            nudFiyat = new NumericUpDown { Minimum = 1, Maximum = 1000000, DecimalPlaces = 2, Increment = 100, Value = 1000, ThousandsSeparator = true };
            nudKapasite = new NumericUpDown { Minimum = 1, Maximum = 6, Value = 1 };

            cmbDurum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDurum.Items.AddRange(new object[]
            {
                new Secenek(OdaDurumu.Bos, "Boş"),
                new Secenek(OdaDurumu.Dolu, "Dolu"),
                new Secenek(OdaDurumu.Bakimda, "Bakımda")
            });

            // Etiket + kontrol çiftlerini alt alta diz
            void Satir(string etiket, Control kontrol)
            {
                panel.Controls.Add(new Label { Text = etiket, Location = new Point(0, y + 3), AutoSize = true });
                kontrol.Location = new Point(95, y);
                kontrol.Width = 170;
                panel.Controls.Add(kontrol);
                y += 36;
            }
            y = 15;
            Satir("Oda No:", txtOdaNo);
            Satir("Tür:", cmbTur);
            Satir("Kat:", nudKat);
            Satir("Taban Fiyat:", nudFiyat);
            Satir("Kapasite:", nudKapasite);
            Satir("Durum:", cmbDurum);

            btnEkle = new Button { Text = "Ekle", Location = new Point(0, y + 10), Size = new Size(130, 36) };
            btnGuncelle = new Button { Text = "Güncelle", Location = new Point(135, y + 10), Size = new Size(130, 36) };
            btnSil = new Button { Text = "Sil", Location = new Point(0, y + 52), Size = new Size(130, 36) };
            btnTemizle = new Button { Text = "Temizle", Location = new Point(135, y + 52), Size = new Size(130, 36) };
            btnEkle.Click += (s, e) => Ekle();
            btnGuncelle.Click += (s, e) => Guncelle();
            btnSil.Click += (s, e) => Sil();
            btnTemizle.Click += (s, e) => Temizle();
            panel.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });

            var lblRenk = new Label
            {
                Text = "Renkler:  yeşil = boş,  kırmızı = dolu,  sarı = bakımda",
                Location = new Point(0, y + 105),
                Size = new Size(270, 40),
                ForeColor = Color.DimGray
            };
            panel.Controls.Add(lblRenk);

            // Resepsiyon rolü odaları sadece görüntüler
            if (!_yonetici)
            {
                foreach (Control c in new Control[] { btnEkle, btnGuncelle, btnSil })
                    c.Enabled = false;
            }

            Controls.AddRange(new Control[] { dgvOdalar, lblOzet, panel });

            // Yüksek DPI (%125, %150) ekranlarda form ve kontroller orantılı büyüsün
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ResumeLayout(false);
            PerformLayout();
            Temizle();
        }

        // ------------------------------------------------------------ listeleme
        private void Listele()
        {
            try
            {
                DataTable tablo = OdaVeri.Listele();
                dgvOdalar.DataSource = tablo;

                dgvOdalar.Columns["OdaId"].Visible = false;
                dgvOdalar.Columns["OdaNo"].HeaderText = "Oda No";
                dgvOdalar.Columns["Tur"].HeaderText = "Tür";
                dgvOdalar.Columns["TabanFiyat"].HeaderText = "Taban Fiyat (₺)";
                dgvOdalar.Columns["TabanFiyat"].DefaultCellStyle.Format = "N2";

                int dolu = tablo.Select($"Durum = '{OdaDurumu.Dolu}'").Length;
                int bakim = tablo.Select($"Durum = '{OdaDurumu.Bakimda}'").Length;
                lblOzet.Text = $"Toplam: {tablo.Rows.Count} oda   |   Boş: {tablo.Rows.Count - dolu - bakim}   Dolu: {dolu}   Bakımda: {bakim}";
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        /// <summary>Durum ve tür kodlarını Türkçe gösterir, satırı duruma göre renklendirir.</summary>
        private void DgvOdalar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string kolon = dgvOdalar.Columns[e.ColumnIndex].Name;
            DataGridViewRow satir = dgvOdalar.Rows[e.RowIndex];
            string durum = satir.Cells["Durum"].Value?.ToString();

            satir.DefaultCellStyle.BackColor = durum switch
            {
                OdaDurumu.Dolu => Color.MistyRose,
                OdaDurumu.Bakimda => Color.LightYellow,
                _ => Color.Honeydew
            };

            if (kolon == "Durum")
            {
                e.Value = durum switch { OdaDurumu.Dolu => "Dolu", OdaDurumu.Bakimda => "Bakımda", _ => "Boş" };
                e.FormattingApplied = true;
            }
            else if (kolon == "Tur")
            {
                e.Value = e.Value?.ToString() switch
                {
                    OdaTuru.TekKisilik => "Tek Kişilik",
                    OdaTuru.CiftKisilik => "Çift Kişilik",
                    _ => "Suit"
                };
                e.FormattingApplied = true;
            }
        }

        // ------------------------------------------------------------ form <-> nesne
        private void SecileniFormaDoldur()
        {
            if (dgvOdalar.CurrentRow?.DataBoundItem is not DataRowView satir) return;

            _seciliOdaId = Convert.ToInt32(satir["OdaId"]);
            txtOdaNo.Text = satir["OdaNo"].ToString();
            Secenek.Sec(cmbTur, satir["Tur"].ToString());   // kapasite sınırlarını da ayarlar
            nudKat.Value = Convert.ToInt32(satir["Kat"]);
            nudFiyat.Value = Convert.ToDecimal(satir["TabanFiyat"]);
            nudKapasite.Value = Convert.ToInt32(satir["Kapasite"]);
            Secenek.Sec(cmbDurum, satir["Durum"].ToString());
        }

        /// <summary>Tek=1, Çift=2 sabittir; suit için 2-6 arası seçilebilir.</summary>
        private void KapasiteyiTureGoreAyarla()
        {
            string tur = (cmbTur.SelectedItem as Secenek)?.Kod;
            if (tur == OdaTuru.Suit)
            {
                nudKapasite.Enabled = true;
                nudKapasite.Minimum = 2;
                nudKapasite.Maximum = 6;
                if (nudKapasite.Value < 4) nudKapasite.Value = 4;
            }
            else
            {
                int kapasite = tur == OdaTuru.CiftKisilik ? 2 : 1;
                nudKapasite.Minimum = 1;
                nudKapasite.Maximum = 6;
                nudKapasite.Value = kapasite;
                nudKapasite.Enabled = false;
            }
        }

        /// <summary>Formdaki değerlerden doğru Oda alt sınıfını üretir (doğrulama kurucuda yapılır).</summary>
        private Oda FormdanOdaOlustur()
        {
            if (cmbTur.SelectedItem is not Secenek tur)
                throw new ArgumentException("Oda türü seçin.");

            Oda oda = OdaFabrikasi.Olustur(tur.Kod, txtOdaNo.Text, (int)nudKat.Value, nudFiyat.Value, (int)nudKapasite.Value);
            oda.OdaId = _seciliOdaId;
            oda.Durum = (cmbDurum.SelectedItem as Secenek)?.Kod ?? OdaDurumu.Bos;
            return oda;
        }

        // ------------------------------------------------------------ işlemler
        private void Ekle()
        {
            try
            {
                _seciliOdaId = 0;
                Oda oda = FormdanOdaOlustur();
                if (OdaVeri.OdaNoVarMi(oda.OdaNo, 0))
                    throw new InvalidOperationException($"{oda.OdaNo} numaralı oda zaten kayıtlı.");

                OdaVeri.Ekle(oda);
                Mesaj.Bilgi($"{oda} eklendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void Guncelle()
        {
            try
            {
                if (_seciliOdaId == 0) throw new InvalidOperationException("Önce listeden bir oda seçin.");

                Oda oda = FormdanOdaOlustur();
                if (OdaVeri.OdaNoVarMi(oda.OdaNo, oda.OdaId))
                    throw new InvalidOperationException($"{oda.OdaNo} numarası başka bir odada kullanılıyor.");

                OdaVeri.Guncelle(oda);
                Mesaj.Bilgi($"{oda} güncellendi.");
                Listele();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void Sil()
        {
            try
            {
                if (_seciliOdaId == 0) throw new InvalidOperationException("Önce listeden bir oda seçin.");
                if (!Mesaj.Onay($"{txtOdaNo.Text} numaralı oda silinsin mi?")) return;

                OdaVeri.Sil(_seciliOdaId);
                Listele();
                Temizle();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void Temizle()
        {
            _seciliOdaId = 0;
            txtOdaNo.Clear();
            cmbTur.SelectedIndex = 0;
            nudKat.Value = 1;
            nudFiyat.Value = 1000;
            cmbDurum.SelectedIndex = 0;
            dgvOdalar.ClearSelection();
            txtOdaNo.Focus();
        }
    }
}
