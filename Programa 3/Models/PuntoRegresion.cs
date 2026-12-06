using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_3.Models
{
    public class PuntoRegresion
    {
        public double ValorX { get; }
        public double ValorY { get; }

        public PuntoRegresion(double valorX, double valorY)
        {
            ValorX = valorX;
            ValorY = valorY;
        }
    }
}