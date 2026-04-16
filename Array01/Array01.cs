namespace Array01;
class Program
{
    static void Main(string[] args)
    {
        //===================ejercicio 1 ARRAY===================//
        int[] numeros1 = new int[3];
        numeros1[0] = 14;
        numeros1[1] = 25;
        numeros1[2] = 33;

        Console.WriteLine("--- EJERCICIO 1: FUNDAMENTOS DE ARREGLOS ---");
        Console.WriteLine("Valor en indice 0: " + numeros1[0]);
        Console.WriteLine("Valor en indice 1: " + numeros1[1]);
        Console.WriteLine("Valor en indice 2: " + numeros1[2]);
        Console.WriteLine("Presione Enter para el siguiente ejercicio");
        Console.ReadLine();

        //===================ejercicio 2 ARRAY===================//
        int[] numeros2 = new int[3];
        Console.WriteLine("--- EJERCICIO 2 ---");
        numeros2[0] = 35;
        numeros2[1] = 30;
        numeros2[2] = 25;

        Console.WriteLine("Índice 0: " + numeros2[0]);
        Console.WriteLine("Índice 1: " + numeros2[1]);
        Console.WriteLine("Índice 2: " + numeros2[2]);
        Console.WriteLine("Presione Enter para el siguiente ejercicio");
        Console.ReadLine();

        //===================ejercicio 3 ARRAY===================//
        int[] edades = new int[3];
        Console.WriteLine("--- EJERCICIO 3: EDADES ---");
        edades[0] = 17;
        edades[1] = 24;
        edades[2] = 34;

        Console.WriteLine("Edad 1: " + edades[0]);
        Console.WriteLine("Edad 2: " + edades[1]);
        Console.WriteLine("Edad 3: " + edades[2]);
        Console.WriteLine("Presione Enter para el siguiente ejercicio");
        Console.ReadLine();

        //===================ejercicio 4 ARRAY===================//
        int[] notas = new int[3];
        Console.WriteLine("--- EJERCICIO 4: NOTAS ---");
        notas[0] = 7;
        notas[1] = 8;
        notas[2] = 10;

        Console.WriteLine("Nota 1: " + notas[0]);
        Console.WriteLine("Nota 2: " + notas[1]);
        Console.WriteLine("Nota 3: " + notas[2]);
        Console.WriteLine("Presione Enter para el siguiente ejercicio");
        Console.ReadLine();

        //===================ejercicio 5 ARRAY===================//
        int[] valores = new int[3];
        Console.WriteLine("--- EJERCICIO 5: VALORES ---");
        valores[0] = 1000;
        valores[1] = 2000;
        valores[2] = 10000;

        Console.WriteLine("Valor 1: " + valores[0]);
        Console.WriteLine("Valor 2: " + valores[1]);
        Console.WriteLine("Valor 3: " + valores[2]);

        Console.WriteLine("\nFin de los ejercicios. Presione Enter para cerrar.");
        Console.ReadLine();
    }
}