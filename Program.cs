using System;

namespace EjerciciosListasEnlazadas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===============================================");
            Console.WriteLine("TAREA: EJERCICIOS DE LISTAS ENLAZADAS");
            Console.WriteLine("===============================================\n");
            Console.WriteLine("Autor: Stalin Mendieta\n");

            // ===== EJERCICIOS =====

            // Ejercicio 2: Invertir una lista enlazada
            Ejercicio2.Ejecutar();

            // Ejercicio 4: Eliminar nodos fuera de un rango
            Ejercicio4.Ejecutar();

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}