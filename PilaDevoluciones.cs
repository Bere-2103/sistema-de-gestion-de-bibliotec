using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sistema_de_gestion_de_bibliotec
{
    public class PilaDevoluciones
    {
        private Stack<Libros> pila = new Stack<Libros>();

        public void Push(Libros libro)
        {
            pila.Push(libro);
        }

        public Libros Pop()
        {
            return pila.Count > 0 ? pila.Pop() : null;
        }

        public List<Libros> ObtenerDevoluciones()
        {
            return new List<Libros>(pila);
        }
    }
}
