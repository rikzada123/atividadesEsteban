using System;

class Program
{
    static void Main()
    {
        int a;

        Console.Write("Digite um numero: ");
        a = int.Parse(Console.ReadLine());

        if(a%2==0)
        {
            Console.WriteLine("É PAR");
        }
        else
        {
            Console.WriteLine("É IMPAR");
        }
    }
}