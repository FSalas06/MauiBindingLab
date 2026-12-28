#!/usr/bin/env zsh
set -e

MODULE="mylibrarymath"
AAR_NAME="${MODULE}-release.aar"
BINDING_DIR="MyMath.Android.Binding"

echo "→ Compilando AAR..."
(cd native/android && ./gradlew ":${MODULE}:clean" ":${MODULE}:assembleRelease")

echo "→ Reemplazando AAR y limpiando caché..."
cp -f "native/android/${MODULE}/build/outputs/aar/${AAR_NAME}" "${BINDING_DIR}/"
rm -rf "${BINDING_DIR}/bin" "${BINDING_DIR}/obj"

echo "→ Recompilando Binding y App MAUI..."
dotnet build "${BINDING_DIR}"
dotnet build BindingLab.App -f net10.0-android

echo "✓ Listo. Si DotRush no actualiza el autocompletado, recarga la ventana de VS Code."