using LABO1.nodoSimple;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABO1.operaciones
{
    public class ListaEnlazadaSimple
    {
        private Nodo cabeza;

        //Constructor que asigna null al atributo cabeza
        public ListaEnlazadaSimple()
        {
            cabeza = null;
        }

        //Método para adicionar al inicio
        public void insertar_al_inicio(String texto)
        {
            Nodo nuevoNodo = new Nodo(texto); //vagon nuevo
            nuevoNodo.siguiente = cabeza;
            cabeza = nuevoNodo;
        }

        public void insertar_al_final(String texto)
        {
            Nodo nuevoNodo = new Nodo(texto); //vagon nuevo

            //Si la lista esta vacia el nuevo nodo es la cabeza
            if (cabeza == null)
            {
                cabeza = nuevoNodo;
                return; //le dice al programa que se detenga
            }

            //Usamos un nodo temporal (actual) para recorrer la lista sin mover la cabeza
            Nodo actual = cabeza;
            while (actual.siguiente != null) //necesitamos saber cual es el ultimo vagon
            {
                actual = actual.siguiente;
            }

            //Cuando el while termina, 'actual' es el último nodo. Lo enlazamos
            actual.siguiente = nuevoNodo;
        }


        // Método para eliminar el primer nodo
        public void eliminar_al_inicio()
        {
            if (cabeza != null) //revisamos que la lista no este vacia
            {
                cabeza = cabeza.siguiente; //le dice que la cabeza cambie a la siguiente eliminando la cabeza que esta en primera posición "Garbage Collector" pasa por la memoria y lo detecta como basura ya que no esta conectado a ningun nodo
                Console.WriteLine("Primer nodo eliminado."); //un mensaje para decirle al usuario que se elimino el primer nodo
            }
        }

        // Método para eliminar el último nodo
        public void eliminar_al_final()
        {
            if (cabeza == null) return; // Verificar que la lista este vacía

            if (cabeza.siguiente == null) // verifica si solo hay un nodo y lo elimina osea que si cabeza esta enganchado con el nulo lo, entrara y borrar la cabeza
            {
                cabeza = null; //ahora la cabeza sera nulo
                return;
            }

            Nodo actual = cabeza; //variable temporal
            while (actual.siguiente.siguiente != null) 
            {
                actual = actual.siguiente;//esto hace que actual se quede en el penultimo vagon
            }
            actual.siguiente = null; // y como el actual es el penultimo cuando colocamos el .siguiente hacemos que "actual" cambie al ultimo vagon y que lo desconecte
            Console.WriteLine("Último nodo eliminado."); //Mensaje de confirmación de eliminación
        }


        public void mostrar_datos()
        {
            Nodo temp = cabeza;
            while (temp != null)//para saber que si existen vagones
            {
                Console.Write(temp.dato + " -> ");
                temp = temp.siguiente;//esto hace que avance de vagon y que no se quede en el mismo
            }
            Console.Write("null");//esto sirve para diferenciar cual es el ultimo vagon
        }
    }
}
