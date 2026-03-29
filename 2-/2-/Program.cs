using System;
class Program
{
    static void Main()
    {
        string[] Prod = new string[10];
        int[] Valor = new int[10];
        int Pesquisa;
        Console.WriteLine("Produtos");
        for (int i = 0; i < 10; i++)
        {
            Prod[i] = Console.ReadLine().ToUpper();
        }
        for (int i = 0;i < 10; i++)
        {
            Console.WriteLine($"Valor do produto {Prod[i]}");
            Valor[i] = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("Qual o valor maximo:");
        Pesquisa = int.Parse(Console.ReadLine());
        for (int i = 0; i < 10; i++)
        {
            if (Pesquisa >= Valor[i])
            {
                Console.WriteLine($"{Prod[i]} R${Valor[i]}");
            }
        }
    }
}