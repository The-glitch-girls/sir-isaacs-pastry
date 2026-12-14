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

# Optional: SPLIT_DATA_MB=90 splits the data file into pieces under that size, for
# hosts that reject large files (Vercel anonymous deployments allow 100 MB per file).
# The page template joins the pieces again in the browser.
if [ -n "${SPLIT_DATA_MB:-}" ]; then
  for data in "$OUT"/Build/*.data.unityweb "$OUT"/Build/*.data; do
    [ -f "$data" ] || continue
    split -b "${SPLIT_DATA_MB}M" -d -a 2 "$data" "$data.part"
    rm "$data"
    count=$(ls "$data".part* | wc -l)
    sed -i "s/var dataPartCount = 0;/var dataPartCount = $count;/" "$OUT/index.html"
    grep -q "var dataPartCount = $count;" "$OUT/index.html" || { echo "Could not write the part count into index.html" >&2; exit 1; }
    echo "Split $(basename "$data") into $(ls "$data".part* | wc -l) parts of up to ${SPLIT_DATA_MB} MB"
    ls -la "$data".part*
  done
fi
# Optional: SPLIT_WASM_MB=4 does the same for the wasm file (for upload paths that cap
# each file, such as the Vercel connector, which accepts about 6 MB per file).
if [ -n "${SPLIT_WASM_MB:-}" ]; then
  for wasm in "$OUT"/Build/*.wasm.unityweb "$OUT"/Build/*.wasm; do
    [ -f "$wasm" ] || continue
    split -b "${SPLIT_WASM_MB}M" -d -a 2 "$wasm" "$wasm.part"
    rm "$wasm"
    count=$(ls "$wasm".part* | wc -l)
    sed -i "s/var codePartCount = 0;/var codePartCount = $count;/" "$OUT/index.html"
    grep -q "var codePartCount = $count;" "$OUT/index.html" || { echo "Could not write the wasm part count into index.html" >&2; exit 1; }
    echo "Split $(basename "$wasm") into $count parts of up to ${SPLIT_WASM_MB} MB"
  done
fi
echo "WebGL build ready in $OUT"
ls -la "$OUT" "$OUT/Build"
