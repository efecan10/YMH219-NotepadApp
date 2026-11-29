namespace NotDefteri;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-NotepadApp");
        // İkinci oturumun eski bir listeyle dosyanın üzerine yazmasını önler.
        using var kilit = new Mutex(true, @"Local\YMH219-NotepadApp", out var ilkOturum);
        if (!ilkOturum)
        {
            MessageBox.Show("Not Defteri zaten açık.", "Not Defteri");
            return;
        }

        Application.Run(new NotFormu(new NotDeposu(Path.Combine(klasor, "notlar.json"))));
    }
}
