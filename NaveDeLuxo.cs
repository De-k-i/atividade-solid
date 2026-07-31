using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace solid
{
    internal class NaveDeLuxo : NaveEspacial, ITeletransportavel
    {
        public NaveDeLuxo(string nome) : base(nome) {}

        public override void Decolar()
        {
            if (NivelCombustivel() == 0) { Console.WriteLine("[SEM COMBUSTÍVEL]"); return; }
            Console.WriteLine($"Iniciando procedimento de decolagem da nave de luxo {Nome}...");
            Thread.Sleep(1000);
            Console.WriteLine("Ligando turbinas...");
            Thread.Sleep(1000);
            Console.WriteLine("Sistemas de som e de luzes on-line...");
            Thread.Sleep(1000);
            Console.WriteLine("Contagem regressiva...");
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
            Console.WriteLine($"A nave {Nome} alçoou voo com um som groovy e show de luzes com sucesso!");
        }

        public void Teletransportar(string destino) => Console.WriteLine($"A nave de luxo {Nome} se teletransportou para {destino} com um som groovy e show de luzes.");
        
    }
}
