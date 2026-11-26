using System;
using ListaEnlazadaImagenes;
using ListaSimplementeEnlazadaVideo;

internal static class VerificarListas
{
    private static int revisiones;

    private static void Verificar(bool seCumple, string descripcion)
    {
        if (!seCumple) throw new InvalidOperationException(descripcion);
        revisiones++;
    }

    private static void ProbarGaleria(string ruta)
    {
        using (var lista = new ListaDobleEnlazadaImagenes())
        {
            Verificar(lista.Cantidad == 0 && lista.PosicionActual == 0, "Contador de galeria vacia.");
            Verificar(lista.Reiniciar() == null && lista.ObtenerActual() == null &&
                lista.ObtenerSiguiente() == null && lista.ObtenerAnterior() == null, "Navegacion con galeria vacia.");

            lista.AgregarImagen("1", ruta);
            var primero = lista.ObtenerActual();
            Verificar(primero.Anterior == null && primero.Siguiente == null, "Un nodo no conecta consigo mismo.");
            Verificar(!lista.PuedeAvanzar && !lista.PuedeRetroceder, "Botones bloqueados con un solo nodo.");
            Verificar(lista.ObtenerAnterior() == primero && lista.ObtenerSiguiente() == primero, "Se mantiene la unica imagen.");

            for (int i = 2; i <= 4; i++) lista.AgregarImagen(i.ToString(), ruta);
            Verificar(lista.Cantidad == 4 && lista.PosicionActual == 1, "Estable al insertar imagenes.");
            for (int i = 2; i <= 4; i++)
            {
                var anterior = lista.ObtenerActual();
                var nodo = lista.ObtenerSiguiente();
                Verificar(nodo.Anterior == anterior && anterior.Siguiente == nodo, "Enlace reciproco " + i);
                Verificar(nodo.Nombre == i.ToString() && lista.PosicionActual == i, "Posicion de imagen " + i);
            }
            var ultimo = lista.ObtenerActual();
            Verificar(ultimo.Siguiente == null && !lista.PuedeAvanzar && lista.ObtenerSiguiente() == ultimo, "Limite final sin vuelta.");

            lista.AgregarImagen("5", ruta);
            Verificar(lista.PosicionActual == 4 && lista.PuedeAvanzar, "Insercion mientras se mira el ultimo.");
            Verificar(lista.ObtenerSiguiente().Nombre == "5" && lista.PosicionActual == 5, "Nuevo final.");
            for (int i = 4; i >= 1; i--)
                Verificar(lista.ObtenerAnterior().Nombre == i.ToString() && lista.PosicionActual == i, "Retroceso de imagen " + i);
            Verificar(lista.ObtenerAnterior() == primero && !lista.PuedeRetroceder, "Limite inicial sin vuelta.");
            lista.ObtenerSiguiente();
            Verificar(lista.Reiniciar() == primero && lista.PosicionActual == 1, "Reinicio de galeria.");
        }
    }

    private static void ProbarTelevisor()
    {
        var lista = new ListaDobleCircularCanales();
        Verificar(lista.Cantidad == 0 && lista.PosicionActual == 0, "Contador de televisor vacio.");
        Verificar(lista.Reiniciar() == null && lista.ObtenerActual() == null &&
            lista.ObtenerSiguiente() == null && lista.ObtenerAnterior() == null, "Navegacion con televisor vacio.");

        lista.AgregarCanal("1", "Demo", "1.mp4");
        var primero = lista.ObtenerActual();
        Verificar(primero.Anterior == primero && primero.Siguiente == primero, "Un nodo circular se apunta a si mismo.");
        Verificar(lista.ObtenerSiguiente() == primero && lista.ObtenerAnterior() == primero && lista.PosicionActual == 1, "Vuelta con un nodo.");

        for (int i = 2; i <= 4; i++) lista.AgregarCanal(i.ToString(), "Demo", i + ".mp4");
        Verificar(lista.Cantidad == 4 && lista.PosicionActual == 1, "Estable al insertar canales.");
        for (int i = 2; i <= 4; i++)
        {
            var anterior = lista.ObtenerActual();
            var nodo = lista.ObtenerSiguiente();
            Verificar(nodo.Anterior == anterior && anterior.Siguiente == nodo, "Enlace reciproco de canal " + i);
            Verificar(nodo.Nombre == i.ToString() && lista.PosicionActual == i, "Posicion de canal " + i);
        }
        var ultimo = lista.ObtenerActual();
        Verificar(ultimo.Siguiente == primero && primero.Anterior == ultimo, "Cierre del circulo en ambas direcciones.");
        Verificar(lista.ObtenerSiguiente() == primero && lista.PosicionActual == 1, "Vuelta del ultimo al primero.");
        Verificar(lista.ObtenerAnterior() == ultimo && lista.PosicionActual == 4, "Vuelta del primero al ultimo.");
        for (int i = 3; i >= 1; i--)
            Verificar(lista.ObtenerAnterior().Nombre == i.ToString() && lista.PosicionActual == i, "Retroceso de canal " + i);

        lista.ObtenerAnterior();
        lista.AgregarCanal("5", "Demo", "5.mp4");
        Verificar(lista.ObtenerSiguiente().Nombre == "5" && lista.PosicionActual == 5, "Insercion en el circulo mientras se mira el ultimo.");
        Verificar(lista.ObtenerSiguiente() == primero && lista.PosicionActual == 1, "El nuevo final cierra el circulo.");
        Verificar(lista.ObtenerAnterior().Nombre == "5" && lista.PosicionActual == 5, "El inicio apunta al nuevo final.");
        Verificar(lista.Reiniciar() == primero && lista.PosicionActual == 1, "Reinicio del televisor.");
    }

    private static int Main(string[] argumentos)
    {
        try
        {
            ProbarGaleria(argumentos[0]);
            ProbarTelevisor();
            Console.WriteLine("OK: " + revisiones + " comprobaciones de listas.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }
}
