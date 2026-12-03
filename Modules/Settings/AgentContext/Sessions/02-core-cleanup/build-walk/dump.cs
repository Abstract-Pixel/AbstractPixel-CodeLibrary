System.Type t = null;
foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var x = a.GetType("AbstractPixel.Settings.SettingsManager"); if (x != null) { t = x; break; } }
var m = t.GetProperty("Instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.FlattenHierarchy | System.Reflection.BindingFlags.DeclaredOnly).GetValue(null);
var d = t.GetMethod("CaptureData").Invoke(m, null);
var sb = new System.Text.StringBuilder();
foreach (var n in new[]{"IntegerSettings","FloatSettings","BooleanSettings","StringSettings"}) {
  var dict = (System.Collections.IDictionary)(d.GetType().GetProperty(n) != null ? d.GetType().GetProperty(n).GetValue(d) : d.GetType().GetField(n).GetValue(d));
  foreach (System.Collections.DictionaryEntry e in dict) sb.Append(e.Key + "=" + e.Value + "; ");
}
sb.Append(" || Screen " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height + " mode " + UnityEngine.Screen.fullScreenMode + " vSync " + UnityEngine.QualitySettings.vSyncCount + " quality " + UnityEngine.QualitySettings.GetQualityLevel() + " fps " + UnityEngine.Application.targetFrameRate + " volume " + UnityEngine.AudioListener.volume);
return sb.ToString();
