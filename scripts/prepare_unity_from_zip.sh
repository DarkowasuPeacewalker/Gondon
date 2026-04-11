#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
ZIP_PATH="${1:-$PROJECT_DIR/unity-cli-main.zip}"
EXTRACT_DIR="$PROJECT_DIR/.tools"

if [[ ! -f "$ZIP_PATH" ]]; then
  echo "ZIP not found: $ZIP_PATH"
  echo "Place unity-cli-main.zip in repo root or pass path as argument."
  exit 1
fi

mkdir -p "$EXTRACT_DIR"
unzip -oq "$ZIP_PATH" -d "$EXTRACT_DIR"

# Try to find Unity executable inside extracted contents.
UNITY_BIN="$(find "$EXTRACT_DIR" -type f \( -name Unity -o -name Unity.exe \) | head -n 1 || true)"

if [[ -z "$UNITY_BIN" ]]; then
  echo "Archive extracted, but Unity binary not found in $EXTRACT_DIR"
  echo "If this archive is a wrapper/CLI, set UNITY_BIN to actual Unity Editor path before build."
  exit 2
fi

chmod +x "$UNITY_BIN" || true
echo "Unity binary detected: $UNITY_BIN"
echo "Run build with: UNITY_BIN='$UNITY_BIN' ./scripts/build_windows.sh"
