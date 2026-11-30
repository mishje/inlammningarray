using System;
class Program
{
    static void Main(string[] args)
    {
        string[] q = new string[4] { "Vad heter Australiens huvustad?", "Vilken valuta använder Storbritannien?", "Vilket land dricker mest kaffe per person i världen?", "Vad står # för i C#?" };
        string[] a = new string[4] { "Canberra", "pund", "Finland", "sharp" };
        int choice;
        string ans;
        while (true)
        {
            Console.Write("Vilken fråga vill du svara på? (1-4): ");
            Console.WriteLine("");
            choice = int.Parse(Console.ReadLine()) - 1;
            Console.Write($"{q[choice]}: ");
            ans = Console.ReadLine();
            if (ans.ToLower() == a[choice].ToLower())
            {
                Console.WriteLine("Rätt!");
            }
            else
            {
                Console.WriteLine($"Fel. Rätt svar var {a[choice]}.");
            }
            Console.Write("Vill du fortsätta med frågesporten? (j/n): ");
            while (true)
            {
                ans = Console.ReadLine().ToLower();
                if (ans == "j")
                {
                    break;
                }
                else if (ans == "n")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Svara med j eller n. :");
                    continue;
                }
            }

        }

    }
}