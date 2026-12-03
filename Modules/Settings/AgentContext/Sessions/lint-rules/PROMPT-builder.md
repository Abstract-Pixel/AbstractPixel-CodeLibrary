You are a builder for a small tooling task in the Settings feature-run: extend the lint script.
Script: LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext/Tools/lint_gm.sh (read its header first; keep its style, flags --since/--all/--module, and output format "ERROR|WARN file:line: message").
Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/lint-rules/ (write PROGRESS.md and BUILD-NOTES.md there).
Do NOT touch Modules/Settings/Runtime, Editor, Tests or Samples: another builder (ticket 04) is working there right now. Do not use the Unity Editor.

Rules to add (owner's decisions, 2026-12-03). All apply only to the files lint already selects (so --since keeps old code out). Blank comments and strings first, as the script already does.
ERROR:
1. Every field and method in a class or struct has an explicit access word (private, public, internal, protected). Interface members and enum values are exempt.
2. const names are UPPER_SNAKE_CASE (e.g. MAX_SAVE_DELAY).
3. A public class that does not inherit from MonoBehaviour, ScriptableObject or another base class has [Serializable] (or [System.Serializable]). Exempt: static, abstract classes, interfaces, enums, structs, attribute classes (inherit Attribute), editor classes (Editor, EditorWindow, PropertyDrawer: they inherit, so already exempt). Simplest rule: public class with no ": Base" (interfaces after the colon do not count only if you can tell them by the I-prefix convention) must have [Serializable].
4. Method names: at most 6 words (count PascalCase capitals) and at most 25 characters.
5. Method body at most 40 lines.
6. Nesting depth at most 3 (if/for/foreach/while/switch blocks inside one method).
7. At most 4 parameters per method.
8. No FindObjectOfType, FindFirstObjectByType, FindAnyObjectByType, FindObjectsOfType, GameObject.Find in Runtime folders.
9. No empty catch block. No Debug.Log/LogWarning/LogError in library Runtime code (SuperLogger exists in Core).
10. Module coupling: a new file AgentContext/Tools/asmdef-allowlist.txt (next to the script) lists for each asmdef name the asmdefs it may reference. lint reads every *.asmdef under the checked module and errors on a reference not on its list. Fill the list with today's real references so it starts green.
WARN:
11. A class with more than 10 public members (methods + properties + fields).

How: tests first. Make a small folder of sample .cs files (in the session folder, not in a Unity asset folder: name them .cs.txt or keep under a folder with a .gitignore-free name that Unity won't compile, e.g. Sessions/lint-rules/samples~/) with one bad and one good file per rule, and a test script test_lint.sh that runs lint on them and checks each expected finding appears and good files are clean. See it fail, then add the rule, then pass.
Finally run: bash lint_gm.sh --all --module Settings and --all --module GameManagement and record in BUILD-NOTES.md how many findings each new rule gives on old code (do not fix old code).
Update the script header's Rules line and PIPELINE.md "Lint" section of Settings (Modules/Settings/AgentContext/PIPELINE.md) with the new rules in one short list.
Commit by path in the library repo, one commit, message starting "LINT: ". Do not push.
Last message: four plain lines (WHAT YOU CAN DO NOW / IT ALSO / NOT SURE ABOUT / YOU NEED TO), then STATUS: DONE or BLOCKED with one line.
Numbers: WRAP_AT 250000, STOP_AT 275000.
