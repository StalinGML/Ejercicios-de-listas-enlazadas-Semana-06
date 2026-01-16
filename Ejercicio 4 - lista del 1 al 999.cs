using System;

namespace EjerciciosListasEnlazadas
{
    // Nodo de la lista enlazada
    class NodoRango
    {
        public int Valor;              // Valor almacenado
        public NodoRango Siguiente;    // Enlace al siguiente nodo

        public NodoRango(int valor)
        {
            Valor = valor;
            Siguiente = null;
        }
    }

    // Lista enlazada simple
    class ListaRango
    {
        private NodoRango cabeza;      // Primer nodo de la lista

        // Inserta un valor al final de la lista
        public void InsertarFinal(int valor)
        {
            NodoRango nuevo = new NodoRango(valor);

            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                NodoRango aux = cabeza;
                while (aux.Siguiente != null)
                    aux = aux.Siguiente;

                aux.Siguiente = nuevo;
            }
        }

        // Elimina nodos fuera del rango [min, max]
        public void EliminarFueraDeRango(int min, int max)
        {
            // Eliminar nodos iniciales fuera del rango
            while (cabeza != null && (cabeza.Valor < min || cabeza.Valor > max))
            {
                cabeza = cabeza.Siguiente;
            }

            NodoRango actual = cabeza;

            while (actual != null && actual.Siguiente != null)
            {
                if (actual.Siguiente.Valor < min || actual.Siguiente.Valor > max)
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                }
                else
                {
                    actual = actual.Siguiente;
                }
            }
        }

        // Muestra los elementos de la lista
        public void Mostrar()
        {
            NodoRango aux = cabeza;
            while (aux != null)
            {
                Console.Write(aux.Valor + " ");
                aux = aux.Siguiente;
            }
            Console.WriteLine();
        }
    }

    // Clase ejecutora del Ejercicio 4
    class Ejercicio4
    {
        public static void Ejecutar()
        {
            Console.WriteLine("\n===Ejercicio 4 - Eliminar nodos fuera de un rango===\n");

            ListaRango lista = new ListaRango();
            Random random = new Random();

            // Generar 50 números aleatorios entre 1 y 999
            for (int i = 0; i < 50; i++)
            {
                lista.InsertarFinal(random.Next(1, 1000));
            }

            Console.WriteLine("Lista original:");
            lista.Mostrar();

            int min, max;
            do
            {
                Console.Write("\nIngrese valor mínimo del rango: ");
                min = int.Parse(Console.ReadLine());
                Console.Write("Ingrese valor máximo del rango: ");
                max = int.Parse(Console.ReadLine());

                if (min > max)
                    Console.WriteLine("Error: el mínimo no puede ser mayor que el máximo. Intente nuevamente.\n");

            } while (min > max);
            
            lista.EliminarFueraDeRango(min, max);

            Console.WriteLine("\nLista después de eliminar valores fuera del rango:");
            lista.Mostrar();
        }
    }
}