using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Osa_5_
{
    internal class StartClass
    {
        static void Main()
        {
            Console.WriteLine("Kas lugeda tooteid failist? (y/n) [faili formaat: Nimi;Kalorid100g ühe rea kohta]");
            var vasta = Console.ReadLine()?.Trim().ToLowerInvariant();
            List<Toode> tooted = null;
            if (vasta == "y")
            {
                Console.WriteLine("Sisesta failitee (vajuta Enter vaikimisi 'tooted.txt'):");
                var path = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(path)) path = "tooted.txt";
                tooted = Funktsioonid.LoeTootedFailist(path);
                if (tooted.Count == 0)
                {
                    Console.WriteLine($"Faili '{path}' ei leitud või selles ei olnud kehtivaid ridu. Kasutan näidismenüüd.");
                    tooted = Funktsioonid.NaitaVaikeTooted();
                }
            }
            else
            {
                tooted = Funktsioonid.NaitaVaikeTooted();
            }


            var inimene = new Inimene();
            Console.WriteLine("Sisesta oma nimi:");
            inimene.Nimi = Console.ReadLine() ?? string.Empty;

            int vanus;
            while (true)
            {
                Console.WriteLine("Vanus (aastates):");
                if (int.TryParse(Console.ReadLine(), out vanus) && vanus > 0) break;
                Console.WriteLine("Sisesta kehtiv positiivne täisarv.");
            }
            inimene.Vanus = vanus;

            char sugu;
            while (true)
            {
                Console.WriteLine("Sugu (M = mees, N = naine):");
                var s = Console.ReadLine()?.Trim().ToUpperInvariant();
                if (!string.IsNullOrEmpty(s) && (s[0] == 'M' || s[0] == 'N'))
                {
                    sugu = s[0];
                    break;
                }
                Console.WriteLine("Sisesta 'M' või 'N'.");
            }
            inimene.Sugu = sugu;

            double pikkus;
            while (true)
            {
                Console.WriteLine("Pikkus cm:");
                if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out pikkus) && pikkus > 0) break;
                Console.WriteLine("Sisesta kehtiv arv.");
            }
            inimene.PikkusCm = pikkus;

            double kaal;
            while (true)
            {
                Console.WriteLine("Kaal kg:");
                if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out kaal) && kaal > 0) break;
                Console.WriteLine("Sisesta kehtiv arv.");
            }
            inimene.KaalKg = kaal;


            Console.WriteLine("Vali aktiivsustase:");
            Console.WriteLine("1 - Väga passiivne (kontoritöö, vähe liikumist) - 1.2");
            Console.WriteLine("2 - Kerge aktiivsus (1-3 treeningut nädalas) - 1.375");
            Console.WriteLine("3 - Mõõdukas (3-5 treeningut nädalas) - 1.55");
            Console.WriteLine("4 - Aktiivne (raskem füüsiline töö või 6-7 treeningut) - 1.725");
            Console.WriteLine("5 - Väga aktiivne (päevane raske treening/töö) - 1.9");

            int tase;
            double multi = 1.2;
            while (true)
            {
                Console.WriteLine("Sisesta valiku number 1-5:");
                if (int.TryParse(Console.ReadLine(), out tase) && tase >= 1 && tase <= 5)
                {
                    switch (tase)
                    {
                        case 1: multi = 1.2; break;
                        case 2: multi = 1.375; break;
                        case 3: multi = 1.55; break;
                        case 4: multi = 1.725; break;
                        case 5: multi = 1.9; break;
                    }
                    break;
                }
                Console.WriteLine("Vali number vahemikus 1 kuni 5.");
            }

            inimene.Aktiivsustase = multi;

            var bmr = inimene.ArvutaBMR();
            var tdee = inimene.ArvutaTDEE();

            Console.WriteLine();
            Console.WriteLine($"{inimene.Nimi}, sinu BMR (Harris-Benedict) on {bmr:F1} kcal/päev.");
            Console.WriteLine($"Sõltuvalt aktiivsusest on sinu päevane energiavajadus (TDEE) umbes {tdee:F0} kcal/päev.");

            Console.WriteLine();
            Console.WriteLine("Toidunimekiri ja soovitatav grammide hulk, et katta päevane kalorivajadus:");
            foreach (var t in tooted)
            {
                if (t.Kalorid100g <= 0)
                {
                    Console.WriteLine($"{t.Nimi}: kalorite info puudub või 0 kcal/100g, vahele jätta.");
                    continue;
                }

                var grammid = Math.Round(tdee * 100.0 / t.Kalorid100g, 1);
                Console.WriteLine($"- {t}: ~{grammid} g päevas (et katta {tdee:F0} kcal)");
            }

            Console.WriteLine();
            Console.WriteLine("Valmis. Vajuta Enter, et väljuda.");
            Console.ReadLine();
        }
    }
}
