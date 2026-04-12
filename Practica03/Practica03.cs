namespace Practica03;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- BLOQUE 2: NUMEROS CON DECIMALES ---");

            //  --- Estatura (double) --- 

            double estatura = 1.75;
            Console.WriteLine("2. TIPO DECIMAL COMUN (double):");
            Console.WriteLine("   Valor guardado: " + estatura + " metros");

            //  --- Dinero (decimal) - Recuerda la 'm' al final --- 

            decimal precioProducto = 199.99m;
            Console.WriteLine("\n3. TIPO DECIMAL FINANCIERO (decimal):");
            Console.WriteLine("   ¡Obligatorio para dinero! Usa la 'm'.");
            Console.WriteLine("   Valor guardado: $" + precioProducto);

            Console.WriteLine("\nPresiona ENTER para cerrar.");
            Console.ReadLine();

            //1.  --- Suma de decimales --- 

            Console.WriteLine("Sumar dos numeros decimales:");
            Console.Write("Ingresa el primer número decimal: ");
            double decimal1 = double.Parse(Console.ReadLine());
            Console.Write("Ingresa el segundo número decimal: ");
            double decimal2 = double.Parse(Console.ReadLine());
            double sumaDecimal = decimal1 + decimal2;
            Console.WriteLine("La suma es: " + sumaDecimal);

            //2.  --- Resta de decimales --- 

            Console.WriteLine("Restar dos numeros decimales:");
            Console.Write("Ingresa el primer numero decimal: ");
            double decimal3 = double.Parse(Console.ReadLine());
            Console.Write("Ingresa el segundo numero decimal: ");
            double decimal4 = double.Parse(Console.ReadLine());
            double restaDecimal = decimal3 - decimal4;
            Console.WriteLine("La resta es: " + restaDecimal);

            //3.  --- Multiplicacion de decimales --- 

            Console.WriteLine("Multiplicar dos numeros decimales:");
            Console.Write("Ingresa el primer numero decimal: ");
            double decimal5 = double.Parse(Console.ReadLine());
            Console.Write("Ingresa el segundo numero decimal: ");
            double decimal6 = double.Parse(Console.ReadLine());
            double multiplicacionDecimal = decimal5 * decimal6;
            Console.WriteLine("La multiplicacion es: " + multiplicacionDecimal);

            //4.  --- Calcular el precio total de una compra --- 

            Console.WriteLine("Calcular precio total de la compra:");
            Console.Write("Ingresa el precio del producto: ");
            decimal precio = decimal.Parse(Console.ReadLine());
            Console.Write("Ingresa la cantidad: ");
            int cantidad = int.Parse(Console.ReadLine());
            decimal CompraTotal = precio * cantidad;
            Console.WriteLine("El total a pagar es: $" + CompraTotal);

            //5.  --- Calcular metros cuadrados de un terreno --- 

            Console.WriteLine("Calcular metros cuadrados de un terreno:");
            Console.Write("Ingresa el largo del terreno: ");
            double largo = double.Parse(Console.ReadLine());
            Console.Write("Ingresa el ancho del terreno: ");
            double ancho = double.Parse(Console.ReadLine());
            double metrosCuadrados = largo * ancho;
            Console.WriteLine("El terreno tiene " + metrosCuadrados + " metros cuadrados.");
            



    }
}