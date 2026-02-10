# Script de Publicación - AcademiEnroll
# Este script compila la aplicación para producción

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  AcademiEnroll - Script de Publicación" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Directorio de publicación
$publishDir = ".\publish"

# Limpiar directorio de publicación anterior
if (Test-Path $publishDir) {
    Write-Host "Limpiando directorio de publicación anterior..." -ForegroundColor Yellow
    Remove-Item -Path $publishDir -Recurse -Force
}

# Compilar y publicar la aplicación
Write-Host "Compilando aplicación para producción..." -ForegroundColor Green
dotnet publish -c Release -o $publishDir

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  ✓ Publicación completada exitosamente" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Los archivos publicados están en: $publishDir" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Para ejecutar la aplicación publicada:" -ForegroundColor Yellow
    Write-Host "  cd $publishDir" -ForegroundColor White
    Write-Host "  dotnet AcademiEnroll.dll" -ForegroundColor White
    Write-Host ""
    Write-Host "Credenciales de Administrador para Portafolio:" -ForegroundColor Magenta
    Write-Host "  Correo: admin@portfolio.com" -ForegroundColor White
    Write-Host "  Contraseña: Admin2026!" -ForegroundColor White
    Write-Host ""
} else {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "  ✗ Error en la publicación" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
}
