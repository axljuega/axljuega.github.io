#!/usr/bin/env bash
# Ejecutar desde cualquier directorio, con mcs y mono instalados.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
command -v mcs >/dev/null
command -v mono >/dev/null
dir="$(mktemp -d)"
trap 'rm -rf "$dir"' EXIT
# Añade los dos campos que Streamer.bot inyecta, solamente en una copia de prueba.
sed 's/^public class CPHInline$/public partial class CPHInline/' "$root/commands/cmd_mention.cs" > "$dir/cmd_mention.cs"
mcs -out:"$dir/ensayo.exe" "$dir/cmd_mention.cs" "$root/rehearsal/test_turno.cs"
mono "$dir/ensayo.exe"
