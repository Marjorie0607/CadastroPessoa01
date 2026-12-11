using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoas
{
    public class Cliente : Pessoa

    {
        public string CodigoCliente;
        public void ExibirDadosClientes()
        {
            Console.WriteLine("Codigo do cliente: " + CodigoCliente);
            Apresentar();

        }
    }
}
