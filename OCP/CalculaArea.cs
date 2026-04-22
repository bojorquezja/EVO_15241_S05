using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCP {
    internal class CalculaArea {
        public static double TotalArea(Object[] arrRec) {
            double area=0;
            foreach (var objRect in arrRec) {
                if (objRect is Rectangulo) {
                    area += ((Rectangulo)objRect).Altura * ((Rectangulo)objRect).Largo;
                } else if (objRect is Circulo) {
                    area += Math.PI * ((Circulo)objRect).Radio * ((Circulo)objRect).Radio;
                }
            }
            return area;
        }
        public static double TotalAreaOCP(Figura[] arrRec) {
            double area = 0;
            foreach (var objRect in arrRec) {
                area += objRect.Area();
            }
            return area;
        }
    }
}
