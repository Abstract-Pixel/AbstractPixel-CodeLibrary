#!/bin/bash
# usage: p5.sh Entry [arg]
HERE="$(cd "$(dirname "$0")" && pwd)"
cd "$HERE/../../../../../../../.." || exit 1
a=(); [ -n "$2" ] && a=(--args "[\"$2\"]")
timeout 60 unity command script run --file "$(cygpath -w "$HERE/P5.cs")" --entry "P5.$1" "${a[@]}" 2>&1 | grep "^result\|^error\|  line"
