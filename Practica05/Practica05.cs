namespace Practica05;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- BLOQUE 4: LÓGICA  (bool SI/NO) ---");

        //  --- EJERCICIO 1: Comparación numérica --- 
        Console.WriteLine("\n1. ¿TERMINÓ EL SECUNDARIO?");
        Console.Write("Ingresa cuántas materias debes: ");
        int materiasPendientes = int.Parse(Console.ReadLine());
        bool terminoSecundario = materiasPendientes == 0;
        Console.WriteLine($"¿Terminó el secundario?: {terminoSecundario}");

        //  --- EJERCICIO 2: Evaluación de rango --- 
        Console.WriteLine("\n2. ¿ES MENOR DE EDAD?");
        Console.Write("Ingresa tu edad: ");
        int edad = int.Parse(Console.ReadLine());
        bool esMenor = edad < 18;
        Console.WriteLine($"¿Es menor de edad?: {esMenor}");

        //  --- EJERCICIO 3: Comparación de texto --- 
        Console.WriteLine("\n3. ¿APROBÓ EL EXAMEN?");
        Console.Write("Ingresa la nota (1-10): ");
        int nota = int.Parse(Console.ReadLine());
        bool aprobo = nota >= 6;
        Console.WriteLine($"¿Está aprobado?: {aprobo}");

        //  --- EJERCICIO 4: Lógica de asistencia --- 
        Console.WriteLine("\n4. ASISTENCIA DE CLASE");
        Console.Write("Ingresa el porcentaje de asistencia (0-100): ");
        int porcentaje = int.Parse(Console.ReadLine());
        bool tieneAsistencia = porcentaje >= 75;
        Console.WriteLine($"¿Cumple con el 75%?: {tieneAsistencia}");

        //  --- EJERCICIO 5: Evaluación de ingreso --- 
        Console.WriteLine("\n5. INGRESO AL TRABAJO");
        Console.Write("¿Cuántos años de experiencia tienes?: ");
        int experiencia = int.Parse(Console.ReadLine());
        bool ingresa = experiencia >= 2;
        Console.WriteLine($"¿Tiene experiencia suficiente (2+ años)?: {ingresa}");

        //  --- Freno final --- 
        Console.WriteLine("\n--- FIN DEL PROGRAMA ---");
        Console.WriteLine("Presiona ENTER para cerrar.");
        Console.ReadLine();
    }
}