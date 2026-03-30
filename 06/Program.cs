using System;

class Ex6
{
    static char[,] tabuleiro = new char[3, 3];

    static void Main()
    {
        int jogadas = 0;
        char jogador;

        Inicializar();

        while (jogadas < 9)
        {
            Console.Clear();
            Exibir();

            jogador = (jogadas % 2 == 0) ? 'X' : 'O';
            Console.WriteLine($"\nJogador {jogador}, informe linha e coluna (0 a 2):");

            int linha = int.Parse(Console.ReadLine());
            int coluna = int.Parse(Console.ReadLine());

            if (tabuleiro[linha, coluna] == ' ')
            {
                tabuleiro[linha, coluna] = jogador;
                jogadas++;

                if (VerificarVitoria(jogador))
                {
                    Console.Clear();
                    Exibir();
                    Console.WriteLine($"\nJogador {jogador} venceu!");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Posição ocupada!");
                Console.ReadKey();
            }
        }

        Console.Clear();
        Exibir();
        Console.WriteLine("\nEmpate!");
    }

    static void Inicializar()
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                tabuleiro[i, j] = ' ';
    }

    static void Exibir()
    {
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"{tabuleiro[i, 0]} | {tabuleiro[i, 1]} | {tabuleiro[i, 2]}");
        }
    }

    static bool VerificarVitoria(char j)
    {
        for (int i = 0; i < 3; i++)
        {
            if (tabuleiro[i, 0] == j && tabuleiro[i, 1] == j && tabuleiro[i, 2] == j)
                return true;

            if (tabuleiro[0, i] == j && tabuleiro[1, i] == j && tabuleiro[2, i] == j)
                return true;
        }

        if (tabuleiro[0, 0] == j && tabuleiro[1, 1] == j && tabuleiro[2, 2] == j)
            return true;

        if (tabuleiro[0, 2] == j && tabuleiro[1, 1] == j && tabuleiro[2, 0] == j)
            return true;

        return false;
    }
}