using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNUI1_Semestralni_prace_2.Models
{
    public static class Defuzzifikator
    {
        public static double Vypocitej(FunkcePrislusnosti agregovanaMnozina, MetodaDefuzzifikace metoda)       
        {
            double hodnota = 0;

            switch (metoda)
            {
                case MetodaDefuzzifikace.COG:
                    hodnota = VypocitejTeziste(agregovanaMnozina.Body);
                    break;

                case MetodaDefuzzifikace.FOM or MetodaDefuzzifikace.MOM or MetodaDefuzzifikace.LOM:
                    hodnota = VypocitejPodleMaxima(agregovanaMnozina.Body, metoda);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(metoda));
            }

            return hodnota;
        }

        private static double VypocitejTeziste(List<BodFuzzyMnoziny> body)
        {
            double plocha = 0;
            double moment = 0;

            for (int i = 1; i < body.Count; i++)
            {
                BodFuzzyMnoziny levyBod = body[i - 1];
                BodFuzzyMnoziny pravyBod = body[i];
                double sirka = pravyBod.X - levyBod.X;
                double plochaUseku = sirka * (levyBod.Stupen + pravyBod.Stupen) / 2;
                plocha += plochaUseku;

                // Přesný integrál x * μ(x) na úseku s lineární μ(x)
                moment += levyBod.X * plochaUseku + sirka * sirka * (levyBod.Stupen + 2 * pravyBod.Stupen) / 6;
            }

            if(plocha <= 0)
            {
                throw new InvalidOperationException("Výstupní fuzzy množina má nulovou nebo zápornou plochu!");
            }

            return moment / plocha;
        }

        private static double VypocitejPodleMaxima(List<BodFuzzyMnoziny> body, MetodaDefuzzifikace metoda)
        {
            double maximum = body.Max(bod => bod.Stupen);
            double tolerance = maximum * 1e-12;
            BodFuzzyMnoziny[] bodyMaxim = body.Where(bod => maximum - bod.Stupen <= tolerance).ToArray();

            if (metoda == MetodaDefuzzifikace.FOM)
            {
                return bodyMaxim[0].X;
            }

            if (metoda == MetodaDefuzzifikace.LOM)
            {
                return bodyMaxim[^1].X;
            }

            double delka = 0;
            double moment = 0;
            for (int i = 1; i < body.Count; i++)
            {
                BodFuzzyMnoziny levyBod = body[i - 1];
                BodFuzzyMnoziny pravyBod = body[i];
                if (maximum - levyBod.Stupen > tolerance || maximum - pravyBod.Stupen > tolerance)
                {
                    continue;
                }

                double sirka = pravyBod.X - levyBod.X;
                delka += sirka;
                moment += sirka * (levyBod.X + pravyBod.X) / 2;
            }

            // Pokud všechna bodyMaxim leží v izolovaných bodech, použije se jejich aritmetický průměr
            if(delka <= 0)
            {
                return bodyMaxim.Average(bod => bod.X);
            }

            else
            {
                return moment / delka;
            }
        }
    }
}
