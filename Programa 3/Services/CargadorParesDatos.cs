using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Programa_3.Models;

namespace Programa_3.Services
{
    public class CargadorParesDatos
    {
        private static readonly char[] Separadores = { ',', ';', '\t', ' ' };

        public AlmacenParesEnlazado CargarDesdeArchivo(string rutaCruda)
        {
            string ruta = (rutaCruda ?? string.Empty).Trim().Trim('"', '\'');
            if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
            {
                throw new FileNotFoundException("No se encontró el archivo de pares (X, Y) en la ruta indicada.", ruta);
            }

            var almacen = new AlmacenParesEnlazado();
            int numeroLinea = 0;

            foreach (string lineaCruda in File.ReadLines(ruta))
            {
                numeroLinea++;
                string linea = lineaCruda.Trim();

                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }

                if (!TryParsearPar(linea, out double x, out double y))
                {
                    throw new FormatException($"Formato inválido en la línea {numeroLinea}: '{linea}'. Se espera 'X, Y'.");
                }

                almacen.AgregarPar(x, y);
            }

            return almacen;
        }

        public AlmacenParesEnlazado CargarDesdeConsola()
        {
            var almacen = new AlmacenParesEnlazado();
            Console.WriteLine("\nIngrese pares (X, Y) separados por coma o espacio (escriba 'fin' para terminar):");

            while (true)
            {
                Console.Write($"Par [{almacen.Cantidad + 1}]: ");
                string? entrada = Console.ReadLine();

                if (entrada is null || entrada.Trim().Equals("fin", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(entrada))
                {
                    continue;
                }

                if (TryParsearPar(entrada.Trim(), out double x, out double y))
                {
                    almacen.AgregarPar(x, y);
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Ejemplo válido: 130, 186 o 15.0, 69.9");
                }
            }

            return almacen;
        }

        private static bool TryParsearPar(string texto, out double x, out double y)
        {
            x = 0;
            y = 0;

            string normalizado = texto.Replace(',', ' ');
            string[] partes = normalizado.Split(Separadores, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length < 2)
            {
                return false;
            }

            bool okX = double.TryParse(partes[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x) && double.IsFinite(x);
            bool okY = double.TryParse(partes[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y) && double.IsFinite(y);

            return okX && okY;
        }
    }
}