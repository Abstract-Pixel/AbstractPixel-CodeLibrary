#!/bin/bash
# usage: click.sh <GameObject name>  -> real pointer click at the object's screen centre
cd C:/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift
pos=$(unity command --runtime RallyShift.exe eval --code "foreach(var r in UnityEngine.Object.FindObjectsByType<UnityEngine.RectTransform>(UnityEngine.FindObjectsSortMode.None)){ if(r.name!=\"$1\"||!r.gameObject.activeInHierarchy) continue; var c=r.GetComponentInParent<UnityEngine.Canvas>().rootCanvas; var cam=c.renderMode==UnityEngine.RenderMode.ScreenSpaceOverlay?null:c.worldCamera; var p=UnityEngine.RectTransformUtility.WorldToScreenPoint(cam,r.TransformPoint(r.rect.center)); return ((int)p.x)+\" \"+((int)p.y);} return \"none\";" --result-only 2>&1 | grep -o '"result": "[^"]*' | cut -d'"' -f4)
echo "$1 at $pos"
[ "$pos" = "none" ] || [ -z "$pos" ] && exit 1
set -- $pos
unity command --runtime RallyShift.exe simulate_pointer --x $1 --y $2 --action move >/dev/null 2>&1
sleep 0.3
unity command --runtime RallyShift.exe simulate_pointer --x $1 --y $2 --action click 2>&1 | tail -1
