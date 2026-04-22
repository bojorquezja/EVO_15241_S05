using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCP {
    internal class Triangulo : Figura {
        public double Altura { get; set; }
        public double Base { get; set; }

        public Triangulo(double altura, double @base) {
            Altura = altura;
            Base = @base;
        }

        public double Area() {
            return Altura * Base / 2;
        }
    }
}
