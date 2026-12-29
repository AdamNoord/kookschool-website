namespace Kookschool;

public record MenuItem(string Naam, string Prijs, string Omschrijving);
public record Openingstijd(string Dag, string Tijden);

/// <summary>
/// Alle gegevens van de kookschool. Tekst tussen [vierkante haken] is voorbeeldtekst
/// en wordt geel gemarkeerd; vervang de hele waarde, inclusief haken.
/// </summary>
public static class Gegevens
{
    public const string Naam = "Aan het Fornuis";
    public const string Introductie = "Bij Aan het Fornuis in Amsterdam leer je koken door het te doen. Je kookt in een ontspannen sfeer en schuift daarna samen aan tafel. Ervaring is niet nodig.";

    public static readonly MenuItem[] Menu =
    [
        new("Verse pasta maken", "€ 65 p.p.", "Van deeg tot bord: je rolt, snijdt en vult je eigen pasta en maakt er twee sauzen bij."),
        new("Hollandse klassiekers", "€ 69 p.p.", "Stoofvlees, stamppot en appeltaart zoals vroeger, met een eigentijdse draai."),
        new("Groente in de hoofdrol", "€ 59 p.p.", "Een vegetarisch driegangenmenu met groenten van het seizoen."),
        new("Samen bakken", "€ 55 per duo", "Ouders en kinderen bakken samen brood, koekjes en een taart om mee naar huis te nemen."),
    ];

    public static readonly Openingstijd[] Uren =
    [
        new("Maandag", "Gesloten"),
        new("Dinsdag", "Gesloten"),
        new("Woensdag", "13:30 – 21:30"),
        new("Donderdag", "17:30 – 21:30"),
        new("Vrijdag", "17:30 – 22:00"),
        new("Zaterdag", "10:30 – 22:00"),
        new("Zondag", "11:00 – 17:00"),
    ];

    public const string Adres = "Adres volgt na boeking";
    public const string Plaats = "Amsterdam";
    public const string Email = "fornuis@gmail.com";
}
