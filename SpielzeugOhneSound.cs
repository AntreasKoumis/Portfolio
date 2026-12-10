using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpilezeugHersteller
{
    public class SpielzeugOhneSound : ISpielzeug
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public string Farbe { get; set; }
        public string Material { get; set; }

      

        public string Hersteller { get; set; }

        public SpielzeugOhneSound(string name, int price, string farbe, string material, string hersteller)
        {
            Name = name;
            Price = price;
            Farbe = farbe;
            Material = material;
            Hersteller = hersteller;
        }

        

        public void Move()
        {
            Console.WriteLine("tOY IS MOVING");
        }
    }
}
