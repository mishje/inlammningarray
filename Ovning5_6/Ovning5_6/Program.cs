using System;
using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {
        int tot = 1;
        Console.WriteLine("Skriv ett fritt antal tal skiljda med *.");
        string str = Console.ReadLine();
        string[] tal = str.Split('*');

        for (int i = 0; i < tal.Length; i++)
        {
            try { int.Parse(tal[i]);} catch(System.FormatException) { continue; }
            tot *= int.Parse(tal[i]);
        }

        Console.WriteLine(tot);
    }
}