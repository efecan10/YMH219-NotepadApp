namespace NotDefteri;

internal sealed record Not(
    Guid Id, string Baslik, string Icerik, string Kategori,
    DateTimeOffset Olusturma, DateTimeOffset Duzenleme);
