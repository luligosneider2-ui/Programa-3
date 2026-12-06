using Programa_3.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_3.Services
{
    public class MotorRegresionLineal
    {
        public ResultadoRegresionLineal Calcular(AlmacenParesEnlazado almacen, double xk)
        {
            if (almacen is null || almacen.Cantidad < 2)
            {
                throw new InvalidOperationException("Se requieren al menos 2 pares (X, Y) para calcular la regresión lineal.");
            }

            if (!double.IsFinite(xk))
            {
                throw new ArgumentException("El valor estimado xk debe ser un número finito.", nameof(xk));
            }

            int n = almacen.Cantidad;
            double sumaX = 0.0;
            double sumaY = 0.0;

            almacen.Recorrer(p =>
            {
                sumaX += p.ValorX;
                sumaY += p.ValorY;
            });

            double mediaX = sumaX / n;
            double mediaY = sumaY / n;

            double numBeta1 = 0.0;
            double denBeta1 = 0.0;
            double sumaCuadradosY = 0.0;

            almacen.Recorrer(p =>
            {
                double dx = p.ValorX - mediaX;
                double dy = p.ValorY - mediaY;
                numBeta1 += dx * dy;
                denBeta1 += dx * dx;
                sumaCuadradosY += dy * dy;
            });

            if (Math.Abs(denBeta1) < 1e-12)
            {
                throw new InvalidOperationException("No se puede calcular la regresión porque todos los valores de X son iguales.");
            }

            double beta1 = numBeta1 / denBeta1;
            double beta0 = mediaY - (beta1 * mediaX);

            double productoDenominadorR = denBeta1 * sumaCuadradosY;
            if (productoDenominadorR <= 0.0)
            {
                throw new InvalidOperationException("No se puede calcular la correlación porque la varianza en Y es nula.");
            }

            double r = numBeta1 / Math.Sqrt(productoDenominadorR);
            r = Math.Clamp(r, -1.0, 1.0);
            double r2 = r * r;
            double yk = beta0 + (beta1 * xk);

            return new ResultadoRegresionLineal
            {
                CantidadPares = n,
                Beta0 = beta0,
                Beta1 = beta1,
                CorrelacionR = r,
                DeterminacionR2 = r2,
                ValorXk = xk,
                PrediccionYk = yk
            };
        }
    }
}