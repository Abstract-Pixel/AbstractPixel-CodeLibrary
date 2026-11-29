#!/bin/bash
# Prints which Settings ticket runs next, read from the Route table in Wayfinder/map.md.
# Works the same for single-ticket and mega-ticket runs, because the map is the only place that holds status.
#
# usage: next_ticket.sh            the next ticket, its mega group, and what is left in that group
#        next_ticket.sh --all      also prints every row with its status
#
# Exit code: 0 a ticket can run, 2 a ticket is half done (finish it first), 3 everything is done or waits for the owner.

SCRIPT_FOLDER="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
MAP_FILE="$SCRIPT_FOLDER/../Wayfinder/map.md"

if [ ! -f "$MAP_FILE" ]; then
    echo "ERROR: map not found at $MAP_FILE. Run this script from inside the library clone."
    exit 1
fi

# Route rows look like: | 02 | [name](link) | type | blocked by | mega | status |
ROUTE_ROWS="$(awk '/^## Route/{inside=1; next} /^## /{inside=0} inside && /^\| [0-9]/' "$MAP_FILE")"

ticket_status() {
    echo "$ROUTE_ROWS" | awk -F'|' -v wanted="$1" '{ gsub(/ /, "", $2); if ($2 == wanted) { gsub(/^ +| +$/, "", $7); print $7 } }'
}

# A blocker written "GM-12b" is a ticket on the game management map; its rows end with the status column.
GM_MAP_FILE="$SCRIPT_FOLDER/../../../GameManagement/AgentContext/Wayfinder/map.md"

game_management_ticket_status() {
    if [ ! -f "$GM_MAP_FILE" ]; then
        echo "missing"
        return
    fi
    awk -F'|' -v wanted="$1" '/^\| [0-9]/ { id=$2; gsub(/ /, "", id); if (id == wanted) { status=$(NF-1); gsub(/^ +| +$/, "", status); print status } }' "$GM_MAP_FILE"
}

blockers_are_done() {
    local blocked_by="$1"
    if [ "$blocked_by" = "none" ]; then
        return 0
    fi
    local blocker
    local status
    for blocker in $(echo "$blocked_by" | tr ',' ' '); do
        if [[ "$blocker" == GM-* ]]; then
            status="$(game_management_ticket_status "${blocker#GM-}")"
        else
            status="$(ticket_status "$blocker")"
        fi
        if [ "$status" != "done" ]; then
            return 1
        fi
    done
    return 0
}

print_row() {
    echo "  $1  [$5]  mega $4  $2"
}

HALF_DONE=""
RUNNABLE=""

while IFS='|' read -r _ id name type blocked mega status _; do
    id="$(echo "$id" | sed -E 's/^ +| +$//g')"
    name="$(echo "$name" | sed -E 's/\[([^]]*)\].*/\1/' | sed -E 's/^ +| +$//g')"
    blocked="$(echo "$blocked" | sed -E 's/^ +| +$//g')"
    mega="$(echo "$mega" | sed -E 's/^ +| +$//g')"
    status="$(echo "$status" | sed -E 's/^ +| +$//g')"

    if [ "$1" = "--all" ]; then
        print_row "$id" "$name" "$type" "$mega" "$status"
    fi

    if [ "$status" = "building" ] || [ "$status" = "checking" ]; then
        HALF_DONE="$HALF_DONE $id($status)"
    fi

    if [ "$status" = "open" ] && blockers_are_done "$blocked"; then
        RUNNABLE="$RUNNABLE$id|$mega|$name"$'\n'
    fi
done <<< "$ROUTE_ROWS"

echo
if [ -n "$HALF_DONE" ]; then
    echo "HALF DONE:$HALF_DONE"
    echo "Finish this ticket first, in either mode, from its session folder (Sessions/<ticket file name>/)."
    echo "Do not start another ticket or switch mode until its status is done."
    exit 2
fi

if [ -z "$RUNNABLE" ]; then
    echo "Nothing can run: every ticket is done, or the next one waits for the owner (status 'owner') or a blocker."
    exit 3
fi

echo "CAN RUN NOW (one at a time; they share the Editors):"
while IFS='|' read -r id mega name; do
    [ -z "$id" ] && continue
    if [ "$mega" = "none" ]; then
        echo "  $id  $name"
        echo "      on its own: /feature-run run <BRIEF.md path> only $id   (or by hand, see the ticket)"
    else
        LEFT_IN_GROUP="$(echo "$ROUTE_ROWS" | awk -F'|' -v group="$mega" '{ m=$6; s=$7; gsub(/ /, "", m); gsub(/ /, "", s); gsub(/ /, "", $2); if (m == group && s != "done") printf "%s ", $2 }')"
        echo "  $id  $name"
        echo "      single: /feature-run run <BRIEF.md path> only $id"
        echo "      mega:   /feature-run run <mega/$mega-*.md path>   (runs $LEFT_IN_GROUP; skips done tickets)"
    fi
done <<< "$RUNNABLE"
exit 0
