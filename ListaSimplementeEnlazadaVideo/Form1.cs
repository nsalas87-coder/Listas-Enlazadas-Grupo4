using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Forms.Integration;

namespace ListaSimplementeEnlazadaVideo
{
    public partial class Form1 : Form
    {
        private ListaDobleCircularCanales canales;
        private MediaElement reproductor;
        private bool reproduciendo;

        public Form1()
        {
            InitializeComponent();
            InicializarCanales();
            Shown += AlMostrarTelevisor;
        }

        private void InicializarCanales()
        {
            canales = new ListaDobleCircularCanales();

            // Los clips viajan con el proyecto: no se necesita internet.
            string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Videos");
            canales.AgregarCanal("Arenal al amanecer", "VOLCANES", Path.Combine(carpeta, "arenal.mp4"));
            canales.AgregarCanal("Entre nubes", "MONTEVERDE", Path.Combine(carpeta, "monteverde.mp4"));
            canales.AgregarCanal("Costa del Pacífico", "MANUEL ANTONIO", Path.Combine(carpeta, "manuel-antonio.mp4"));
            canales.AgregarCanal("Dentro del Poás", "VOLCANES", Path.Combine(carpeta, "poas.mp4"));
        }

        private void AlMostrarTelevisor(object sender, EventArgs e)
        {
            InicializarReproductor();
            ReproducirCanal(canales.ObtenerActual());
        }

        private void InicializarReproductor()
        {
            // El formulario es WinForms; el elemento multimedia se aloja en su panel.
            reproductor = new MediaElement
            {
                LoadedBehavior = MediaState.Manual,
                UnloadedBehavior = MediaState.Close,
                Stretch = System.Windows.Media.Stretch.Uniform,
                Focusable = false
            };
            reproductor.MediaOpened += (sender, e) => btnReproducir.Enabled = true;
            reproductor.MediaEnded += (sender, e) =>
            {
                reproductor.Stop();
                CambiarEstadoReproduccion(false);
            };
            reproductor.MediaFailed += (sender, e) =>
            {
                CambiarEstadoReproduccion(false);
                btnReproducir.Enabled = false;
                lblExplicacion.Text = "No se pudo reproducir este clip. Todavía puedes cambiar de canal.";
            };

            var pantalla = new Grid { Background = System.Windows.Media.Brushes.Black };
            pantalla.Children.Add(reproductor);
            panelReproductor.Controls.Add(new ElementHost
            {
                Dock = DockStyle.Fill,
                TabStop = false,
                Child = pantalla
            });
        }

        private void ReproducirCanal(NodoCanal canal, string aviso = null)
        {
            reproductor.Close();
            reproductor.Source = null;
            CambiarEstadoReproduccion(false);
            btnReproducir.Enabled = false;

            if (canal == null)
            {
                lblNombreCanal.Text = "No hay canales disponibles";
                lblCategoria.Text = "LISTA VACÍA";
                lblNumeroCanal.Text = "SIN CANAL";
                lblContador.Text = "0 / 0";
                btnAnterior.Enabled = btnSiguiente.Enabled = btnReiniciar.Enabled = false;
                return;
            }

            lblNombreCanal.Text = canal.Nombre;
            lblCategoria.Text = canal.Categoria;
            lblNumeroCanal.Text = "CANAL " + canales.PosicionActual.ToString("00");
            lblContador.Text = canales.PosicionActual + " / " + canales.Cantidad;
            lblExplicacion.Text = aviso ?? "LISTA CIRCULAR  ·  El último canal conecta con el primero en ambos sentidos.";

            if (!File.Exists(canal.RutaVideo))
            {
                lblExplicacion.Text = "No se encontró el clip. Revisa la carpeta Videos de este proyecto.";
                return;
            }

            reproductor.Source = new Uri(canal.RutaVideo, UriKind.Absolute);
            reproductor.Play();
            CambiarEstadoReproduccion(true);
        }

        private void CambiarEstadoReproduccion(bool activo)
        {
            reproduciendo = activo;
            btnReproducir.Text = activo ? "Ⅱ  PAUSAR CLIP" : "▶  REPRODUCIR CLIP";
        }

        private void btnReproducir_Click(object sender, EventArgs e)
        {
            if (reproduciendo)
                reproductor.Pause();
            else
                reproductor.Play();
            CambiarEstadoReproduccion(!reproduciendo);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            bool dioLaVuelta = canales.PosicionActual == 1;
            ReproducirCanal(canales.ObtenerAnterior(),
                dioLaVuelta ? "VUELTA COMPLETA  ·  Del primer canal al último." : null);
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            bool dioLaVuelta = canales.PosicionActual == canales.Cantidad;
            ReproducirCanal(canales.ObtenerSiguiente(),
                dioLaVuelta ? "VUELTA COMPLETA  ·  Del último canal al primero." : null);
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            ReproducirCanal(canales.Reiniciar());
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
