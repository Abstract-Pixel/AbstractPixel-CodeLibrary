# Lint rules: build notes (2026-12-03)

## What changed
- `GameManagement/AgentContext/Tools/lint_gm.sh`: runs the new structure rules on every selected file, then checks asmdef references against the allowlist. Header Rules line updated.
- `structure_rules.awk` (new, next to the script): rules 1–9 and 11. It blanks strings, chars, `//` and `/* */` comments, then tracks `{ }` blocks to know whether it is in a class, a method, a control block or a `catch`.
- `asmdef-allowlist.txt` (new): today's real references for every Settings and GameManagement asmdef. Package asmdefs referenced by GUID are named in `guid <guid> = <name>` lines, so the list reads as names. Both modules start green on this rule.
- `LINT_ALLOWLIST=<file>` points lint at another allowlist (the tests use it).
- Settings `PIPELINE.md`: new "Lint rules" list under the commands table.
- Asmdef search skips `AgentContext` folders, and reads paths line by line so folders with spaces ("01 Minimal Game") work.

## Tests
`bash Modules/Settings/AgentContext/Sessions/lint-rules/test_lint.sh` from the library root. `samples~/rNN/` has one Bad and one Good file per rule (Unity ignores `~` folders). Every Bad file must give its finding; every other file must be clean, under old rules too. It failed on all 13 checks before the rules existed, and passes now.

## Findings on old code (`--all`, not fixed)

| Rule | Settings | GameManagement |
|---|---|---|
| 1 no access word | 84 | 0 |
| 2 const not UPPER_SNAKE_CASE | 20 | 147 |
| 3 public class, no base, no [Serializable] | 12 | 110 |
| 4 method name too long | 64 | 502 |
| 5 method body over 40 lines | 7 | 13 |
| 6 nesting over 3 | 1 | 0 |
| 7 more than 4 parameters | 0 | 17 |
| 8 Find calls in Runtime | 2 | 2 |
| 9 empty catch | 0 | 0 |
| 9 Debug.Log in Runtime | 8 | 25 |
| 10 asmdef reference not allowed | 0 | 0 |
| 11 WARN over 15 public members | 1 | 13 |

Totals with old rules: Settings 209 errors, 2 warnings (114 files). GameManagement 816 errors, 13 warnings (300 files).

Most of the noise is in Tests: most of GameManagement's 829 findings are in `Tests/` (498 of the 502 long method names are test names like `Given_When_Then`; NUnit fixtures are public classes with no base, so rule 3 flags them; test classes with many `[Test]` methods trip rule 11).

## Known limits
- A finding on a member with attributes on the lines above points at the first attribute line, not the name line.
- Rule 3 treats a first base starting with `I` + capital as an interface (`: ITimeScaleTarget` still needs `[Serializable]`).
- Rule 6 counts only braced `if/for/foreach/while/switch` blocks; a one-line `if` with no braces doesn't add depth.
- `--all --module` takes about 40 seconds on Settings (awk per file on Windows).
- Old bug, not touched: the main file loop splits paths on spaces, so `.cs` files under "01 Minimal Game" are skipped by every rule.
- 2026-12-03 owner change: rule 11 warns above 15 public members (was 10). Counts above are for 15.
