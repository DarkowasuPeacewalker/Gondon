#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
LOG_FILE="$PROJECT_DIR/Builds/windows-build.log"

resolve_unity_bin() {
  if [[ $# -ge 1 && -n "${1:-}" ]]; then
    echo "$1"
    return 0
  fi

  if [[ -n "${UNITY_BIN:-}" ]]; then
    echo "$UNITY_BIN"
    return 0
  fi

  local candidates=(
    "$PROJECT_DIR/Unity/Editor/Unity"
    "$PROJECT_DIR/Tools/Unity/Editor/Unity"
    "/opt/unity/Editor/Unity"
    "/opt/Unity/Editor/Unity"
    "$PROJECT_DIR/.tools/unity-cli-main/Editor/Unity"
    "$PROJECT_DIR/.tools/unity-cli-main/Editor/Unity.exe"
  )

  for candidate in "${candidates[@]}"; do
    if [[ -x "$candidate" ]]; then
      echo "$candidate"
      return 0
    fi
  done

  local discovered
  discovered="$(find "$PROJECT_DIR/.tools" -type f \( -name Unity -o -name Unity.exe \) 2>/dev/null | head -n 1 || true)"
  if [[ -n "$discovered" && -x "$discovered" ]]; then
    echo "$discovered"
    return 0
  fi

  return 1
}

if ! UNITY_BIN_PATH="$(resolve_unity_bin "${1:-}")"; then
  echo "Unity binary not found."
  echo "Usage: $0 <UNITY_EDITOR_PATH>"
  echo "Or set UNITY_BIN=/path/to/Unity"
  exit 1
fi

mkdir -p "$PROJECT_DIR/Builds"

"$UNITY_BIN_PATH" \
  -batchmode \
  -nographics \
  -quit \
  -projectPath "$PROJECT_DIR" \
  -executeMethod PrimitiveKnight.Editor.BuildScript.BuildWindows \
  -logFile "$LOG_FILE"

echo "Build finished. Log: $LOG_FILE"
