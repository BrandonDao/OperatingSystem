#!/usr/bin/env bash

set -euo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
assembler="$script_dir/../../Assembler/bin/Debug/net10.0/Assembler.exe"
output_dir="$script_dir/build"

mkdir -p "$output_dir"

shopt -s nullglob
for source_file in "$script_dir"/*.asm; do
	file_name="$(basename "$source_file" .asm)"
	"$assembler" "$source_file" "$output_dir/$file_name.bin"
done