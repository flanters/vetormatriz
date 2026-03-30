namespace exerciciosvm
{
    using System;

    class Program
    {
        static void Main()
        {
            // Criando o vetor de 15 posições
            int[] numeros = new int[15];

            // Lendo os dados do usuário
            for (int i = 0; i < 15; i++)
            {
                Console.Write($"Digite o número para a posição {i}: ");
                numeros[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n--- Números nas posições pares (Índices 0, 2, 4...) ---");

            // Exibindo apenas os valores nos índices pares
            for (int i = 0; i < 15; i++)
            {
                if (i % 2 == 0) // Verifica se o ÍNDICE é par
                {
                    Console.WriteLine($"Posição [{i}]: {numeros[i]}");
                }
            }
        }
    }

}
