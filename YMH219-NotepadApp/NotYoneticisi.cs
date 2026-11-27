namespace YMH219_NotepadApp
{
    // Not listesini (List<Not>) yöneten sınıf
    public class NotYoneticisi
    {
        private readonly List<Not> notlar = new List<Not>();

        // Dışarıdan sadece okunabilir
        public IReadOnlyList<Not> Notlar => notlar;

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
            not.DuzenlemeTarihi = DateTime.Now;   // oluşturma tarihi değişmez
        }

        public void Sil(Not not)
        {
            if (!notlar.Remove(not))
                throw new InvalidOperationException("Silinecek not bulunamadı.");
        }

        // En son düzenlenen en üstte
        public List<Not> SiraliListe()
        {
            return notlar.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
        }

        private static void BaslikKontrol(string baslik)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Not başlığı boş olamaz.");
        }
    }
}