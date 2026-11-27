using System;

class Program
{
static void Adicao(double n1, double n2)
{
double resultado = n1 + n2;
Console.WriteLine("Resultado: " + resultado);
}

static void Subtracao(double n1, double n2)
{
double resultado = n1 - n2;
Console.WriteLine("Resultado: " + resultado);
}

static void Multiplicacao(double n1, double n2)
{
double resultado = n1 * n2;
Console.WriteLine("Resultado: " + resultado);
}

static void Divisao(double n1, double n2)
{
    if (n2 == 0)
{
Console.ForegroundColor = ConsoleColor.Red;                     
Console.WriteLine("Erro! Não é possível dividir por zero.");
Console.ResetColor();
}
else
{
double resultado = n1 / n2;
Console.WriteLine("Resultado: " + resultado);
}
}

static void Main()
{
int opcao;

do
{
Console.WriteLine("\nCalculadora");
Console.WriteLine("1 - Adição");
Console.WriteLine("2 - Subtração");
Console.WriteLine("3 - Multiplicação");
Console.WriteLine("4 - Divisão");
Console.WriteLine("0 - Sair");
Console.Write("\nOpção: ");

opcao = int.Parse(Console.ReadLine());

if (opcao >= 1 && opcao <= 4)
{
    Console.Write("Digite o primeiro número: ");
double num1 = double.Parse(Console.ReadLine());

Console.Write("Digite o segundo número: ");
double num2 = double.Parse(Console.ReadLine());

switch (opcao)
{
case 1:
Adicao(num1, num2);
break;

case 2:
Subtracao(num1, num2);
break;

case 3:
Multiplicacao(num1, num2);
break;

case 4:
Divisao(num1, num2);
break;
}
}
else if (opcao != 0)
{
Console.WriteLine("Opção inválida!");
}

} while (opcao != 0);

Console.WriteLine("Calculadora encerrada!");
}
}
