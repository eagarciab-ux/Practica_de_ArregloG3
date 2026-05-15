using System;

class Program
{
    static void Main()
    {
        // 1. Crear dos arreglos
        int[] vectorA = new int[5];
        int[] vectorB = new int[5];
        int[] vectorResultado = new int[5];

        vectorA[0] = 2; vectorA[1] = 4; vectorA[2] = 6; vectorA[3] = 8; vectorA[4] = 10;
        vectorB[0] = 1; vectorB[1] = 3; vectorB[2] = 5; vectorB[3] = 7; vectorB[4] = 9;

        for (int i = 0; i < vectorA.Length; i++)
        {
            vectorResultado[i] = vectorA[i] + vectorB[i];
        }

        Console.WriteLine("Vector A: [{0}]", string.Join(", ", vectorA));
        Console.WriteLine("Vector B: [{0}]", string.Join(", ", vectorB));
        Console.WriteLine("Vector Resultante (A + B): [{0}]", string.Join(", ", vectorResultado));

        Console.WriteLine("\nVerificación de sumas:");
        for (int i = 0; i < vectorA.Length; i++)
        {
            Console.WriteLine($"A[{i}] + B[{i}] = {vectorA[i]} + {vectorB[i]} = {vectorResultado[i]}");
        }
    }
}