#!/bin/bash
cd /c/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift
C="Assets/[1]Project/ProjectServices/GameManagment/RallyGameStateCatalog.asset"; B=/c/Users/avig7/AppData/Local/Temp/claude/catalog-owner.asset
git show "HEAD:$C" > "$C"; sleep 8
timeout 500 unity command run_script --file AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs --entry BuildOneLevelPlayer.Run --args "[\"${1:-Dev}\"]" --timeout_ms 400000 --timeout 410 --result-only 2>&1 | grep '"result"' | cut -c1-200
cp $B "$C"; sha256sum "$C" | cut -c1-16
