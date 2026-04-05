using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enlaces
{ // Ceamos la clase Nodo
    class Nodo
    {
        public int dato;
        public Nodo siguiente;

        public Nodo (int dato)
        {
            this.dato = dato;
            this.siguiente = null;
        }

        static void Main(string[] args)
        {
            Nodo n1 = new Nodo(10);
            Nodo n2 = new Nodo(20);
            Nodo n3 = new Nodo(30);
            Nodo n4 = new Nodo(40);
            Nodo n5 = new Nodo(50);
            Nodo n6 = new Nodo(60);
            Nodo n7 = new Nodo(70);
            Nodo n8 = new Nodo(80);
            Nodo n9 = new Nodo(90);
            Nodo n10 = new Nodo(100);

            n1.siguiente = n2;
            n2.siguiente = n3;
            n3.siguiente = n4;
            n4.siguiente = n5;
            n5.siguiente = n6;
            n6.siguiente = n7;
            n7.siguiente = n8;
            n8.siguiente = n9;
            n9.siguiente = n10;

            Nodo cabeza = n1;
            Nodo actual = cabeza;

            Console.WriteLine("Ingrese un número entero: ");
            int num = int.Parse(Console.ReadLine());

            while (actual != null && actual.dato != num)
            {
                actual = actual.siguiente;
            }

            if (actual != null)
            {
                Console.WriteLine("Dato [" + num + "] encontrado en la posicion de memoria: 0x[" + actual.GetHashCode().ToString()+"]");
            }
            else
            {
                Console.WriteLine("El dato no pertenece a la lista");
            }
            Console.ReadKey();
        }       
    }
}
