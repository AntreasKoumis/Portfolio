
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using SpilezeugHersteller;

public class Program
{
    public static void Main(string[] args)
    {
        SpielzeugOhneSound BabyYoda = new SpielzeugOhneSound("BabyYoda", 20, "Green", string.Empty, "Disney") { };
        SpielzeugMitSound LaserSchwert = new SpielzeugMitSound("Laserschwert", 80, string.Empty, string.Empty, "Zmmmmbbbhhhh", "Toyserus");
        SpielzeugOhneSound Todesstern = new SpielzeugOhneSound("Todesstern", 5, string.Empty, "Weich", "Toyserus");
        SpielzeugMitSound ObiVanKenobi = new SpielzeugMitSound("Figur-Obi-Van-Kenobi", 160, string.Empty, string.Empty, "Hello theres!", "Toyserus");

        List<SpielzeugOhneSound> Spielzeuge = new List<SpielzeugOhneSound>()
        {
            BabyYoda,
            LaserSchwert,
            Todesstern,
            ObiVanKenobi,
        };

        List<SpielzeugMitSound> SpielzeugeMit = new List<SpielzeugMitSound>()
        {
            LaserSchwert,
            ObiVanKenobi,
        };

        while (true)
        {
            foreach (var s in Spielzeuge)
            {
                Console.WriteLine($"Spielzeug: {s.Name}| " + $"Preis: {s.Price}");
                Console.WriteLine();
            }

            Console.WriteLine("Which one do u want? Just enter the name");
            string userInput = Console.ReadLine();

            Console.WriteLine();

            if (userInput == "BabyYoda" || userInput == "Todesstern")
            {
                PrintSpielzeugOhneSound(userInput);
            }

            else if (userInput == "Laserschwert" || userInput == "Figur-Obi-Van-Kenobi")
            {
                PrintSpielzeugMitSound(userInput);
            }

            Console.WriteLine();
            Console.WriteLine("Do u want to look at an other Toy");

            userInput = Console.ReadLine();

            if (userInput == "no")
            {
                break;
            }
        }

        void PrintSpielzeugOhneSound(string spielzeugName)
        {
            var result = Spielzeuge.First(s => s.Name == spielzeugName);

            Console.WriteLine($"Spielzeug: {result.Name}| " + $"Preis: {result.Price}| " + $"Farbe: {result.Farbe}| " + $"Hersteller: {result.Hersteller}");
            Console.WriteLine();


        }

        void PrintSpielzeugMitSound(string nameSpielzeug)
        {
            var result = SpielzeugeMit.Last(s => s.Name == nameSpielzeug);

            Console.WriteLine($"Spielzeug: {result.Name}| " + $"Preis: {result.Price}| " + $"Farbe: {result.Farbe}| " + $"Sound: {result.GetSound()}| " + $"Hersteller: {result.Hersteller}");
            Console.WriteLine();


        }
    }
}