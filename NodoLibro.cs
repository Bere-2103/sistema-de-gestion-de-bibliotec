using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sistema_de_gestion_de_bibliotec
{
    public class NodoLibro
    {
        public Libros Datos;
        public NodoLibro Siguiente;
        public NodoLibro Anterior;

        public NodoLibro(Libros datos)
        {
            Datos = datos;
            Siguiente = null;
            Anterior = null;
        }
    }
}
