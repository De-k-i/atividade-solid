using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace solid
{
    internal class NaveDeCarga : NaveEspacial
    {
        public NaveDeCarga(string nome) : base(nome) {}

        public override void Decolar()
        {
            if (NivelCombustivel() == 0) { Console.WriteLine("[SEM COMBUSTÍVEL]"); return; }
            Console.WriteLine($"Iniciando procedimento de decolagem da nave de carga {Nome}...");
            Thread.Sleep(5000);
            Console.WriteLine("Ligando turbinas...");
            Thread.Sleep(5000);
            Console.WriteLine("Contagem regressiva...");
            Thread.Sleep(3000);
            Console.WriteLine("10...");
            Thread.Sleep(1000);
            Console.WriteLine("9...");
            Thread.Sleep(1000);
            Console.WriteLine("8...");
            Thread.Sleep(1000);
            Console.WriteLine("7...");
            Thread.Sleep(1000);
            Console.WriteLine("6...");
            Thread.Sleep(1000);
            Console.WriteLine("5...");
            Thread.Sleep(1000);
            Console.WriteLine("4...");
            Thread.Sleep(1000);
            Console.WriteLine("3...");
            Thread.Sleep(1000);
            Console.WriteLine("2...");
            Thread.Sleep(1000);
            Console.WriteLine("1...");
            Thread.Sleep(1000);
            Console.WriteLine($"A nave {Nome} alçoou voo com sua carga pesada com sucesso!");
        }
    }
}
