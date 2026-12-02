#!/bin/bash
# usage: texts.sh <ancestor-name-prefix>  -> all active TMP texts under objects whose name starts with it
./rt.sh eval 'var s=""; foreach(var m in UnityEngine.Object.FindObjectsByType<UnityEngine.MonoBehaviour>(UnityEngine.FindObjectsSortMode.None)){ if(!m.GetType().Name.StartsWith("TextMesh")) continue; var p=m.transform; while(p!=null && !p.name.StartsWith("'"$1"'")) p=p.parent; if(p==null) continue; s+=p.name+":"+m.GetType().GetProperty("text").GetValue(m)+" | ";} return s;'
