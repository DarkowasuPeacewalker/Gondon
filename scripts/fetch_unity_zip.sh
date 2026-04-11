#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
URL="${1:-}"
OUT_ZIP="${2:-$PROJECT_DIR/unity-cli-main.zip}"

if [[ -z "$URL" ]]; then
  echo "Usage: $0 <zip_url> [output_zip_path]"
  echo "Example: $0 https://example.com/unity-cli-main.zip"
  exit 1
fi

mkdir -p "$(dirname "$OUT_ZIP")"
curl -fL "$URL" -o "$OUT_ZIP"
echo "Downloaded: $OUT_ZIP"
