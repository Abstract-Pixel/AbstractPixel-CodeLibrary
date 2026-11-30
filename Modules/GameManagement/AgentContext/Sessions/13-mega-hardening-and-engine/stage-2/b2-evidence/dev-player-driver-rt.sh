#!/usr/bin/env bash
# Driver for the running dev player. usage: source rt.sh ; then: rt '<C# statements ending in return ...;>'
R=/c/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift
TOK=$(python -I -c "import json;print(json.load(open(r'Builds/GmDogfood/Dev/.unity-pipeline-runtime-port'))['evalToken'])")
PORT=7900
rt() {
  python -I - "$1" <<'PY' > /tmp/rt_body.json
import json,sys
print(json.dumps({"command":"eval","parameters":{"code":sys.argv[1],"timeout":20000}}))
PY
  curl -s -m 30 -H "Authorization: Bearer $TOK" -H "Content-Type: application/json" -d @/tmp/rt_body.json http://127.0.0.1:$PORT/api/exec | python -I -c "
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
STATE='System.Func<string, System.Type> T = n => { foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType(n); if (t != null) return t; } return null; };
System.Func<string, string, object> G = (tn, mn) => { var t = T(tn); if (t == null) return "?type"; var p = t.GetProperty(mn, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic); return p != null ? p.GetValue(null) : "?member"; };
var topObj = G("AbstractPixel.GameManagement.GameStates", "Top"); string top = topObj is UnityEngine.Object ? ((UnityEngine.Object)topObj).name : "none";
var es = UnityEngine.EventSystems.EventSystem.current; string sel = (es != null && es.currentSelectedGameObject != null) ? es.currentSelectedGameObject.name : "none";
object asset = GlobalInput.PlayerInputActions.GetType().GetProperty("asset").GetValue(GlobalInput.PlayerInputActions);
var mapList = new System.Collections.Generic.List<string>();
foreach (object m in (System.Collections.IEnumerable)asset.GetType().GetProperty("actionMaps").GetValue(asset)) { if ((bool)m.GetType().GetProperty("enabled").GetValue(m)) mapList.Add((string)m.GetType().GetProperty("name").GetValue(m)); }
return "top=" + top + " scene=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " ts=" + UnityEngine.Time.timeScale.ToString("0.###") + " cursor=" + UnityEngine.Cursor.lockState + "/" + UnityEngine.Cursor.visible + " sel=" + sel + " maps=" + string.Join("+", mapList) + " loading=" + G("AbstractPixel.SceneManagement.SceneActions", "IsLoadingSceneGroup") + " screen=" + G("AbstractPixel.SceneTransitions.TransitionActions", "ScreenState");'
S() { rt "$STATE"; }
# GamepadButton bit numbers: DpadUp0 DpadDown1 DpadLeft2 DpadRight3 North4 East5 South6 West7 LeftStick8 RightStick9 LeftShoulder10 RightShoulder11 Start12 Select13
pad() {
  case "$1" in DpadUp) n=0;; DpadDown) n=1;; DpadLeft) n=2;; DpadRight) n=3;; North) n=4;; East) n=5;; South) n=6;; West) n=7;; Start) n=12;; Select) n=13;; *) echo bad button; return;; esac
  rt "var asm = System.Linq.Enumerable.First(System.AppDomain.CurrentDomain.GetAssemblies(), a => a.GetName().Name == \"Unity.InputSystem\");
var tIS = asm.GetType(\"UnityEngine.InputSystem.InputSystem\"); var tGS = asm.GetType(\"UnityEngine.InputSystem.LowLevel.GamepadState\");
object dev = null; foreach (object d in (System.Collections.IEnumerable)tIS.GetProperty(\"devices\").GetValue(null)) { if ((string)d.GetType().GetProperty(\"name\").GetValue(d) == \"PDGamepad\") dev = d; }
if (dev == null) dev = System.Linq.Enumerable.First(tIS.GetMethods(), m => m.Name == \"AddDevice\" && m.GetParameters().Length == 3 && m.GetParameters()[0].ParameterType == typeof(string)).Invoke(null, new object[] { \"Gamepad\", \"PDGamepad\", null });
var q = System.Linq.Enumerable.First(tIS.GetMethods(), m => m.Name == \"QueueStateEvent\" && m.IsGenericMethod && m.GetParameters().Length == 3).MakeGenericMethod(tGS);
object down = System.Activator.CreateInstance(tGS); tGS.GetField(\"buttons\").SetValue(down, (uint)(1u << $n)); q.Invoke(null, new object[] { dev, down, -1.0 });
System.Threading.Tasks.Task.Delay(150).ContinueWith(t => { object up = System.Activator.CreateInstance(tGS); q.Invoke(null, new object[] { dev, up, -1.0 }); });
return \"pad $1\";"
}
LOG=Logs/b2/flows.log
log() { echo "$(date +%H:%M:%S) $*" | tee -a $LOG; }
waitS() { # waitS <regex> <seconds> : poll the state until it matches
  local end=$((SECONDS+$2)); local s
  while [ $SECONDS -lt $end ]; do s=$(S); if echo "$s" | grep -Eq "$1"; then echo "$s"; return 0; fi; sleep 1; done
  echo "TIMEOUT waiting for /$1/ last: $s"; return 1
}
OVERLAY='System.Type t = null; foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { t = a.GetType("AbstractPixel.GameManagement.Debugging.DebuggerOverlay"); if (t != null) break; }
if (t == null) return "overlay type missing"; var inst = t.GetProperty("Instance").GetValue(null); if (inst == null) return "overlay instance null";'
overlay() { # overlay show|hide|state
  case "$1" in show) a='t.GetMethod("SetShown").Invoke(inst, new object[]{true});';; hide) a='t.GetMethod("SetShown").Invoke(inst, new object[]{false});';; *) a='';; esac
  rt "$OVERLAY $a return \"overlayShown=\" + t.GetProperty(\"IsShown\").GetValue(inst);"
}
simkey() { # simkey <Key> <down|up>
  curl -s -m 20 -H "Authorization: Bearer $TOK" -H "Content-Type: application/json" -d "{\"command\":\"simulate_key\",\"parameters\":{\"key\":\"$1\",\"action\":\"$2\"}}" http://127.0.0.1:$PORT/api/exec >/dev/null
}
key() { simkey $1 down; sleep 0.2; simkey $1 up; }
