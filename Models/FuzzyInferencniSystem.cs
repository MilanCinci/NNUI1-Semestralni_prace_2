using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNUI1_Semestralni_prace_2.Models
{
    public class FuzzyInferencniSystem
    {
        public VysledekVetrani Vyhodnot(double koncentraceCO2, double teplota, double? pocetOsob,
        MetodaInference metodaInference, OperatorA spojkaA, MetodaDefuzzifikace metodaDefuzzifikace)
        {
            double[] prislusnostiCO2 = BazeZnalostiVetrani.KoncentraceCO2.Fuzzifikuj(koncentraceCO2);
            double[] prislusnostiTeploty = BazeZnalostiVetrani.Teplota.Fuzzifikuj(teplota);
            double[]? prislusnostiPoctuOsob;
            if (pocetOsob.HasValue)
            {
                prislusnostiPoctuOsob = BazeZnalostiVetrani.PocetOsob.Fuzzifikuj(pocetOsob.Value);
            }

            else
            {
                prislusnostiPoctuOsob = null;
            }

            List<PravidloVetrani> pravidla;
            if (prislusnostiPoctuOsob == null)
            {
                pravidla = BazeZnalostiVetrani.ZakladniPravidla;
            }

            else
            {
                pravidla = BazeZnalostiVetrani.RozsirenaPravidla;
            }

            List<AktivacePravidla> aktivniPravidla = new List<AktivacePravidla>();

            foreach (PravidloVetrani pravidlo in pravidla)
            {
                double miraAktivace = VyhodnotSpojkuA(prislusnostiCO2[pravidlo.KoncentraceCO2], prislusnostiTeploty[pravidlo.Teplota], spojkaA);
                if (pravidlo.PocetOsob is int terminPoctuOsob)
                {
                    miraAktivace = VyhodnotSpojkuA(miraAktivace, prislusnostiPoctuOsob![terminPoctuOsob], spojkaA);
                }

                if (miraAktivace > 0)
                {
                    aktivniPravidla.Add(new AktivacePravidla(pravidlo, miraAktivace));
                }
            }

            // U obou implikací stačí nejsilnější pravidlo pro každý stejný důsledek
            // Výsledné maximum je stejné jako při agregaci všech pravidel jednotlivě
            List<FunkcePrislusnosti> vystupyPravidel = aktivniPravidla.GroupBy(aktivace => aktivace.Pravidlo.VykonVentilatoru)
                .Select(skupina => BazeZnalostiVetrani.VykonVentilatoru.Terminy[skupina.Key].Funkce
                .PouzijImplikaci(skupina.Max(aktivace => aktivace.MiraAktivace), metodaInference)).ToList();

            FunkcePrislusnosti agregovanaMnozina = Agreguj(vystupyPravidel);
            return new VysledekVetrani(prislusnostiCO2.ToList(), prislusnostiTeploty.ToList(), prislusnostiPoctuOsob?.ToList(),
                aktivniPravidla, agregovanaMnozina, Defuzzifikator.Vypocitej(agregovanaMnozina, metodaDefuzzifikace));
        }

        private static double VyhodnotSpojkuA(double leva, double prava, OperatorA spojkaA)
        {
            if (spojkaA == OperatorA.Minimum)
            {
                return Math.Min(leva, prava);
            }

            else
            {
                return leva * prava;
            }
        }

        private static FunkcePrislusnosti Agreguj(List<FunkcePrislusnosti> vystupyPravidel)
        {
            if (vystupyPravidel.Count == 0)
            {
                throw new("Pro zadané vstupy se neaktivovalo žádné pravidlo!");
            }

            double[] zlomy = vystupyPravidel.SelectMany(krivka => krivka.Body.Select(bod => bod.X))
                .Distinct().Order().ToArray();
            SortedSet<double> souradnice = new SortedSet<double>(zlomy);

            for (int i = 1; i < zlomy.Length; i++)
            {
                double leva = zlomy[i - 1];
                double prava = zlomy[i];
                for (int prvni = 0; prvni < vystupyPravidel.Count; prvni++)
                {
                    for (int druha = prvni + 1; druha < vystupyPravidel.Count; druha++)
                    {
                        double rozdilVlevo = vystupyPravidel[prvni].StupenPro(leva) - vystupyPravidel[druha].StupenPro(leva);
                        double rozdilVpravo = vystupyPravidel[prvni].StupenPro(prava) - vystupyPravidel[druha].StupenPro(prava);
                        if (FunkcePrislusnosti.MajiOpacnaZnamenka(rozdilVlevo, rozdilVpravo))
                        {
                            souradnice.Add(FunkcePrislusnosti.SouradnicePruseciku(leva, prava, rozdilVlevo, rozdilVpravo));
                        }
                    }
                }
            }

            return new FunkcePrislusnosti(souradnice.Select(x => new BodFuzzyMnoziny(x, vystupyPravidel.Max(krivka => krivka.StupenPro(x)))));
        }
    }
}