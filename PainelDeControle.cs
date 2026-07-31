using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solid
{
    internal static class PainelDeControle
    {
        public static void ExibirStatusDaFrota(IEnumerable<NaveEspacial> naves)
        {
            Console.WriteLine("***** STATUS DA FROTA *****");
            if (naves.Count() <= 0) Console.WriteLine("[FROTA VAZIA]");
            else
            {
                foreach (var item in naves)
                {
                    Console.WriteLine($"[NAVE]: {item.Nome} | [COMBUSTÍVEL]: {item.NivelCombustivel()}l");
                }
            }
            Console.WriteLine("***************************");
            Console.ReadKey();
        }
    }
}
