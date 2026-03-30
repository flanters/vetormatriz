namespace vm4
{
    using System;

    class Program
    {
        static void Main()
        {
            int[,] matriz = new int[5, 5];
            int contador = 1;

            // 1. Preenchendo a matriz de 1 a 25
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matriz[i, j] = contador++;
                }
            }

            // 2. Exibindo a Diagonal Principal (0,0 | 1,1 | 2,2 | 3,3 | 4,4)
            Console.WriteLine("--- Diagonal Principal ---");
            for (int i = 0; i < 5; i++)
            {
                Console.Write(matriz[i, i] + " ");
            }

            // 3. Exibindo a Diagonal Secundária (0,4 | 1,3 | 2,2 | 3,1 | 4,0)
            Console.WriteLine("\n\n--- Diagonal Secundária ---");
            for (int i = 0; i < 5; i++)
            {
                // A soma dos índices i + j sempre será 4 em uma matriz 5x5
                Console.Write(matriz[i, 4 - i] + " ");
            }

            Console.WriteLine();
        }
    }

}
