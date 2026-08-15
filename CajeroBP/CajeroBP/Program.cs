namespace CajeroBP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ejecutar();
        }

        // Método menú principal
        static void MostrarMenu()
        {
            Console.WriteLine("================ CAJERO AUTOMÁTICO ================");
            Console.WriteLine();
            Console.WriteLine(" 1. Consultar saldo");
            Console.WriteLine(" 2. Depositar dinero");
            Console.WriteLine(" 3. Retirar dinero");
            Console.WriteLine(" 4. Salir");
            Console.WriteLine();
            Console.WriteLine("===================================================");
        }

        // Método número entero (opción del menú)
        static int SolicitarOpcion(string texto)
        {
            Console.Write(texto);
            int opcion = int.Parse(Console.ReadLine()!);
            return opcion;
        }

        // Método valor decimal (montos de dinero)
        static double SolicitarMonto(string texto)
        {
            Console.Write(texto);
            double monto = double.Parse(Console.ReadLine()!);
            return monto;
        }

        // Método principal
        static void Ejecutar()
        {
            Cajero cajero = new Cajero();
            int opcion = 0;

            do
            {
                Console.Clear();
                MostrarMenu();
                opcion = SolicitarOpcion("Seleccione una opción: ");

                Console.WriteLine();

                switch (opcion)
                {
                    //Consultar saldo
                    case 1:
                        double saldoActual = cajero.ConsultarSaldo();
                        Console.WriteLine($"Su saldo actual es: Q{saldoActual:F2}");
                        break;
                    
                    //Solicitar monto
                    case 2:
                        double montoDeposito = SolicitarMonto("Ingrese la cantidad a depositar: Q");
                        cajero.Depositar(montoDeposito);
                        break;

                    //Solicitar retiro
                    case 3:
                        double montoRetiro = SolicitarMonto("Ingrese la cantidad a retirar: Q");
                        cajero.Retirar(montoRetiro);
                        break;

                    //Salir
                    case 4:
                        Console.WriteLine("¡Gracias por utilizar nuestro cajero automático! Que tenga un buen día.");
                        break;

                    //Metodo ingreso de opcion incorrecta
                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        break;
                }

                //Metodo menu hasta seleccionar salir
                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }
    }
}