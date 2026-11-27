namespace YMH219_NotepadApp
{
    // Tek bir not: başlık, içerik ve tarih bilgileri
    public class Not
    {
        // Set'ler public, çünkü yarın JSON'dan geri yüklerken gerekecek
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        // ListBox'ta böyle görünür
        public override string ToString()
        {
            return $"{Baslik}   ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}