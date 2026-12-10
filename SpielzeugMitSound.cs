using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpilezeugHersteller
{
    public class SpielzeugMitSound : SpielzeugOhneSound
    {

        public string Sound { get; set; }

        public SpielzeugMitSound(string name, int price, string farbe, string material, string sound, string hersteller) : base(name, price, farbe, material, hersteller) 
        {
            Sound = sound;
        }

        public string GetSound()
        {
            return Sound;
        }
    }
}
