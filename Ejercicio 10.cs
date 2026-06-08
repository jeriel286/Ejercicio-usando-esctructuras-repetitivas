using System;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de números: ");
        int n = int.Parse(Console.ReadLine());

        int[] numeros = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Número {i + 1}: ");
            numeros[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < n; i++)
        {
            bool contado = false;

            for (int j = 0; j < i; j++)
            {
                if (numeros[i] == numeros[j])
                {
                    contado = true;
                    break;
                }
            }

            if (!contado)
            {
                int frecuencia = 0;

                for (int k = 0; k < n; k++)
                {
                    if (numeros[i] == numeros[k])
                    {
                        frecuencia++;
                    }
                }

                Console.WriteLine($"El número {numeros[i]} se repite {frecuencia} veces");
            }
        }
    }
}
