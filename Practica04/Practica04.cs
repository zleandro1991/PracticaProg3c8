namespace Programa04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- BLOQUE 3: TEXTO Y CARACTERES ---");

            // --- Ejemplo 1: Concatenación ---
            Console.WriteLine("\n1. UNIR TEXTOS:");
            Console.Write("Nombre: ");
            string n = Console.ReadLine();
            Console.Write("Apellido: ");
            string a = Console.ReadLine();
            Console.WriteLine("Resultado: " + n + " " + a);

            // --- Ejemplo 2: Interpolación ---
            Console.WriteLine("\n2. INTERPOLACIÓN ($):");
            Console.Write("Materia favorita: ");
            string mat = Console.ReadLine();
            Console.WriteLine($"Éxitos en tu parcial de {mat}!");

            // --- Ejemplo 3: Char ---
            Console.WriteLine("\n3. EXTRACCIÓN DE CARÁCTER:");
            Console.Write("Escribe una frase: ");
            string frase = Console.ReadLine();
            Console.WriteLine($"El primer caracter es: '{frase[0]}'");

            // --- Ejemplo 4: Mayúsculas ---
            Console.WriteLine("\n4. MÉTODOS DE STRING (ToUpper):");
            Console.Write("Escribe tu nombre en minúsculas: ");
            string minus = Console.ReadLine();
            Console.WriteLine("Gritando: " + minus.ToUpper() + "!!!");

            // --- Ejemplo 5: Conteo --- 
            Console.WriteLine("\n5. CONTEO DE CARACTERES:");
            Console.Write("Nombre de tu mascota: ");
            string masco = Console.ReadLine();
            Console.WriteLine($"'{masco}' tiene {masco.Length} letras.");

            //  --- Freno final --- 
            Console.WriteLine("\nPresiona ENTER para cerrar.");
            Console.ReadLine();
        }
    }
}