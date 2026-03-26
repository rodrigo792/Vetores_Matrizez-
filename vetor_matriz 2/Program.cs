namespace vetor_matriz_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] nomes = new string[10];
            double[] precos = new double[10];

           
            Console.WriteLine("Cadastro de 10 produtos:\n");
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Nome do produto " + (i + 1) + ": ");
                nomes[i] = Console.ReadLine();

                Console.Write("Preço do produto " + (i + 1) + ": ");
                precos[i] = double.Parse(Console.ReadLine());
                Console.WriteLine();
            }

           
            Console.Write("Digite um valor para filtrar os produtos: ");
            double valor = double.Parse(Console.ReadLine());

           
            Console.WriteLine("\nProdutos com preço até " + valor + ":");

            for (int i = 0; i < 10; i++)
            {
                if (precos[i] <= valor)
                {
                    Console.WriteLine(nomes[i] + " - R$ " + precos[i]);
                }
            }
        }
    }
}
