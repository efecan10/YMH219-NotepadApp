using System.Text.Json;

namespace NotDefteri;

internal sealed class NotDeposu(string dosyaYolu)
{
    private static readonly JsonSerializerOptions JsonAyarlari = new() { WriteIndented = true };

    public List<Not> Yukle(bool eksikDosyaBosListe = false)
    {
        try
        {
            using var dosya = File.OpenRead(dosyaYolu);
            var notlar = JsonSerializer.Deserialize<List<Not>>(dosya, JsonAyarlari);
            var kimlikler = new HashSet<Guid>();
            if (notlar is null || notlar.Any(not => not is null
                || not.Id == Guid.Empty || !kimlikler.Add(not.Id)
                || string.IsNullOrWhiteSpace(not.Baslik)
                || not.Icerik is null || not.Kategori is null
                || not.Olusturma == default || not.Duzenleme < not.Olusturma))
            {
                throw new InvalidDataException("JSON dosyasında geçersiz not verisi var.");
            }

            return notlar;
        }
        catch (FileNotFoundException) when (eksikDosyaBosListe)
        {
            return [];
        }
        catch (DirectoryNotFoundException) when (eksikDosyaBosListe)
        {
            return [];
        }
    }

    public void Kaydet(List<Not> notlar)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dosyaYolu)!);
        var geciciYol = dosyaYolu + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var dosya = new FileStream(geciciYol, FileMode.CreateNew, FileAccess.Write))
            {
                JsonSerializer.Serialize(dosya, notlar, JsonAyarlari);
                dosya.Flush(flushToDisk: true);
            }

            File.Move(geciciYol, dosyaYolu, overwrite: true);
        }
        finally
        {
            File.Delete(geciciYol);
        }
    }

    public static void MetinAktar(Not not, string hedef)
    {
        File.WriteAllLines(hedef, [not.Baslik, "", not.Icerik]);
    }
}
