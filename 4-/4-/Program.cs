using System;
class Program
{
    static void Main()
    {
        int[,] Matrix = new int[5, 5];
        int[] Caixa1 = new int[5];
        int[] Caixa2 = new int[5];
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Matrix[i, j] = int.Parse(Console.ReadLine());
                if (i == j) Caixa1[i] = Matrix[i, j];
                if (i + j == 4) Caixa2[i] = Matrix[i, j];
            }
        }
        Console.WriteLine("Primeira Diagonal");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(Caixa1[i]);
        }
        Console.WriteLine("Segunda Diagonal");
        for(int i = 0;i < 5; i++)
        {
            Console.WriteLine(Caixa2[i]);
        }
    }
}