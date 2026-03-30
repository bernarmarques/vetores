using System;

class Ex1
{
    static void Main()
    {
        int[] vetor = new int[15];

        Console.WriteLine("Digite 15 números:");
        for (int i = 0; i < 15; i++)
        {
            vetor[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nValores nas posições pares:");
        for (int i = 0; i < 15; i += 2)
        {
            Console.WriteLine($"Posição {i}: {vetor[i]}");
        }
    }
}