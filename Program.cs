using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solid
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<NaveEspacial> naves = new List<NaveEspacial>();
            PainelDeControle.ExibirStatusDaFrota(naves);
            naves.Add(new NaveDeCarga("Zepelim Espacial"));
            naves.Add(new NaveDeLuxo("Cruzeiro Groovy"));
            naves.Add(new NaveDeCombate("X-Wing"));
            naves.Add(new NaveExploradora("USS Enterprise"));
            PainelDeControle.ExibirStatusDaFrota(naves);
            foreach (var nave in naves)
            {
                nave.Abastecer(100);
                CentralDeDocas.AutorizarDecolagem(nave);
            }
        }
    }
}
