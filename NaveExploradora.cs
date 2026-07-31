using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace solid
{
    internal class NaveExploradora : NaveEspacial, ITeletransportavel
    {
        public NaveExploradora(string nome) : base(nome)
        {
        }

        public override void Decolar()
        {
            if (NivelCombustivel() == 0) { Console.WriteLine("[SEM COMBUSTÍVEL]"); return; }
            Console.WriteLine($"Iniciando procedimento de decolagem da nave exploradora {Nome}...");
            Thread.Sleep(250);
            Console.WriteLine("Ligando turbinas...");
            Thread.Sleep(250);
            Console.WriteLine("Scanners de vida alienígena on-line...");
            Thread.Sleep(250);
            Console.WriteLine("Contagem regressiva...");
            Thread.Sleep(250);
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
            Console.WriteLine($"A nave {Nome} alçoou voo para iniciar sua exploração da fronteira final com sucesso!");
        }

        public void Teletransportar(string destino) => Console.WriteLine($"A nave exporadora {Nome} se teletransportou para {destino} para continuar sua exploração da fronteira final.");
    }
}
