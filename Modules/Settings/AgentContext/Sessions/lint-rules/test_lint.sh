#!/bin/bash
# Checks the lint rules against samples~/: each rNN/Bad file must give its finding, every other file must be clean.
# usage: bash test_lint.sh   (exit 1 on any failure)
HERE="$(cd "$(dirname "$0")" && pwd)"
LIB="$(cd "$HERE/../../../../.." && pwd)"
LINT="$LIB/Modules/GameManagement/AgentContext/Tools/lint_gm.sh"
SAMPLES="${HERE#$LIB/}/samples~"
FAILED=0

# rule folder | file that must report | words the finding must contain
EXPECTED="r01|Bad.cs|no access word
r02|Bad.cs|UPPER_SNAKE_CASE
r03|Bad.cs|[Serializable]
r04|Bad.cs|method name
r05|Bad.cs|lines (limit 40)
r06|Bad.cs|nesting depth
r07|Bad.cs|parameters (limit 4)
r08|Bad.cs|FindFirstObjectByType
r08|Bad.cs|GameObject.Find
r09|Bad.cs|empty catch
r09|Bad.cs|Debug.Log
r10|Samples.Bad.asmdef|Samples.Forbidden
r11|Bad.cs|public members"

OUTPUT="$(LINT_ALLOWLIST="$LIB/$SAMPLES/r10/allowlist.txt" bash "$LINT" --all "$SAMPLES")"
while IFS='|' read -r folder file words; do
  if ! echo "$OUTPUT" | grep -F "/$folder/" | grep -F "$file:" | grep -qF -- "$words"; then
    echo "FAIL $folder/$file: expected a finding with \"$words\""
    FAILED=1
  fi
done <<< "$EXPECTED"

# Good files and helper files: no finding of any kind.
CLEAN="$(echo "$OUTPUT" | grep -E '^(ERROR|WARN) ' | grep -vE '/(Bad\.cs|Samples\.Bad\.asmdef):')"
if [ -n "$CLEAN" ]; then
  echo "FAIL good files have findings:"
  echo "$CLEAN"
  FAILED=1
fi

[ "$FAILED" -eq 0 ] && echo "test_lint: all rules PASS" || echo "test_lint: FAILED"
exit $FAILED
