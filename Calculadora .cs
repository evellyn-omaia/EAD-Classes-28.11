using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD__Classes_28._11
{
    public class Calculadora 
    {

        public void Somar(int a,int b)
        {
           double soma= a + b;
            Console.WriteLine($"A soma dos números informados é de: {soma}");
        }

        public void Subtrair(int a, int b)
        {
            double sub = a-b;
             Console.WriteLine($"A Subtração dos números informados é de: {sub}");
        }

        public void Multiplicar(int a, int b)
        {
            double mult = a* b;
            Console.WriteLine($"A Multiplicação dos números informados é de: {mult}"); 
        }

        public void Dividir(int a, int b)
        {
            if(b == 0)
            {
                Console.WriteLine(" 0 não pode ser o divisor");
                return;
            }
            else
            {
                 double div = a/b;
             Console.WriteLine($"A Divisão dos números informados é de: {div.ToString("F2")}");
            }
           
        }
    }
}