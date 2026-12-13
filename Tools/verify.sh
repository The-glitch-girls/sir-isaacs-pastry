#!/usr/bin/env bash
# Compila los scripts del juego contra las DLL de Unity sin abrir el editor.
# UNITY_EDITOR_DATA apunta a la carpeta Editor/Data de Unity 6000.0.x.
set -eo pipefail
cd "$(dirname "$0")/.."
if [ -z "$DOTNET" ]; then
  if command -v dotnet >/dev/null 2>&1; then DOTNET=dotnet; else DOTNET="$HOME/.dotnet/dotnet"; fi
fi
"$DOTNET" build Tools/verify -nologo -v q -clp:NoSummary "$@"
# The tests need the game scripts, so they build second
if [ -d Assets/Editor ]; then
  "$DOTNET" build Tools/verify-editor -nologo -v q -clp:NoSummary "$@"
fi
if [ -d Assets/Tests ]; then
  "$DOTNET" build Tools/verify-tests -nologo -v q -clp:NoSummary "$@"
fi
