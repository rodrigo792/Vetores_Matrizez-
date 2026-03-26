namespace vetor_matriz_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char[,] tabuleiro = new char[3, 3];
            int jogadas = 0;
            bool ganhou = false;

            // Inicializa o tabuleiro
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    tabuleiro[i, j] = '-';

            while (jogadas < 9 && !ganhou)
            {
                Console.Clear();
                MostrarTabuleiro(tabuleiro);

                char jogador = (jogadas % 2 == 0) ? 'X' : 'O';

                Console.WriteLine("\nJogador " + jogador);
                Console.Write("Linha (0 a 2): ");
                int linha = int.Parse(Console.ReadLine());

                Console.Write("Coluna (0 a 2): ");
                int coluna = int.Parse(Console.ReadLine());

                if (tabuleiro[linha, coluna] == '-')
                {
                    tabuleiro[linha, coluna] = jogador;
                    jogadas++;

                    if (VerificarVitoria(tabuleiro, jogador))
                    {
                        Console.Clear();
                        MostrarTabuleiro(tabuleiro);
                        Console.WriteLine("\nJogador " + jogador + " venceu!");
                        ganhou = true;
                    }
                }
                else
                {
                    Console.WriteLine("Posição já ocupada! Pressione uma tecla...");
                    Console.ReadKey();
                }
            }

            if (!ganhou)
            {
                Console.Clear();
                MostrarTabuleiro(tabuleiro);
                Console.WriteLine("\nEmpate!");
            }
        }

        static void MostrarTabuleiro(char[,] t)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(t[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        static bool VerificarVitoria(char[,] t, char j)
        {
            
            for (int i = 0; i < 3; i++)
            {
                if ((t[i, 0] == j && t[i, 1] == j && t[i, 2] == j) ||
                    (t[0, i] == j && t[1, i] == j && t[2, i] == j))
                    return true;
            }

      
            if ((t[0, 0] == j && t[1, 1] == j && t[2, 2] == j) ||
                (t[0, 2] == j && t[1, 1] == j && t[2, 0] == j))
                return true;

            return false;
        }
    }
}
