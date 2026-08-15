using System;
using System.Collections.Generic;
using System.Text;

namespace CalculadoraBP
{
    internal class Calculadora
    {
        //Suma
        public double Sumar(double a, double b)
        {
            return a + b;
        }

        //Resta
        public double Restar(double a, double b)
        {
            return a - b;
        }

        //Multiplicación
        public double Multiplicar(double a, double b)
        {
            return a * b;
        }

        //División
        public double Dividir(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: No se puede dividir entre cero.");
                return 0;
            }
            return a / b;
        }
    }
}
