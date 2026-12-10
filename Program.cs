using System.Drawing;
using System.Formats.Asn1;
using System.Xml;

public class Calculation
{

    static void Main(string[] args)
    {
        while (true)
        {
            int ende = 0;

            Console.WriteLine(" Which Area do u want to be calculated? Circle, Triangle or Rectangle ");
            string antwort = Console.ReadLine();

            while (antwort == "")
            {
                Console.WriteLine("Which Area do u want to be calculated? Circle, Triangle or Rectangle?");
                antwort = Console.ReadLine();
                break;

            }

            if (antwort.Length == 6 && antwort.Contains("C") || antwort.Length == 6 && antwort.Contains("c"))
            {
                Console.WriteLine("Whats ur radius?");
                string radius = Console.ReadLine();

                double r = Convert.ToDouble(radius);
                var area = Math.PI * (r * r);

                Console.WriteLine($"Ur area is {(area)}" + "m²");
                ende++;
            }

            else if (antwort.Length == 8 && antwort.Contains("T") || antwort.Length == 8 && antwort.Contains("t"))
            {
                Console.WriteLine("Whats ur x?"); // Grundseite
                string X = Console.ReadLine();

                Console.WriteLine("Whats ur hight?");
                string H = Console.ReadLine();

                var x = Convert.ToDouble(X);
                var h = Convert.ToDouble(H);

                double area = (0.5 * x) * h;

                Console.WriteLine($"Ur area is {(area)}" + "m²");
                ende++;
            }

            else if (antwort.Length == 9 && antwort.Contains("R") || antwort.Length == 9 && antwort.Contains("r"))
            {
                Console.WriteLine("Whats ur a?");
                string A = Console.ReadLine();

                Console.WriteLine("Whats ur b");
                string B = Console.ReadLine();

                var a = Convert.ToDouble(A);
                var b = Convert.ToDouble(B);

                var area = a * b;

                Console.WriteLine($"Ur area is {(area)}" + "m² ");
                ende++;
            }

            if (ende > 0)
            {
                Console.WriteLine("Do u want to calculate another area?");
                antwort = Console.ReadLine();

                if (antwort == "no")
                {
                    break;
                }

            }

        }
    }

}