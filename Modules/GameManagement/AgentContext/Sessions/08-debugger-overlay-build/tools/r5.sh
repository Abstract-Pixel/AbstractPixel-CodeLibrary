#!/bin/bash
# usage: r5.sh Entry [arg]  (Rally, old command names): runs P5.cs there
HERE="$(cd "$(dirname "$0")" && pwd)"
cd "C:/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift" || exit 1
a=(); [ -n "$2" ] && a=(--args "[\"$2\"]")
timeout 90 unity command run_script --file "$(cygpath -w "$HERE/P5.cs")" --entry "P5.$1" "${a[@]}" 2>&1 | grep -v "^command\s" | cut -c1-900
