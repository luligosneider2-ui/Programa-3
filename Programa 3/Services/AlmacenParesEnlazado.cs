using Programa_3.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_3.Services
{
    public class AlmacenParesEnlazado
    {
        private sealed class NodoPar
        {
            public PuntoRegresion Par { get; }
            public NodoPar? Siguiente { get; set; }

            public NodoPar(PuntoRegresion par)
            {
                Par = par;
            }
        }

        private NodoPar? _cabeza;
        private NodoPar? _cola;

        public int Cantidad { get; private set; }

        public void AgregarPar(double x, double y)
        {
            var nuevoNodo = new NodoPar(new PuntoRegresion(x, y));

            if (_cabeza is null)
            {
                _cabeza = nuevoNodo;
                _cola = nuevoNodo;
            }
            else
            {
                _cola!.Siguiente = nuevoNodo;
                _cola = nuevoNodo;
            }

            Cantidad++;
        }

        public void Recorrer(Action<PuntoRegresion> accion)
        {
            NodoPar? actual = _cabeza;
            while (actual is not null)
            {
                accion(actual.Par);
                actual = actual.Siguiente;
            }
        }
    }
}