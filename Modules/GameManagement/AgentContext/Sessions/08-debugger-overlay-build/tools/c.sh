#!/bin/bash
# usage: c.sh Entry [args...] -> runs Chk.<Entry> (Chk.cs next to this script) in the Lab
HERE="$(cd "$(dirname "$0")" && pwd)"
cd "$HERE/../../../../../../../.." || exit 1
entry=$1
shift
args=()
if [ $# -gt 0 ]; then
  args=(--args "$(python -c "import sys,json; print(json.dumps(sys.argv[1:]))" "$@")")
fi
timeout 60 unity command script run --file "$(cygpath -w "$HERE/Chk.cs")" --entry "Chk.$entry" "${args[@]}" 2>&1 | grep -v "^Finding\|^diagnostics\|^compileMs\|^executeMs\|^assemblyName\|^success\|^command"
