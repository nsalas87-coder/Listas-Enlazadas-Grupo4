using System.Drawing;

namespace ListaEnlazadaImagenes
{
    /// <summary>
    /// Nodo de la lista doblemente enlazada.
    /// Guarda la imagen y las referencias al nodo anterior y al siguiente.
    /// </summary>
    internal class NodoImagen
    {
        public string Nombre { get; private set; }
        public Image Imagen { get; private set; }
        public NodoImagen Siguiente { get; set; }
        public NodoImagen Anterior { get; set; }

        public NodoImagen(string nombre, string ruta)
        {
            Nombre = nombre;
            // Copia la imagen para no dejar bloqueado el archivo en disco.
            using (Image original = Image.FromFile(ruta))
                Imagen = new Bitmap(original);
            Siguiente = null;
            Anterior = null;
        }
    }
}
