cd /c/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab
S="${DOCSSTILL_CS:?set DOCSSTILL_CS to the Windows path of a .cs copy of tools/DocsStill.cs.txt, outside Assets}"
D="C:/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Sessions/13-mega-hardening-and-engine/stage-3/stills/$1"
mkdir -p "$D"
r(){ unity command script run --file "$S" --entry "DocsStill.$1" --args "$2" 2>&1 | grep -i "^result\|^error" | head -3; }
f(){ powershell -File ../ProjectRallyShift/AgentScripts/Tools/focus_unity_project.ps1 -Project Abstract_Pixel_Lab >/dev/null 2>&1; }
for p in "Home:home" "guide/get-started:get-started" "guide/change-scene:change-scene" "reference/find-a-problem:find-a-problem" "types/SceneActions:SceneActions"; do
  topic="${p%%:*}"; name="${p##*:}"
  r Show "[\"$topic\",760,900]"; f; sleep 5
  r Grab "[\"$D/$name.png\"]"
done
r Show '["Home",760,900]'; f; sleep 3
r Search '["preload"]'; sleep 4
r Grab "[\"$D/search-preload.png\"]"
r Close '[]'
