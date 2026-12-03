using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNUI1_Semestralni_prace_2.Models
{
    public readonly record struct BodFuzzyMnoziny(double X, double Stupen);

    public class FunkcePrislusnosti
    {
        public List<BodFuzzyMnoziny> Body { get; }

        public FunkcePrislusnosti(IEnumerable<BodFuzzyMnoziny> body)
        {
            Body = body.ToList();
        }

        public static FunkcePrislusnosti LeveRameno(double minimum, double a, double b, double maximum)
        {
            BodFuzzyMnoziny[] bodyMnoziny = new BodFuzzyMnoziny[]
            {
                new BodFuzzyMnoziny(minimum, 1),
                new BodFuzzyMnoziny(a, 1),
                new BodFuzzyMnoziny(b, 0),
                new BodFuzzyMnoziny(maximum, 0)
            };

            return new FunkcePrislusnosti(bodyMnoziny);
        }

        public static FunkcePrislusnosti PraveRameno(double minimum, double a, double b, double maximum)
        {
            BodFuzzyMnoziny[] bodyMnoziny = new BodFuzzyMnoziny[]
            {
                new BodFuzzyMnoziny(minimum, 0),
                new BodFuzzyMnoziny(a, 0),
                new BodFuzzyMnoziny(b, 1),
                new BodFuzzyMnoziny(maximum, 1)
            };

            return new FunkcePrislusnosti(bodyMnoziny);
        }

        public static FunkcePrislusnosti Trojuhelnikova(double minimum, double a, double b, double c, double maximum)
        {
            BodFuzzyMnoziny[] bodyMnoziny = new BodFuzzyMnoziny[]
            {
                new BodFuzzyMnoziny(minimum, 0),
                new BodFuzzyMnoziny(a, 0),
                new BodFuzzyMnoziny(b, 1),
                new BodFuzzyMnoziny(c, 0),
                new BodFuzzyMnoziny(maximum, 0)
            };

            return new FunkcePrislusnosti(bodyMnoziny);
        }

        public static FunkcePrislusnosti Lichobeznikova(double minimum, double a, double b, double c, double d, double maximum)
        {
            BodFuzzyMnoziny[] bodyMnoziny = new BodFuzzyMnoziny[]
            {
                new BodFuzzyMnoziny(minimum, 0),
                new BodFuzzyMnoziny(a, 0),
                new BodFuzzyMnoziny(b, 1),
                new BodFuzzyMnoziny(c, 1),
                new BodFuzzyMnoziny(d, 0),
                new BodFuzzyMnoziny(maximum, 0)
            };

            return new FunkcePrislusnosti(bodyMnoziny);
        }

        public double StupenPro(double hodnota)
        {
            if (hodnota < Body[0].X || hodnota > Body[^1].X)
            {
                return 0;
            }

            for (int i = 1; i < Body.Count; i++)
            {
                BodFuzzyMnoziny pravyBod = Body[i];
                if (hodnota > pravyBod.X)
                {
                    continue;
                }

                BodFuzzyMnoziny levyBod = Body[i - 1];
                if (hodnota == levyBod.X)
                {
                    return levyBod.Stupen;
                }

                if (hodnota == pravyBod.X)
                {
                    return pravyBod.Stupen;
                }

                double pomer = (hodnota - levyBod.X) / (pravyBod.X - levyBod.X);

                return levyBod.Stupen + pomer * (pravyBod.Stupen - levyBod.Stupen);
            }

            return Body[^1].Stupen;
        }

        public FunkcePrislusnosti PouzijImplikaci(double miraAktivace, MetodaInference metodaInference)
        {
            if (metodaInference == MetodaInference.Larsen)
            {
                return new(Body.Select(bod => new BodFuzzyMnoziny(bod.X, bod.Stupen * miraAktivace)));
            }

            // Při oříznutí přidáme průsečíky původní funkce s hladinou aktivace
            List<BodFuzzyMnoziny> oriznuteBody = new List<BodFuzzyMnoziny>
            {
                new BodFuzzyMnoziny(Body[0].X, Math.Min(Body[0].Stupen, miraAktivace))
            };

            for (int i = 1; i < Body.Count; i++)
            {
                BodFuzzyMnoziny levyBod = Body[i - 1];
                BodFuzzyMnoziny pravyBod = Body[i];
                double levyRozdil = levyBod.Stupen - miraAktivace;
                double pravyRozdil = pravyBod.Stupen - miraAktivace;

                if (MajiOpacnaZnamenka(levyRozdil, pravyRozdil))
                {
                    oriznuteBody.Add(new(SouradnicePruseciku(levyBod.X, pravyBod.X, levyRozdil, pravyRozdil), miraAktivace));
                }

                oriznuteBody.Add(new(pravyBod.X, Math.Min(pravyBod.Stupen, miraAktivace)));
            }

            return new(oriznuteBody);
        }

        public static bool MajiOpacnaZnamenka(double a, double b)
        {
            return (a < 0 && b > 0) || (a > 0 && b < 0);
        }

        public static double SouradnicePruseciku(double x0, double x1, double rozdil0, double rozdil1)
        {
            return x0 + (x1 - x0) * (rozdil0 / (rozdil0 - rozdil1));
        }
    }
}
