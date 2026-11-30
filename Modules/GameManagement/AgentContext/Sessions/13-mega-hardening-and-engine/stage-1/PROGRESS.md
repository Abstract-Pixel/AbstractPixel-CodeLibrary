# Stage 1b batch A progress (fix builder, rows 1 to 5)
- [x] 0 preflight, start-up reading (ctx 115k)
- [x] row 1 done ctx 115k->
- [x] row 2 done
- [x] row 3 done
- [x] row 4 done
- [x] row 5 done (not a defect) ctx 173k
- [x] checks, notes, commit c734a71 ctx ~185k

# Stage 1b batch B progress (rows 13, 6, 7, 8, 9-12)
- [x] row 13 done ctx 168k
- [x] rows 6, 7, 8 done
- [x] rows 9-12 text done (README, Setup rank note)
- [x] Setup last page still read
- [x] checks, notes, commit

## Handover (batch B, ctx ~250k)
- Done: rows 13 (code, tests, README, Setup text), 6, 7, 8, 9 to 12. Committed on library main.
- Next: (1) Row 13 real Esc proof (steps in BUILD-NOTES Known gaps). (2) Owner addition: format the Setup last page note card as a list, read stills narrow and normal. (3) Batch C.
- Uncommitted: none of mine. Editor idle, not in Play.

# Batch B2a progress (rows: Esc proof, Setup list, row 14 a+b)
- [x] row 1 Esc proof ctx 199k
- [x] row 2 Setup list, commit d8ba259 ctx 199k
- [ ] row 14 step (a)
- [ ] row 14 step (b)
- [x] row 14 step (a) committed 238c2ef ctx 246k

## Handover (B2a, ctx ~250k)
- Done: row 1 (Esc proof), row 2 (Setup list), row 14 step (a). All on library main.
- Next: row 14 step (b) only: (1) `IWatchdogWorld` new method for rules (each map in `MapsOn` enabled, each in `MapsOff` disabled; implement in `UnityWatchdogWorld` and test fake `FakeWatchdogWorld`), `GameWatchdog.ReadMaps` use it when `wanted.MapsOn/MapsOff` is not null, warning names the state and rule (`wanted.InputRuleText`). (2) `DebuggerSnapshot` line 71 (Input text), `Editor/Debugger/Journal/RowDetails.cs`, `ChangeLine.cs`, `Editor/Debugger/Window/DetailsFooter.cs`: print `InputRuleText` ("Pause: UI on, Player off"), keep the legacy wording for legacy states; add tests next to `RowDetailsTests`. Do NOT build the inspector, Problems row, Setup states or README (B2b).
- Open: none failing. Uncommitted of mine: none. Editor idle, not in Play.
