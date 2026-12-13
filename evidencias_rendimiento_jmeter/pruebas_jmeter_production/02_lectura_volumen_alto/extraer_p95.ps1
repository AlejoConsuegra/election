# Configuración
$RESULTADOS = "resultados_raw"
$ARCHIVO_SALIDA = "p95_lectura_alto.csv"

# Crear archivo de salida con encabezado
"Corrida,TotalPeticiones,Min,Max,Promedio,Mediana,p95,p99" | Out-File -FilePath $ARCHIVO_SALIDA -Encoding UTF8

Write-Host "=== EXTRAYENDO p95 DE 10 CORRIDAS ===" -ForegroundColor Green
Write-Host ""

for ($i = 1; $i -le 10; $i++) {
    $numero = $i.ToString("00")
    $archivoJtl = Join-Path $RESULTADOS "corrida_$numero.jtl"
    
    if (!(Test-Path $archivoJtl)) {
        Write-Host "  ERROR: No existe $archivoJtl" -ForegroundColor Red
        continue
    }
    
    # Leer el archivo CSV
    $datos = Import-Csv $archivoJtl
    
    # Filtrar solo HTTP Request (excluir Login)
    $httpRequests = $datos | Where-Object { $_.label -eq "HTTP Request" }
    
    if ($httpRequests.Count -eq 0) {
        Write-Host "  Corrida ${i}: Sin datos de HTTP Request" -ForegroundColor Yellow
        continue
    }
    
    # Extraer valores de elapsed y convertir a enteros
    $tiempos = $httpRequests | ForEach-Object { [int]$_.elapsed } | Sort-Object
    
    # Calcular estadísticas
    $total = $tiempos.Count
    $min = $tiempos[0]
    $max = $tiempos[-1]
    $promedio = [math]::Round(($tiempos | Measure-Object -Average).Average, 2)
    
    # Mediana (percentil 50)
    $posMediana = [math]::Floor($total * 0.5)
    $mediana = $tiempos[$posMediana]
    
    # Percentil 95
    $posP95 = [math]::Ceiling($total * 0.95) - 1
    $p95 = $tiempos[$posP95]
    
    # Percentil 99
    $posP99 = [math]::Ceiling($total * 0.99) - 1
    $p99 = $tiempos[$posP99]
    
    # Guardar en CSV
    "${i},${total},${min},${max},${promedio},${mediana},${p95},${p99}" | Out-File -FilePath $ARCHIVO_SALIDA -Append -Encoding UTF8
    
    Write-Host "  Corrida ${i}: Total=${total}, Min=${min}, Max=${max}, Prom=${promedio}, Med=${mediana}, p95=${p95}, p99=${p99}" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "=== COMPLETADO ===" -ForegroundColor Green
Write-Host "Resultados guardados en: $ARCHIVO_SALIDA" -ForegroundColor Yellow