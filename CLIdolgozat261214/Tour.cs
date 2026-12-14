#nullable disable
using System.Globalization;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Tour
{
    public string Nev { get; set;}
    public string Hegyseg { get; set;}
    public DateTime Datum { get; set;}
    public double Tav_km { get; set;}
    public int Szint_m { get; set; }
    public int Letszam { get; set; }
    public string Vezeto { get; set; }

    public Tour(string sor)
    {
        string[] p = sor.Split(',');
        Nev = p[0];
        Hegyseg = p[1];
        Datum = DateTime.Parse(p[2]);
        Tav_km = double.Parse(p[3].Replace('.',','));
        Szint_m = int.Parse(p[4]);
        Letszam = int.Parse(p[5]);
        Vezeto = p[6];
    }
    public override string ToString() => $"\tNév: {Nev}\n\tHegység: {Hegyseg}\n\tDátum:{Datum}\n\tTavolság:{Tav_km}\n\tMéter: {Szint_m} \n\tLétszám: {Letszam}\n\tVezető: {Vezeto}\n";
}