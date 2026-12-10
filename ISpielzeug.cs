using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpilezeugHersteller
{
    public interface ISpielzeug
    {
        string Name { get; }
        string Hersteller {  get; }

        public void Move();
    }
}
