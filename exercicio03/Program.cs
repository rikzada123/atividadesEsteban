using System;

class Program
{
    static void Main()
    {
        double n1, n2, n3, media;
        Console.Write("Digite o valor da primeira nota: ");
        n1 = double.Parse(Console.ReadLine());

        Console.Write("Digite o valor da segunda nota: ");
        n2 = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor da terceira nota: ");
        n3 = int.Parse(Console.ReadLine());

        media = (n1*2+n2*3+n3*5)/10;

        Console.WriteLine("A media final é: "+ media);
    }
}