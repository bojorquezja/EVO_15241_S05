using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCP {
    internal class Rectangulo : Figura{
        public double Altura { get; set; }
        public double Largo { get; set; }

        public Rectangulo(double altura, double largo) {
            Altura = altura;
            Largo = largo;
        }

        public double Area() {
            return Altura * Largo;
        }
    }
}
