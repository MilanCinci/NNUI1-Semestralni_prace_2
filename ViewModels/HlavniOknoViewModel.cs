using NNUI1_Semestralni_prace_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNUI1_Semestralni_prace_2.ViewModels
{
    public class HlavniOknoViewModel : BaseViewModel
    {
        private readonly FuzzyInferencniSystem inferencniSystem;

        private RezimSystemu rezim = RezimSystemu.Rozsireny;
        private MetodaInference metodaInference = MetodaInference.Mamdani;
        private OperatorA spojkaA = OperatorA.Minimum;
        private MetodaDefuzzifikace metodaDefuzzifikace = MetodaDefuzzifikace.COG;
        private VysledekVetrani vysledekVetrani = null!;

        public List<Volba<RezimSystemu>> Rezimy { get; } =
        [
            new(RezimSystemu.Zakladni, "A · Základní (2 vstupy)"),
            new(RezimSystemu.Rozsireny, "B · Rozšířený (3 vstupy)")
        ];

        public List<Volba<MetodaInference>> MetodyInference { get; } =
        [
            new(MetodaInference.Mamdani, "Mamdani"),
            new(MetodaInference.Larsen, "Larsen")
        ];

        public List<Volba<OperatorA>> OperatoryA { get; } =
        [
            new(OperatorA.Minimum, "Minimum"),
            new(OperatorA.Soucin, "Součin")
        ];

        public List<Volba<MetodaDefuzzifikace>> MetodyDefuzzifikace { get; } =
        [
            new(MetodaDefuzzifikace.COG, "COG · Těžiště"),
            new(MetodaDefuzzifikace.FOM, "FOM · První maximum"),
            new(MetodaDefuzzifikace.MOM, "MOM · Průměrné maximum"),
            new(MetodaDefuzzifikace.LOM, "LOM · Poslední maximum")
        ];

        public HlavniOknoViewModel(FuzzyInferencniSystem inferencniSystem)
        {
            this.inferencniSystem = inferencniSystem;
            foreach (var vstup in new[] { KoncentraceCO2, Teplota, PocetOsob })
            {
                vstup.HodnotaZmenena += (_, _) => Prepocitej();
            }

            Prepocitej();
        }

        public VstupViewModel KoncentraceCO2 { get; } = new(BazeZnalostiVetrani.KoncentraceCO2, 900, krok: 10);
        public VstupViewModel Teplota { get; } = new(BazeZnalostiVetrani.Teplota, 25);
        public VstupViewModel PocetOsob { get; } = new(BazeZnalostiVetrani.PocetOsob, 13);
        public bool JeRozsirenyRezim => Rezim == RezimSystemu.Rozsireny;

        public RezimSystemu Rezim
        {
            get => rezim;
            set
            {
                if (!SetField(ref rezim, value))
                {
                    return;
                }

                OnPropertyChanged(nameof(JeRozsirenyRezim));
                Prepocitej();
            }
        }

        public MetodaInference Inference
        {
            get => metodaInference;
            set 
            {
                if (SetField(ref metodaInference, value))
                {
                    Prepocitej();
                }
            }
        }

        public OperatorA SpojkaA
        {
            get => spojkaA;
            set 
            {
                if (SetField(ref spojkaA, value))
                {
                    Prepocitej();
                }
            }
        }

        public MetodaDefuzzifikace Defuzzifikace
        {
            get => metodaDefuzzifikace;
            set 
            {
                if (SetField(ref metodaDefuzzifikace, value))
                {
                    Prepocitej();
                }
            }
        }

        public double VykonVentilatoruVProcentech => vysledekVetrani.VykonVentilatoruVProcentech;
        public DataGrafuPrislusnosti DataVystupnihoGrafu => new(BazeZnalostiVetrani.VykonVentilatoru, vysledekVetrani.VykonVentilatoruVProcentech, vysledekVetrani.AgregovanaMnozina);
        public string PocetPravidel => $"{vysledekVetrani.AktivniPravidla.Count} z {(JeRozsirenyRezim
            ? BazeZnalostiVetrani.RozsirenaPravidla.Count : BazeZnalostiVetrani.ZakladniPravidla.Count)}";
        public List<RadekPravidla> Pravidla { get; private set; } = new List<RadekPravidla>();

        private void Prepocitej()
        {
            vysledekVetrani = inferencniSystem.Vyhodnot(KoncentraceCO2.Hodnota, Teplota.Hodnota, JeRozsirenyRezim ? PocetOsob.Hodnota : null,
                Inference, SpojkaA, Defuzzifikace);

            KoncentraceCO2.AktualizujPrislusnosti(vysledekVetrani.PrislusnostiCO2);
            Teplota.AktualizujPrislusnosti(vysledekVetrani.PrislusnostiTeploty);
            if (vysledekVetrani.PrislusnostiPoctuOsob is { } prislusnostiPoctuOsob)
            {
                PocetOsob.AktualizujPrislusnosti(prislusnostiPoctuOsob);
            }

            Pravidla = vysledekVetrani.AktivniPravidla.OrderByDescending(aktivace => aktivace.MiraAktivace).ThenBy(aktivace => aktivace.Pravidlo.Cislo)
                .Select(PopisPravidlo).ToList();

            OnPropertyChanged(nameof(VykonVentilatoruVProcentech));
            OnPropertyChanged(nameof(DataVystupnihoGrafu));
            OnPropertyChanged(nameof(Pravidla));
            OnPropertyChanged(nameof(PocetPravidel));
        }

        private static RadekPravidla PopisPravidlo(AktivacePravidla aktivace)
        {
            PravidloVetrani pravidlo = aktivace.Pravidlo;
            string? terminCO2 = BazeZnalostiVetrani.KoncentraceCO2.Terminy[pravidlo.KoncentraceCO2].Nazev.ToLowerInvariant();
            string? terminTeploty = BazeZnalostiVetrani.Teplota.Terminy[pravidlo.Teplota].Nazev.ToLowerInvariant();
            string? terminVykonu = BazeZnalostiVetrani.VykonVentilatoru.Terminy[pravidlo.VykonVentilatoru].Nazev.ToLowerInvariant();

            string podminka = $"JESTLIŽE je koncentrace CO₂ {terminCO2} A v učebně je {terminTeploty}";
            if (pravidlo.PocetOsob is int indexTerminuPoctuOsob)
            {
                string? terminPoctuOsob = BazeZnalostiVetrani.PocetOsob.Terminy[indexTerminuPoctuOsob].Nazev.ToLowerInvariant();
                podminka += indexTerminuPoctuOsob == 1
                    ? " A v učebně je střední počet osob"
                    : $" A v učebně je {terminPoctuOsob} osob";
            }

            return new($"R{pravidlo.Cislo:00}", podminka, $"PAK je výkon ventilátoru {terminVykonu}.", aktivace.MiraAktivace);
        }
    }

    public sealed record Volba<T>(T Hodnota, string Popisek);
    public sealed record RadekPravidla(string Oznaceni, string Podminka, string Zaver, double MiraAktivace);
}