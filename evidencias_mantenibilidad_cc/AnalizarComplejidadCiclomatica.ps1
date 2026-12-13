# =============================================================================
# Análisis Automatizado de Complejidad Ciclomática - Backend .NET
# Implementación del algoritmo de McCabe (P + 1)
# Autor: Alejandro Antonio Consuegra Torres
# Fecha: Diciembre 2026
# =============================================================================

param(
    [string]$RutaProyecto = "./Election.CRM.API",
    [string]$RutaSalida = "./evidencias_mantenibilidad_cc/resultados_cc.csv"
)

# Palabras clave que incrementan la complejidad ciclomática
$PuntosDecision = @(
    'if\s*\(',
    'else\s+if\s*\(',
    'for\s*\(',
    'foreach\s*\(',
    'while\s*\(',
    'case\s+',
    'catch\s*\(',
    '\?\?',
    '\|\|',
    '&&'
)

# Buscar todos los archivos .cs en el proyecto (excluir bin, obj, Migrations)
$ArchivosCS = Get-ChildItem -Path $RutaProyecto -Recurse -Filter "*.cs" | 
    Where-Object { 
        $_.FullName -notmatch '\\bin\\' -and 
        $_.FullName -notmatch '\\obj\\' -and 
        $_.FullName -notmatch '\\Migrations\\'
    }

$Resultados = @()

foreach ($Archivo in $ArchivosCS) {
    $Contenido = Get-Content $Archivo.FullName -Raw
    $Lineas = Get-Content $Archivo.FullName
    
    # Extraer métodos usando regex
    $PatronMetodo = '(public|private|protected|internal)\s+(static\s+)?(async\s+)?[\w<>\[\]]+\s+(\w+)\s*\([^)]*\)\s*(async)?\s*\{?'
    $Metodos = [regex]::Matches($Contenido, $PatronMetodo)
    
    foreach ($Metodo in $Metodos) {
        $NombreMetodo = $Metodo.Groups[4].Value
        $PosicionInicio = $Metodo.Index
        
        # Encontrar el cuerpo del método (balanceo de llaves)
        $LlaveAbierta = 0
        $PosicionActual = $Metodo.Index
        $EncontradoInicio = $false
        
        for ($i = $PosicionActual; $i -lt $Contenido.Length; $i++) {
            if ($Contenido[$i] -eq '{') {
                $LlaveAbierta++
                $EncontradoInicio = $true
            } elseif ($Contenido[$i] -eq '}') {
                $LlaveAbierta--
                if ($LlaveAbierta -eq 0 -and $EncontradoInicio) {
                    $CuerpoMetodo = $Contenido.Substring($PosicionActual, $i - $PosicionActual + 1)
                    break
                }
            }
        }
        
        # Contar puntos de decisión
        $Puntos = 0
        foreach ($Patron in $PuntosDecision) {
            $Coincidencias = [regex]::Matches($CuerpoMetodo, $Patron)
            $Puntos += $Coincidencias.Count
        }
        
        # CC = P + 1
        $CC = $Puntos + 1
        
        $Resultados += [PSCustomObject]@{
            Archivo = $Archivo.Name
            Metodo = $NombreMetodo
            PuntosDecision = $Puntos
            ComplejidadCiclomatica = $CC
        }
    }
}

# Ordenar por CC descendente
$ResultadosOrdenados = $Resultados | Sort-Object -Property ComplejidadCiclomatica -Descending

# Exportar a CSV
$ResultadosOrdenados | Export-Csv -Path $RutaSalida -NoTypeInformation -Encoding UTF8

# Mostrar resumen en consola
Write-Host "`n========================================" -ForegroundColor Green
Write-Host "ANÁLISIS DE COMPLEJIDAD CICLOMÁTICA" -ForegroundColor Green
Write-Host "========================================`n" -ForegroundColor Green

Write-Host "Total de métodos analizados: $($Resultados.Count)" -ForegroundColor Cyan
Write-Host "Métodos con CC > 10 (alto riesgo): $(($Resultados | Where-Object { $_.ComplejidadCiclomatica -gt 10 }).Count)" -ForegroundColor $(if (($Resultados | Where-Object { $_.ComplejidadCiclomatica -gt 10 }).Count -gt 0) { 'Red' } else { 'Green' })
Write-Host "Métodos con CC entre 6-10 (riesgo moderado): $(($Resultados | Where-Object { $_.ComplejidadCiclomatica -ge 6 -and $_.ComplejidadCiclomatica -le 10 }).Count)" -ForegroundColor Yellow
Write-Host "Métodos con CC <= 5 (bajo riesgo): $(($Resultados | Where-Object { $_.ComplejidadCiclomatica -le 5 }).Count)`n" -ForegroundColor Green

Write-Host "Top 10 métodos con mayor complejidad:" -ForegroundColor Magenta
$ResultadosOrdenados | Select-Object -First 10 | Format-Table -AutoSize

Write-Host "Resultados exportados a: $RutaSalida" -ForegroundColor Green