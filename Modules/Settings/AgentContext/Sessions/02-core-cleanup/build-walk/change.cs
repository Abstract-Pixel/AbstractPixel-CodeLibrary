System.Type mt = null; System.Type saveActions = null; System.Type settingsFile = null;
foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) {
  if (mt == null) mt = a.GetType("AbstractPixel.Settings.SettingsManager");
  foreach (var x in a.GetTypes()) { if (x.Name == "SaveActions" && saveActions == null) saveActions = x; if (x.FullName != null && x.FullName.EndsWith("SaveFiles+Settings")) settingsFile = x; }
}
var m = mt.GetProperty("Instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly).GetValue(null);
var get = mt.GetMethod("GetSetting");
System.Func<string, object> find = n => { foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("AbstractPixel.Settings." + n); if (t != null) return get.Invoke(m, new object[]{ t }); } return null; };
var log = new System.Text.StringBuilder();
var res = find("ResolutionSetting");
var names = (string[])res.GetType().GetProperty("OptionDisplayNames").GetValue(res);
int idx = System.Array.IndexOf(names, "1280 x 720"); log.Append("resIndex " + idx + "; ");
System.Action<object, object> set = (s, v) => { bool ok = (bool)s.GetType().GetMethod("TrySetFromBoxed").Invoke(s, new[]{ v }); s.GetType().GetMethod("ApplySettingLogic").Invoke(s, null); log.Append(s.GetType().Name + " set " + ok + "; "); };
set(res, idx);
set(find("ScreenModeSetting"), 2);
set(find("VSyncSetting"), 1);
set(find("GraphicsPresetSetting"), 0);
set(find("MasterVolumeSetting"), 0.5f);
System.Array.Find(saveActions.GetMethods(), x => x.Name == "Save" && x.IsGenericMethod && x.GetParameters().Length == 0).MakeGenericMethod(settingsFile).Invoke(null, null);
log.Append("saved");
return log.ToString();
