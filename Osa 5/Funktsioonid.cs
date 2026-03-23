using System.Globalization;
using System.IO;
using System.Collections.Generic;


class Toode
{
    public string Nimi { get; set; }
    public double Kalorid100g { get; set; }

    public override string ToString() => $"{Nimi} ({Kalorid100g} kcal/100g)";
}



 class Funktsioonid
{
    static public List<Toode> LoeTootedFailist(string path)
    {
        var tooted = new List<Toode>();
        if (!File.Exists(path)) return tooted;

        foreach (var rida in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(rida)) continue;

            var osad = rida.Split(';');
            if (osad.Length < 2) continue;
            if (!double.TryParse(osad[1], NumberStyles.Any, CultureInfo.InvariantCulture, out var kcal))
                continue;
            tooted.Add(new Toode { Nimi = osad[0].Trim(), Kalorid100g = kcal });
        }
        return tooted;
    }

    static public List<Toode> NaitaVaikeTooted()
    {
        return new List<Toode>
        {
            new Toode { Nimi = "Rukki leib", Kalorid100g = 250 },
            new Toode { Nimi = "Kana (keedetud)", Kalorid100g = 165 },
            new Toode { Nimi = "Õun", Kalorid100g = 52 },
            new Toode { Nimi = "Banaan", Kalorid100g = 89 },
            new Toode { Nimi = "Riis (keedetud)", Kalorid100g = 130 }
        };
    }
}
