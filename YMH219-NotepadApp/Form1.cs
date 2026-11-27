namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotYoneticisi yonetici = new NotYoneticisi();
        private Not? seciliNot;              // null ise yeni not yazılıyor
        private bool listeYenileniyor;       // liste yenilenirken seçim olayını yok saymak için

        private readonly Label lblNotlar;
        private readonly ListBox lstNotlar;
        private readonly Button btnYeni;
        private readonly TextBox txtBaslik;
        private readonly RichTextBox rtbIcerik;
        private readonly Label lblTarih;
        private readonly Button btnKaydet;
        private readonly Button btnSil;
        private readonly Label lblDurum;

        public Form1()
        {
            InitializeComponent();

            Text = "Not Defteri";
            ClientSize = new Size(800, 550);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10);
            KeyPreview = true;

            // Sol taraf: not listesi
            lblNotlar = new Label
            {
                Text = "Notlar (0)",
                AutoSize = true,
                Location = new Point(20, 15),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            lstNotlar = new ListBox { Location = new Point(20, 40), Size = new Size(250, 410) };
            btnYeni = new Button { Text = "+ Yeni Not", Location = new Point(20, 460), Size = new Size(250, 40) };

            // Sağ taraf: düzenleme alanı
            var lblBaslik = new Label { Text = "Başlık:", AutoSize = true, Location = new Point(290, 15) };
            txtBaslik = new TextBox { Location = new Point(290, 40), Width = 490 };

            var lblIcerik = new Label { Text = "İçerik:", AutoSize = true, Location = new Point(290, 75) };
            rtbIcerik = new RichTextBox { Location = new Point(290, 100), Size = new Size(490, 310) };

            lblTarih = new Label { AutoSize = true, Location = new Point(290, 420), ForeColor = Color.DimGray };

            btnKaydet = new Button { Text = "💾 Notu Kaydet", Location = new Point(290, 460), Size = new Size(150, 40) };
            btnSil = new Button { Text = "🗑 Sil", Location = new Point(450, 460), Size = new Size(150, 40) };

            lblDurum = new Label { AutoSize = true, Location = new Point(20, 515) };

            Controls.AddRange(new Control[]
            {
                lblNotlar, lstNotlar, btnYeni, lblBaslik, txtBaslik,
                lblIcerik, rtbIcerik, lblTarih, btnKaydet, btnSil, lblDurum
            });

            lstNotlar.SelectedIndexChanged += (s, e) => NotSecildi();
            btnYeni.Click += (s, e) => YeniNot();
            btnKaydet.Click += (s, e) => NotuKaydet();
            btnSil.Click += (s, e) => NotuSil();

            // Ctrl+S ile de kaydet
            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.S)
                {
                    NotuKaydet();
                    e.SuppressKeyPress = true;   // "ding" sesi çıkmasın
                }
            };

            ListeyiYenile();
            NotuGoster(null);
            Durum("Hoş geldiniz. Yeni bir not yazıp kaydedebilirsiniz.", Color.DimGray);
        }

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
                if (seciliNot == null)
                {
                    seciliNot = yonetici.Ekle(txtBaslik.Text, rtbIcerik.Text);
                    Durum($"\"{seciliNot.Baslik}\" eklendi.", Color.SeaGreen);
                }
                else
                {
                    yonetici.Guncelle(seciliNot, txtBaslik.Text, rtbIcerik.Text);
                    Durum($"\"{seciliNot.Baslik}\" güncellendi.", Color.SeaGreen);
                }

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

                ListeyiYenile();
                NotuGoster(null);
                Durum($"\"{baslik}\" silindi.", Color.Firebrick);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Listeyi baştan doldurur, seçili notu korur
        private void ListeyiYenile()
        {
            listeYenileniyor = true;

            lstNotlar.Items.Clear();
            foreach (var not in yonetici.SiraliListe())
                lstNotlar.Items.Add(not);

            if (seciliNot != null)
                lstNotlar.SelectedItem = seciliNot;

            lblNotlar.Text = $"Notlar ({yonetici.Notlar.Count})";
            listeYenileniyor = false;
        }

        // Seçili notu sağ tarafta gösterir (null ise boş düzenleme alanı)
        private void NotuGoster(Not? not)
        {
            if (not == null)
            {
                txtBaslik.Clear();
                rtbIcerik.Clear();
                lblTarih.Text = "Yeni not";
                btnSil.Enabled = false;
                return;
            }

            txtBaslik.Text = not.Baslik;
            rtbIcerik.Text = not.Icerik;
            lblTarih.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}    •    " +
                            $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            btnSil.Enabled = true;
        }

        // Alttaki durum çubuğuna geri bildirim yazar
        private void Durum(string mesaj, Color renk)
        {
            lblDurum.Text = $"[{DateTime.Now:HH:mm:ss}]  {mesaj}";
            lblDurum.ForeColor = renk;
        }
    }
}