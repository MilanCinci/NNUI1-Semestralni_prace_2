using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNUI1_Semestralni_prace_2.Models
{
    public record FuzzyTermin(string Nazev, FunkcePrislusnosti Funkce);

    public record JazykovaPromenna(string Nazev, string Jednotka, double Minimum, double Maximum, List<FuzzyTermin> Terminy)
    {
        public double[] Fuzzifikuj(double hodnota)
        {
            if (!double.IsFinite(hodnota) || hodnota < Minimum || hodnota > Maximum)
            {
                throw new ArgumentOutOfRangeException(nameof(hodnota), $"Hodnota musí být v rozsahu {Minimum}–{Maximum}.");
            }

            return Terminy.Select(termin => termin.Funkce.StupenPro(hodnota)).ToArray();
        }
    }

    public record PravidloVetrani(int Cislo, int KoncentraceCO2, int Teplota, int? PocetOsob, int VykonVentilatoru);

    public record AktivacePravidla(PravidloVetrani Pravidlo, double MiraAktivace);

    public record VysledekVetrani(List<double> PrislusnostiCO2, List<double> PrislusnostiTeploty,
        List<double>? PrislusnostiPoctuOsob,
        List<AktivacePravidla> AktivniPravidla,
        FunkcePrislusnosti AgregovanaMnozina,
        double VykonVentilatoruVProcentech);
}
