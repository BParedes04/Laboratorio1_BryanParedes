using System;
using System.Collections.Generic;
using System.Text;

namespace CajeroBP
{
    internal class Cajero
    {
        // Saldo disponible de Q1,000.00
        private double saldo = 1000.00;

        // Método para consultar saldo
        public double ConsultarSaldo()
        {
            return saldo;
        }

        // Método para depositar dinero
        public void Depositar(double monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("Error: El monto a depositar debe ser mayor a Q0.00.");
            }
            else
            {
                saldo += monto;
                Console.WriteLine($"Depósito realizado con éxito. Nuevo saldo: Q{saldo:F2}");
            }
        }

        // Método para retirar dinero
        public void Retirar(double monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("Error: El monto a retirar debe ser mayor a Q0.00.");
            }
            else if (monto > saldo)
            {
                Console.WriteLine("No cuenta con saldo suficiente.");
            }
            else
            {
                saldo -= monto;
                Console.WriteLine($"Retiro realizado con éxito. Nuevo saldo: Q{saldo:F2}");
            }
        }
    }
}
