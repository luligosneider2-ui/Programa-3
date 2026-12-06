using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_3.Models
{
    public class ResultadoRegresionLineal
    {
        public int CantidadPares { get; init; }
        public double Beta0 { get; init; }
        public double Beta1 { get; init; }
        public double CorrelacionR { get; init; }
        public double DeterminacionR2 { get; init; }
        public double ValorXk { get; init; }
        public double PrediccionYk { get; init; }
    }
}