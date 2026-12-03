using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading.Tasks;

namespace NNUI1_Semestralni_prace_2.Models
{
    public static class BazeZnalostiVetrani
    {
        private const string NazevKoncentraceCO2 = "Koncentrace C0₂";
        private const string JednotkyKoncentraceCO2 = "ppm";
        private const string NazevTeplota = "Teplota v učebně";
        private const string JednotkyTeploty = "°C";
        private const string NazevPocetOsob = "Počet osob";
        private const string JednotkyPocetOsob = "os.";
        private const string NazevVykonVentilatoru = "Výkon ventilátoru";
        private const string JednotkyVykonVentilatoru = "%";

        private const string NazevUrovneNizka = "Nízká";
        private const string NazevUrovneStredni = "Střední";
        private const string NazevUrovneVysoka = "Vysoká";
        private const string NazevUrovneChladno = "Chladno";
        private const string NazevUrovnePrijemne = "Příjemně";
        private const string NazevUrovneTeplo = "Teplo";
        private const string NazevUrovneMalo = "Málo";
        private const string NazevUrovneStredne = "Středně";
        private const string NazevUrovneHodne = "Hodně";
        private const string NazevUrovneSlaby = "Slabý";
        private const string NazevUrovneSilny = "Silný";

        private const int MinKoncentraceCO2 = 400;
        private const int MaxKoncentraceCO2 = 2000;
        private const int MinTeplota = 15;
        private const int MaxTeplota = 35;
        private const int MinPocetOsob = 0;
        private const int MaxPocetosob = 35;
        private const int MinVykonVentilatoru = 0;
        private const int MaxVykonVentilatoru = 100;

        private const int Slaby = 0;
        private const int Stredni = 1;
        private const int Silny = 2;

        public static JazykovaPromenna KoncentraceCO2 { get; } = new(NazevKoncentraceCO2, JednotkyKoncentraceCO2, 
            MinKoncentraceCO2, MaxKoncentraceCO2,
        new List<FuzzyTermin>()
        {
            new FuzzyTermin(NazevUrovneNizka, FunkcePrislusnosti.LeveRameno(MinKoncentraceCO2, 650, 1000, MaxKoncentraceCO2)),
            new FuzzyTermin(NazevUrovneStredni, FunkcePrislusnosti.Trojuhelnikova(MinKoncentraceCO2, 800, 1150, 1500, MaxKoncentraceCO2)),
            new FuzzyTermin(NazevUrovneVysoka, FunkcePrislusnosti.PraveRameno(MinKoncentraceCO2, 1300, 1650, MaxKoncentraceCO2))
        });

        public static JazykovaPromenna Teplota { get; } = new(NazevTeplota, JednotkyTeploty, MinTeplota, MaxTeplota,
        [
            new FuzzyTermin(NazevUrovneChladno, FunkcePrislusnosti.LeveRameno(MinTeplota, 18, 22, MaxTeplota)),
            new FuzzyTermin(NazevUrovnePrijemne, FunkcePrislusnosti.Trojuhelnikova(MinTeplota, 20, 23, 26, MaxTeplota)),
            new FuzzyTermin(NazevUrovneTeplo, FunkcePrislusnosti.PraveRameno(MinTeplota, 24, 29, MaxTeplota))
        ]);

        public static JazykovaPromenna PocetOsob { get; } = new(NazevPocetOsob, JednotkyPocetOsob, MinPocetOsob, MaxPocetosob,
        [
            new FuzzyTermin(NazevUrovneMalo, FunkcePrislusnosti.LeveRameno(MinPocetOsob, 5, 15, MaxPocetosob)),
            new FuzzyTermin(NazevUrovneStredne, FunkcePrislusnosti.Trojuhelnikova(MinPocetOsob, 10, 18, 26, MaxPocetosob)),
            new FuzzyTermin(NazevUrovneHodne, FunkcePrislusnosti.PraveRameno(MinPocetOsob, 22, 30, MaxPocetosob))
        ]);

        public static JazykovaPromenna VykonVentilatoru { get; } = new(NazevVykonVentilatoru, JednotkyVykonVentilatoru, 
            MinVykonVentilatoru, MaxVykonVentilatoru,
        [
            new FuzzyTermin(NazevUrovneSlaby, FunkcePrislusnosti.LeveRameno(MinVykonVentilatoru, 15, 40, MaxVykonVentilatoru)),
            new FuzzyTermin(NazevUrovneStredne, FunkcePrislusnosti.Lichobeznikova(MinVykonVentilatoru, 25, 42, 58, 75, MaxVykonVentilatoru)),
            new FuzzyTermin(NazevUrovneSilny, FunkcePrislusnosti.PraveRameno(MinVykonVentilatoru, 65, 85, MaxVykonVentilatoru))
        ]);     

        private static readonly int[,] TabulkaProZakladniRezimNeboMaloOsob = 
        {
            { Slaby, Slaby, Stredni },
            { Slaby, Stredni, Silny },
            { Silny, Silny, Silny }
        };

        private static readonly int[,] TabulkaProStredniPocetOsob = 
        {
            { Slaby,   Slaby,   Stredni },
            { Stredni, Stredni, Silny },
            { Silny, Silny, Silny }
        };

        private static readonly int[,] TabulkaProHodneOsob = 
        {
            { Slaby,   Stredni, Silny },
            { Stredni, Silny, Silny },
            { Silny, Silny, Silny }
        };

        public static List<PravidloVetrani> ZakladniPravidla { get; } = VytvorPravidla(TabulkaProZakladniRezimNeboMaloOsob, null, 1).ToList();

        public static List<PravidloVetrani> RozsirenaPravidla { get; } = VytvorPravidla(TabulkaProZakladniRezimNeboMaloOsob, 0, 1)
                .Concat(VytvorPravidla(TabulkaProStredniPocetOsob, 1, 10))
                .Concat(VytvorPravidla(TabulkaProHodneOsob, 2, 19)).ToList();

        private static IEnumerable<PravidloVetrani> VytvorPravidla(int[,] tabulka, int? terminPoctuOsob, int prvniCislo)
        {
            int cislo = prvniCislo;
            for (int terminCO2 = 0; terminCO2 < tabulka.GetLength(0); terminCO2++)
            {
                for (int terminTeploty = 0; terminTeploty < tabulka.GetLength(1); terminTeploty++)
                {
                    yield return new(cislo++, terminCO2, terminTeploty, terminPoctuOsob, tabulka[terminCO2, terminTeploty]);
                }
            }
        }
    }
}
