internal class Program
{
    private static void Main(string[] args)
    {

        {
            int rows = 4;
            int cols = 5;
            int[,] matrix = new int[rows, cols];
            Random rnd = new Random();

            // Random matrisi doldur
            Console.WriteLine("Random Matris:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = rnd.Next(0, 10); // 0-9 arası sayılar
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }

            // Sparse matrise dönüştür
            Console.WriteLine("\nSparse Matris (row, col, value):");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] != 0)
                    {
                        Console.WriteLine($"{i}, {j}, {matrix[i, j]}");
                    }
                }
            }
        }
    }
}