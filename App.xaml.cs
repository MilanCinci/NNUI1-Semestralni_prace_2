using NNUI1_Semestralni_prace_2.Models;
using NNUI1_Semestralni_prace_2.ViewModels;
using System.Configuration;
using System.Data;
using System.Windows;

namespace NNUI1_Semestralni_prace_2
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs argumenty)
        {
            try
            {
                base.OnStartup(argumenty);

                MainWindow = new HlavniOknoView
                {
                    DataContext = new HlavniOknoViewModel(new FuzzyInferencniSystem())
                };

                MainWindow.Show();
            }

            catch (System.Exception chyba)
            {
                MessageBox.Show(
                    chyba.ToString(),
                    "Chyba při spuštění aplikace",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(1);
            }
        }
    }
}
