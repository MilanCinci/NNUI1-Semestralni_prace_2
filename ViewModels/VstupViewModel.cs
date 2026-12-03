using NNUI1_Semestralni_prace_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNUI1_Semestralni_prace_2.ViewModels
{
    public class VstupViewModel(JazykovaPromenna promenna, double vychoziHodnota, double krok = 1) : BaseViewModel
    {
        private double hodnota = vychoziHodnota;
        private List<PrislusnostTerminu> prislusnosti = new List<PrislusnostTerminu>();

        public JazykovaPromenna Promenna { get; } = promenna;
        public double Krok { get; } = krok;
        public double VelkyKrok => 5 * Krok;
        public event EventHandler? HodnotaZmenena;

        public double Hodnota
        {
            get => hodnota;
            set
            {
                if (!SetField(ref hodnota, value))
                {
                    return;
                }

                OnPropertyChanged(nameof(DataGrafu));
                HodnotaZmenena?.Invoke(this, EventArgs.Empty);
            }
        }

        public List<PrislusnostTerminu> Prislusnosti
        {
            get => prislusnosti;
            private set
            {
                SetField(ref prislusnosti, value);
            }
        }

        public DataGrafuPrislusnosti DataGrafu => new(Promenna, Hodnota);

        public void AktualizujPrislusnosti(IReadOnlyList<double> prislusnosti)
            => Prislusnosti = Promenna.Terminy.Select((termin, poradi) =>
                new PrislusnostTerminu(termin.Nazev, poradi, prislusnosti[poradi])).ToList();
    }

    public sealed record PrislusnostTerminu(string Nazev, int Poradi, double Stupen);
}
