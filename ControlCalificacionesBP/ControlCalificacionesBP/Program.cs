namespace ControlCalificacionesBP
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
            Console.WriteLine("================ CONTROL DE CALIFICACIONES ================");
            Console.WriteLine();
            Console.WriteLine(" 1. Registrar calificaciones de los 10 estudiantes");
            Console.WriteLine(" 2. Mostrar resumen de resultados");
            Console.WriteLine(" 3. Salir");
            Console.WriteLine();
            Console.WriteLine("==========================================================");
        }

        // Método para solicitar una opción
        static int SolicitarOpcion(string texto)
        {
            Console.Write(texto);
            int opcion = int.Parse(Console.ReadLine()!);
            return opcion;
        }

        // Método para registrar las 10 notas validando rango de 0 a 100
        static double[] RegistrarNotas()
        {
            double[] notas = new double[10];

            Console.WriteLine("\n--- INGRESO DE CALIFICACIONES ---");
            for (int i = 0; i < 10; i++)
            {
                double nota;
                bool valida = false;

                do
                {
                    Console.Write($"Ingrese la calificación del estudiante #{i + 1} : ");
                    nota = double.Parse(Console.ReadLine()!);

                    if (nota >= 0 && nota <= 100)
                    {
                        valida = true;
                        notas[i] = nota;
                    }
                    else
                    {
                        Console.WriteLine("Error: La calificación debe estar entre 0 y 100. Intente de nuevo.");
                    }
                } while (!valida);
            }

            Console.WriteLine("\n¡Todas las calificaciones fueron registradas con éxito!");
            return notas;
        }

        // Método principal de ejecución
        static void Ejecutar()
        {
            ControlCalificaciones control = new ControlCalificaciones();
            int opcion = 0;
            bool datosRegistrados = false;

            do
            {
                Console.Clear();
                MostrarMenu();
                opcion = SolicitarOpcion("Seleccione una opción: ");

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        double[] notas = RegistrarNotas();
                        control.SetCalificaciones(notas);
                        datosRegistrados = true;
                        break;

                    case 2:
                        if (!datosRegistrados)
                        {
                            Console.WriteLine("Primero debe registrar las calificaciones (Opción 1).");
                        }
                        else
                        {
                            Console.WriteLine("================ RESUMEN DE RESULTADOS ================");
                            Console.WriteLine($"• Promedio general: {control.CalcularPromedio():F2}");
                            Console.WriteLine($"• Nota más alta:    {control.ObtenerNotaMasAlta():F2}");
                            Console.WriteLine($"• Nota más baja:    {control.ObtenerNotaMasBaja():F2}");
                            Console.WriteLine($"• Aprobados : {control.ContarAprobados()} estudiantes");
                            Console.WriteLine($"• Reprobados : {control.ContarReprobados()} estudiantes");
                            Console.WriteLine("=======================================================");
                        }
                        break;

                    case 3:
                        Console.WriteLine("¡Gracias por utilizar el sistema de calificaciones! Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        break;
                }

                if (opcion != 3)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 3);
        }
    }
}
