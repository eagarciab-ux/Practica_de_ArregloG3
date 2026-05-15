using System;

class Program
{
    static void Main()
    {
        int[] vectorA = new int[5];
        int[] vectorB = new int[5];
        int productoEscalar = 0;

        vectorA[0] = 1; vectorA[1] = 2; vectorA[2] = 3; vectorA[3] = 4; vectorA[4] = 5;
        vectorB[0] = 5; vectorB[1] = 4; vectorB[2] = 3; vectorB[3] = 2; vectorB[4] = 1;

        Console.WriteLine("=== PRODUCTO ESCALAR DE VECTORES ===");
        Console.WriteLine("Fórmula: A·B = Σ(aᵢ * bᵢ) para i = 0 a 4");
        Console.WriteLine("Vector A = (1, 2, 3, 4, 5)");
        Console.WriteLine("Vector B = (5, 4, 3, 2, 1)");
        Console.WriteLine();

        Console.WriteLine("Cálculo paso a paso:");
        Console.WriteLine(new string('=', 60));
        
        for (int i = 0; i < vectorA.Length; i++)
        {
            int multiplicacion = vectorA[i] * vectorB[i];

            productoEscalar += multiplicacion;
            
            Console.WriteLine($"A[{i}] * B[{i}] = {vectorA[i]} × {vectorB[i]} = {multiplicacion}");
        }

        Console.WriteLine(new string('=', 60));
        Console.WriteLine($" PRODUCTO ESCALAR TOTAL: A·B = {productoEscalar}");
        Console.WriteLine();

        Console.WriteLine("Verificación: 1×5 + 2×4 + 3×3 + 4×2 + 5×1 = 5 + 8 + 9 + 8 + 5 = 35");
    }
}