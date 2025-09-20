#!/bin/bash

# Script para ejecutar la Property API
# Uso: ./run.sh [comando]
# Comandos disponibles: build, test, run, clean, restore

set -e

PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
API_PROJECT="$PROJECT_ROOT/PropertyAPI.API"

case "${1:-run}" in
    "build")
        echo "🔨 Compilando la solución..."
        dotnet build
        echo "✅ Compilación exitosa"
        ;;
    "test")
        echo "🧪 Ejecutando pruebas..."
        dotnet test
        echo "✅ Pruebas completadas"
        ;;
    "run")
        echo "🚀 Iniciando la API..."
        echo "📍 URL: https://localhost:7001"
        echo "📚 Swagger: https://localhost:7001"
        echo "🛑 Presiona Ctrl+C para detener"
        dotnet run --project "$API_PROJECT"
        ;;
    "clean")
        echo "🧹 Limpiando archivos de compilación..."
        dotnet clean
        echo "✅ Limpieza completada"
        ;;
    "restore")
        echo "📦 Restaurando paquetes NuGet..."
        dotnet restore
        echo "✅ Paquetes restaurados"
        ;;
    "help"|"-h"|"--help")
        echo "Property API - Script de comandos"
        echo ""
        echo "Uso: ./run.sh [comando]"
        echo ""
        echo "Comandos disponibles:"
        echo "  build   - Compila la solución"
        echo "  test    - Ejecuta las pruebas unitarias"
        echo "  run     - Inicia la API (por defecto)"
        echo "  clean   - Limpia archivos de compilación"
        echo "  restore - Restaura paquetes NuGet"
        echo "  help    - Muestra esta ayuda"
        ;;
    *)
        echo "❌ Comando desconocido: $1"
        echo "Usa './run.sh help' para ver los comandos disponibles"
        exit 1
        ;;
esac

