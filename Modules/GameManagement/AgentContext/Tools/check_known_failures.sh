#!/bin/bash
# Splits failing test names into KNOWN (listed in KNOWN-FAILURES.md) and NEW. Exits 1 when any is NEW.
# A name matches a row when the row's first-column text (a full test name or a class name) is part of it.
# usage: check_known_failures.sh <test name> ...      or      <one test name per line> | check_known_failures.sh
HERE="$(cd "$(dirname "$0")" && pwd)"
LIST="$HERE/KNOWN-FAILURES.md"
[ -f "$LIST" ] || { echo "no file: $LIST"; exit 2; }

# First column of each table row, backticks removed. The header and divider rows drop out.
known="$(awk -F'|' 'NF >= 5 { gsub(/^[ \t`]+|[ \t`]+$/, "", $2); if ($2 != "" && $2 != "Test or class" && $2 !~ /^-+$/) print $2 }' "$LIST")"

if [ $# -gt 0 ]; then names="$(printf '%s\n' "$@")"; else names="$(cat)"; fi
new=0
while IFS= read -r name; do
  name="$(echo "$name" | tr -d '\r' | sed 's/^[ \t]*//; s/[ \t]*$//')"
  [ -z "$name" ] && continue
  hit=""
  while IFS= read -r row; do
    case "$name" in *"$row"*) hit="$row"; break ;; esac
  done <<< "$known"
  if [ -n "$hit" ]; then
    echo "KNOWN  $name (row: $hit)"
  else
    echo "NEW    $name"
    new=$((new + 1))
  fi
done <<< "$names"

[ "$new" -gt 0 ] && { echo "check_known_failures: $new new failing test(s): fix them or explain them"; exit 1; }
echo "check_known_failures: every failing test is known"
exit 0
