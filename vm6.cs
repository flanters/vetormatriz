namespace vm5
{
    using System;

    class Program
    {
        static void Main()
        {
            char[,] tabuleiro = new char[3, 3];
            int jogadas = 0;
            bool jogoFinalizado = false;

            // 1. Inicializa o tabuleiro com espaços em branco
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    tabuleiro[i, j] = ' ';

            while (jogadas < 9 && !jogoFinalizado)
            {
                Console.Clear();
                ExibirTabuleiro(tabuleiro);

                // 2. Define o jogador atual (Par = Jogador 1 'X', Ímpar = Jogador 2 'O')
                char simboloAtual = (jogadas % 2 == 0) ? 'X' : 'O';
                int jogadorNumerico = (jogadas % 2 == 0) ? 1 : 2;

                Console.WriteLine($"\nVez do JOGADOR {jogadorNumerico} ({simboloAtual})");

                Console.Write("Linha (0-2): ");
                int linha = int.Parse(Console.ReadLine());
                Console.Write("Coluna (0-2): ");
                int coluna = int.Parse(Console.ReadLine());

                // 3. Valida a jogada
                if (linha >= 0 && linha < 3 && coluna >= 0 && coluna < 3 && tabuleiro[linha, coluna] == ' ')
                {
                    tabuleiro[linha, coluna] = simboloAtual;

                    if (VerificarVitoria(tabuleiro, simboloAtual))
                    {
                        Console.Clear();
                        ExibirTabuleiro(tabuleiro);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\nPARABÉNS! JOGADOR {jogadorNumerico} VENCEU!");
                        Console.ResetColor();
                        jogoFinalizado = true;
                    }

                    jogadas++;
                }
                else
                {
                    Console.WriteLine("Jogada inválida! Tente novamente.");
                    Console.ReadKey();
                }
            }

            if (jogadas == 9 && !jogoFinalizado)
            {
                Console.Clear();
                ExibirTabuleiro(tabuleiro);
                Console.WriteLine("\nDEU VELHA! Empate.");
            }
        }

        static void ExibirTabuleiro(char[,] t)
        {
            Console.WriteLine("  0   1   2");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"{i} {t[i, 0]} | {t[i, 1]} | {t[i, 2]}");
                if (i < 2) Console.WriteLine(" ---|---|---");
            }
        }

        static bool VerificarVitoria(char[,] t, char s)
        {
            // Linhas e Colunas
            for (int i = 0; i < 3; i++)
            {
                if ((t[i, 0] == s && t[i, 1] == s && t[i, 2] == s) ||
                    (t[0, i] == s && t[1, i] == s && t[2, i] == s)) return true;
            }
            // Diagonais
            if ((t[0, 0] == s && t[1, 1] == s && t[2, 2] == s) ||
                (t[0, 2] == s && t[1, 1] == s && t[2, 0] == s)) return true;

            return false;
        }
    }

}
