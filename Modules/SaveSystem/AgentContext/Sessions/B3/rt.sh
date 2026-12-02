#!/bin/bash
# usage: rt.sh eval 'C# code'   |  rt.sh shot name   |  rt.sh key <Key> | rt.sh raw <args...>
cd C:/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift
SES=C:/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/B3
case $1 in
 eval) unity command --runtime RallyShift.exe eval --code "$2" --result-only 2>&1 | grep -E '"result"|error|Error' | head -5;;
 shot) unity command --runtime RallyShift.exe eval --code "UnityEngine.ScreenCapture.CaptureScreenshot(\"$SES/shots/$2.png\"); return \"ok\";" --result-only >/dev/null 2>&1; sleep 2; ls $SES/shots/$2.png;;
 *) unity command --runtime RallyShift.exe "$@" 2>&1 | head -20;;
esac
