//ATIVIDADE 1
using EAD__Classes_28._11;

Pessoa pessoa = new Pessoa();
Console.WriteLine($"Informe o seu nome");
pessoa.Nome = Console.ReadLine();
Console.WriteLine("");
Console.WriteLine($"Informe sua idade");
pessoa.Idade = int.Parse(Console.ReadLine());

pessoa.ExibirDados();
Console.WriteLine("");

//ATIVIDADE 2

ContaBancaria contaBancaria = new ContaBancaria();
int escolha =0;

Console.WriteLine("Informe o numero da conta de três digitos");
contaBancaria.NumeroConta= Console.ReadLine();

while(escolha != 4){

Console.WriteLine("");
Console.WriteLine("Escolha a opção que você deseja");
Console.WriteLine("1. Ver saldo");
Console.WriteLine("2. Depositar");
Console.WriteLine("3. Sacar");
Console.WriteLine("4. Sair");
Console.WriteLine("");

Console.Write("Opção: ");
escolha = int.Parse(Console.ReadLine());

if (escolha == 1)
{
    contaBancaria.VerSaldo();
    Console.WriteLine("");
}
else if (escolha == 2)
{
     Console.WriteLine("");

    Console.WriteLine("Informe o valor que você deseja depositar");
    double valor = double.Parse(Console.ReadLine());
   contaBancaria.Depositar(valor);
}
else if (escolha == 3)
{
    Console.WriteLine("Informe o valor que você deseja sacar");
    double valor = double.Parse(Console.ReadLine());
    contaBancaria.Sacar(valor);
}

}

//ATIVIDADE 3

Calculadora calculadora = new Calculadora();
int escolha2 = 0;

while (escolha2 != 5)
{

    Console.WriteLine("");
    Console.WriteLine("Escolha a opção que você deseja");
    Console.WriteLine("1. Somar");
    Console.WriteLine("2. Subtrair");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Sair");
    Console.WriteLine("");

    Console.Write("Opção: ");
    escolha2 = int.Parse(Console.ReadLine());
    if (escolha2 == 5)
        break;

    Console.WriteLine("Informe o primeiro número");
    Console.Write("Numero 1: ");
    int a = int.Parse(Console.ReadLine());

    Console.WriteLine("Informe o segundo número da operação");
    Console.Write("Numero 2: ");
    int b = int.Parse(Console.ReadLine());

    if (escolha2 == 1)
    {
        calculadora.Somar(a, b);
    }
    else if (escolha2 == 2)
    {
        calculadora.Subtrair(a, b);
    }
    else if (escolha2 == 3)
    {
        calculadora.Multiplicar(a, b);
    }
    else if (escolha2 == 4)
    {
        calculadora.Dividir(a, b);
    }

}

//ATIVIDADE 4 

Produto produto = new Produto();

Console.WriteLine("Informe os dados do produto");
Console.Write("Nome: ");
produto.Nome2 = Console.ReadLine();
Console.Write("Preço: ");
produto.Preço = double.Parse(Console.ReadLine());
Console.Write("Quantidade: ");
produto.Quantidade = int.Parse(Console.ReadLine());

Console.WriteLine("");

produto.CalcularTotal();

//ATIVIDADE 5

Aluno aluno = new Aluno();
Console.WriteLine(" ");

Console.WriteLine("Informe o nome do aluno");
aluno.Nome3 =Console.ReadLine();
Console.WriteLine(" ");

Console.WriteLine("As notas dele(a) são: ");
Console.Write("Nota 1: ");
aluno.nota=double.Parse(Console.ReadLine());
Console.Write("Nota 2: ");
aluno.nota2=double.Parse(Console.ReadLine());

aluno.CalcularMedia();

Console.WriteLine("");
aluno.VerificarSituação();