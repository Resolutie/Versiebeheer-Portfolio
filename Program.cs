const decimal HogeKortingsgrens = 100m;
const decimal HoogKortingspercentage = 0.10m;
const decimal LageKortingsgrens = 50m;
const decimal LaagKortingspercentage = 0.05m;
const decimal BtwPercentage = 0.21m;

Console.WriteLine("=== Kassa ===");

string productnaam = LeesGeldigeInvoer(
    "Productnaam: ",
    "Ongeldige invoer. Vul een productnaam in.",
    invoer => (!string.IsNullOrWhiteSpace(invoer), invoer.Trim()));

decimal prijsPerStuk = LeesGeldigeInvoer(
    "Prijs per stuk: ",
    "Ongeldige invoer. Vul een geldig bedrag in dat niet negatief is.",
    invoer =>
    {
        bool gelukt = decimal.TryParse(invoer, out decimal waarde) && waarde >= 0;
        return (gelukt, waarde);
    });

int aantal = LeesGeldigeInvoer(
    "Aantal: ",
    "Ongeldige invoer. Vul een geldig geheel getal in dat niet negatief is.",
    invoer =>
    {
        bool gelukt = int.TryParse(invoer, out int waarde) && waarde >= 0;
        return (gelukt, waarde);
    });

try
{
    decimal subtotaal = BerekenSubtotaal(prijsPerStuk, aantal);
    decimal korting = BerekenKorting(subtotaal);
    decimal bedragNaKorting = subtotaal - korting;
    decimal btw = BerekenBtw(bedragNaKorting);
    decimal teBetalen = BerekenTeBetalenBedrag(bedragNaKorting, btw);

    ToonKassabon(productnaam, prijsPerStuk, aantal, subtotaal, korting, btw, teBetalen);
}
catch (OverflowException)
{
    Console.WriteLine("De ingevoerde waarden zijn te groot om te berekenen.");
}

static T LeesGeldigeInvoer<T>(string prompt, string foutmelding, Func<string, (bool, T)> probeerTeVerwerken)
{
    while (true)
    {
        Console.Write(prompt);
        string invoer = Console.ReadLine() ?? "";
        (bool geldig, T waarde) = probeerTeVerwerken(invoer);

        if (geldig)
        {
            return waarde;
        }

        Console.WriteLine(foutmelding);
    }
}

static decimal BerekenSubtotaal(decimal prijsPerStuk, int aantal)
{
    return prijsPerStuk * aantal;
}

static decimal BerekenKorting(decimal subtotaal)
{
    if (subtotaal >= HogeKortingsgrens)
    {
        return subtotaal * HoogKortingspercentage;
    }

    if (subtotaal >= LageKortingsgrens)
    {
        return subtotaal * LaagKortingspercentage;
    }

    return 0;
}

static decimal BerekenBtw(decimal bedragNaKorting)
{
    return bedragNaKorting * BtwPercentage;
}

static decimal BerekenTeBetalenBedrag(decimal bedragNaKorting, decimal btw)
{
    return bedragNaKorting + btw;
}

static void ToonKassabon(
    string productnaam,
    decimal prijsPerStuk,
    int aantal,
    decimal subtotaal,
    decimal korting,
    decimal btw,
    decimal teBetalen)
{
    Console.WriteLine();
    Console.WriteLine("==========================");
    Console.WriteLine("         KASSABON");
    Console.WriteLine("==========================");
    Console.WriteLine("Product: " + productnaam);
    Console.WriteLine("Prijs per stuk: " + prijsPerStuk.ToString("C"));
    Console.WriteLine("Aantal: " + aantal);
    Console.WriteLine("Subtotaal: " + subtotaal.ToString("C"));
    Console.WriteLine("Korting: " + korting.ToString("C"));
    Console.WriteLine("BTW: " + btw.ToString("C"));
    Console.WriteLine("--------------------------");
    Console.WriteLine("Te betalen: " + teBetalen.ToString("C"));
    Console.WriteLine("==========================");
}