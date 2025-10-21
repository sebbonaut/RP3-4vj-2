using Sucelja;

AkcijskiArtikl a = new(1.55M, 0.4M, "123", "Gris", 0.25M),
    b = new(1.35M, 0.4M, "243", "Krumpirov kruh", 0.1M);
IUsporedivo c = b;
Artikl d = (Artikl)c;
Console.WriteLine(b.Usporedi(a));
Console.WriteLine(c.Usporedi(a));
Console.WriteLine(c.Usporedi(c));

Artikl[] nizArtikala =
{
    a,
    b,
    new Artikl(1.39M, 0.064M, "132", "Alpska juha"),
    new Artikl(4.69M, 0.5M, "100", "Kikiriki slani"),
    new Artikl(0.99M, 0.275M, "002", "Lisnato tijesto")
};

IspisSvih(nizArtikala);
Console.WriteLine("Sortiranje...");
Sortiraj(nizArtikala);
IspisSvih(nizArtikala);

Natjecatelj[] natjecatelji =
{
    new Natjecatelj("Nikola", "Mamic", "123", new int[]{3,4,4}),
    new Natjecatelj("Jelena", "Zaja", "142", new int[]{5,5,5}),
    new Natjecatelj("Ivan", "Tomic", "422", Array.Empty<int>())
};
Console.WriteLine("Natjecatelji:");
Sortiraj(natjecatelji);
IspisSvih(natjecatelji);

static void Sortiraj(IUsporedivo[] niz)
{
    for(int i = 0; i < niz.Length - 1; i++)
        for(int j = i + 1; j < niz.Length; j++)
            if (!niz[i].Usporedi(niz[j]))
            {
                IUsporedivo temp = niz[i];
                niz[i] = niz[j];
                niz[j] = temp;
            }
}

static void IspisSvih(IInfo[] niz)
{
    foreach (var item in niz)
    {
        item.Info();
    }
}