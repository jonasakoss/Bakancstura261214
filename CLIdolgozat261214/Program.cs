#nullable disable
List<Tour> tour = [];
const string Filepath = ".\\.\\.\\.\\data\\tours.csv";
using StreamReader olvaso = new(Filepath);
olvaso.ReadLine();
while (!olvaso.EndOfStream) 
{
    tour.Add(new(olvaso.ReadLine()));
}
Console.WriteLine($"Túrák száma: {tour.Count}");
Console.WriteLine($"A túrákon összesen: {tour.Sum(p => p.Letszam)} résztvevő volt");
var longesttour = tour.MaxBy(p => p.Tav_km);
Console.WriteLine($"leghosszabb túra az alábbi volt: \n{longesttour}");
var atlagtav = tour.Average(p => p.Tav_km);
Console.WriteLine($"A túrák átlag távolsága: {atlagtav:0.00}");
Console.WriteLine($"Van olyan túra ahol 30-nál többen voltak: {tour.Exists(p=>p.Letszam > 30)}");
var rovidturak = tour.Where(p => p.Tav_km > 10).OrderBy(p => p.Tav_km);
foreach (var tura in rovidturak) 
{
    Console.WriteLine($"\t{tura.Nev}: {tura.Tav_km:0.00}");
}
Console.WriteLine("Hegységenként a turak száma:");
var hegyekptura = tour.GroupBy(p => p.Hegyseg).OrderByDescending(p => p.Count()).ThenBy(p => p.Key);
foreach (var hegy in hegyekptura)
{
    Console.WriteLine($"{hegy.Key}: {hegy.Count()}db");
}
//ehhez
Console.WriteLine("Hegysegekkent a resztvevok");
var resztvevokphegy = tour.GroupBy(p => p.Hegyseg).OrderByDescending(p => p.Sum(p => p.Letszam));
foreach (var hegy in resztvevokphegy)
{
    Console.WriteLine($"\t{hegy.Key}: {hegy.Sum(t => t.Letszam)}fő");
}
//es ehhez is kellett pdf
Console.WriteLine("Turavezetok leghosszabb turaja:");
var turavezetokhosszusagabbturajuk = tour.GroupBy(p => p.Vezeto).OrderBy(p => p.Key);
foreach (var turavezetok in turavezetokhosszusagabbturajuk) 
{
    var leghosszabb = turavezetok.MaxBy(p => p.Tav_km);
    Console.WriteLine($"\t{turavezetok.Key}: {leghosszabb.Nev} ({leghosszabb.Tav_km:0.00} km)");
}