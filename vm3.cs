namespace vm3
{
    using System;

    class Program
    {
        static void Main()
        {
            // Matriz de 3 linhas e 5 colunas (Total: 15 elementos)
            int[,] matriz = new int[3, 5];

            // 1. Leitura dos dados
            for (int linha = 0; linha < 3; linha++)
            {
                for (int coluna = 0; coluna < 5; coluna++)
                {
                    Console.Write($"Digite o valor para [{linha},{coluna}]: ");
                    matriz[linha, coluna] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\n--- Soma por Linha ---");

            // 2. Cálculo e Exibição da soma de cada linha
            for (int linha = 0; linha < 3; linha++)
            {
                int somaLinha = 0;
                for (int coluna = 0; coluna < 5; coluna++)
                {
                    somaLinha += matriz[linha, coluna];
                }
                Console.WriteLine($"Soma da Linha {linha}: {somaLinha}");
            }
        }
    }

}
