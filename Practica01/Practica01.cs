namespace Practica01;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- REGISTRO DE NUEVO USUARIO---");

        //1.  --- Entrada de Texto (Simple) --- 
        Console.Write("Ingrese su nombre: ");
        string nombre = Console.ReadLine();

        //2.  --- Entrada de numeros enteros --- 
        Console.Write("Ingrese su edad: ");
        string EdadTexto = Console.ReadLine();
        int edad = int.Parse(EdadTexto); //Cambiamos el texto a numeros enteros

        //3.  --- Entrada de numeros decimales --- 
        Console.Write("Ingrese su estatura: ");
        double estatura = double.Parse(Console.ReadLine()); //  Conversion directa en una linea

        //4.  --- Entrada de numeros decimales --- 
        Console.Write("Ingrese su peso: ");
        decimal peso = decimal.Parse(Console.ReadLine());

        //5.  --- Mostrar todos los datos ingresados --- 
        Console.WriteLine("\n--- PERFIL CREADO ---");
        
        Console.WriteLine("Nombre: " + nombre);

        Console.WriteLine("Edad actual: " + edad);

        Console.WriteLine("Estatura: " + estatura + " Metros");

        Console.WriteLine("Peso: " + peso + " Kilogramos");

        Console.WriteLine("\nPresiona ENTER para salir.");

        Console.ReadLine();

        }
}