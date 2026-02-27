using System;

class Program
{
    static void Main()
    {
        double x1, x2, y1, y2, d;

        Console.Write("Digite o valor de X1: ");
        x1 = double.Parse(Console.ReadLine()!);

        Console.Write("Digite o valor de X2: ");
        x2 = double.Parse(Console.ReadLine()!);

        Console.Write("Digite o valor de Y1: ");
        y1 = double.Parse(Console.ReadLine()!);

        Console.Write("Digite o valor de Y2: ");
        y2 = double.Parse(Console.ReadLine()!);

        d = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

        Console.WriteLine($"O distancia entre os dois pontos é: {d:F2}");
    }
}