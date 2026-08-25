using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABO1.nodoSimple
{
    internal class Nodo
    {
        //CREACION DEL NODO
        //ATRIBUTOS EN PÚBLICOS
        public string dato;
        public Nodo siguiente;

        public Nodo(string dato) 
        {
            this.dato = dato; //this.dato se refiera a la variable porque sino estuviera el this el 1er "dato" se va al valor mas cercano que seria el parametro pero no queremos eso.
            siguiente = null;
        }
    }
}
