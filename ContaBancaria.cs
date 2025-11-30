using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD__Classes_28._11
{
    public class ContaBancaria
    {
        public string NumeroConta { get; set; }
        public double Saldo { get; set; }
        public double valor { get; set; }



        public void Depositar(double valor)
        {
            Saldo += valor;
            VerSaldo();
        }

      public void Sacar(double valor)
{
    if (valor > Saldo)
    {
        Console.WriteLine("Saldo insuficiente para saque");
        return;
    }

    Saldo -= valor;
    VerSaldo();
}

        public void VerSaldo()
        {
            Console.WriteLine("");
            Console.WriteLine($"O saldo da conta {NumeroConta} é de R${Saldo.ToString("F2")}");
            Console.WriteLine("");
        }
    }
}