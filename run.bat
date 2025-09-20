@echo off
REM Script para ejecutar la Property API en Windows
REM Uso: run.bat [comando]
REM Comandos disponibles: build, test, run, clean, restore

setlocal

if "%1"=="" set "1=run"

if "%1"=="build" (
    echo 🔨 Compilando la solución...
    dotnet build
    if %errorlevel% equ 0 (
        echo ✅ Compilación exitosa
    ) else (
        echo ❌ Compilation error
        exit /b 1
    )
) else if "%1"=="test" (
    echo 🧪 Ejecutando pruebas...
    dotnet test
    if %errorlevel% equ 0 (
        echo ✅ Pruebas completadas
    ) else (
        echo ❌ Test error
        exit /b 1
    )
) else if "%1"=="run" (
    echo 🚀 Iniciando la API...
    echo 📍 URL: https://localhost:7001
    echo 📚 Swagger: https://localhost:7001
    echo 🛑 Presiona Ctrl+C para detener
    dotnet run --project PropertyAPI.API
) else if "%1"=="clean" (
    echo 🧹 Limpiando archivos de compilación...
    dotnet clean
    echo ✅ Limpieza completada
) else if "%1"=="restore" (
    echo 📦 Restaurando paquetes NuGet...
    dotnet restore
    echo ✅ Paquetes restaurados
) else if "%1"=="help" (
    echo Property API - Script de comandos
    echo.
    echo Uso: run.bat [comando]
    echo.
    echo Comandos disponibles:
    echo   build   - Compila la solución
    echo   test    - Ejecuta las pruebas unitarias
    echo   run     - Inicia la API (por defecto)
    echo   clean   - Limpia archivos de compilación
    echo   restore - Restaura paquetes NuGet
    echo   help    - Muestra esta ayuda
) else (
    echo ❌ Comando desconocido: %1
    echo Usa 'run.bat help' para ver los comandos disponibles
    exit /b 1
)

endlocal

