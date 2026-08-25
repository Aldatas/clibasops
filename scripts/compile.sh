#! /usr/bin/env bash

set -euo pipefail

# Always move to project root
cd "$(dirname "$0")/.."

if [ "$#" -eq 0 ]; then
    echo "Usage: scripts/compile.sh <file.c> [file.c ...]"
    exit 1
fi

files=()

for file in "$@"; do
    files+=("src/$file")
done

mkdir -p build

gcc \
    -std=c23 \
    -Wall \
    -Wextra \
    -Wpedantic \
    -g \
    "${files[@]}" \
    -o build/bin
