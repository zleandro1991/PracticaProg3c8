namespace Practica07
{
    class Program
    {
        static void Main(string[] args)
        {
            
            // 1. BLOQUE DE CONSTANTES (Reglas de Negocio)
            
            const string NOMBRE_APP = "TucuVentas Pro";
            const string VERSION = "2.0.1";
            const decimal TASA_IVA = 0.21m;
            const decimal DESCUENTO_EFECTIVO = 0.15m;
            const int STOCK_MINIMO = 5;
            const char SIMBOLO_PESO = '$';

            
            // 2. INICIO DE LA APLICACIÓN (Texto y Char)
            
            Console.WriteLine($"=== {NOMBRE_APP} ({VERSION}) ===");
            Console.Write("Ingrese el nombre del vendedor: ");
            string vendedor = Console.ReadLine();
            char inicialVendedor = vendedor[0];

            Console.WriteLine($"\nAtendido por: {vendedor.ToUpper()} (ID: {inicialVendedor})");
            Console.WriteLine("------------------------------------------");

            
            // 3. ENTRADA DE DATOS (Números y Decimales)
            
            Console.Write("Ingrese el nombre del producto: ");
            string producto = Console.ReadLine();

            Console.Write($"Ingrese el precio base de {producto}: ");
            decimal precioBase = decimal.Parse(Console.ReadLine());

            Console.Write("Ingrese la cantidad en stock actual: ");
            int cantidad = int.Parse(Console.ReadLine());

            
            // 4. CÁLCULOS LÓGICOS (Booleanos)
            
            bool necesitaReposicion = cantidad <= STOCK_MINIMO;
            
            Console.Write("¿Es pago en efectivo? (true/false): ");
            bool esEfectivo = bool.Parse(Console.ReadLine());

            
            // 5. CÁLCULOS FINANCIEROS (Decimal)
            
            decimal montoIva = precioBase * TASA_IVA;
            decimal subtotal = precioBase + montoIva;
            
            // Aplicamos descuento si es efectivo, sino 0
            decimal descuento = esEfectivo ? (subtotal * DESCUENTO_EFECTIVO) : 0m;
            decimal totalFinal = subtotal - descuento;

            // 6. REPORTE FINAL (Salida unificada)
            
            Console.WriteLine("\n--- RESUMEN DE OPERACIÓN ---");
            Console.WriteLine($"Producto: {producto.Trim()}");
            Console.WriteLine($"Precio Base: {SIMBOLO_PESO}{precioBase:N2}");
            Console.WriteLine($"IVA ({TASA_IVA * 100}%): {SIMBOLO_PESO}{montoIva:N2}");
            Console.WriteLine($"Subtotal: {SIMBOLO_PESO}{subtotal:N2}");
            
            if (esEfectivo)
            {
                Console.WriteLine($"Descuento Efectivo ({DESCUENTO_EFECTIVO * 100}%): -{SIMBOLO_PESO}{descuento:N2}");
            }

            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"TOTAL A PAGAR: {SIMBOLO_PESO}{totalFinal:N2}");
            Console.WriteLine("------------------------------------------");
            
            Console.WriteLine($"¿Alerta de reposición necesaria?: {necesitaReposicion}");
            
            // Freno final
            Console.WriteLine("\nPresiona ENTER para finalizar el turno.");
            Console.ReadLine();
        }
    }
}