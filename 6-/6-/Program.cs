using System;
class Program
{
    static void Main()
    {
        char[,] Tabuleiro = new char[3, 3];
        int L, C;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Tabuleiro[i, j] = '-';
            }
        }
        for (int i = 0; i < 9; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                for (int k = 0; k < 3; k++)
                {
                    if (k == 2) Console.WriteLine(Tabuleiro[j, k]);
                    else Console.Write(Tabuleiro[j, k]);
                }
            }
            if (i % 2 == 0)
            {
                while (true)
                {
                    Console.WriteLine("Jogador 1");
                    Console.WriteLine("Digite a Linha(0 à 2)");
                    L = int.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a Coluna(0 à 2)");
                    C = int.Parse(Console.ReadLine());
                    if (Tabuleiro[L, C] == '-')
                    {
                        Tabuleiro[L, C] = 'X';
                        break;
                    }
                    else Console.WriteLine("Espaço já foi preenchido");
                }
            }
            else
            {
                while (true)
                {
                    Console.WriteLine("Jogador 2");
                    Console.WriteLine("Digite a Linha(0 à 2)");
                    L = int.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a Coluna(0 à 2)");
                    C = int.Parse(Console.ReadLine());
                    if (Tabuleiro[L, C] == '-')
                    {
                        Tabuleiro[L, C] = 'O';
                        break;
                    }
                    else Console.WriteLine("Espaço já foi preenchido");
                }
            }
            for (int j = 0; j < 3; j++)
            {
                if (Tabuleiro[j, 0] == Tabuleiro[j, 1] && Tabuleiro[j, 1] == Tabuleiro[j, 2] && Tabuleiro[j, 0] != '-')
                {
                    for (int m = 0; m < 3; m++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (k == 2) Console.WriteLine(Tabuleiro[m, k]);
                            else Console.Write(Tabuleiro[m, k]);
                        }
                    }
                    Console.WriteLine("Linha");
                    return;
                }
                if (Tabuleiro[0, j] == Tabuleiro[1, j] && Tabuleiro[1, j] == Tabuleiro[2, j] && Tabuleiro[0, j] != '-')
                {
                    for (int m = 0; m < 3; m++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (k == 2) Console.WriteLine(Tabuleiro[m, k]);
                            else Console.Write(Tabuleiro[m, k]);
                        }
                    }
                    Console.WriteLine("Coluna");
                    return;
                }
            }
            if (Tabuleiro[0, 0] == Tabuleiro[1, 1] && Tabuleiro[1, 1] == Tabuleiro[2, 2] && Tabuleiro[0, 0] != '-')
            {
                for (int j = 0; j < 3; j++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == 2) Console.WriteLine(Tabuleiro[j, k]);
                        else Console.Write(Tabuleiro[j, k]);
                    }
                }
                Console.WriteLine("Diagonal");
                return;
            }
            if (Tabuleiro[0, 2] == Tabuleiro[1, 1] && Tabuleiro[1, 1] == Tabuleiro[2, 0] && Tabuleiro[0, 2] != '-')
            {
                for (int j = 0; j < 3; j++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == 2) Console.WriteLine(Tabuleiro[j, k]);
                        else Console.Write(Tabuleiro[j, k]);
                    }
                }
                Console.WriteLine("Diagonal");
                return;
            }
        }
    }
}