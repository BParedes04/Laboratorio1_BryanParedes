namespace CalculadoraBP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ejecutar();
        }

        //Método menú
        static void MostrarMenu()
        {
            Console.WriteLine("---------------- CALCULADORA ----------------");
            Console.WriteLine();
            Console.WriteLine(" 1. Suma");
            Console.WriteLine(" 2. Resta");
            Console.WriteLine(" 3. Multiplicación");
            Console.WriteLine(" 4. División");
            Console.WriteLine(" 5. Salir");
            Console.WriteLine();
        }

        //Método para solicitar un número
        static int SolicitarNumero(string texto)
        {
            int numero = 0;
            Console.WriteLine(texto);
            numero = int.Parse(Console.ReadLine()!);
            return numero;
        }

        // Método para operar
        static void Ejecutar()
        {
            //Instanciar una clase: Calculadora
            Calculadora calculadora = new Calculadora();
            int opcion = 0;

            do
            {
                Console.Clear();
                MostrarMenu();
                opcion = SolicitarNumero("Seleccione una opción: ");

                switch (opcion)
                {
                    //Opcion 1 Suma
                    case 1:
                        double a = SolicitarNumero("Ingrese el primer número: ");
                        double b = SolicitarNumero("Ingrese el segundo número: ");
                        double suma = calculadora.Sumar(a, b);
                        Console.WriteLine("El resultado de la suma es: " + suma);
                        break;

                    //Opcion 2 Resta
                    case 2:
                        double c = SolicitarNumero("Ingrese el primer número: ");
                        double d = SolicitarNumero("Ingrese el segundo número: ");
                        double resta = calculadora.Restar(c, d);
                        Console.WriteLine("El resultado de la resta es: " + resta);
                        break;

                    //Opcion 3 Multiplicación
                    case 3:
                        double e = SolicitarNumero("Ingrese el primer número: ");
                        double f = SolicitarNumero("Ingrese el segundo número: ");
                        double mult = calculadora.Multiplicar(e, f);
                        Console.WriteLine("El resultado de la multiplicación es: " + mult);
                        break;

                    //Opcion 4 División
                    case 4:
                        double g = SolicitarNumero("Ingrese el primer número: ");
                        double h = SolicitarNumero("Ingrese el segundo número: ");
                        double div = calculadora.Dividir(g, h);
                        Console.WriteLine("El resultado de la división es: " + div);
                        break;

                    //Opcion 5 Salida
                    case 5:
                        Console.WriteLine("¡Gracias por usar la calculadora! Saliendo...");
                        break;

                    //Al colocar un numero incorrecto
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

                //Condicional repetir menu
                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 5);
        }
    }
}
