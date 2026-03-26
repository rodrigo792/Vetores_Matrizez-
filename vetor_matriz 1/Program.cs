namespace vetor_matriz_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] vetor = new int[15];

           
            Console.WriteLine("Digite 15 números inteiros:");
            for (int i = 0; i < 15; i++)
            {
                Console.Write("Posição " + i + ": ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            
            Console.WriteLine("\nNúmeros nas posições pares:");
            for (int i = 0; i < 15; i++)
            {
                if (i % 2 == 0) // posição par
                {
                    Console.WriteLine("Posição " + i + ": " + vetor[i]);
                }
            }
        }
    }
}
