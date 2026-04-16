namespace Array03
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ejecutamos cada bloque en orden
            Ejercicio1.Ejecutar();
            Ejercicio2.Ejecutar();
            Ejercicio3.Ejecutar();
            Ejercicio4.Ejecutar();
            Ejercicio5.Ejecutar();

            Console.WriteLine("--- TODOS LOS EJERCICIOS COMPLETADOS ---");
        }
    }

    // ======================== EJERCICIO1 ======================== //

    class Ejercicio1
    {
        public static void Ejecutar()
        {
            Console.WriteLine("--- EJERCICIO 3: USO DE .Length Y BUCLE FOR ---");

            int[] edades = { 15, 22, 30, 18, 25 };

            int cantidadElementos = edades.Length;

            Console.WriteLine("El arreglo tiene " + cantidadElementos + " elementos.");
            Console.WriteLine("-------------------------------------");

            for (int i = 0; i < cantidadElementos; i++)
            {
                Console.WriteLine("Índice " + i + ": La edad es " + edades[i]);
            }

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }

    // ======================== EJERCICIO2 ======================== //
    class Ejercicio2
    {
        public static void Ejecutar()
        {
            int[] numeros = { 2, 4, 6, 8, 10 };

            int cantidad = numeros.Length;

            Console.WriteLine("--- EJERCICIO 2 ---");
            Console.WriteLine("Cantidad de elementos: " + cantidad);

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("Índice " + i + ": " + numeros[i]);
            }

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }

    // ======================== EJERCICIO3 ======================== //
    class Ejercicio3
    {
        public static void Ejecutar()
        {
            string[] nombres = { "Leandro", "Yanet", "Pamela", "Vanessa" };

            int total = nombres.Length;

            Console.WriteLine("--- EJERCICIO 3 ---");
            Console.WriteLine("Total de nombres: " + total);

            for (int i = 0; i < total; i++)
            {
                Console.WriteLine("Posición " + i + ": " + nombres[i]);
            }

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }

    // ======================== EJERCICIO4 ======================== //
    class Ejercicio4
    {
        public static void Ejecutar()
        {
            int[] valores = { 10, 15, 30, 60 };

            int suma = 0;

            for (int i = 0; i < valores.Length; i++)
            {
                suma = suma + valores[i];
            }

            Console.WriteLine("--- EJERCICIO 4 ---");
            Console.WriteLine("La suma total es: " + suma);

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }

    // ======================== EJERCICIO5 ======================== //
    class Ejercicio5
    {
        public static void Ejecutar()
        {
            int[] edades = { 35, 30, 22, 32, 18 };

            Console.WriteLine("--- EJERCICIO 5 ---");
            Console.WriteLine("Edades mayores o iguales a 18:");

            for (int i = 0; i < edades.Length; i++)
            {
                if (edades[i] >= 18)
                {
                    Console.WriteLine(edades[i]);
                }
            }

            Console.WriteLine("\nPresione Enter para finalizar...");
            Console.ReadLine();
        }
    }
}