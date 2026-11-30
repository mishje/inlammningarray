using System;
class Progmram
{
    static void Main(string[] args)
    {
        string[] namn = { "Anton", "Bogdan", "Simon", "Ameen", "Tim" };
        Array.Sort(namn);
        foreach(string i in namn)
        {
            Console.WriteLine(i);
        }
    }
}