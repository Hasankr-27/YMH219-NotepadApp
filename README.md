[README.md](https://github.com/user-attachments/files/35543968/README.md)
# Not Defteri – C# Windows Forms (Dosya İşlemleri + Serileştirme)

YMH 219 Nesne Tabanlı Programlama dersi ek uygulama ödevi kapsamında geliştirilmiş bir not defteri uygulamasıdır. Notlar JSON biçiminde dosyaya serileştirilerek kalıcı olarak saklanır; uygulama kapatılıp açılsa bile notlar korunur.

**Öğrenci:** Hasan Kara – 250541015

## Ekran Görüntüleri

| Ana ekran | Arama |
|---|---|
| <img width="796" height="594" alt="Ana ekran" src="https://github.com/user-attachments/assets/ef958fd8-a29f-49bc-9cb1-f0b569d990b5" /> | <img width="799" height="601" alt="Arama" src="https://github.com/user-attachments/assets/884045e4-60d0-4cfb-a60e-65ebb21fa303" /> |

## Kullanılan Teknolojiler

- C#
- .NET 8
- Windows Forms (TextBox, RichTextBox, ListBox, Button, MenuStrip)
- `System.Text.Json` – notların JSON'a serileştirilmesi ve geri yüklenmesi
- `System.IO` (`File`, `StreamWriter`) – dosya okuma/yazma ve .txt dışa aktarma
- LINQ – arama ve sıralama

Harici bir NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/Hasankr-27/YMH219-NotepadApp.git
   ```
2. `.sln` / `.slnx` dosyasını Visual Studio 2022 veya üzeriyle açın.
3. `F5` ile çalıştırın.

Notlar şu dosyada saklanır:
```
%APPDATA%\YMH219-NotepadApp\notlar.json
```
Klasöre uygulama içinden **Dosya → Kayıt Klasörünü Aç** menüsüyle ulaşılabilir.

## Kullanım

1. **+ Yeni Not** butonuna basın, başlık ve içerik yazın.
2. **💾 Notu Kaydet** butonuna veya `Ctrl + S` tuşlarına basın. Not listeye eklenir ve dosyaya kaydedilir.
3. Listeden bir not seçerek görüntüleyin, değiştirip tekrar kaydedin.
4. **🗑 Sil** ile seçili notu silin (onay istenir).
5. **📄 TXT'ye Aktar** ile seçili notu düz metin dosyası olarak dışa aktarın.
6. Sol üstteki arama kutusuyla notları başlığa veya içeriğe göre filtreleyin.

## Özellikler

- Not ekleme, listeleme, düzenleme ve silme
- Her not için oluşturma ve son düzenleme tarihi
- Notların JSON dosyasına serileştirilmesi ve uygulama açılışında otomatik geri yüklenmesi
- Her işlemden sonra otomatik kaydetme
- Güvenli kaydetme: önce geçici dosyaya yazılır, sonra asıl dosyayla değiştirilir; yazma yarıda kesilirse mevcut notlar bozulmaz
- Seçili notu başlık ve tarihlerle birlikte `.txt` olarak dışa aktarma
- Başlığa veya içeriğe göre anlık arama (büyük/küçük harf duyarsız)
- Notların son düzenleme tarihine göre sıralanması
- Dosya menüsü: Tümünü Kaydet, Yeniden Yükle, TXT Olarak Aktar, Kayıt Klasörünü Aç, Çıkış
- Durum çubuğunda her işlem için zaman damgalı geri bildirim
- Hata yönetimi:
  - Kayıt dosyası yoksa (ilk açılış) boş liste ile başlanır
  - Kayıt dosyası bozuksa yedeği alınır (`notlar.json.bozuk_...`), kullanıcı uyarılır ve uygulama çalışmaya devam eder
  - Dosya okunamaz veya yazılamazsa uygulama kapanmadan hata mesajı gösterilir
  - Boş başlıkla kaydetme engellenir

## Proje Yapısı

| Sınıf | Görevi |
|---|---|
| `Not` | Tek bir not: kimlik, başlık, içerik, oluşturma ve düzenleme tarihi |
| `NotYoneticisi` | `List<Not>` koleksiyonunu yönetir: ekleme, güncelleme, silme, arama, JSON kaydetme/yükleme, .txt dışa aktarma |
| `Form1` | Arayüz, menü, kullanıcı etkileşimi ve geri bildirim |

Veri ve dosya işlemleri `NotYoneticisi` sınıfında, arayüz işlemleri `Form1`'de tutulmuştur.

## Bilinen Sınırlamalar

- Notlarda kategori veya etiket desteği yoktur.
- İçerik düz metin olarak saklanır; RichTextBox biçimlendirmeleri (kalın, renk vb.) kaydedilmez.
- Kaydedilmeden başka bir not seçilirse düzenleme alanındaki değişiklikler kaybolur.
- Notlar şifrelenmeden saklanır.
