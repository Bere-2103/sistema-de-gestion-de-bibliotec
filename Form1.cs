using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sistema_de_gestion_de_bibliotec
{
    public partial class FormPrincipal : Form
    {
        private ListaDobleLibros listaLibros = new ListaDobleLibros();
        private ColaPrestamos cola = new ColaPrestamos();
        private PilaDevoluciones pila = new PilaDevoluciones();
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnRegistrarLibro_Click_1(object sender, EventArgs e)
        {
            string titulo = txtTitulo.Text;
            string autor = txtAutor.Text;
            int anio;

            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(autor) || !int.TryParse(txtAnio.Text, out anio))
            {
                MessageBox.Show("Ingresa correctamente todos los datos del libro.");
                return;
            }

            Libros libro = new Libros(titulo, autor, anio);
            listaLibros.Agregar(libro);
            MessageBox.Show("Libro registrado correctamente.");

            // Limpiamos los campos
            txtTitulo.Clear();
            txtAutor.Clear();
            txtAnio.Clear();
        }

        private void btnMostrarLibros_Click(object sender, EventArgs e)
        {
            MostrarLibros();
        }

        private void MostrarLibros()
        {
            listBoxDatos.Items.Clear();
            foreach (var libro in listaLibros.ObtenerLibros())
                listBoxDatos.Items.Add(libro);
        }

        private void btnBuscarLibro_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();
            listBoxDatos.Items.Clear();

            if (string.IsNullOrWhiteSpace(texto))
            {
                MessageBox.Show("Escribe un título o autor para buscar.");
                return;
            }

            var libro = listaLibros.BuscarPorTituloOAutor(texto);
            if (libro != null)
                listBoxDatos.Items.Add(libro);
            else
                MessageBox.Show("No se encontró ningún libro con ese título o autor.");
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            listaLibros.OrdenarPorTitulo();
            MessageBox.Show("Lista ordenada por título.");
            MostrarLibros();
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text;
            var libro = listaLibros.BuscarPorTituloOAutor(texto);
            if (libro != null && libro.Disponible)
            {
                cola.Encolar(libro);
                libro.Disponible = false;
                MessageBox.Show($"Libro '{libro.Titulo}' prestado correctamente.");
                MostrarLibros();
            }
            else
                MessageBox.Show("Libro no disponible o no encontrado.");
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            Libros devuelto = cola.Desencolar();
            if (devuelto != null)
            {
                devuelto.Disponible = true;
                pila.Push(devuelto);
                MessageBox.Show($"Libro '{devuelto.Titulo}' devuelto correctamente.");
                MostrarLibros();
            }
            else
                MessageBox.Show("No hay préstamos pendientes.");
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            listBoxDatos.Items.Clear();
            foreach (var libro in pila.ObtenerDevoluciones())
                listBoxDatos.Items.Add(libro);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
