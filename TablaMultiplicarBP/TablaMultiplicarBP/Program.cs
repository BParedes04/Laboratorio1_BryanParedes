namespace TablaMultiplicarBP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ejecutar();
        }

        // Método para mostrar el menú principal
        static void MostrarMenu()
        {
            Console.WriteLine("================ GENERADOR DE TABLAS DE MULTIPLICAR ================");
            Console.WriteLine();
            Console.WriteLine(" 1. Generar tabla de multiplicar");
            Console.WriteLine(" 2. Salir");
            Console.WriteLine();
            Console.WriteLine("===================================================================");
        }

        // Método para solicitar y validar la opción del menú
        static int SolicitarOpcion(string texto)
        {
            int opcion;
            Console.Write(texto);

            while (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.Write("Entrada no válida. Por favor, ingrese un número: ");
            }

            return opcion;
        }

        // Método para solicitar y validar un número entero para la tabla
        static int SolicitarNumero(string texto)
        {
            int numero;
            Console.Write(texto);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Error: Debe ingresar un valor numérico entero. Intente de nuevo: ");
            }

            return numero;
        }

        // Método principal de ejecución
        static void Ejecutar()
        {
            TablaMultiplicar generador = new TablaMultiplicar();
            int opcion = 0;

            do
            {
                Console.Clear();
                MostrarMenu();
                opcion = SolicitarOpcion("Seleccione una opción: ");

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        int numeroIngresado = SolicitarNumero("Ingrese un número entero para generar su tabla: ");
                        generador.GenerarTabla(numeroIngresado);
                        break;

                    case 2:
                        Console.WriteLine("¡Gracias por utilizar el programa! Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        break;
                }

                if (opcion != 2)
                {
                    Console.WriteLine("\nPresione cualquier tecla para regresar al menú principal...");
                    Console.ReadKey();
                }

            } while (opcion != 2);
        }
    }
}