using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sistema_de_gestion_de_bibliotec
{
    public class ColaPrestamos
    {
        private Queue<Libros> cola = new Queue<Libros>();

        public void Encolar(Libros libro)
        {
            cola.Enqueue(libro);
        }

        public Libros Desencolar()
        {
            return cola.Count > 0 ? cola.Dequeue() : null;
        }

        public List<Libros> ObtenerPrestamos()
        {
            return new List<Libros>(cola);
        }
    }
}
