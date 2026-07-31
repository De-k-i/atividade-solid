using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solid
{
    internal abstract class NaveEspacial
    {
        private string _nome;
        private int _combustivel;

        public string Nome
        {
            get => _nome;
            set {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nome inválido.");
                _nome = value;
            }
        }

        protected NaveEspacial(string nome)
        {
            Nome = nome;
            _combustivel = 0;
        }

        public void Abastecer(int quantidade)
        {
            if (_combustivel + quantidade > 100) 
            {
                _combustivel = 100;
                Console.WriteLine($"Quantidade de combustível excedeu a capacidade do tanque. Tanque cheio e excesso retido.");
                return; 
            };
            _combustivel += quantidade;
            Console.WriteLine($"Nave {Nome} abastecida em {quantidade} litros. [COMBUSTÍVEL]: {NivelCombustivel()}l");
        }

        public int NivelCombustivel() => _combustivel;

        public abstract void Decolar();
    }
}
