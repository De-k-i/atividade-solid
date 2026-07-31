using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solid
{
    internal class NaveModoFesta : NaveDeLuxo
    {
        public NaveModoFesta(string nome) : base(nome)
        {
        }
        /*
         * Primeiro problema é que não dá pra dar override no método da classe NaveDeLuxo porque ele não é virtual e nem abstract
         * Assim, precisaria ser modificada a classe NaveDeLuxo para que ele deixe de herdar de NaveEspacial ou implemente outro método abastecer
         * Outro problema é que o método Abastecer não está utilizando o valor passado como parâmetro então ele sempre enche o tanque da nave
         * Isso pode causar problemas caso seja implementada alguma funcionalidade envolvendo enchimento parcial e validação do nível de combustível
         * Para resolver esses problemas eu faria NaveModoFesta implementar um método diverso que não dá override em nenhum da classe base
         * Poderia ter um método EncherTanqueParaFesta() que abastece 100
         * Assim, qualquer parte do programa que chamar o método abastecer da classe base funcionará normalmente
         * Da mesma forma, caso o programa queira chamar especificamente o método dessa classe, também funcionará
         */
        public void EncherTanqueModoFesta()
        {
            base.Abastecer(100);
        }
    }

}
