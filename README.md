# Proyecto de listas enlazadas

Solución de C# Windows Forms formada por los dos ejercicios solicitados:

1. **GaleriaDobleEnlazada («Postales de Costa Rica»):** galería construida con una lista doblemente enlazada no circular.
2. **TelevisorDobleCircular («NEXO TV»):** reproductor de canales construido con una lista doblemente enlazada circular.

## Cómo abrirlo

1. Descomprima el ZIP corregido en una carpeta nueva. No mezcle los archivos con la copia anterior.
2. Abra `WindowsFormsApp3.sln` con Visual Studio 2022.
3. En el Explorador de soluciones aparecerán los dos proyectos.
4. Para ejecutar uno, haga clic derecho sobre el proyecto y seleccione **Establecer como proyecto de inicio**. Según Visual Studio, el televisor puede aparecer como `TelevisorDobleCircular` o `ListaSimplementeEnlazadaVideo`.
5. Presione **F5** o el botón verde de iniciar.

## Galería doblemente enlazada

- Cada nodo guarda una imagen, un puntero `Siguiente` y un puntero `Anterior`.
- El primer nodo tiene `Anterior = null`.
- El último nodo tiene `Siguiente = null`.
- Los botones se desactivan al llegar a esos extremos.
- Las imágenes usan rutas relativas, por lo que funcionan al mover el proyecto a otra computadora.
- También puede navegarse con las flechas del teclado y reiniciarse con la tecla Inicio.

Archivos principales:

- `NodoImagen.cs`
- `ListaDobleEnlazadaImagenes.cs`
- `FormPrincipal.cs`

## Televisor doblemente enlazado circular

- Cada nodo guarda el nombre, la categoría y la ruta del clip del canal.
- Cada nodo tiene los punteros `Siguiente` y `Anterior`.
- `cola.Siguiente` apunta a `cabeza`.
- `cabeza.Anterior` apunta a `cola`.
- Al avanzar desde el último canal se regresa al primero.
- Al retroceder desde el primero se pasa al último.
- Los cuatro clips MP4 son animaciones de las postales y vienen en la carpeta `Videos`: no se necesita internet.

Archivos principales:

- `NodoCanal.cs`
- `ListaDobleCircularCanales.cs`
- `Form1.cs`

## Importante

La estructura fue programada manualmente. No se utiliza `List<T>`, `LinkedList<T>` ni otra colección que haga el trabajo de la lista automáticamente.

La solución conserva **.NET Framework 4.8.1** y utiliza la carga de trabajo **Desarrollo de escritorio de .NET** de Visual Studio. El formulario del televisor usa `MediaElement` (WPF) dentro de un panel de Windows Forms para reproducir los MP4. Ya no utiliza referencias ActiveX/COM ni el recurso binario `Form1.resx`. No es necesario cambiar la configuración de seguridad del equipo. La reproducción usa los componentes multimedia de Windows.

## Cómo demostrar la diferencia

- **Galería:** desde la primera, Anterior está deshabilitado. Avance hasta la cuarta: Siguiente queda deshabilitado. Presione Anterior y luego Reiniciar para regresar a la primera.
- **NEXO TV:** desde el canal 01, presione Anterior para pasar al 04. Presione Siguiente para volver al 01. Los dos cambios muestran un aviso de vuelta en pantalla.

Para verificar la lógica sin abrir los formularios, ejecute `Pruebas\Validar-Listas.ps1` en Windows PowerShell. Las pruebas compilan las clases del proyecto y cubren listas vacías, un nodo, varios nodos, límites, vueltas y reinicio. Esa prueba no verifica el reproductor: abra los dos formularios y reproduzca los cuatro clips en el equipo de la demo.

## Recursos visuales

Las cuatro imágenes son ilustraciones generadas para el proyecto, inspiradas en el Arenal, Monteverde, Manuel Antonio y el Poás. Los clips son animaciones silenciosas de esas mismas ilustraciones.
