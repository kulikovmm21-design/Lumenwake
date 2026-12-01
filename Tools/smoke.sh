#!/bin/bash
set -euo pipefail
PROJECT_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
"$PROJECT_ROOT/Builds/Lumenwake.app/Contents/MacOS/Lumenwake" -lumenSmoke -lumenQaPath "$PROJECT_ROOT/QA" -logFile "$PROJECT_ROOT/QA/player-smoke.log"
cat "$PROJECT_ROOT/QA/smoke-results.txt"
