using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD__Classes_28._11
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

        public void ExibirDados()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Idade: {Idade}");
        }
    }
}