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

Console.WriteLine($"Beolvasott járatok száma: {jaratok.Count} db");
Console.WriteLine(" ");

