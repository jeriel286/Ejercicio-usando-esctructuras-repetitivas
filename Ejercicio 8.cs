
using System;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de números: ");
        int n = int.Parse(Console.ReadLine());

        int[] numeros = new int[n];

        int positivos = 0;
        int negativos = 0;
        int ceros = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Número {i + 1}: ");
            numeros[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < n; i++)
        {
            if (numeros[i] > 0)
                positivos++;
            else if (numeros[i] < 0)
                negativos++;
            else
                ceros++;
        }

        Console.WriteLine($"Positivos: {positivos}");
        Console.WriteLine($"Negativos: {negativos}");
        Console.WriteLine($"Ceros: {ceros}");
    }
}