using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Random rand = new Random();

        Console.Write("Введіть кількість рядків n: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введіть кількість стовпців m: ");
        int m = int.Parse(Console.ReadLine());

        double[,] matrix = new double[n, m];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                matrix[i, j] = Math.Round(rand.NextDouble() * (126.3 + 12.3) - 12.3, 1);
            }
        }

        Console.WriteLine("\nПочаткова матриця:");
        PrintMatrix(matrix, n, m);

        double[] colSums = new double[m];
        for (int j = 0; j < m; j++)
        {
            double sum = 0;
            for (int i = 0; i < n; i++)
                sum += matrix[i, j];
            colSums[j] = sum;
        }

        Console.WriteLine("\nСума елементів кожного стовпця:");
        Console.WriteLine(string.Join("; ", colSums.Select(x => x.ToString("F1"))));

        double maxSum = colSums.Max();
        Console.WriteLine($"\nНайбільша сума серед стовпців: {maxSum:F1}");

        for (int i = 0; i < n / 2; i++)
        {
            int opposite = n - 1 - i;
            for (int j = 0; j < m; j++)
            {
                double temp = matrix[i, j];
                matrix[i, j] = matrix[opposite, j];
                matrix[opposite, j] = temp;
            }
        }

        Console.WriteLine("\nМатриця після обміну рядків:");
        PrintMatrix(matrix, n, m);
    }

    static void PrintMatrix(double[,] matrix, int n, int m)
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write($"{matrix[i, j],8:F1}");
            }
            Console.WriteLine();
        }
    }
}

