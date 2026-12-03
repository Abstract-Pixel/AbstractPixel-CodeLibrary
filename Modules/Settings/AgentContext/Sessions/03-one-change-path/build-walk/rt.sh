#!/usr/bin/env bash
# usage: source rt.sh ; rt '<C# ending in return ...;>'
R=/c/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift
B=/c/Users/avig7/AppData/Local/Temp/claude/s/489109309354/scratchpad/s03b
TOK=$(python -I -c "import json;print(json.load(open(r'C:/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift/Builds/SettingsDogfood/Dev/.unity-pipeline-runtime-port'))['evalToken'])" 2>/dev/null)
PORT=7900
rt() {
  python -I - "$1" <<'PY' > rt_body.json
import json,sys
print(json.dumps({"command":"eval","parameters":{"code":sys.argv[1],"timeout":20000}}))
PY
  curl -s -m 30 -H "Authorization: Bearer $TOK" -H "Content-Type: application/json" -d @rt_body.json http://127.0.0.1:$PORT/api/exec | python -I -c "
import json,sys
try:
    d=json.load(sys.stdin)
except Exception as e:
    print('NO-JSON',e); sys.exit()
r=d.get('result',d)
if isinstance(r,dict) and 'result' in r: r=r['result']
print(json.dumps(r) if not isinstance(r,str) else r)
"
}
# Settings state through the public API (reflection: eval has no library references).
DUMP='System.Type A = null; System.Type B = null; System.Type C = null;
foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { if (A == null) A = a.GetType("AbstractPixel.Settings.SettingsActions"); if (B == null) B = a.GetType("AbstractPixel.Settings.SettingsStartup"); if (C == null) C = a.GetType("AbstractPixel.Settings.SettingsManager"); }
var sb = new System.Text.StringBuilder();
sb.Append("HasLoaded=" + A.GetProperty("HasLoaded").GetValue(null) + "; ");
var mgr = B.GetProperty("Current", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).GetValue(null);
var d = C.GetMethod("CaptureData", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).Invoke(mgr, null);
foreach (var n in new[]{"IntegerSettings","FloatSettings","BooleanSettings","StringSettings"}) {
  var p = d.GetType().GetProperty(n); var f = d.GetType().GetField(n);
  var dict = (System.Collections.IDictionary)(p != null ? p.GetValue(d) : f.GetValue(d));
  foreach (System.Collections.DictionaryEntry e in dict) sb.Append(e.Key + "=" + e.Value + "; ");
}
int managers = 0; foreach (var o in UnityEngine.Object.FindObjectsByType<UnityEngine.MonoBehaviour>(UnityEngine.FindObjectsInactive.Include, UnityEngine.FindObjectsSortMode.None)) { if (o.GetType().Name == "SettingsManager") managers++; }
var runner = UnityEngine.GameObject.Find("Settings Runner");
sb.Append(" || SettingsManager components " + managers + " runner " + (runner != null) + " scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
sb.Append(" || Screen " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height + " mode " + UnityEngine.Screen.fullScreenMode + " vSync " + UnityEngine.QualitySettings.vSyncCount + " quality " + UnityEngine.QualitySettings.GetQualityLevel() + " fps " + UnityEngine.Application.targetFrameRate + " volume " + UnityEngine.AudioListener.volume);
return sb.ToString();'
dump() { rt "$DUMP"; }
