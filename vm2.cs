namespace vm2
{
    using System;

    class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // 1. Criando o vetor para armazenar 10 objetos da classe Produto
            Produto[] listaProdutos = new Produto[10];

            // 2. Leitura dos dados
            for (int i = 0; i < 10; i++)
            {
                listaProdutos[i] = new Produto(); // Instanciando cada posição do vetor

                Console.WriteLine($"--- Cadastro do Produto {i + 1} ---");
                Console.Write("Nome: ");
                listaProdutos[i].Nome = Console.ReadLine();

                Console.Write("Preço: ");
                listaProdutos[i].Preco = double.Parse(Console.ReadLine());
            }

            // 3. Pesquisa por valor máximo
            Console.Write("\nDigite o valor máximo para a pesquisa: ");
            double valorMaximo = double.Parse(Console.ReadLine());

            Console.WriteLine($"\n--- Produtos com preço até R$ {valorMaximo:F2} ---");

            bool encontrou = false;
            foreach (var p in listaProdutos)
            {
                if (p.Preco <= valorMaximo)
                {
                    Console.WriteLine($"- {p.Nome}: R$ {p.Preco:F2}");
                    encontrou = true;
                }
            }

            if (!encontrou)
            {
                Console.WriteLine("Nenhum produto encontrado nesta faixa de preço.");
            }
        }
    }

}
