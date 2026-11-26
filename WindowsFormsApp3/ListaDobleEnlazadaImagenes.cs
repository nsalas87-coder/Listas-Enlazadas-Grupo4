using System;

namespace ListaEnlazadaImagenes
{
    /// <summary>
    /// Lista doblemente enlazada NO circular para la galería.
    /// El primer nodo no tiene anterior y el último no tiene siguiente.
    /// </summary>
    internal class ListaDobleEnlazadaImagenes : IDisposable
    {
        private NodoImagen cabeza;
        private NodoImagen cola;
        private NodoImagen actual;
        private int posicionActual;

        public int Cantidad { get; private set; }
        public int PosicionActual { get { return actual == null ? 0 : posicionActual; } }
        public bool PuedeAvanzar { get { return actual != null && actual.Siguiente != null; } }
        public bool PuedeRetroceder { get { return actual != null && actual.Anterior != null; } }

        public void AgregarImagen(string nombre, string ruta)
        {
            NodoImagen nuevoNodo = new NodoImagen(nombre, ruta);

            if (cabeza == null)
            {
                cabeza = nuevoNodo;
                cola = nuevoNodo;
                actual = nuevoNodo;
                Cantidad = 1;
                posicionActual = 1;
                return;
            }

            // Se enlaza el nodo nuevo en ambos sentidos.
            nuevoNodo.Anterior = cola;
            cola.Siguiente = nuevoNodo;
            cola = nuevoNodo;
            Cantidad++;
        }

        public NodoImagen ObtenerActual()
        {
            return actual;
        }

        public NodoImagen ObtenerSiguiente()
        {
            if (PuedeAvanzar)
            {
                actual = actual.Siguiente;
                posicionActual++;
            }

            return actual;
        }

        public NodoImagen ObtenerAnterior()
        {
            if (PuedeRetroceder)
            {
                actual = actual.Anterior;
                posicionActual--;
            }

            return actual;
        }

        public NodoImagen Reiniciar()
        {
            actual = cabeza;
            posicionActual = actual == null ? 0 : 1;
            return actual;
        }

        // La galería es dueña de las imágenes y las libera al cerrarse.
        public void Dispose()
        {
            NodoImagen nodo = cabeza;
            while (nodo != null)
            {
                nodo.Imagen.Dispose();
                nodo = nodo.Siguiente;
            }
            cabeza = cola = actual = null;
            Cantidad = posicionActual = 0;
        }
    }
}
