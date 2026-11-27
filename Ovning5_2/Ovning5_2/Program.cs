using System;
class Program
{
    static void Main(string[] args)
    {
        int antal;
        Console.WriteLine("Hur många tal vill du mata in?: ");
        antal = int.Parse(Console.ReadLine());
        int[] tal = new int[antal];
        Console.WriteLine("Skriv in " + antal + " tal.");
        for(int i = 0; i < antal; i++)
        {
            tal[i] = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("Du skrev in");
        for(int i = 0; i < antal; i++)
        {
            Console.WriteLine("Tal " + (i+1) + ": " + tal[i]);
        }


    }
}