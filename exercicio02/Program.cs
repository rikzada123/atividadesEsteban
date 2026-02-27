using System;

class Program
{
    static void Main()
    {
        double a, b, c, r, s;
        double d;

        Console.Write("Digite o valor de A: ");
        a = double.Parse(Console.ReadLine()!);

        Console.Write("Digite o valor de B: ");
        b = double.Parse(Console.ReadLine()!);

        Console.Write("Digite o valor de C: ");
        c = double.Parse(Console.ReadLine()!);

        r = Math.Pow(a+b, 2);
        s = Math.Pow(b+c, 2);

        d = (r+s)/2;

        Console.WriteLine("O valor de D: "+ d);
    }
}