using Programa_3.Models;
using Programa_3.Services;
using System;
using System.Globalization;

namespace Programa3_RegresionLineal
{
    internal class Program
    {
        private const double ValorXkPorDefecto = 386.0;

        private static void Main()
        {
            var cargador = new CargadorParesDatos();
            var motor = new MotorRegresionLineal();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==========================================================");
                Console.WriteLine("   REGRESIÓN LINEAL Y CORRELACIÓN — PROGRAMA 3 (PSP1)   ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Cargar pares (X, Y) desde archivo (.txt / .csv)");
                Console.WriteLine("2. Ingresar pares (X, Y) por teclado");
                Console.WriteLine("3. Salir");
                Console.Write("\nSeleccione una opción: ");

                string? opcion = Console.ReadLine()?.Trim();
                if (opcion == "3")
                {
                    break;
                }

                try
                {
                    AlmacenParesEnlazado almacen = opcion switch
                    {
                        "1" => SolicitarArchivo(cargador),
                        "2" => cargador.CargarDesdeConsola(),
                        _ => throw new ArgumentException("Opción no válida.")
                    };

                    double xk = SolicitarValorXk(ValorXkPorDefecto);
                    ResultadoRegresionLineal resultado = motor.Calcular(almacen, xk);
                    MostrarResultados(resultado);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Aviso]: {ex.Message}");
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        private static AlmacenParesEnlazado SolicitarArchivo(CargadorParesDatos cargador)
        {
            Console.Write("\nIngrese la ruta del archivo de pares (X, Y): ");
            string ruta = Console.ReadLine() ?? string.Empty;
            return cargador.CargarDesdeArchivo(ruta);
        }

        private static double SolicitarValorXk(double defecto)
        {
            Console.Write($"Ingrese el valor estimado xk [Enter para usar {defecto.ToString("0", CultureInfo.InvariantCulture)}]: ");
            string? entrada = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(entrada))
            {
                return defecto;
            }

            string normalizado = entrada.Replace(',', '.');
            if (double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor) && double.IsFinite(valor))
            {
                return valor;
            }

            throw new FormatException("El valor ingresado para xk no es un número real válido.");
        }

        private static void MostrarResultados(ResultadoRegresionLineal r)
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("                   RESULTADOS DEL MODELO                  ");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine($"Cantidad de pares (n)         : {r.CantidadPares}");
            Console.WriteLine($"Parámetro β0 (Intercepto)     : {r.Beta0.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Parámetro β1 (Pendiente)      : {r.Beta1.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Coeficiente correlación (r)   : {r.CorrelacionR.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Coeficiente determinación (r²) : {r.DeterminacionR2.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Valor estimado (xk)           : {r.ValorXk.ToString("F4", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Predicción (yk = β0 + β1·xk)  : {r.PrediccionYk.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine("----------------------------------------------------------");
        }
    }
}