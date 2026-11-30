using System;
class Program
{
    static void Main(string[] args)
    {
        string[] eightball = { "Det är helt säkert.", "Utan tvekan.", "Ja, definitivt.", "Du kan lita på det.", "Som jag ser det, ja.", "Fråga igen senare.", "Bäst att inte berätta för dig nu.", "Kan inte förutspå det just nu.", "Räkna inte med det.", "Mycket tveksamt." };
        Random random = new Random();
        int slumptal;
        Console.Write("Skriv din fråga: ");
        while (true)
        {
            slumptal = random.Next(eightball.Length);
            string ans = Console.ReadLine();
            if (ans.ToLower() == "a") break;
            else if (ans == "") Console.Write("Skriv något!: ");
            else
            {
                Console.WriteLine("");
                Console.Write("Skakar 8-bollen.");
                Console.Write(".");
                Thread.Sleep(250);
                Console.Write(".");
                Thread.Sleep(250);
                Console.WriteLine(".");
                Console.WriteLine(eightball[slumptal]);
                Console.WriteLine("");
                Console.Write("Skriv din fråga: ");
            }
        }

    }
}