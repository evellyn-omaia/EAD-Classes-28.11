using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD__Classes_28._11
{
    public class Produto
    {
        public string Nome2 {get;set;}
        public double Preço {get;set;}
        public int Quantidade {get;set;}

        public void CalcularTotal()
        {
           Preço  *= Quantidade;
           Console.WriteLine($"O valor total dos produtos é R${Preço.ToString("F2")}");
        }
    }
}