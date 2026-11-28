#!/bin/bash
# usage: parity.sh <scenario> : runs the Rally scenario, shows the overlay a few seconds in (queued key), then diffs with the Session 4 recording
HERE="$(cd "$(dirname "$0")" && pwd)"
cd "C:/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift" || exit 1
P=../Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Parity/baseline
bash AgentScripts/Probes/run_scenario.sh "$1" > "Temp/parity_$1.out" 2>&1 &
RUN=$!
sleep 25
bash "$HERE/r.sh" Key Backquote >/dev/null; sleep 0.3; bash "$HERE/r.sh" Key up >/dev/null
bash "$HERE/r.sh" Status > "Temp/parity_$1.overlay" 2>&1
wait $RUN
echo "exit=$?"; tail -5 "Temp/parity_$1.out"; cat "Temp/parity_$1.overlay" | cut -c1-200
strip() { sed -E 's/"(frame|firstFrame|frameCount|bomb)": [-0-9.]+,? ?//g; s/"car": \{[^}]*\}, //' "$1" | uniq; }
diff <(strip "$P/$1.json") <(strip "Temp/ProbeRuns/parity/$1.json") | head -40; echo "difflines=$(diff <(strip "$P/$1.json") <(strip "Temp/ProbeRuns/parity/$1.json") | wc -l)"
