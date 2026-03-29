using System;
class Program
{
    static void Main()
    {
        int[] vet = new int[15];
        for (int i = 0; i < 15; i++)
        {
            vet[i] = int.Parse(Console.ReadLine());
        }
        for (int i = 0; i < 15; i += 2)
        {
            Console.WriteLine(vet[i]);
        }
    }
}