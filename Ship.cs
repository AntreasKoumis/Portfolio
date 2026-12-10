using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Piracy
{
    public class Ship
    {   
        public string Name { get; }
        public int Draft { get;  }
        public int NumberCrew { get; }

        public Ship(string name,int draft, int crew)
        { 
            this.Name = name;
            this.Draft = draft;
            this.NumberCrew = crew;
            
        }

        // Lohnt es sich das Schiff zu pluendern
        public double IsWorthIt()
        {
            double shipWeight = this.Draft * (1.5 * this.NumberCrew);

            if (shipWeight > 100) 
            {
                Console.WriteLine();
                Console.WriteLine("Its worth to loot");
                return shipWeight;
            }

            else if(shipWeight < 100)
            {
                Console.WriteLine();
                Console.WriteLine("Its not worth to loot");
                return shipWeight;
            }
            return shipWeight;
        }

       

    }
}
