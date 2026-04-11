#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
LOG_FILE="$PROJECT_DIR/Builds/linux-build.log"
UNITY_BIN_PATH="${1:-${UNITY_BIN:-/opt/unity/Editor/Unity}}"

if [[ ! -x "$UNITY_BIN_PATH" ]]; then
  echo "Unity binary not executable: $UNITY_BIN_PATH"
  exit 1
fi

mkdir -p "$PROJECT_DIR/Builds"

"$UNITY_BIN_PATH" \
  -batchmode \
  -nographics \
  -quit \
  -projectPath "$PROJECT_DIR" \
  -executeMethod PrimitiveKnight.Editor.BuildScript.BuildLinux \
  -logFile "$LOG_FILE"

echo "Build finished. Log: $LOG_FILE"
