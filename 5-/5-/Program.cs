using System;
class Program
{
    static void Main()
    {
        string[] Nome = new string[10];
        string[] Resultado = new string[10];
        double[,] Nota = new double[10, 3];
        double[] Media = new double[10];
        double Calculo = 0;

        for (int i = 0; i < 10; i++)
        {
            Nome[i] = Console.ReadLine();
        }
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Aluno {Nome[i]}");
            for (int j = 0; j < 3; j++)
            {
                Nota[i, j] = double.Parse(Console.ReadLine());
                Calculo += Nota[i, j];
            }
            Media[i] = Calculo / 3;
            Calculo = 0;
            if (Media[i] >= 7) Resultado[i] = "Aprovado";
            else Resultado[i] = "Reprovado";
        }
        for (int i = 0; i < 10;i++)
        {
            if (Resultado[i] == "Aprovado")
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Aluno {Nome[i]}, Notas {Nota[i, 0]} - {Nota[i, 1]} - {Nota[i, 2]} Media {Media[i]} aprovado");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Aluno {Nome[i]}, Notas {Nota[i, 0]} - {Nota[i, 1]} - {Nota[i, 2]} Media {Media[i]} reprovado");
            }
        }
    }
}