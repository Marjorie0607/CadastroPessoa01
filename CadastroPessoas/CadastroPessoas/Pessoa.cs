using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoas
{
    public abstract class Pessoa
    {
        public string Nome;
        public int Idade;

        public Pessoa(string nome, int Idade)
        {
            Nome = nome;
            Idade = Idade;
        }

        public void Apresentar()
        {
            Console.WriteLine("Nome:  " + Nome);
            Console.WriteLine("Idade: " + Idade);
        }
    }
}
