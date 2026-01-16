using System;

namespace EjerciciosListasEnlazadas
{
    // Nodo de la lista enlazada
    class Nodo
    {
        public int Dato;          // Valor almacenado
        public Nodo Siguiente;    // Enlace al siguiente nodo

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    // Lista enlazada simple
    class Lista
    {
        private Nodo cabeza;      // Primer nodo de la lista

        // Agrega un elemento al final de la lista
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                Nodo aux = cabeza;
                while (aux.Siguiente != null)
                    aux = aux.Siguiente;

                aux.Siguiente = nuevo;
            }
        }

        // Invierte los enlaces de la lista
        public void Invertir()
        {
            Nodo anterior = null;
            Nodo actual = cabeza;
            Nodo siguiente;

            while (actual != null)
            {
                siguiente = actual.Siguiente;
                actual.Siguiente = anterior;
                anterior = actual;
                actual = siguiente;
            }

            cabeza = anterior;
        }

        // Muestra los elementos de la lista
        public void Mostrar()
        {
            Nodo aux = cabeza;
            while (aux != null)
            {
                Console.Write(aux.Dato + " -> ");
                aux = aux.Siguiente;
            }
            Console.WriteLine("null");
        }
    }

    // Clase ejecutora del Ejercicio 2
    class Ejercicio2
    {
        public static void Ejecutar()
        {
            Console.WriteLine("\n===Ejercicio 2 - Invertir lista enlazada===\n");

            Lista lista = new Lista();

            lista.Agregar(1);
            lista.Agregar(2);
            lista.Agregar(3);
            lista.Agregar(4);

            Console.WriteLine("Lista original:");
            lista.Mostrar();

            lista.Invertir();

            Console.WriteLine("\nLista invertida:");
            lista.Mostrar();
        }
    }
}