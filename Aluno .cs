using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace EAD__Classes_28._11
{
    public class Aluno 
    {
        public string Nome3 {get;set;} 

        public double nota {get;set;}

        public double nota2 {get;set;}

        public double media {get;set;}

        public void CalcularMedia()
        {
             media = (nota+nota2) / 2;
            Console.WriteLine($"A media do(a) aluno(a) {Nome3} é de {media}");

        }

        public void VerificarSituação()
        {
            if(media >= 7)
            {
                Console.WriteLine("O(a) aluno(a) está aprovado(a)");

            }
            else if( media == 6)
            {
                Console.WriteLine("O(a) aluno(a) está de recuperação");
            }
            else
            {
                Console.WriteLine("O(a) aluno(a) está reprovado(a)");
            }
        }
    }
}