using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace solid
{
    internal class NaveDeCombate : NaveEspacial
    {
        public NaveDeCombate(string nome) : base(nome) {}

        public override void Decolar()
        {
            if (NivelCombustivel() == 0) { Console.WriteLine("[SEM COMBUSTÍVEL]"); return; }
            Console.WriteLine($"Iniciando procedimento de decolagem da nave de combate {Nome}...");
            Thread.Sleep(250);
            Console.WriteLine("Ligando turbinas...");
            Thread.Sleep(250);
            Console.WriteLine("Sistema de armamentos on-line...");
            Thread.Sleep(250);
            Console.WriteLine("Contagem regressiva...");
            Thread.Sleep(250);
            Console.WriteLine("3...");
            Thread.Sleep(1000);
            Console.WriteLine("2...");
            Thread.Sleep(1000);
            Console.WriteLine("1...");
            Thread.Sleep(1000);
            Console.WriteLine($"A nave {Nome} alçoou voo para combater seus inimigos com sucesso!");
        }
    }
}
