using System;

class Program
{
    static void Main()
    {
        int a, b, c, soma, maior;
        
        Console.Write("Digite o valor de A: ");
        a = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor de B: ");
        b = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor de C: ");
        c = int.Parse (Console.ReadLine());

        if(a > b && a > c)
        {
            maior = a;
        }

        else if(b > a && b > c)
        {
            maior = b;    
        }

        else
        {
            maior = c;
        }

        Console.WriteLine("O numero maior dentre os 3 numero é o: "+ maior);

        soma = a + b + c;

        if(soma % 2 == 0)
        {
            Console.WriteLine("É PAR");
        }
        else
        {
            Console.WriteLine("É IMPAR");
        }
    }
}