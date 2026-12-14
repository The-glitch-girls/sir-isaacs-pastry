#!/usr/bin/env bash
# Builds the WebGL (browser) version into Builds/WebGL and adds vercel.json.
#
# Usage:
#   bash Tools/build_webgl.sh
#   UNITY=/path/to/Unity bash Tools/build_webgl.sh
#
# Needs Unity 6000.0.85f2 with Web Build Support and an active license.
# The editor must be closed for this project (Unity locks the project folder).
set -eo pipefail
cd "$(dirname "$0")/.."

UNITY="${UNITY:-$HOME/unity/6000.0.85f2/Editor/Unity}"
OUT="Builds/WebGL"
mkdir -p Logs

if [ ! -d "$(dirname "$UNITY")/Data/PlaybackEngines/WebGLSupport" ]; then
  echo "Web Build Support is not installed for $UNITY" >&2
  exit 1
fi

"$UNITY" -batchmode -nographics -quit \
  -projectPath "$PWD" \
  -buildTarget WebGL \
  -executeMethod SirIsaac.EditorTools.WebGLBuild.Build \
  -logFile - || { echo "Unity build failed; see the log above." >&2; exit 1; }

if [ ! -f "$OUT/index.html" ]; then
  echo "No $OUT/index.html after the build." >&2
  exit 1
fi

cp Tools/webgl/vercel.json "$OUT/vercel.json"
echo "WebGL build ready in $OUT"
ls -la "$OUT" "$OUT/Build"
