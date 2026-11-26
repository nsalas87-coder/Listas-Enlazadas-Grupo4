$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$compilador = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (-not (Test-Path $compilador)) {
    throw 'No se encontro el compilador de .NET Framework en este equipo.'
}

$temporal = Join-Path ([System.IO.Path]::GetTempPath()) ('prueba-listas-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temporal | Out-Null
try {
    $exe = Join-Path $temporal 'Validar-Listas.exe'
    $archivos = @(
        (Join-Path $PSScriptRoot 'VerificarListas.cs')
        (Join-Path $raiz 'WindowsFormsApp3\NodoImagen.cs')
        (Join-Path $raiz 'WindowsFormsApp3\ListaDobleEnlazadaImagenes.cs')
        (Join-Path $raiz 'ListaSimplementeEnlazadaVideo\NodoCanal.cs')
        (Join-Path $raiz 'ListaSimplementeEnlazadaVideo\ListaDobleCircularCanales.cs')
    )
    & $compilador /nologo /target:exe /reference:System.Drawing.dll "/out:$exe" @archivos
    if ($LASTEXITCODE -ne 0) { throw 'No se pudieron compilar las clases.' }
    & $exe (Join-Path $raiz 'WindowsFormsApp3\Imagenes\arenal.jpg')
    if ($LASTEXITCODE -ne 0) { throw 'Fallo una prueba de listas.' }
}
finally {
    # La carpeta es nueva, de uso exclusivo de la prueba, y solo contiene el ejecutable.
    if (Test-Path $exe -PathType Leaf) { Remove-Item -LiteralPath $exe }
    Remove-Item -LiteralPath $temporal
}
