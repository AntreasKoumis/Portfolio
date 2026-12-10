
using System.Globalization;
using System.Xml.Linq;
using Piracy;

public class Program
{
    private static void Main(string[] args)
    {
        Random rand = new Random();

        Ship Titanic = new Ship("Titanic", rand.Next(20, 100), rand.Next(1, 15));
        Ship Titanic2 = new Ship("Titanic2", rand.Next(20, 100), rand.Next(1, 15));
        Ship Sturmwächter = new Ship("Sturmwaechter", rand.Next(30, 100), rand.Next(1, 25));
        Ship Meerestiefe = new Ship("Meerestife", rand.Next(5, 25), rand.Next(1, 7));
        Ship Nordstern = new Ship("Nordstern", rand.Next(2, 50), rand.Next(1, 5));
        Ship Wellenbrecher = new Ship("Wellenbrecher", rand.Next(10, 55), rand.Next(1, 9));
        Ship OzeanPerle = new Ship("OzeanPerle", rand.Next(20, 75), rand.Next(2, 10));

        List<Ship> ships = new List<Ship>()
        {
            Titanic,
            Sturmwächter,
            Meerestiefe,
            Nordstern,
            Wellenbrecher,
            OzeanPerle,
            Titanic2
        };

        PrintShips();

        void PrintShips()
        {
            while (true)
            {
                foreach (Ship ship in ships) 
                {
                    Console.WriteLine(ship.Name + "\n"); 
                }

                Console.WriteLine("Which one do u want to Loot? Just enter the name... ");
                string userInput = Console.ReadLine();

                if (userInput == "no")
                {
                    break;
                }

                if (userInput == "")
                {
                    break;
                }

                var result = ships.Where(s => s.Name == userInput).ToList();

                foreach (var s in result) 
                {
                    Console.WriteLine($"ShipsName: {s.Name}| " + $"ShipsWeight: {s.IsWorthIt()} \n");
                }

            }

        }
    }
}