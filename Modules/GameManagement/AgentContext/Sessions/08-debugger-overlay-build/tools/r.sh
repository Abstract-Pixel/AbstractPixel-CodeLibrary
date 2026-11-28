#!/bin/bash
# usage: r.sh Entry [args...] -> R.<Entry> in Rally (old command names)
HERE="$(cd "$(dirname "$0")" && pwd)"
cd "C:/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift" || exit 1
entry=$1; shift
a=(); [ $# -gt 0 ] && a=(--args "$(python -c "import sys,json; print(json.dumps(sys.argv[1:]))" "$@")")
timeout 90 unity command run_script --file "$(cygpath -w "$HERE/R.cs")" --entry "R.$entry" "${a[@]}" 2>&1 | grep -v "^command\s" | sed -E 's/.*"success":(true|false),"result":"?([^}]*)"?\}.*/\1 \2/; s/.*"message":"([^"]*)".*/ERR \1/' | cut -c1-700
