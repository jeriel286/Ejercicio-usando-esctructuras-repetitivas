
using System;

class Program
{
    static void Main()
    {
        int[] numeros = { 5, 10, 15, 20, 25 };

        Console.Write("Número a buscar: ");
        int buscar = int.Parse(Console.ReadLine());

        bool encontrado = false;

        for (int i = 0; i < numeros.Length; i++)
        {
            if (numeros[i] == buscar)
            {
                Console.WriteLine($"Encontrado en la posición {i}");
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontró el número.");
        }
    }
}
