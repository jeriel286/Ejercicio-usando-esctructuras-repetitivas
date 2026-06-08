using System;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de notas: ");
        int cantidad = int.Parse(Console.ReadLine());

        double suma = 0;

        for (int i = 1; i <= cantidad; i++)
        {
            Console.Write($"Nota {i}: ");
            double nota = double.Parse(Console.ReadLine());

            suma += nota;
        }

        double promedio = suma / cantidad;

        Console.WriteLine("Promedio: " + promedio);
    }
}
