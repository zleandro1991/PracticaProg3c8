namespace Array02
{
    class Program
    {
        static void Main(string[] args)
        {
            // Llamamos a cada ejercicio uno tras otro
            Ejercicio1.Ejecutar();
            Ejercicio2.Ejecutar();
            Ejercicio3.Ejecutar();
            Ejercicio4.Ejecutar();
            Ejercicio5.Ejecutar();
            
            Console.WriteLine("--- FIN DE LA GUÍA ---");
        }
    }

    // ======================== EJERCICIO 1 ======================== //
    class Ejercicio1
    {
        public static void Ejecutar()
        {
            Console.WriteLine("--- EJERCICIO 1: INICIALIZACIÓN DIRECTA Y FOREACH ---");

            string[] frutas = { "NARANJA", "PALTA", "UVA", "MANZANA" };

            Console.WriteLine("Lista de frutas usando foreach:");

            foreach (string fruta in frutas)
            {
                Console.WriteLine("- " + fruta);
            }

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }

    // ======================== EJERCICIO 2 ======================== //
    class Ejercicio2
    {
        public static void Ejecutar()
        {
            int[] numeros = { 35, 30, 15, 32, 25 };

            Console.WriteLine("--- EJERCICIO 2 ---");
            Console.WriteLine("Lista de números:");

            foreach (int num in numeros)
            {
                Console.WriteLine(num);
            }

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }

    // ======================== EJERCICIO 3 ======================== //
    class Ejercicio3
    {
        public static void Ejecutar()
        {
            string[] nombres = { "Leandro", "Oscar", "Yanet", "Liria" };

            Console.WriteLine("--- EJERCICIO 3 ---");
            Console.WriteLine("Lista de nombres:");

            foreach (string nombre in nombres)
            {
                Console.WriteLine("Hola " + nombre);
            }

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }

    // ======================== EJERCICIO 4 ======================== //
    class Ejercicio4
    {
        public static void Ejecutar()
        {
            double[] precios = { 50.5, 250.75, 1.99, 150.25 };

            Console.WriteLine("--- EJERCICIO 4 ---");
            Console.WriteLine("Precios de productos:");

            foreach (double precio in precios)
            {
                Console.WriteLine("$" + precio);
            }

            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }

    // ======================== EJERCICIO 5 ======================== //
    class Ejercicio5
    {
        public static void Ejecutar()
        {
            string[] materias = { "Metodologia", "Programacion", "Ingles", "Base de Datos II" };

            Console.WriteLine("--- EJERCICIO 5 ---");
            Console.WriteLine("Mis materias:");

            foreach (string materia in materias)
            {
                Console.WriteLine("- " + materia);
            }

            Console.WriteLine("\nPresione Enter para finalizar...");
            Console.ReadLine();
        }
    }
}