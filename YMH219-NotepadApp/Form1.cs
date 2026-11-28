using System.Diagnostics;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotYoneticisi yonetici = new NotYoneticisi();
        private Not? seciliNot;
        private bool listeYenileniyor;

        private readonly TextBox txtAra;
        private readonly Label lblNotlar;
        private readonly ListBox lstNotlar;
        private readonly Button btnYeni;
        private readonly TextBox txtBaslik;
        private readonly RichTextBox rtbIcerik;
        private readonly Label lblTarih;
        private readonly Button btnKaydet;
        private readonly Button btnSil;
        private readonly Button btnTxt;
        private readonly Label lblDurum;

        public Form1()
        {
            InitializeComponent();

            Text = "Not Defteri";
            ClientSize = new Size(800, 565);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10);
            KeyPreview = true;

            // ----- Menü -----
            var menu = new MenuStrip();
            var mnuDosya = new ToolStripMenuItem("Dosya");
            mnuDosya.DropDownItems.Add("Tümünü Kaydet", null, (s, e) => TumunuKaydet(true));
            mnuDosya.DropDownItems.Add("Yeniden Yükle", null, (s, e) => NotlariYukle());
            mnuDosya.DropDownItems.Add("Seçili Notu TXT Olarak Aktar...", null, (s, e) => TxtAktar());
            mnuDosya.DropDownItems.Add(new ToolStripSeparator());
            mnuDosya.DropDownItems.Add("Kayıt Klasörünü Aç", null, (s, e) => KayitKlasorunuAc());
            mnuDosya.DropDownItems.Add(new ToolStripSeparator());
            mnuDosya.DropDownItems.Add("Çıkış", null, (s, e) => Close());
            menu.Items.Add(mnuDosya);
            MainMenuStrip = menu;

            // ----- Sol taraf: arama + liste -----
            txtAra = new TextBox
            {
                Location = new Point(20, 40),
                Width = 250,
                PlaceholderText = "🔍 Ara (başlık veya içerik)"
            };
            lblNotlar = new Label
            {
                Text = "Notlar (0)",
                AutoSize = true,
                Location = new Point(20, 75),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            lstNotlar = new ListBox { Location = new Point(20, 100), Size = new Size(250, 370) };
            btnYeni = new Button { Text = "+ Yeni Not", Location = new Point(20, 480), Size = new Size(250, 40) };

            // ----- Sağ taraf: düzenleme -----
            var lblBaslik = new Label { Text = "Başlık:", AutoSize = true, Location = new Point(290, 40) };
            txtBaslik = new TextBox { Location = new Point(345, 37), Width = 435 };

            var lblIcerik = new Label { Text = "İçerik:", AutoSize = true, Location = new Point(290, 75) };
            rtbIcerik = new RichTextBox { Location = new Point(290, 100), Size = new Size(490, 325) };

            lblTarih = new Label { AutoSize = true, Location = new Point(290, 440), ForeColor = Color.DimGray };

            btnKaydet = new Button { Text = "💾 Notu Kaydet", Location = new Point(290, 480), Size = new Size(155, 40) };
            btnSil = new Button { Text = "🗑 Sil", Location = new Point(455, 480), Size = new Size(155, 40) };
            btnTxt = new Button { Text = "📄 TXT'ye Aktar", Location = new Point(620, 480), Size = new Size(160, 40) };

            lblDurum = new Label { AutoSize = true, Location = new Point(20, 535) };

            Controls.AddRange(new Control[]
            {
                menu, txtAra, lblNotlar, lstNotlar, btnYeni, lblBaslik, txtBaslik,
                lblIcerik, rtbIcerik, lblTarih, btnKaydet, btnSil, btnTxt, lblDurum
            });

            // ----- Olaylar -----
            txtAra.TextChanged += (s, e) => ListeyiYenile();
            lstNotlar.SelectedIndexChanged += (s, e) => NotSecildi();
            btnYeni.Click += (s, e) => YeniNot();
            btnKaydet.Click += (s, e) => NotuKaydet();
            btnSil.Click += (s, e) => NotuSil();
            btnTxt.Click += (s, e) => TxtAktar();

            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.S)
                {
                    NotuKaydet();
                    e.SuppressKeyPress = true;
                }
            };

            NotlariYukle();   // açılışta otomatik yükle
        }

        // ================= Dosya işlemleri =================

        private void NotlariYukle()
        {
            try
            {
                bool dosyaVardi = yonetici.Yukle();
                Durum(dosyaVardi
                        ? $"{yonetici.Notlar.Count} not yüklendi."
                        : "Henüz kayıtlı not yok. İlk notunuzu yazabilirsiniz.",
                      Color.DimGray);
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(ex.Message, "Dosya Bozuk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Durum("Bozuk dosya yedeklendi, boş liste ile devam ediliyor.", Color.DarkOrange);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar yüklenemedi:\n" + ex.Message, "Yükleme Hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Durum("Notlar yüklenemedi.", Color.Firebrick);
            }

            seciliNot = null;
            ListeyiYenile();
            NotuGoster(null);
        }

        // Her işlemden sonra otomatik çağrılır; başarılıysa true döner
        private bool TumunuKaydet(bool mesajGoster = false)
        {
            try
            {
                yonetici.Kaydet();
                if (mesajGoster)
                    Durum($"Tüm notlar kaydedildi ({yonetici.Notlar.Count} not).", Color.SeaGreen);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar dosyaya kaydedilemedi:\n" + ex.Message, "Kaydetme Hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Durum("Dosyaya kaydedilemedi!", Color.Firebrick);
                return false;
            }
        }

        private void TxtAktar()
        {
            if (seciliNot == null)
            {
                Durum("Dışa aktarmak için listeden bir not seçin.", Color.DarkOrange);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Notu TXT Olarak Aktar",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = GecerliDosyaAdi(seciliNot.Baslik) + ".txt"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                yonetici.TxtDisaAktar(seciliNot, dialog.FileName);
                Durum($"\"{seciliNot.Baslik}\" dışa aktarıldı: {dialog.FileName}", Color.SeaGreen);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Bu klasöre yazma izniniz yok. Başka bir konum seçin.", "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KayitKlasorunuAc()
        {
            string klasor = Path.GetDirectoryName(yonetici.DosyaYolu)!;
            Directory.CreateDirectory(klasor);
            Process.Start("explorer.exe", $"\"{klasor}\"");
        }

        // Başlıkta dosya adında kullanılamayan karakter varsa _ yapar
        private static string GecerliDosyaAdi(string ad)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            return ad;
        }

        // ================= Not işlemleri =================

        private void NotSecildi()
        {
            if (listeYenileniyor) return;

            seciliNot = lstNotlar.SelectedItem as Not;
            NotuGoster(seciliNot);
        }

        private void YeniNot()
        {
            seciliNot = null;
            lstNotlar.ClearSelected();
            NotuGoster(null);
            txtBaslik.Focus();
            Durum("Yeni not yazılıyor...", Color.DimGray);
        }

        private void NotuKaydet()
        {
            try
            {
                string islem;
                if (seciliNot == null)
                {
                    seciliNot = yonetici.Ekle(txtBaslik.Text, rtbIcerik.Text);
                    islem = "eklendi";
                }
                else
                {
                    yonetici.Guncelle(seciliNot, txtBaslik.Text, rtbIcerik.Text);
                    islem = "güncellendi";
                }

                if (TumunuKaydet())
                    Durum($"\"{seciliNot.Baslik}\" {islem} ve dosyaya kaydedildi.", Color.SeaGreen);

                ListeyiYenile();
                NotuGoster(seciliNot);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NotuSil()
        {
            if (seciliNot == null)
            {
                Durum("Silmek için listeden bir not seçin.", Color.DarkOrange);
                return;
            }

            var cevap = MessageBox.Show($"\"{seciliNot.Baslik}\" notu silinsin mi?", "Silme Onayı",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                string baslik = seciliNot.Baslik;
                yonetici.Sil(seciliNot);
                seciliNot = null;

                if (TumunuKaydet())
                    Durum($"\"{baslik}\" silindi.", Color.Firebrick);

                ListeyiYenile();
                NotuGoster(null);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= Ekran =================

        private void ListeyiYenile()
        {
            listeYenileniyor = true;

            var liste = yonetici.SiraliListe(txtAra.Text);
            lstNotlar.Items.Clear();
            foreach (var not in liste)
                lstNotlar.Items.Add(not);

            if (seciliNot != null && liste.Contains(seciliNot))
                lstNotlar.SelectedItem = seciliNot;

            // Arama yapılıyorsa "Notlar (2/5)" gibi göster
            lblNotlar.Text = string.IsNullOrWhiteSpace(txtAra.Text)
                ? $"Notlar ({yonetici.Notlar.Count})"
                : $"Notlar ({liste.Count}/{yonetici.Notlar.Count})";

            listeYenileniyor = false;
        }

        private void NotuGoster(Not? not)
        {
            bool secili = not != null;
            btnSil.Enabled = secili;
            btnTxt.Enabled = secili;

            if (not == null)
            {
                txtBaslik.Clear();
                rtbIcerik.Clear();
                lblTarih.Text = "Yeni not";
                return;
            }

            txtBaslik.Text = not.Baslik;
            rtbIcerik.Text = not.Icerik;
            lblTarih.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}    •    " +
                            $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }

        private void Durum(string mesaj, Color renk)
        {
            lblDurum.Text = $"[{DateTime.Now:HH:mm:ss}]  {mesaj}";
            lblDurum.ForeColor = renk;
        }
    }
}