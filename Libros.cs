using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sistema_de_gestion_de_bibliotec
{
    public class Libros
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AnioPublicacion { get; set; }
        public bool Disponible { get; set; }
        public Libros(string titulo, string autor, int anio)
        {
            Titulo = titulo;
            Autor = autor;
            AnioPublicacion = anio;
            Disponible = true;
        }

        public override string ToString()
        {
            return $"{Titulo} - {Autor} ({AnioPublicacion}) | Disponible: {Disponible}";
        }
    }
}
