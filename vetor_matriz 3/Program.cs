namespace vetor_matriz_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matriz = new int[3, 5];

          
            Console.WriteLine("Digite os valores da matriz 3x5:\n");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.Write("Elemento [" + i + "," + j + "]: ");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
                Console.WriteLine();
            }

            
            Console.WriteLine("Soma dos valores de cada linha:\n");
            for (int i = 0; i < 3; i++)
            {
                int soma = 0;
                for (int j = 0; j < 5; j++)
                {
                    soma += matriz[i, j];
                }
                Console.WriteLine("Linha " + i + ": " + soma);
            }
        }
    }
}
