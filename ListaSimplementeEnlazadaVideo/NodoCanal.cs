namespace ListaSimplementeEnlazadaVideo
{
    /// <summary>
    /// Nodo de una lista doblemente enlazada circular.
    /// </summary>
    internal class NodoCanal
    {
        public string Nombre { get; private set; }
        public string Categoria { get; private set; }
        public string RutaVideo { get; private set; }
        public NodoCanal Siguiente { get; set; }
        public NodoCanal Anterior { get; set; }

        public NodoCanal(string nombre, string categoria, string rutaVideo)
        {
            Nombre = nombre;
            Categoria = categoria;
            RutaVideo = rutaVideo;
            Siguiente = null;
            Anterior = null;
        }
    }
}
