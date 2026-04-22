using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace OCP {
    internal class Circulo : Figura{
        public double Radio { get; set; }

        public Circulo(double radio) {
            Radio = radio;
        }

        public double Area() {
            return Math.PI * Radio * Radio;
        }
    }
}
