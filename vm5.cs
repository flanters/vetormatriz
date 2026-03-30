namespace vm6
{
    using System;

    class Program
    {
        static void Main()
        {
            // 1. Definição das estruturas de dados
            string[] nomes = new string[10];
            double[,] notas = new double[10, 3];
            double[] medias = new double[10];

            // 2. Leitura dos dados
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"--- Cadastro do Aluno {i + 1} ---");
                Console.Write("Nome: ");
                nomes[i] = Console.ReadLine();

                double soma = 0;
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Digite a nota {j + 1}: ");
                    notas[i, j] = double.Parse(Console.ReadLine());
                    soma += notas[i, j];
                }
                // 3. Cálculo da média
                medias[i] = soma / 3;
                Console.WriteLine();
            }

            // 4. Exibição do Relatório
            Console.WriteLine("\n======= RELATÓRIO FINAL =======");

            for (int i = 0; i < 10; i++)
            {
                // Define a cor baseada na média
                if (medias[i] >= 7.0)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("[APROVADO]  ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("[REPROVADO] ");
                }

                // Exibe os dados do aluno
                Console.Write($"Nome: {nomes[i].PadRight(15)} | ");
                Console.Write($"Notas: {notas[i, 0]:F1}, {notas[i, 1]:F1}, {notas[i, 2]:F1} | ");
                Console.WriteLine($"Média: {medias[i]:F2}");
            }

            // Reseta a cor do console para o padrão (branco/cinza)
            Console.ResetColor();
            Console.WriteLine("===============================");
        }
    }

}
