# 29 build notes (partial: stopped at the 250k context limit, CONTINUE)

Built: scene system colour (`Editor/Branding/SceneSystemBranding.cs`, #F0705A dark theme, #C4442E light theme); docs use it;
docs title "Scene System documentation" and Home page level badge (No Code), like Save; old setup pill uses the colour.
Not built: the setup window port to the shared onboarding base (steps rail, footer, All set page). Plan in PROGRESS.md Handover.
Commits: `git log --grep "^29:"` in the library.

Checked:
- Compile 6.7 (GmStrangerTest): clean, DLLs newer than source, 0 warnings from the scene/transition/save modules (Warn28.Dump).
- TEST: Documentation.Tests.Editor and Onboarding.Tests.Editor, 0 failed.
- LOOK docs: `tickets/29-stills/after-docs-home.png` next to `before-docs-home.png` and `compare-save-docs-home.png`. Same shape as Save now.
- LOOK setup pill: `tickets/29-stills/after-setup-p4-pill.png` (only the pill changes; the window is still the old one).

Not checked:
- UNVERIFIED light theme look (colour picked for contrast, not seen). Steps: Preferences > General > Editor Theme Light, open the docs.
- UNVERIFIED SceneManagement.Editor.Tests (570) not run: only the docs title constant and accent changed; run with the port.

Surprises:
- The docs window title changes from "Scene documentation" to "Scene System documentation" (tab and header).
- The accent is read once when the docs open first; switching Editor theme needs a script reload to change it.

Decided without you:
- A darker shade in the light theme (the ticket asks for readable in both themes).
- Kept the docs prefs keys (`AbstractPixel.SceneDocs.`), so saved rail widths and open foldouts survive the title change.
- Lint not run: the changed C# is one new 20-line file and two one-line edits.

Repo state: only my paths committed. The library's other changes (Unity 6.7 .meta churn, GM/Save AgentContext edits) were there
before I started and are not mine.
