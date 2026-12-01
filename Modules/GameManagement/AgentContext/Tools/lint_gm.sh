#!/bin/bash
# Lint for the mechanical rules in PIPELINE.md ("Lint"). Prints one line per finding and exits 1 on any ERROR.
# Judgement rules (strings that configure, Unity 7 only APIs behind a guard) stay with the checker.
#
# usage: lint_gm.sh [--all | --since <commit>] [--module <Name>] [path ...]
#   --since <commit>  only files changed since that commit (committed, uncommitted, new). Default: since HEAD.
#   --all             every script under the paths (shows old findings too)
#   --module <Name>   lint Modules/<Name> instead of GameManagement (its Runtime, Editor, Tests and Samples)
#   path              folders under the library root. Default: the module's Runtime, Editor, Tests and Samples.
#                     A ticket that changes another module adds its folders, for example Modules/SceneManagement/Editor/Settings
#
# Rules: ERROR var, GetInstanceID, a file over 400 lines, a folder with more than 8 scripts, more than 2 types in a
# file, code crammed on one line. WARN: 2 types in one file, a static field with no reset or no-cleanup attribute.
LIB="$(cd "$(dirname "$0")/../../../.." && pwd)"
MODE="since"
BASE="HEAD"
MODULE="GameManagement"
PATHS=()
while [ $# -gt 0 ]; do
  case "$1" in
    --all) MODE="all" ;;
    --since) MODE="since"; BASE="$2"; shift ;;
    --module) MODULE="$2"; shift ;;
    *) PATHS+=("$1") ;;
  esac
  shift
done
# AgentContext holds throwaway session tools, so it is not linted.
[ ${#PATHS[@]} -eq 0 ] && PATHS=("Modules/$MODULE/Runtime" "Modules/$MODULE/Editor" "Modules/$MODULE/Tests" "Modules/$MODULE/Samples")

cd "$LIB" || exit 2
if [ "$MODE" = "all" ]; then
  FILES="$(git ls-files --cached --others --exclude-standard -- "${PATHS[@]}" | grep '\.cs$' | sort -u)"
else
  FILES="$( { git diff --name-only "$BASE" -- "${PATHS[@]}"
              git ls-files --others --exclude-standard -- "${PATHS[@]}"; } | grep '\.cs$' | sort -u)"
fi
# A deleted file has nothing to lint.
FILES="$(for f in $FILES; do [ -f "$f" ] && echo "$f"; done)"
[ -z "$FILES" ] && { echo "lint_gm: no scripts to check ($MODE)"; exit 0; }

ERRORS=0
WARNINGS=0
report() {
  echo "$1 $2:$3 $4"
  if [ "$1" = "ERROR" ]; then ERRORS=$((ERRORS + 1)); else WARNINGS=$((WARNINGS + 1)); fi
}

# Line rules. One awk pass per file: comments and string contents are blanked first, so words inside them never count.
for file in $FILES; do
  lines="$(wc -l < "$file" | tr -d ' ')"
  [ "$lines" -gt 400 ] && report ERROR "$file" "$lines" "file has $lines lines (limit 400): split it by responsibility"

  while IFS=$'\t' read -r level line message; do
    [ -n "$level" ] && report "$level" "$file" "$line" "$message"
  done < <(tr -d '\r' < "$file" | awk '
    { raw = $0; code = $0
      gsub(/"([^"\\]|\\.)*"/, "\"\"", code)
      sub(/\/\/.*/, "", code)
      if (match(code, /^[ \t]*/)) indent = RLENGTH
      trimmed = code; gsub(/^[ \t]+|[ \t]+$/, "", trimmed)
      if (trimmed == "") next

      if (trimmed ~ /(^|[^A-Za-z0-9_.])var[ \t]+[A-Za-z_]/) print "ERROR\t" NR "\tvar: write the type out"
      if (trimmed ~ /GetInstanceID/) print "ERROR\t" NR "\tGetInstanceID is banned: use the object itself or a stable id"

      # Types: count declarations at the shallowest indent among them.
      if (trimmed ~ /^((public|internal|private|protected|static|sealed|abstract|partial|readonly|unsafe)[ \t]+)*(class|struct|enum|interface|record)[ \t]+[A-Za-z_]/) {
        typeCount++; typeIndent[typeCount] = indent
        if (typeCount == 1 || indent < minIndent) minIndent = indent
      }

      # Crammed lines. Properties and lambdas are left alone.
      if (trimmed ~ /(^|[ \t])(get|set|init)[ \t]*(;|\{)/ || trimmed ~ /=>/) next
      header = trimmed
      if (header ~ /^((if|else if|foreach|while|lock|for)[ \t(]|using[ \t]*\()/ && header ~ /[;}][ \t]*$/)
        print "ERROR\t" NR "\tcontrol statement and its body share one line: put the body on its own lines"
      else if (header ~ /^else[ \t]+[^i{ \t]/)
        print "ERROR\t" NR "\telse and its body share one line: put the body on its own lines"
      else if (header ~ /^for[ \t]*\(/) next
      else {
        count = gsub(/;/, ";", header)
        if (count > 1) print "ERROR\t" NR "\tmore than one statement on a line: one idea per line"
      }
    }
    END {
      top = 0
      for (i = 1; i <= typeCount; i++) if (typeIndent[i] == minIndent) top++
      if (top > 2) print "ERROR\t1\t" top " types in one file (limit: one, plus one small type that belongs to it)"
      else if (top == 2) print "WARN\t1\t2 types in one file: the second must be small and belong to the first"
    }')

  # Statics: a mutable static field needs a reset at SubsystemRegistration, or [NoAutoStaticsCleanup] if it only holds names.
  if ! grep -q "RuntimeInitializeOnLoadMethod\|NoAutoStaticsCleanup" "$file"; then
    first="$(tr -d '\r' < "$file" | grep -nE '^[[:space:]]*(public|internal|private|protected)?[[:space:]]*static[[:space:]]+[A-Za-z_<>,\[\]\. ?]+[[:space:]]+[A-Za-z_]+[[:space:]]*(=.*)?;[[:space:]]*$' \
              | grep -vE 'static[[:space:]]+(readonly|extern)|[[:space:]]const[[:space:]]|\(' | head -1 | cut -d: -f1)"
    [ -n "$first" ] && report WARN "$file" "$first" "mutable static with no reset: add a SubsystemRegistration reset, or [NoAutoStaticsCleanup] behind #if UNITY_6000_7_OR_NEWER if it only holds names"
  fi
done

# Folders: at most 8 scripts each, counted for every folder that holds a checked file.
for folder in $(for f in $FILES; do dirname "$f"; done | sort -u); do
  count="$(ls "$folder"/*.cs 2>/dev/null | wc -l | tr -d ' ')"
  [ "$count" -gt 8 ] && report ERROR "$folder" 0 "folder has $count scripts (limit 8): split it into folders named for their part of the module"
done

echo "lint_gm: $(echo "$FILES" | wc -l | tr -d ' ') files, $ERRORS errors, $WARNINGS warnings ($MODE)"
[ "$ERRORS" -gt 0 ] && exit 1
exit 0
