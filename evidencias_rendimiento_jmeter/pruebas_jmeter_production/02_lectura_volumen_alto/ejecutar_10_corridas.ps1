# Configuración para Volumen Alto (10,000 registros)
$JMETER_EXE = "C:\Herramientas\apache-jmeter-5.6.3\bin\jmeter.bat"
$JMX = "prueba_lectura.jmx"
$RESULTADOS = "resultados_raw"
$REPETICIONES = 10
$PAUSA_SEGUNDOS = 65

# Verificar que JMeter existe
if (!(Test-Path $JMETER_EXE)) {
    Write-Host "ERROR: No se encontro JMeter en $JMETER_EXE" -ForegroundColor Red
    exit
}

# Crear carpeta si no existe
if (!(Test-Path $RESULTADOS)) {
    New-Item -ItemType Directory -Path $RESULTADOS | Out-Null
}

Write-Host "=== INICIANDO 10 CORRIDAS DE LECTURA (VOLUMEN ALTO: 10,000 REGISTROS) ===" -ForegroundColor Green
Write-Host "Pausa entre corridas: $PAUSA_SEGUNDOS segundos" -ForegroundColor Yellow
Write-Host ""

for ($i = 1; $i -le $REPETICIONES; $i++) {
    $numero = $i.ToString("00")
    $archivoSalida = Join-Path $RESULTADOS "corrida_$numero.jtl"
    
    Write-Host "Corrida $i de $REPETICIONES..." -ForegroundColor Cyan
    
    # Ejecutar JMeter con ruta completa
    & $JMETER_EXE -n -t $JMX -l $archivoSalida
    
    if (Test-Path $archivoSalida) {
        # Contar errores
        $errores = (Import-Csv $archivoSalida | Where-Object { $_.success -eq "false" }).Count
        $total = (Import-Csv $archivoSalida).Count
        Write-Host "  OK - Guardado: $archivoSalida | Total: $total | Errores: $errores" -ForegroundColor Green
    } else {
        Write-Host "  ERROR - No se genero el archivo" -ForegroundColor Red
    }
    
    if ($i -lt $REPETICIONES) {
        Write-Host "  Esperando $PAUSA_SEGUNDOS segundos por Rate Limiting..." -ForegroundColor DarkGray
        Start-Sleep -Seconds $PAUSA_SEGUNDOS
    }
}

Write-Host ""
Write-Host "=== COMPLETADO ===" -ForegroundColor Green
Write-Host "Archivos generados en: $RESULTADOS" -ForegroundColor Yellow