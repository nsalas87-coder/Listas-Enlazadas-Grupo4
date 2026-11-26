namespace ListaSimplementeEnlazadaVideo
{
    /// <summary>
    /// Lista doblemente enlazada circular.
    /// La cabeza apunta hacia la cola con Anterior y la cola regresa a la cabeza con Siguiente.
    /// </summary>
    internal class ListaDobleCircularCanales
    {
        private NodoCanal cabeza;
        private NodoCanal cola;
        private NodoCanal actual;
        private int posicionActual;

        public int Cantidad { get; private set; }
        public int PosicionActual { get { return actual == null ? 0 : posicionActual; } }

        public void AgregarCanal(string nombre, string categoria, string rutaVideo)
        {
            NodoCanal nuevoNodo = new NodoCanal(nombre, categoria, rutaVideo);

            if (cabeza == null)
            {
                cabeza = nuevoNodo;
                cola = nuevoNodo;
                actual = nuevoNodo;

                // Un único nodo se apunta a sí mismo en ambos sentidos.
                nuevoNodo.Siguiente = nuevoNodo;
                nuevoNodo.Anterior = nuevoNodo;
                Cantidad = 1;
                posicionActual = 1;
                return;
            }

            // Inserción al final manteniendo el círculo en las dos direcciones.
            nuevoNodo.Anterior = cola;
            nuevoNodo.Siguiente = cabeza;
            cola.Siguiente = nuevoNodo;
            cabeza.Anterior = nuevoNodo;
            cola = nuevoNodo;
            Cantidad++;
        }

        public NodoCanal ObtenerActual()
        {
            return actual;
        }

        public NodoCanal ObtenerSiguiente()
        {
            if (actual == null) return null;

            actual = actual.Siguiente;
            posicionActual = posicionActual == Cantidad ? 1 : posicionActual + 1;
            return actual;
        }

        public NodoCanal ObtenerAnterior()
        {
            if (actual == null) return null;

            actual = actual.Anterior;
            posicionActual = posicionActual == 1 ? Cantidad : posicionActual - 1;
            return actual;
        }

        public NodoCanal Reiniciar()
        {
            actual = cabeza;
            posicionActual = actual == null ? 0 : 1;
            return actual;
        }
    }
}
