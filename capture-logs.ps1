# Script para capturar logs de Android
Write-Host "Capturando logs de Android..." -ForegroundColor Green
Write-Host "Presiona Ctrl+C para detener" -ForegroundColor Yellow
Write-Host ""

# Limpiar logs anteriores
adb logcat -c

# Capturar logs filtrados
adb logcat | Select-String -Pattern "InventarioFacturacion|mono|FATAL|AndroidRuntime|Exception"
