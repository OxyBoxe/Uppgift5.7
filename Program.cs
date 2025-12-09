using System;

class Program
{
    static void Main()
    {
        string[] länder = {
            "Kina",
            "Indien",
            "USA",
            "Indonesien",
            "Pakistan"
        };

        for (int i = 0; i < länder.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + länder[i]);
        }

        Console.WriteLine("Skriv numren på de länder du vill visa igen (separera med mellanslag):");
        string input = Console.ReadLine();

        string[] delar = input.Split(' ');

        foreach (string d in delar)
        {
            int index = int.Parse(d) - 1;
            if (index >= 0 && index < länder.Length)
                Console.WriteLine((index + 1) + ". " + länder[index]);
        }
    }
}
