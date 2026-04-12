using System;

namespace Practica02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- BLOQUE 1: NÚMEROS ENTEROS ---");

            //  --- Declaración de un Entero --- 
            int edad = 35;
            Console.WriteLine("1. TIPO ENTERO (int):");
            Console.WriteLine("   Para números sin decimales, como edad o cantidad.");
            Console.WriteLine("   Valor guardado: " + edad);

            // --- OPERACIONES ---

            Console.WriteLine("\n--- COMIENZO DE OPERACIONES ---");

            // 1. --- Suma ---
            Console.WriteLine("\nSumar dos números:");
            Console.Write("Ingresa el primer número: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingresa el segundo número: ");
            int num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("La suma es: " + (num1 + num2));

            // 2. --- Resta ---
            Console.WriteLine("\nRestar dos números:");
            Console.Write("Ingresa el primer número: ");
            int num3 = int.Parse(Console.ReadLine());
            Console.Write("Ingresa el segundo número: ");
            int num4 = int.Parse(Console.ReadLine());
            Console.WriteLine("La resta es: " + (num3 - num4));

            // 3. --- Multiplicación ---
            Console.WriteLine("\nMultiplicar dos números:");
            Console.Write("Ingresa el primer número: ");
            int num5 = int.Parse(Console.ReadLine());
            Console.Write("Ingresa el segundo número: ");
            int num6 = int.Parse(Console.ReadLine());
            Console.WriteLine("La multiplicación es: " + (num5 * num6));

            // 4. --- Suma de edades ---
            Console.WriteLine("\nSumar las edades de dos personas:");
            Console.Write("Edad persona 1: ");
            int edad1 = int.Parse(Console.ReadLine());
            Console.Write("Edad persona 2: ");
            int edad2 = int.Parse(Console.ReadLine());
            Console.WriteLine("La suma es: " + (edad1 + edad2));

            // 5. --- Resta de edades ---
            Console.WriteLine("\nRestar las edades de dos personas:");
            Console.Write("Edad persona 1: ");
            int edadA = int.Parse(Console.ReadLine());
            Console.Write("Edad persona 2: ");
            int edadB = int.Parse(Console.ReadLine());
            Console.WriteLine("La diferencia es: " + (edadA - edadB));

            //  --- Freno final --- 
            Console.WriteLine("\n--- FIN DEL PROGRAMA ---");
            Console.WriteLine("Presiona ENTER para salir.");
            Console.ReadLine();
        }
    }
}