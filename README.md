# YMH219-NotepadApp · Not Defteri

Windows üzerinde çalışan Türkçe bir not defteri. Notlar JSON dosyasında saklanır ve uygulama tekrar açıldığında otomatik yüklenir. YMH 219 kapsamında dosya işlemlerini, nesne serileştirmeyi ve Windows Forms olaylarını örnekler.

**Öğrenci** — Efecan Önal · 250541093

## Teknolojiler

- C# ve .NET 8, Windows Forms
- `System.IO` ile JSON ve TXT dosyası işlemleri
- `System.Text.Json` ile serileştirme
- Ek NuGet paketi gerekmez.

## Kurulum ve çalıştırma

1. Windows'ta .NET 8 SDK'yı ve Visual Studio 2022 17.8 veya daha yeni bir sürümü kurun. Visual Studio Installer'da **.NET masaüstü geliştirme** iş yükünü seçin.
2. Depoyu klonlayın veya ZIP dosyasını çıkarın.
3. `YMH219-NotepadApp.sln` dosyasını açın ve **F5** ile çalıştırın.

Windows terminalinden, proje klasöründe `dotnet run --project YMH219-NotepadApp.csproj` komutunu da kullanabilirsiniz.

## Temel özellikler

- **Yeni not** ile başlık, içerik ve isteğe bağlı kategori girin. **Kaydet** veya **Ctrl+S** ile değişikliği diske yazın.
- Bir notu listeden seçerek açın, düzenleyin veya onay vererek silin. Silme işlemi de hemen diske kaydedilir.
- Aramayı başlığa, içeriğe veya kategoriye göre yapın. Liste en son düzenlenen notu üstte gösterir.
- Her notun oluşturma ve son düzenleme zamanını editörün altında görün.
- **TXT aktar** ile seçili notun editördeki başlığını ve içeriğini UTF-8 metin dosyası olarak dışa aktarın.
- **Dosya → Diskten yükle** veya **Ctrl+O** ile JSON dosyasını tekrar okuyun. **Ctrl+N** ile yeni not açın.

## Ekran görüntüleri

Örnek notun listede seçili olduğu düzenleme ekranı

![Not düzenleme ekranı](docs/not-duzenleme.png)

“proje” araması ile filtrelenen liste

![Filtrelenmiş not listesi](docs/not-arama.png)

## Kodun yapısı

- `Not.cs` her notun kimliğini, başlığını, içeriğini, kategorisini ve zaman bilgilerini tanımlar.
- `NotDeposu.cs` bir `List<Not>` koleksiyonunu JSON olarak okur ve yazar. Yeni dosyayı önce aynı klasördeki geçici bir dosyaya yazar, ardından hedef dosyanın yerine geçirir. TXT aktarımı da bu sınıftadır.
- `NotFormu.cs` form olaylarını, filtrelemeyi ve kaydedilmemiş düzenlemeler için kullanıcı onayını yönetir. Bellekteki kayıt listesini, disk yazma işlemi başarılı olduğunda günceller.

## Bilinen sınırlamalar ve geliştirme notları

- Not dosyası `%LOCALAPPDATA%\YMH219-NotepadApp\notlar.json` yolundadır. Veriler kullanıcıya özeldir ve cihazlar arasında eşitlenmez.
- İlk açılışta dosya yoksa boş liste açılır. Var olan dosya bozuksa yükleme hatası gösterilir ve yazma durdurulur. Geçerli bir kopya yerleştirdikten sonra **Diskten yükle** komutunu kullanın.
- İçerik düz metin olarak saklanır. Düzenleme taslağını diske geçirmek için **Kaydet** kullanılır. Kayıtlı bir notu silme işlemi kalıcıdır.
