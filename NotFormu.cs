using System.Globalization;
using System.Text.Json;

namespace NotDefteri;

internal sealed class NotFormu : Form
{
    private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    private readonly NotDeposu depo;
    private readonly TextBox arama = new() { Dock = DockStyle.Fill, PlaceholderText = "Başlık, içerik veya kategori ara", AccessibleName = "Not ara" };
    private readonly ListBox liste = new() { Dock = DockStyle.Fill, IntegralHeight = false, AccessibleName = "Not listesi" };
    private readonly TextBox baslik = new() { Dock = DockStyle.Fill, AccessibleName = "Başlık" };
    private readonly TextBox kategori = new() { Dock = DockStyle.Fill, AccessibleName = "Kategori" };
    private readonly RichTextBox icerik = new() { Dock = DockStyle.Fill, DetectUrls = false, AccessibleName = "İçerik" };
    private readonly Label tarihler = new() { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(65, 82, 107) };
    private readonly ToolStripStatusLabel durum = new() { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly ToolStripStatusLabel sayac = new();
    private readonly Button sil = Dugme("Sil");
    private readonly Button aktar = Dugme("TXT aktar");

    private List<Not> notlar = [];
    private Not? etkinNot;
    private bool listeYenileniyor;
    private bool yazmaHazir;

    public NotFormu(NotDeposu depo)
    {
        this.depo = depo;
        Text = "Not Defteri";
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(243, 246, 251);
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 620);
        MinimumSize = new Size(760, 460);
        AutoScaleMode = AutoScaleMode.Font;

        ArayuzuKur();
        arama.TextChanged += (_, _) => ListeyiYenile();
        liste.SelectedIndexChanged += (_, _) => SecimDegisti();
        sil.Click += (_, _) => NotSil();
        aktar.Click += (_, _) => MetinAktar();
        FormClosing += (_, e) => e.Cancel = !TaslagiCoz();
        Shown += (_, _) => Yukle(ilkAcilis: true);
    }

    private static Button Dugme(string metin) => new()
    {
        Text = metin, AutoSize = true, Height = 34, FlatStyle = FlatStyle.System
    };

    private void ArayuzuKur()
    {
        var menu = new MenuStrip();
        var dosya = new ToolStripMenuItem("&Dosya");
        dosya.DropDownItems.Add(new ToolStripMenuItem("&Yeni not", null, (_, _) => YeniNot(), Keys.Control | Keys.N));
        dosya.DropDownItems.Add(new ToolStripMenuItem("&Kaydet", null, (_, _) => Kaydet(), Keys.Control | Keys.S));
        dosya.DropDownItems.Add(new ToolStripMenuItem("&Diskten yükle", null, (_, _) => Yukle(), Keys.Control | Keys.O));
        dosya.DropDownItems.Add(new ToolStripMenuItem("&TXT olarak dışa aktar", null, (_, _) => MetinAktar()));
        menu.Items.Add(dosya);
        MainMenuStrip = menu;

        var alt = new StatusStrip();
        alt.Items.AddRange([durum, sayac]);

        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2 };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 275));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var sol = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 14, 0), RowCount = 3 };
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 37));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var yeni = Dugme("+ Yeni not");
        yeni.Dock = DockStyle.Fill;
        yeni.Click += (_, _) => YeniNot();
        sol.Controls.Add(yeni, 0, 0);
        sol.Controls.Add(arama, 0, 1);
        sol.Controls.Add(liste, 0, 2);

        var sag = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 8 };
        foreach (int yukseklik in new[] { 25, 35, 25, 35, 25 })
            sag.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        sag.Controls.Add(new Label { Text = "Başlık", AutoSize = true }, 0, 0);
        sag.Controls.Add(baslik, 0, 1);
        sag.Controls.Add(new Label { Text = "Kategori (isteğe bağlı)", AutoSize = true }, 0, 2);
        sag.Controls.Add(kategori, 0, 3);
        sag.Controls.Add(new Label { Text = "İçerik", AutoSize = true }, 0, 4);
        sag.Controls.Add(icerik, 0, 5);
        sag.Controls.Add(tarihler, 0, 6);

        var komutlar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var kaydet = Dugme("Kaydet");
        kaydet.Click += (_, _) => Kaydet();
        komutlar.Controls.AddRange([kaydet, aktar, sil]);
        sag.Controls.Add(komutlar, 0, 7);

        govde.Controls.Add(sol, 0, 0);
        govde.Controls.Add(sag, 1, 0);
        Controls.Add(govde);
        Controls.Add(alt);
        Controls.Add(menu);
    }

    private bool TaslakVar => baslik.Text != (etkinNot?.Baslik ?? "")
        || kategori.Text != (etkinNot?.Kategori ?? "")
        || icerik.Text != (etkinNot?.Icerik ?? "");

    private bool TaslagiCoz()
    {
        if (!TaslakVar)
            return true;

        var karar = MessageBox.Show(this, "Düzenlemeler kaydedilsin mi?", Text,
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        return karar == DialogResult.No || (karar == DialogResult.Yes && Kaydet());
    }

    private void YeniNot()
    {
        if (!TaslagiCoz())
            return;
        EditoruAc(null);
        ListeyiYenile();
        baslik.Focus();
        durum.Text = "Yeni not oluşturuluyor.";
    }

    private void EditoruAc(Not? not)
    {
        etkinNot = not;
        baslik.Text = not?.Baslik ?? "";
        kategori.Text = not?.Kategori ?? "";
        icerik.Text = not?.Icerik ?? "";
        sil.Enabled = aktar.Enabled = not is not null;
        tarihler.Text = not is null ? "" :
            $"Oluşturma  {not.Olusturma.ToLocalTime():dd.MM.yyyy HH:mm}     Son düzenleme  {not.Duzenleme.ToLocalTime():dd.MM.yyyy HH:mm}";
    }

    private void ListeyiYenile()
    {
        var sorgu = arama.Text.Trim();
        bool Eslesir(string metin) => Turkce.IndexOf(metin, sorgu, CompareOptions.IgnoreCase) >= 0;
        var gorunenler = notlar
            .Where(not => Eslesir(not.Baslik) || Eslesir(not.Icerik) || Eslesir(not.Kategori))
            .OrderByDescending(not => not.Duzenleme)
            .Select(not => new ListeSatiri(not))
            .ToArray();

        listeYenileniyor = true;
        liste.BeginUpdate();
        try
        {
            liste.Items.Clear();
            liste.Items.AddRange(gorunenler);
            liste.SelectedIndex = Array.FindIndex(gorunenler, satir => satir.Not.Id == etkinNot?.Id);
        }
        finally
        {
            liste.EndUpdate();
            listeYenileniyor = false;
        }
        sayac.Text = $"{gorunenler.Length} / {notlar.Count} not";
    }

    private void SecimDegisti()
    {
        if (listeYenileniyor || liste.SelectedItem is not ListeSatiri satir || satir.Not.Id == etkinNot?.Id)
            return;

        if (TaslagiCoz())
            EditoruAc(satir.Not);

        ListeyiYenile();
    }

    private bool Kaydet()
    {
        var temizBaslik = baslik.Text.Trim();
        if (temizBaslik.Length == 0)
        {
            MessageBox.Show(this, "Not başlığı boş bırakılamaz.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            baslik.Focus();
            return false;
        }
        if (etkinNot is not null && !TaslakVar)
            return true;

        var simdi = DateTimeOffset.UtcNow;
        var olusturma = etkinNot?.Olusturma ?? simdi;
        var not = new Not(etkinNot?.Id ?? Guid.NewGuid(), temizBaslik, icerik.Text, kategori.Text.Trim(),
            olusturma, simdi < olusturma ? olusturma : simdi);
        var yeniListe = notlar.Where(kayit => kayit.Id != not.Id).Append(not).ToList();
        if (!ListeyiKaydet(yeniListe))
            return false;

        EditoruAc(not);
        ListeyiYenile();
        durum.Text = "Not kaydedildi.";
        return true;
    }

    private void NotSil()
    {
        var silinecek = etkinNot;
        if (silinecek is null || MessageBox.Show(this,
            $"“{silinecek.Baslik}” silinsin mi? Bu notun taslağı da silinir.", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        if (!ListeyiKaydet(notlar.Where(not => not.Id != silinecek.Id).ToList()))
            return;

        EditoruAc(null);
        ListeyiYenile();
        durum.Text = "Not silindi.";
    }

    private bool ListeyiKaydet(List<Not> yeniListe)
    {
        if (!yazmaHazir)
        {
            MessageBox.Show(this, "Not dosyası okunamadığı için kaydetme durduruldu. Dosyayı düzeltip yeniden yükleyin.", Text);
            return false;
        }

        return DosyaIslemi("Kaydedilemedi", () =>
        {
            depo.Kaydet(yeniListe);
            notlar = yeniListe;
        });
    }

    private void Yukle(bool ilkAcilis = false)
    {
        if (!ilkAcilis && !TaslagiCoz())
            return;
        if (!DosyaIslemi("Notlar yüklenemedi", () => notlar = depo.Yukle(ilkAcilis)))
        {
            yazmaHazir = false;
            return;
        }

        yazmaHazir = true;
        EditoruAc(notlar.OrderByDescending(not => not.Duzenleme).FirstOrDefault());
        ListeyiYenile();
        durum.Text = notlar.Count == 0 ? "Henüz kayıtlı not yok." : "Notlar diskten yüklendi.";
    }

    private void MetinAktar()
    {
        if (etkinNot is null)
        {
            MessageBox.Show(this, "Dışa aktarmak için önce bir not kaydedin veya seçin.", Text);
            return;
        }

        var not = etkinNot with { Baslik = baslik.Text, Icerik = icerik.Text };
        var gecersiz = Path.GetInvalidFileNameChars();
        var dosyaAdi = string.Concat(not.Baslik.Select(harf => gecersiz.Contains(harf) ? '_' : harf)).Trim();
        if (dosyaAdi.Length > 100)
            dosyaAdi = dosyaAdi[..100];

        using var pencere = new SaveFileDialog
        {
            Title = "Notu düz metin olarak dışa aktar",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            FileName = (dosyaAdi.Length == 0 ? "Not" : dosyaAdi) + ".txt"
        };

        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;
        if (!string.Equals(Path.GetExtension(pencere.FileName), ".txt", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "Dışa aktarma dosyası .txt uzantılı olmalıdır.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (DosyaIslemi("Dışa aktarılamadı", () => NotDeposu.MetinAktar(not, pencere.FileName)))
            durum.Text = "TXT dosyası oluşturuldu.";
    }

    private bool DosyaIslemi(string mesaj, Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            durum.Text = mesaj;
            MessageBox.Show(this, $"{mesaj}.\n{hata.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private sealed record ListeSatiri(Not Not)
    {
        public override string ToString() => string.IsNullOrWhiteSpace(Not.Kategori)
            ? Not.Baslik
            : $"{Not.Baslik} · {Not.Kategori}";
    }
}
