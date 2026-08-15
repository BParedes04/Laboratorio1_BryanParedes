using System;
using System.Collections.Generic;
using System.Text;

namespace TablaMultiplicarBP
{
    internal class TablaMultiplicar
    {
        // Método para generar y mostrar la tabla de multiplicar del 1 al 10
        public void GenerarTabla(int numero)
        {
            Console.WriteLine($"\n--- TABLA DE MULTIPLICAR DEL {numero} ---");
            Console.WriteLine("-----------------------------------");

            for (int i = 1; i <= 10; i++)
            {
                int resultado = numero * i;
                Console.WriteLine($" {numero} x {i,2} = {resultado}");
            }

            Console.WriteLine("-----------------------------------");
        }
    }
}
