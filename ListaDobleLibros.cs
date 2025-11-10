using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sistema_de_gestion_de_bibliotec
{
    public class ListaDobleLibros
    {
        public NodoLibro inicio;
        public NodoLibro fin;

        public void Agregar(Libros libro)
        {
            NodoLibro nuevo = new NodoLibro(libro);
            if (inicio == null)
                inicio = fin = nuevo;
            else
            {
                fin.Siguiente = nuevo;
                nuevo.Anterior = fin;
                fin = nuevo;
            }
        }

        public List<Libros> ObtenerLibros()
        {
            List<Libros> lista = new List<Libros>();
            NodoLibro actual = inicio;
            while (actual != null)
            {
                lista.Add(actual.Datos);
                actual = actual.Siguiente;
            }
            return lista;
        }

        public Libros BuscarPorTitulo(string titulo)
        {
            NodoLibro actual = inicio;
            while (actual != null)
            {
                if (actual.Datos.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                    return actual.Datos;
                actual = actual.Siguiente;
            }
            return null;
        }
        public Libros BuscarPorTituloOAutor(string texto)
        {
            NodoLibro actual = inicio;
            while (actual != null)
            {
                if (actual.Datos.Titulo.Equals(texto, StringComparison.OrdinalIgnoreCase) ||
                    actual.Datos.Autor.Equals(texto, StringComparison.OrdinalIgnoreCase))
                    return actual.Datos;

                actual = actual.Siguiente;
            }
            return null;
        }
        public void OrdenarPorTitulo()
        {
            if (inicio == null) return;
            bool intercambio;
            do
            {
                intercambio = false;
                NodoLibro actual = inicio;
                while (actual.Siguiente != null)
                {
                    if (string.Compare(actual.Datos.Titulo, actual.Siguiente.Datos.Titulo, true) > 0)
                    {
                        var temp = actual.Datos;
                        actual.Datos = actual.Siguiente.Datos;
                        actual.Siguiente.Datos = temp;
                        intercambio = true;
                    }
                    actual = actual.Siguiente;
                }
            } while (intercambio);
        }
    }
}

