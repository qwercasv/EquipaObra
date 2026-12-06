param(
    [Parameter(Mandatory = $true)]
    [string]$Destino
)

$ErrorActionPreference = 'Stop'
$raizProyecto = Split-Path $PSScriptRoot -Parent
$destinoAbsoluto = [IO.Path]::GetFullPath($Destino)
$apiAnterior = $env:VITE_API_URL

try {
    $env:VITE_API_URL = '/api'
    Push-Location (Join-Path $raizProyecto 'equipaobra-front')
    try {
        npm run build
        if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación de React.' }
    } finally {
        Pop-Location
    }

    dotnet publish (Join-Path $raizProyecto 'EquipaObra.csproj') -c Release -o $destinoAbsoluto
    if ($LASTEXITCODE -ne 0) { throw 'Falló la publicación de la API.' }
    $configuracionDesarrollo = Join-Path $destinoAbsoluto 'appsettings.Development.json'
    if (Test-Path -LiteralPath $configuracionDesarrollo) {
        Remove-Item -LiteralPath $configuracionDesarrollo
    }

    $raizWeb = Join-Path $destinoAbsoluto 'wwwroot'
    New-Item -ItemType Directory -Path $raizWeb -Force | Out-Null
    Copy-Item -Path (Join-Path $raizProyecto 'equipaobra-front/dist/*') -Destination $raizWeb -Recurse -Force
    Write-Output "Paquete preparado en $destinoAbsoluto"
} finally {
    $env:VITE_API_URL = $apiAnterior
}
