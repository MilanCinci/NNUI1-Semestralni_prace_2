using NNUI1_Semestralni_prace_2.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup.Localizer;
using System.Windows.Media;

namespace NNUI1_Semestralni_prace_2.Views
{
    public class GrafPrislusnosti : FrameworkElement
    {
        public static readonly DependencyProperty DataGrafuProperty = DependencyProperty.Register(
        nameof(DataGrafu), typeof(DataGrafuPrislusnosti), typeof(GrafPrislusnosti),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        private static CultureInfo Lokalizace = CultureInfo.GetCultureInfo("cs-CZ");
        private static Typeface Pismo = new Typeface("Segoe UI");
        private static Brush StetecTextu = VytvorStetec(0x4C5C55);
        private static Brush StetecZvyrazneni = VytvorStetec(0x007658);
        private static Brush StetecVyplne = VytvorStetec(0xB7E6D4, 150);
        private static Pen PeroMrizky = VytvorPero(VytvorStetec(0xE0E8E3), 1);
        private static Pen PeroOsy = VytvorPero(VytvorStetec(0x9EAEA4), 1);
        private static Pen PeroZnacky = VytvorPero(VytvorStetec(0x243B34), 1.4, DashStyles.Dash);
        private static Pen PeroAgregace = VytvorPero(StetecZvyrazneni, 2.8);
        private static Pen[] PeraTerminu = VytvorPeraTerminu(vystup: false);
        private static Pen[] PeraVystupnichTerminu = VytvorPeraTerminu(vystup: true);

        private const int MinSirkaGrafu = 126;
        private const int MinVyskaGrafu = 54;
        private const double PoziceLevehoOkrajeVPixelech = 32.0;
        private const double PozicePravehoOkrajeVPixelech = 26;
        private const double PoziceDolnihoOkrajeVPixelech = 24;

        public DataGrafuPrislusnosti? DataGrafu
        {
            get => (DataGrafuPrislusnosti?)GetValue(DataGrafuProperty);
            set => SetValue(DataGrafuProperty, value);
        }

        protected override void OnRender(DrawingContext kontext)
        {
            base.OnRender(kontext);
            if (DataGrafu is not { } dataGrafu || ActualWidth < MinSirkaGrafu || ActualHeight < MinVyskaGrafu)
            {
                return;
            }

            bool jeVystupniGraf = dataGrafu.AgregovanaMnozina != null;
            double levyOkraj = PoziceLevehoOkrajeVPixelech;
            double pravyOkraj = ActualWidth - PozicePravehoOkrajeVPixelech;
            double horniOkraj = jeVystupniGraf ? 18.0 : 10.0;
            double dolniOkraj = ActualHeight - PoziceDolnihoOkrajeVPixelech;
            JazykovaPromenna promenna = dataGrafu.Promenna;
            double rozsah = promenna.Maximum - promenna.Minimum;
            double pixelyNaDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;

            double PrevedSouradniciX(double hodnota) => levyOkraj + (hodnota - promenna.Minimum) / rozsah * (pravyOkraj - levyOkraj);
            double PrevedSouradniciY(double stupen) => dolniOkraj - stupen * (dolniOkraj - horniOkraj);
            Point PrevedBod(BodFuzzyMnoziny bod) => new(PrevedSouradniciX(bod.X), PrevedSouradniciY(bod.Stupen));

            foreach (double stupen in new[] { 0.0, 0.5, 1.0 })
            {
                double y = PrevedSouradniciY(stupen);
                kontext.DrawLine(stupen == 0 ? PeroOsy : PeroMrizky, new(levyOkraj, y), new(pravyOkraj, y));
                Popisek(stupen.ToString("0.#", Lokalizace), levyOkraj - 5, y - 7, TextAlignment.Right);
            }

            Popisek("μ", 0, horniOkraj - 7, TextAlignment.Left);
            double pocetDilku = promenna == BazeZnalostiVetrani.PocetOsob ? 5 : 4;
            for (int dilek = 0; dilek <= pocetDilku; dilek++)
            {
                double hodnotaX = promenna.Minimum + rozsah * dilek / pocetDilku;
                double x = PrevedSouradniciX(hodnotaX);
                kontext.DrawLine(PeroMrizky, new(x, horniOkraj), new(x, dolniOkraj));
                kontext.DrawLine(PeroOsy, new(x, dolniOkraj), new(x, dolniOkraj + 3));
                Popisek(hodnotaX.ToString("0.#", Lokalizace), x, dolniOkraj + 4, TextAlignment.Center);
            }

            Pen[] pera = jeVystupniGraf ? PeraVystupnichTerminu : PeraTerminu;
            for (int i = 0; i < promenna.Terminy.Count; i++)
            {
                kontext.DrawGeometry(null, pera[i], VytvorGeometrii(promenna.Terminy[i].Funkce.Body, sVyplni: false));
            }

            if (dataGrafu.AgregovanaMnozina is { } agregovanaMnozina)
            {
                kontext.DrawGeometry(StetecVyplne, null, VytvorGeometrii(agregovanaMnozina.Body, sVyplni: true));
                kontext.DrawGeometry(null, PeroAgregace, VytvorGeometrii(agregovanaMnozina.Body, sVyplni: false));
            }

            double souradniceZnackyX = PrevedSouradniciX(dataGrafu.PolohaZnacky);
            kontext.DrawLine(PeroZnacky, new(souradniceZnackyX, horniOkraj), new(souradniceZnackyX, dolniOkraj));
            if (dataGrafu.AgregovanaMnozina is { } vystup)
            {
                kontext.DrawEllipse(StetecZvyrazneni, VytvorPero(Brushes.White, 1.6),
                    new(souradniceZnackyX, PrevedSouradniciY(vystup.StupenPro(dataGrafu.PolohaZnacky))), 4.4, 4.4);
            }

            else
            {
                for (int i = 0; i < promenna.Terminy.Count; i++)
                {
                    double stupen = promenna.Terminy[i].Funkce.StupenPro(dataGrafu.PolohaZnacky);
                    if (stupen > 0)
                    {
                        kontext.DrawEllipse(pera[i].Brush, null, new(souradniceZnackyX, PrevedSouradniciY(stupen)), 2.9, 2.9);
                    }
                }
            }

            StreamGeometry VytvorGeometrii(IReadOnlyList<BodFuzzyMnoziny> body, bool sVyplni)
            {
                StreamGeometry geometrie = new StreamGeometry();
                using (var cesta = geometrie.Open())
                {
                    cesta.BeginFigure(sVyplni ? new(PrevedSouradniciX(body[0].X), dolniOkraj) : PrevedBod(body[0]), sVyplni, sVyplni);
                    cesta.PolyLineTo(body.Skip(sVyplni ? 0 : 1).Select(PrevedBod).ToArray(), true, false);
                    if (sVyplni)
                    {
                        cesta.LineTo(new(PrevedSouradniciX(body[^1].X), dolniOkraj), true, false);
                    }
                }

                geometrie.Freeze();
                return geometrie;
            }

            void Popisek(string text, double x, double y, TextAlignment zarovnani)
            {
                FormattedText popisek = new FormattedText(text, Lokalizace, FlowDirection.LeftToRight, Pismo,
                    jeVystupniGraf ? 11 : 10, StetecTextu, pixelyNaDip);
                double posun;
                switch (zarovnani)
                {
                    case TextAlignment.Right:
                        posun = popisek.Width;
                        break;

                    case TextAlignment.Center:
                        posun = popisek.Width / 2;
                        break;

                    default:
                        posun = 0;
                        break;
                }
                
                kontext.DrawText(popisek, new Point(x - posun, y));
            }
        }

        private static Pen[] VytvorPeraTerminu(bool vystup)
        {
            int[]? barvy = new[] { 0xA33825, 0x28638A, 0x6A4D92 };
            return barvy.Select(barva => VytvorPero(VytvorStetec(barva), vystup ? 1.55 : 1.9,
                vystup ? DashStyles.Dash : null)).ToArray();
        }

        private static SolidColorBrush VytvorStetec(int barva, byte kryti = 255)
        {
            SolidColorBrush stetec = new SolidColorBrush(Color.FromArgb(kryti, (byte)(barva >> 16), (byte)(barva >> 8), (byte)barva));
            stetec.Freeze();
            return stetec;
        }

        private static Pen VytvorPero(Brush stetec, double tloustka, DashStyle? carkovani = null)
        {
            Pen pero = new Pen(stetec, tloustka);
            if (carkovani != null)
            {
                pero.DashStyle = carkovani;
            }

            pero.Freeze();
            return pero;
        }
    }
}
