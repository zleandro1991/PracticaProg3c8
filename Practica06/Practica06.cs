namespace Programa06;

class Program
{
    static void Main(string[] args)
    {
        // --- CONSTANTES ---
        const string NOMBRE_APP = "GameMaster Pro";
        const int EDAD_MINIMA = 18;
        const double IVA = 0.21;
        const int CAPACIDAD_MAX = 50;

        Console.WriteLine($"=== {NOMBRE_APP} ===");

        //  --- Ejemplo de uso: Compra de una suscripción --- 
        Console.WriteLine("\n--- PROCESO DE REGISTRO ---");
        Console.Write("Ingresa tu edad: ");
        int edad = int.Parse(Console.ReadLine());
        bool puedeRegistrarse = edad >= EDAD_MINIMA;
        
        Console.WriteLine($"¿Cumple requisitos de edad?: {puedeRegistrarse}");

        Console.WriteLine("\n--- CÁLCULO DE COMPRA ---");
        Console.Write("Precio del juego: ");
        double precio = double.Parse(Console.ReadLine());
        double total = precio * (1 + IVA);
        
        Console.WriteLine($"Total a pagar (con IVA {IVA * 100}%): ${total}");

        //  --- Freno final --- 
        Console.WriteLine("\nPresiona ENTER para cerrar.");
        Console.ReadLine();
    }
}