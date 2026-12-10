using RepterApp;
using System.Text;

List<Jarat> jaratok = new List<Jarat>();
string[] sorok = File.ReadAllLines("jaratok.txt");

foreach (string sor in sorok.Skip(1))
{
    if (string.IsNullOrWhiteSpace(sor)) continue;

    string[] adatok = sor.Split('|');
    Jarat j = new Jarat(
        adatok[0],
        adatok[1],
        adatok[2],
        int.Parse(adatok[3]),
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
    );
    jaratok.Add(j);
}

Console.WriteLine($"Beolvasott jaratok száma: {jaratok.Count} db");
Console.WriteLine(" ");

Console.WriteLine("1. Szürés és egyedi értékek:");
int pontosHosszuJaratok = jaratok.Count(j => j.Pontos && j.TavolsagKm >= 1000);
Console.WriteLine($"Pontos, legalább 1000 km-es járatok: {pontosHosszuJaratok} db");

var legitarsasagok = jaratok.Select(j => j.Legitarsasag).Distinct();
Console.WriteLine($"Előforduló légitársaságok: {string.Join(", ", legitarsasagok)}");
Console.WriteLine(" ");

Console.WriteLine("2. Top 3 legtöbb utast szállító járat:");
var top3 = jaratok
    .OrderByDescending(j => j.UtasokSzama)
    .Take(3);

foreach (var j in top3)
{
    Console.WriteLine(j.ToString());
}
Console.WriteLine(" ");

Console.WriteLine("3. Aggregációs statisztikák:");
int osszesUtas = jaratok.Sum(j => j.UtasokSzama);
double atlagAr = jaratok.Average(j => j.JegyArEur);
int maxTav = jaratok.Max(j => j.TavolsagKm);
int minTav = jaratok.Min(j => j.TavolsagKm);

Console.WriteLine($"Összes utas a járatokon: {osszesUtas} fő");
Console.WriteLine($"Átlagos jegyár: {atlagAr:F1} EUR");
Console.WriteLine($"Leghosszabb távolság: {maxTav} km");
Console.WriteLine($"Legrövidebb távolság: {minTav} km");
Console.WriteLine(" ");

Console.WriteLine("4. Elemkeresés és szélsőértékek:");
var legdragabb = jaratok.OrderByDescending(j => j.JegyArEur).First();
Console.WriteLine($"Legdrágább járat: {legdragabb.JaratSzam} - {legdragabb.Celallomas} ({legdragabb.JegyArEur} EUR)");

var legkevesebbUtas = jaratok.OrderBy(j => j.UtasokSzama).First();
Console.WriteLine($"Legkevesebb utas: {legkevesebbUtas.JaratSzam} - {legkevesebbUtas.Legitarsasag} ({legkevesebbUtas.UtasokSzama} fő)");

var af807 = jaratok.FirstOrDefault(j => j.JaratSzam == "AF-807");
if (af807 != null)
{
    Console.WriteLine($"AF-807 járatszámú járat: {af807.Legitarsasag} - {af807.Celallomas} ({af807.UtasokSzama} fő)");
}

var kesettWizzAir = jaratok.FirstOrDefault(j => j.Legitarsasag == "WizzAir" && !j.Pontos);
if (kesettWizzAir != null)
{
    Console.WriteLine($"Első késett WizzAir járat: {kesettWizzAir.JaratSzam} ({kesettWizzAir.Celallomas})");
}
Console.WriteLine();

Console.WriteLine("5. Logikai vizsgálatok:");
bool van200Fos = jaratok.Any(j => j.UtasokSzama >= 200);
Console.WriteLine($"Van legalább 200 fős járat: {(van200Fos ? "Igen" : "Nem")}");

bool mind500Felett = jaratok.All(j => j.TavolsagKm > 500);
Console.WriteLine($"Minden járat 500 km feletti: {(mind500Felett ? "Igen" : "Nem")}");

List<string> celallomasok = jaratok.Select(j => j.Celallomas).ToList();
bool szerepelBecs = celallomasok.Contains("Bécs");
Console.WriteLine($"Szerepel Bécs a célállomások között: {(szerepelBecs ? "Szerepel" : "Nem szerepel")}");
Console.WriteLine();

Console.WriteLine("6. Légitársaságonkénti összesítés:");
var csoportok = jaratok.GroupBy(j => j.Legitarsasag);

foreach (var csoport in csoportok)
{
    Console.WriteLine($"- {csoport.Key}: {csoport.Count()} db járat | Összes utas: {csoport.Sum(j => j.UtasokSzama)} fő");
}
Console.WriteLine();

var pontosJaratokSorok = jaratok
    .Where(j => j.Pontos)
    .OrderBy(j => j.Celallomas)
    .Select(j => $"{j.JaratSzam};{j.Legitarsasag};{j.Celallomas};{j.TavolsagKm};{j.JegyArEur}");

File.WriteAllLines("pontos_jaratok.txt", pontosJaratokSorok, Encoding.UTF8);
Console.WriteLine("A pontos_jaratok.txt fájl sikeresen elkészült.");
