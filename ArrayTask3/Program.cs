using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Random rand = new Random();

        Console.Write("Введіть кількість елементів масиву n: ");
        int n = int.Parse(Console.ReadLine());

        double[] arr = new double[n];
        for (int i = 0; i < n; i++)
        {
            arr[i] = Math.Round(rand.NextDouble() * (110.35 + 110.34) - 110.34, 2);
        }

        Console.WriteLine("\nПочатковий масив:");
        Console.WriteLine(string.Join("; ", arr));

        double sumNegEvenIndex = 0;
        for (int i = 0; i < n; i += 2) 
        {
            if (arr[i] < 0)
                sumNegEvenIndex += arr[i];
        }

        Console.WriteLine($"\nСума від’ємних елементів із парними індексами: {sumNegEvenIndex:F2}");

        var oddIndexed = arr.Where((x, i) => i % 2 == 1).OrderByDescending(x => x).ToArray();
        int oddPos = 0;
        for (int i = 0; i < n; i++)
        {
            if (i % 2 == 1)
            {
                arr[i] = oddIndexed[oddPos];
                oddPos++;
            }
        }

        Console.WriteLine("\nМасив після впорядкування непарних індексів за спаданням:");
        Console.WriteLine(string.Join("; ", arr));

        Console.WriteLine("\nГотово!");
    }
}
