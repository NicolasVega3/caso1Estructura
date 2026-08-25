using LABO1.operaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABO1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //llamamos a la clase ListaEnlazadaSimple
            ListaEnlazadaSimple lista1 = new ListaEnlazadaSimple();

            //Insertamos datos al inicio
            lista1.insertar_al_inicio("Rosita");
            lista1.insertar_al_inicio("Cristian");
            lista1.insertar_al_inicio("Belen");

            //Insertamos datos al final
            lista1.insertar_al_final("Carlos");
            lista1.insertar_al_final("Elena");

            lista1.mostrar_datos();

            // 6. Probamos eliminar al inicio y al final
            Console.WriteLine("\nEliminando datos...");
            lista1.eliminar_al_inicio();
            lista1.eliminar_al_final();

            // 7. Mostramos cómo quedó la lista
            lista1.mostrar_datos();

            Console.ReadKey();
        }
    }
}
