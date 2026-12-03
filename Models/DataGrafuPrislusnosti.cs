using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNUI1_Semestralni_prace_2.Models
{
    public record DataGrafuPrislusnosti(JazykovaPromenna Promenna, double PolohaZnacky, FunkcePrislusnosti? AgregovanaMnozina = null)
    {
    }
}
