using System;

class Ex2
{
    static void Main()
    {
        string[] nomes = new string[10];
        double[] precos = new double[10];

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Nome do produto: ");
            nomes[i] = Console.ReadLine();

            Console.Write("Preço: ");
            precos[i] = double.Parse(Console.ReadLine());
        }

        Console.Write("\nDigite o valor máximo: ");
        double valor = double.Parse(Console.ReadLine());

        Console.WriteLine("\nProdutos até o valor informado:");
        for (int i = 0; i < 10; i++)
        {
            if (precos[i] <= valor)
            {
                Console.WriteLine($"{nomes[i]} - R$ {precos[i]}");
            }
        }
    }
}