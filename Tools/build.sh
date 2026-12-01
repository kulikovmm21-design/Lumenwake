#!/bin/bash
set -euo pipefail
PROJECT_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
EDITOR_BIN="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.11f1/Unity.app/Contents/MacOS/Unity}"
mkdir -p "$PROJECT_ROOT/QA"
"$EDITOR_BIN" -batchmode -projectPath "$PROJECT_ROOT" -executeMethod Lumenwake.Editor.ContentBuilder.Build -quit -logFile "$PROJECT_ROOT/QA/build.log"
