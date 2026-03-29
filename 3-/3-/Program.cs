using System;
class Program
{
    static void Main()
    {
        int[,] Matrix = new int[5, 3];
        int[] Soma = new int[5];
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Matrix[i,j] = int.Parse(Console.ReadLine());
                Soma[i] += Matrix[i, j];
            }
        }
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(Soma[i]);
        }
    }
}