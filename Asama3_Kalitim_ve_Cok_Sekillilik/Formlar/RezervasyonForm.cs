using System.ComponentModel;
using System.Data;
using OtelRezervasyon.Istisnalar;
using OtelRezervasyon.Modeller;
using OtelRezervasyon.Veri;

namespace OtelRezervasyon.Formlar
{
    /// <summary>
    /// Müsait oda arama, çok şekilli ücret hesabı, rezervasyon, check-in ve check-out.
    /// </summary>
    [DesignerCategory("Code")]
    public class RezervasyonForm : Form
    {
        /// <summary>Müsait oda grid satırı: Oda nesnesi + polimorfik olarak hesaplanmış tutar.</summary>
        public class OdaFiyatSatiri
        {
            public string OdaNo { get; }
            public string Tur { get; }
            public int Kapasite { get; }
            public decimal Gecelik { get; }
            public int Gece { get; }
            public decimal Konaklama { get; }
            public decimal EkHizmet { get; }
            public decimal Kdv { get; }
            public decimal Toplam { get; }

            public OdaFiyatSatiri(Oda oda, Tutar tutar)
            {
                OdaNo = oda.OdaNo;
                Tur = oda.TurAdi;
                Kapasite = oda.Kapasite;
                Gecelik = tutar.GecelikUcret;
                Gece = tutar.GeceSayisi;
                Konaklama = tutar.KonaklamaTutari;
                EkHizmet = tutar.EkHizmetTutari;
                Kdv = tutar.Kdv;
                Toplam = tutar.GenelToplam;
            }
        }

        private List<Oda> _musaitOdalar = new List<Oda>();   // grid satırlarıyla aynı sırada

        private ComboBox cmbMusteri, cmbOdemeTuru;
        private DateTimePicker dtpGiris, dtpCikis;
        private NumericUpDown nudKisi;
        private CheckBox chkKahvalti, chkTransfer;
        private Button btnYeniMusteri, btnAra, btnRezervasyonYap, btnCheckIn, btnCheckOut, btnIptal, btnYenile;
        private DataGridView dgvMusaitOdalar, dgvRezervasyonlar;
        private Label lblTutarDetay;

        public RezervasyonForm()
        {
            BilesenleriOlustur();
            Load += (s, e) =>
            {
                MusterileriYukle(0);
                RezervasyonlariListele();
            };
        }

        // ================================================================ arayüz
        private void BilesenleriOlustur()
        {
            SuspendLayout();
            Text = "Rezervasyon İşlemleri";
            ClientSize = new Size(1180, 740);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);

            // ---- Arama ölçütleri
            var grpArama = new GroupBox { Text = "1) Rezervasyon Bilgileri", Location = new Point(12, 8), Size = new Size(1156, 95) };

            cmbMusteri = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(80, 25), Width = 250 };
            btnYeniMusteri = new Button { Text = "+ Yeni", Location = new Point(335, 24), Size = new Size(65, 28) };
            btnYeniMusteri.Click += (s, e) => YeniMusteri();

            dtpGiris = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(490, 25), Width = 120 };
            dtpCikis = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(700, 25), Width = 120 };
            dtpGiris.MinDate = DateTime.Today;
            dtpGiris.Value = DateTime.Today;
            dtpCikis.Value = DateTime.Today.AddDays(1);

            nudKisi = new NumericUpDown { Minimum = 1, Maximum = 6, Value = 1, Location = new Point(900, 25), Width = 60 };
            chkKahvalti = new CheckBox { Text = "Kahvaltı (150 ₺/kişi/gece)", Location = new Point(80, 60), AutoSize = true };
            chkTransfer = new CheckBox { Text = "Transfer (400 ₺)", Location = new Point(300, 60), AutoSize = true };
            var lblSuitNot = new Label { Text = "Suitte kahvaltı ve transfer dahildir.", Location = new Point(450, 62), AutoSize = true, ForeColor = Color.DimGray };

            btnAra = new Button { Text = "Müsait Oda Ara", Location = new Point(990, 22), Size = new Size(150, 60) };
            btnAra.Click += (s, e) => MusaitOdaAra();

            grpArama.Controls.AddRange(new Control[]
            {
                new Label { Text = "Müşteri:", Location = new Point(12, 28), AutoSize = true }, cmbMusteri, btnYeniMusteri,
                new Label { Text = "Giriş:", Location = new Point(440, 28), AutoSize = true }, dtpGiris,
                new Label { Text = "Çıkış:", Location = new Point(650, 28), AutoSize = true }, dtpCikis,
                new Label { Text = "Kişi:", Location = new Point(860, 28), AutoSize = true }, nudKisi,
                chkKahvalti, chkTransfer, lblSuitNot, btnAra
            });

            // Ölçüt değişince eski sonuçlar geçersiz olur
            dtpGiris.ValueChanged += (s, e) =>
            {
                if (dtpCikis.Value.Date <= dtpGiris.Value.Date) dtpCikis.Value = dtpGiris.Value.Date.AddDays(1);
                SonuclariTemizle();
            };
            dtpCikis.ValueChanged += (s, e) => SonuclariTemizle();
            nudKisi.ValueChanged += (s, e) => SonuclariTemizle();
            chkKahvalti.CheckedChanged += (s, e) => SonuclariTemizle();
            chkTransfer.CheckedChanged += (s, e) => SonuclariTemizle();

            // ---- Müsait odalar + tutar
            var grpOdalar = new GroupBox { Text = "2) Müsait Odalar ve Ücretler", Location = new Point(12, 108), Size = new Size(1156, 290) };
            dgvMusaitOdalar = GridOlustur(new Point(10, 22), new Size(830, 258));
            dgvMusaitOdalar.SelectionChanged += (s, e) => TutarDetayiniGoster();

            lblTutarDetay = new Label
            {
                Location = new Point(855, 22),
                Size = new Size(290, 200),
                Font = new Font("Consolas", 9.5F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(6)
            };
            btnRezervasyonYap = new Button { Text = "Rezervasyon Yap", Location = new Point(855, 230), Size = new Size(290, 50), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnRezervasyonYap.Click += (s, e) => RezervasyonYap();
            grpOdalar.Controls.AddRange(new Control[] { dgvMusaitOdalar, lblTutarDetay, btnRezervasyonYap });

            // ---- Rezervasyon listesi
            var grpListe = new GroupBox
            {
                Text = "3) Rezervasyonlar - Check-in / Check-out",
                Location = new Point(12, 403),
                Size = new Size(1156, 325),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            dgvRezervasyonlar = GridOlustur(new Point(10, 22), new Size(1136, 250));
            dgvRezervasyonlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRezervasyonlar.CellFormatting += DgvRezervasyonlar_CellFormatting;

            btnCheckIn = new Button { Text = "Check-in", Location = new Point(10, 282), Size = new Size(120, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            cmbOdemeTuru = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(245, 288), Width = 130, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            cmbOdemeTuru.Items.AddRange(new object[]
            {
                new Secenek(OdemeTuru.Nakit, "Nakit"),
                new Secenek(OdemeTuru.KrediKarti, "Kredi Kartı"),
                new Secenek(OdemeTuru.Havale, "Havale")
            });
            cmbOdemeTuru.SelectedIndex = 1;
            btnCheckOut = new Button { Text = "Check-out", Location = new Point(380, 282), Size = new Size(120, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnIptal = new Button { Text = "İptal Et", Location = new Point(520, 282), Size = new Size(120, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnYenile = new Button { Text = "Yenile", Location = new Point(1026, 282), Size = new Size(120, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            btnCheckIn.Click += (s, e) => CheckIn();
            btnCheckOut.Click += (s, e) => CheckOut();
            btnIptal.Click += (s, e) => Iptal();
            btnYenile.Click += (s, e) => RezervasyonlariListele();

            grpListe.Controls.AddRange(new Control[]
            {
                dgvRezervasyonlar, btnCheckIn,
                new Label { Text = "Ödeme türü:", Location = new Point(160, 291), AutoSize = true, Anchor = AnchorStyles.Bottom | AnchorStyles.Left },
                cmbOdemeTuru, btnCheckOut, btnIptal, btnYenile
            });

            Controls.AddRange(new Control[] { grpArama, grpOdalar, grpListe });

            // Yüksek DPI (%125, %150) ekranlarda form ve kontroller orantılı büyüsün
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ResumeLayout(false);
            PerformLayout();
            SonuclariTemizle();
        }

        private static DataGridView GridOlustur(Point konum, Size boyut) => new DataGridView
        {
            Location = konum,
            Size = boyut,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToOrderColumns = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        };

        // ================================================================ müşteri
        private void MusterileriYukle(int secilecekMusteriId)
        {
            try
            {
                List<Musteri> musteriler = MusteriVeri.TumMusteriler();
                cmbMusteri.DataSource = musteriler;   // ToString(): "Ad Soyad (telefon)"
                Musteri secilecek = musteriler.FirstOrDefault(m => m.MusteriId == secilecekMusteriId);
                if (secilecek != null) cmbMusteri.SelectedItem = secilecek;
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void YeniMusteri()
        {
            using (var form = new MusteriKayitForm())
            {
                form.ShowDialog(this);
                if (form.KaydedilenMusteri != null)
                    MusterileriYukle(form.KaydedilenMusteri.MusteriId);
            }
        }

        // ================================================================ müsait oda + çok şekilli ücret
        private void MusaitOdaAra()
        {
            try
            {
                DateTime giris = dtpGiris.Value.Date;
                DateTime cikis = dtpCikis.Value.Date;
                int kisi = (int)nudKisi.Value;
                Tutar.GeceSayisiHesapla(giris, cikis);   // tarih aralığını doğrular

                _musaitOdalar = OdaVeri.MusaitOdalar(giris, cikis, kisi);

                // ÇOK ŞEKİLLİLİK: liste Oda tipinde ama her eleman TekKisilikOda, CiftKisilikOda veya Suit.
                // Tutar içindeki GecelikUcretHesapla() / EkHizmetUcreti() çağrıları nesnenin
                // gerçek türündeki override metodu çalıştırır; burada tür kontrolü (if/switch) yoktur.
                var satirlar = new List<OdaFiyatSatiri>();
                foreach (Oda oda in _musaitOdalar)
                {
                    var tutar = new Tutar(oda, giris, cikis, kisi, chkKahvalti.Checked, chkTransfer.Checked);
                    satirlar.Add(new OdaFiyatSatiri(oda, tutar));
                }

                dgvMusaitOdalar.DataSource = satirlar;
                foreach (string kolon in new[] { "Gecelik", "Konaklama", "EkHizmet", "Kdv", "Toplam" })
                    dgvMusaitOdalar.Columns[kolon].DefaultCellStyle.Format = "N2";
                dgvMusaitOdalar.Columns["OdaNo"].HeaderText = "Oda No";
                dgvMusaitOdalar.Columns["Tur"].HeaderText = "Tür";
                dgvMusaitOdalar.Columns["EkHizmet"].HeaderText = "Ek Hizmet";
                dgvMusaitOdalar.Columns["Kdv"].HeaderText = "KDV";
                dgvMusaitOdalar.Columns["Toplam"].DefaultCellStyle.Font = new Font(dgvMusaitOdalar.Font, FontStyle.Bold);

                if (satirlar.Count == 0)
                    Mesaj.Uyari("Bu tarihlerde ve kişi sayısında müsait oda bulunamadı.");

                TutarDetayiniGoster();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private Oda SeciliOda()
        {
            DataGridViewRow satir = dgvMusaitOdalar.CurrentRow;
            if (satir == null || satir.Index < 0 || satir.Index >= _musaitOdalar.Count) return null;
            return _musaitOdalar[satir.Index];
        }

        private void TutarDetayiniGoster()
        {
            Oda oda = SeciliOda();
            if (oda == null)
            {
                lblTutarDetay.Text = "Müsait oda arayıp listeden\nbir oda seçin.";
                btnRezervasyonYap.Enabled = false;
                return;
            }

            try
            {
                var tutar = new Tutar(oda, dtpGiris.Value, dtpCikis.Value, (int)nudKisi.Value,
                                      chkKahvalti.Checked, chkTransfer.Checked);
                lblTutarDetay.Text = $"Oda {oda.OdaNo} - {oda.TurAdi}\n\n" + tutar.Ozet();
                btnRezervasyonYap.Enabled = true;
            }
            catch (Exception ex)
            {
                lblTutarDetay.Text = ex.Message;
                btnRezervasyonYap.Enabled = false;
            }
        }

        private void SonuclariTemizle()
        {
            _musaitOdalar = new List<Oda>();
            dgvMusaitOdalar.DataSource = null;
            TutarDetayiniGoster();
        }

        // ================================================================ rezervasyon
        private void RezervasyonYap()
        {
            Oda oda = SeciliOda();
            try
            {
                if (cmbMusteri.SelectedItem is not Musteri musteri)
                    throw new InvalidOperationException("Önce bir müşteri seçin veya yeni müşteri kaydedin.");
                if (oda == null)
                    throw new InvalidOperationException("Önce müsait oda arayıp bir oda seçin.");

                // Aramadan sonra başka bir rezervasyon girilmiş olabilir: güncel kayıtları oku
                List<Rezervasyon> mevcut = RezervasyonVeri.OdaninAktifRezervasyonlari(oda.OdaId);

                // Kurucu tarih, kapasite ve çakışma kontrolü yapar; gerekirse OdaDoluException fırlatır
                var rezervasyon = new Rezervasyon(musteri, oda, dtpGiris.Value, dtpCikis.Value, (int)nudKisi.Value,
                                                  chkKahvalti.Checked, chkTransfer.Checked, mevcut);

                RezervasyonVeri.Ekle(rezervasyon);

                Mesaj.Bilgi($"Rezervasyon oluşturuldu (No: {rezervasyon.RezervasyonId}).\n\n" +
                            $"{musteri.AdSoyad} - Oda {oda.OdaNo}\n" +
                            $"{rezervasyon.GirisTarihi:dd.MM.yyyy} - {rezervasyon.CikisTarihi:dd.MM.yyyy}\n" +
                            $"Toplam: {rezervasyon.ToplamTutar:N2} ₺");

                MusaitOdaAra();
                RezervasyonlariListele();
            }
            catch (OdaDoluException ex)
            {
                Mesaj.Hata(ex);
                MusaitOdaAra();   // listeyi güncelle, dolu oda listeden düşsün
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        // ================================================================ liste, check-in, check-out
        private void RezervasyonlariListele()
        {
            try
            {
                dgvRezervasyonlar.DataSource = RezervasyonVeri.Listele();
                var k = dgvRezervasyonlar.Columns;
                k["RezervasyonId"].HeaderText = "No";
                k["RezervasyonId"].FillWeight = 35;
                k["Musteri"].HeaderText = "Müşteri";
                k["OdaNo"].HeaderText = "Oda";
                k["OdaNo"].FillWeight = 45;
                k["Tur"].HeaderText = "Tür";
                k["GirisTarihi"].HeaderText = "Giriş";
                k["CikisTarihi"].HeaderText = "Çıkış";
                k["KisiSayisi"].HeaderText = "Kişi";
                k["KisiSayisi"].FillWeight = 35;
                k["ToplamTutar"].HeaderText = "Toplam";
                k["EkHizmetler"].HeaderText = "Ek Hizmetler";
                k["EkHizmetler"].FillWeight = 160;
                foreach (string kolon in new[] { "ToplamTutar", "Odenen", "Kalan" })
                    k[kolon].DefaultCellStyle.Format = "N2";
                k["GirisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                k["CikisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void DgvRezervasyonlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow satir = dgvRezervasyonlar.Rows[e.RowIndex];
            satir.DefaultCellStyle.BackColor = satir.Cells["Durum"].Value?.ToString() switch
            {
                RezervasyonDurumu.CheckIn => Color.MistyRose,     // odada konaklıyor
                RezervasyonDurumu.Aktif => Color.AliceBlue,       // gelecek rezervasyon
                _ => Color.Gainsboro                              // tamamlandı / iptal
            };
        }

        private int? SeciliRezervasyonId()
        {
            if (dgvRezervasyonlar.CurrentRow?.DataBoundItem is DataRowView satir)
                return Convert.ToInt32(satir["RezervasyonId"]);
            Mesaj.Uyari("Listeden bir rezervasyon seçin.");
            return null;
        }

        private void CheckIn()
        {
            int? id = SeciliRezervasyonId();
            if (id == null) return;
            try
            {
                RezervasyonVeri.CheckIn(id.Value);
                Mesaj.Bilgi("Check-in yapıldı. Oda durumu: Dolu.");
                RezervasyonlariListele();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        /// <summary>Check-in yapılmamış (Aktif) rezervasyonu iptal eder; gelmeyen misafir kayıtları da böyle kapatılır.</summary>
        private void Iptal()
        {
            int? id = SeciliRezervasyonId();
            if (id == null) return;
            if (!Mesaj.Onay($"{id} numaralı rezervasyon iptal edilsin mi?\nAlınmış kapora varsa iadesi ayrıca yapılmalıdır.")) return;

            try
            {
                RezervasyonVeri.Iptal(id.Value);
                Mesaj.Bilgi("Rezervasyon iptal edildi.");
                RezervasyonlariListele();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void CheckOut()
        {
            int? id = SeciliRezervasyonId();
            if (id == null) return;

            var satir = (DataRowView)dgvRezervasyonlar.CurrentRow.DataBoundItem;
            decimal kalan = Convert.ToDecimal(satir["Kalan"]);
            var odemeTuru = (Secenek)cmbOdemeTuru.SelectedItem;

            string soru = kalan > 0
                ? $"Kalan {kalan:N2} ₺ {odemeTuru.Ad} ile tahsil edilip check-out yapılsın mı?"
                : "Ödeme tamamlanmış. Check-out yapılsın mı?";
            if (!Mesaj.Onay(soru)) return;

            try
            {
                decimal tahsilat = RezervasyonVeri.CheckOut(id.Value, odemeTuru.Kod);
                Mesaj.Bilgi($"Check-out yapıldı. Tahsil edilen: {tahsilat:N2} ₺. Oda durumu: Boş.");
                RezervasyonlariListele();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }
    }
}
