using System;
using System.IO;
using System.Windows.Forms;

namespace ListaEnlazadaImagenes
{
    public partial class FormPrincipal : Form
    {
        private ListaDobleEnlazadaImagenes galeria;

        public FormPrincipal()
        {
            InitializeComponent();
            InicializarGaleria();
        }

        private void InicializarGaleria()
        {
            galeria = new ListaDobleEnlazadaImagenes();

            // Esta ruta funciona en cualquier computadora donde se abra el proyecto.
            string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagenes");

            AgregarSiExiste("Amanecer en el Arenal", Path.Combine(carpeta, "arenal.jpg"));
            AgregarSiExiste("Bosque nuboso de Monteverde", Path.Combine(carpeta, "monteverde.jpg"));
            AgregarSiExiste("Playa de Manuel Antonio", Path.Combine(carpeta, "manuel-antonio.jpg"));
            AgregarSiExiste("Cráter del volcán Poás", Path.Combine(carpeta, "poas.jpg"));

            MostrarNodo(galeria.ObtenerActual());
        }

        private void AgregarSiExiste(string nombre, string ruta)
        {
            if (File.Exists(ruta))
                galeria.AgregarImagen(nombre, ruta);
        }

        private void MostrarNodo(NodoImagen nodo)
        {
            if (nodo == null)
            {
                lblTituloImagen.Text = "No se encontraron imágenes";
                lblContador.Text = "0 de 0";
                lblEstado.Text = "Verifique la carpeta Imagenes del proyecto.";
                pictureBoxImagen.Image = null;
                btnAnterior.Enabled = false;
                btnSiguiente.Enabled = false;
                btnReiniciar.Enabled = false;
                return;
            }

            pictureBoxImagen.Image = nodo.Imagen;
            lblTituloImagen.Text = nodo.Nombre;
            lblContador.Text = galeria.PosicionActual + " de " + galeria.Cantidad;
            btnAnterior.Enabled = galeria.PuedeRetroceder;
            btnSiguiente.Enabled = galeria.PuedeAvanzar;
            btnReiniciar.Enabled = galeria.PuedeRetroceder;

            if (galeria.Cantidad == 1)
                lblEstado.Text = "Una sola imagen · Ambos enlaces son null";
            else if (!galeria.PuedeRetroceder)
                lblEstado.Text = "Inicio de la lista · Anterior = null";
            else if (!galeria.PuedeAvanzar)
                lblEstado.Text = "Final de la lista · Siguiente = null";
            else
                lblEstado.Text = "Nodo conectado en ambas direcciones";
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            MostrarNodo(galeria.ObtenerAnterior());
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            MostrarNodo(galeria.ObtenerSiguiente());
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            MostrarNodo(galeria.Reiniciar());
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left)
                btnAnterior.PerformClick();
            else if (keyData == Keys.Right)
                btnSiguiente.PerformClick();
            else if (keyData == Keys.Home)
                btnReiniciar.PerformClick();
            else
                return base.ProcessCmdKey(ref msg, keyData);
            return true;
        }
    }
}
