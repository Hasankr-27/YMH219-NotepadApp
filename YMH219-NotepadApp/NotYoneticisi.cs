using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    // Not listesini (List<Not>) yöneten, JSON'a kaydeden/yükleyen sınıf
    public class NotYoneticisi
    {
        private readonly List<Not> notlar = new List<Not>();

        // Notlar: C:\Users\...\AppData\Roaming\YMH219-NotepadApp\notlar.json
        public string DosyaYolu { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp", "notlar.json");

        private static readonly JsonSerializerOptions jsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,                                   // okunabilir, girintili JSON
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Türkçe harfler \u015f gibi görünmesin
        };

        public IReadOnlyList<Not> Notlar => notlar;

        // ================= Ekle / Güncelle / Sil =================

        public Not Ekle(string baslik, string icerik)
        {
            BaslikKontrol(baslik);

            var not = new Not
            {
                Baslik = baslik.Trim(),
                Icerik = icerik
            };
            notlar.Add(not);
            return not;
        }

        public void Guncelle(Not not, string baslik, string icerik)
        {
            BaslikKontrol(baslik);

            if (!notlar.Contains(not))
                throw new InvalidOperationException("Güncellenecek not bulunamadı.");

            not.Baslik = baslik.Trim();
            not.Icerik = icerik;
            not.DuzenlemeTarihi = DateTime.Now;
        }

        public void Sil(Not not)
        {
            if (!notlar.Remove(not))
                throw new InvalidOperationException("Silinecek not bulunamadı.");
        }

        // ================= Listeleme / Arama =================

        // Arama metni boşsa tüm notlar, doluysa başlıkta veya içerikte geçenler
        public List<Not> SiraliListe(string? arama = null)
        {
            IEnumerable<Not> sonuc = notlar;

            if (!string.IsNullOrWhiteSpace(arama))
            {
                string aranan = arama.Trim();
                sonuc = sonuc.Where(n =>
                    n.Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    n.Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase));
            }

            return sonuc.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
        }

        // ================= Dosya İşlemleri =================

        // Tüm notları JSON olarak kaydeder (hata olursa IOException fırlatır, Form yakalar)
        public void Kaydet()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);

            string json = JsonSerializer.Serialize(notlar, jsonAyarlari);

            // Önce geçici dosyaya yaz, sonra asıl dosyanın yerine koy.
            // Yazma yarıda kesilirse eski notlar bozulmaz.
            string geciciDosya = DosyaYolu + ".tmp";
            File.WriteAllText(geciciDosya, json, Encoding.UTF8);
            File.Move(geciciDosya, DosyaYolu, overwrite: true);
        }

        // JSON dosyasından notları yükler. Dosya yoksa false döner (ilk açılış).
        public bool Yukle()
        {
            if (!File.Exists(DosyaYolu))
            {
                notlar.Clear();
                return false;
            }

            string json = File.ReadAllText(DosyaYolu, Encoding.UTF8);

            try
            {
                var yuklenenler = JsonSerializer.Deserialize<List<Not>>(json, jsonAyarlari) ?? new List<Not>();

                notlar.Clear();
                notlar.AddRange(yuklenenler.Where(n => n != null && !string.IsNullOrWhiteSpace(n.Baslik)));
                return true;
            }
            catch (JsonException)
            {
                // Bozuk dosyanın yedeğini al ki içindeki veriler tamamen kaybolmasın
                string yedek = DosyaYolu + $".bozuk_{DateTime.Now:yyyyMMdd_HHmmss}";
                File.Copy(DosyaYolu, yedek, overwrite: true);
                notlar.Clear();

                throw new InvalidDataException(
                    "Not dosyası bozuk olduğu için okunamadı.\nDosyanın yedeği alındı:\n" + yedek);
            }
        }

        // Bir notu düz metin (.txt) olarak dışa aktarır
        public void TxtDisaAktar(Not not, string dosyaYolu)
        {
            using var writer = new StreamWriter(dosyaYolu, false, Encoding.UTF8);

            writer.WriteLine(not.Baslik);
            writer.WriteLine(new string('=', Math.Max(not.Baslik.Length, 10)));
            writer.WriteLine($"Oluşturma      : {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
            writer.WriteLine($"Son düzenleme  : {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
            writer.WriteLine();
            writer.WriteLine(not.Icerik);
        }

        private static void BaslikKontrol(string baslik)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Not başlığı boş olamaz.");
        }
    }
}