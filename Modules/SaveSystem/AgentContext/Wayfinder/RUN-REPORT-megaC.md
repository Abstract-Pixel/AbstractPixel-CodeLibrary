# Run statistics since 2026-12-02

Written 2026-12-03 by `feature-run/run_stats.py`. Facts come from files, not from what an agent said about itself.

**For a reader who has not seen the run** (for example another agent asked to do a retro):
- *Children* are the builder, checker and fix sessions a feature-run orchestrator started. *start k* is the context in
  thousands of tokens at the first call (about 62k of it is fixed tool, system and skill text). *cache-read M* is the
  total tokens re-read over all calls in millions: it grows with calls times context size and is the main cost driver.
- *re-read files* counts files a child read more than once. *status* is the STATUS line the child ended with.
- The orchestrator log has the 5-hour plan points per child (not in transcripts), the estimate against the actual cost
  of each ticket, and `planned side effects` against `surprises found` (does planning catch surprises).
- Check rows are counted by kind (TEST, LOOK, PLAY, BUILD, OWNER) and result.
- The numbers say what happened, not why. For the why, read the run's ORCH-STATE.md, the hand-offs and RETRO.md.
- Sources: transcripts `C:/Users/avig7/.claude/projects/C--Users-avig7-Desktop-AllUnity-ActiveProjects-Abstract-Pixel-Lab`; run log `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/RUN-LOG.tsv`; checks `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions`.

## Children (from the session transcripts)

| id | role | ticket | model | effort | start k | end k | out k | thinking k | cache-read M | calls | re-read files | min | status |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 62ae9428 | builder | 10-watchdog | sonnet-5-5 | medium | 83 | 274 | 76 | 19 | 15.5 | 76 | 4 | 29 | BUILT |
| 2fccefb2 | checker | 10-watchdog | sonnet-5-5 | high | 83 | 225 | 56 | 20 | 14.6 | 87 | 2 | 21 | DONE |
| e304c860 | builder | 11a-code-read | sonnet-5-5 | medium | 83 | 249 | 55 | 27 | 5.3 | 30 | 6 | 7 | BUILT |
| ec374a48 | checker part A | 11a-code-read | sonnet-5-5 | high | 83 | 197 | 36 | 12 | 9.5 | 61 | 3 | 7 | DONE |
| a2bb9a23 | builder | 11b-A-state-machine | sonnet-5-5 | high | 82 | 354 | 146 | 52 | 34.1 | 131 | 6 | 57 | BUILT |
| 3f567930 | checker part A | 11b-A-state-machine | sonnet-5-5 | high | 83 | 205 | 45 | 20 | 9.0 | 58 | 13 | 21 | TESTED |
| ca2b894a | checker part B | 11b-A-state-machine | sonnet-5-5 | high | 82 | 238 | 47 | 17 | 15.6 | 86 | 3 | 20 | DONE |
| 197ce62e | builder | 11b-B-input-settings | sonnet-5-5 | high | 83 | 228 | 59 | 15 | 13.5 | 82 | 7 | 35 | BUILT |
| 6c092abe | builder | 11b-B-input-settings | sonnet-5-5 | high | 82 | 251 | 69 | 24 | 12.1 | 67 | 4 | 18 | CONTINUE |
| b60b82c3 | builder | 11b-B-input-settings | sonnet-5-5 | high | 83 | 246 | 61 | 20 | 13.0 | 73 | 6 | 20 | CONTINUE |
| 7863f53b | checker part A | 11b-B-input-settings | sonnet-5-5 | high | 83 | 221 | 56 | 15 | 15.4 | 93 | 11 | 45 | TESTED |
| ecffb650 | checker part B | 11b-B-input-settings | sonnet-5-5 | high | 83 | 231 | 52 | 21 | 13.1 | 73 | 9 | 35 | ? |
| bc26a173 | builder | 11b-C-broaudio-package | sonnet-5-5 | high | 83 | 210 | 44 | 12 | 10.7 | 66 | 6 | 16 | BUILT |
| 913b1a0e | checker part A | 11b-C-broaudio-package | sonnet-5-5 | high | 83 | 195 | 36 | 14 | 6.7 | 46 | 2 | 7 | DONE |
| 59bf15a9 | fix builder | 11b-C-broaudio-package | sonnet-5-5 | high | 83 | 187 | 36 | 9 | 8.1 | 57 | 2 | 22 | BUILT |
| 02d6995d | builder | 11b-D-random-tests | sonnet-5-5 | high | 83 | 191 | 46 | 14 | 6.7 | 44 | 9 | 11 | BUILT |
| f1e62768 | checker part A | 11b-D-random-tests | sonnet-5-5 | high | 83 | 188 | 36 | 10 | 8.2 | 58 | 2 | 22 | TESTED |
| 531aa732 | checker part B | 11b-D-random-tests | sonnet-5-5 | high | 83 | 169 | 21 | 5 | 4.7 | 34 | 13 | 15 | DONE |
| 1ba0ff7e | builder | 11b-E-leftovers | sonnet-5-5 | high | 84 | 198 | 40 | 13 | 7.2 | 50 | 2 | 22 | BUILT |
| 7c4a0fc2 | builder | 11b-E-leftovers | sonnet-5-5 | high | 83 | 208 | 37 | 9 | 9.8 | 61 | 4 | 15 | BUILT |
| 9dc56b0f | builder | 11b-E-leftovers | sonnet-5-5 | high | 83 | 257 | 68 | 21 | 18.1 | 96 | 5 | 45 | ? |
| bc12407c | builder | 11b-E-leftovers | sonnet-5-5 | high | 84 | 222 | 49 | 14 | 13.0 | 77 | 7 | 21 | BUILT |
| d18846d0 | builder | 11b-E-leftovers | sonnet-5-5 | high | 84 | 240 | 57 | 19 | 12.6 | 71 | 9 | 24 | CONTINUE |
| f144bfe8 | builder | 11b-E-leftovers | sonnet-5-5 | high | 83 | 101 | 53 | 11 | 14.1 | 83 | 19 | 365 | BUILT |
| 2d4f0c83 | checker | 11b-E-leftovers | sonnet-5-5 | high | 84 | 214 | 38 | 11 | 10.6 | 63 | 10 | 31 | TESTED |
| 1a7df0e6 | checker part B | 11b-E-leftovers | sonnet-5-5 | high | 84 | 184 | 17 | 5 | 5.8 | 37 | 1 | 8 | DONE |
| 1c73ada1 | fix builder | 11b-E-leftovers | sonnet-5-5 | high | 84 | 151 | 17 | 3 | 4.6 | 36 | 6 | 12 | BUILT |
| c27ef23e | builder | 11b-E2-leftovers-round-2 | sonnet-5-5 | high | 84 | 254 | 63 | 19 | 19.6 | 105 | 7 | 30 | BUILT |
| 31173c22 | orchestrator | 13-mega-hardening-and-engine | sonnet-5-5 | high | 83 | 204 | 213 | 51 | 50.2 | 269 | 13 | 688 | ? |
| f60a1cb6 | builder | 14 (mega ticket B), stage 1 | sonnet-5-5 | medium | 83 | 228 | 53 | 10 | 11.1 | 64 | 3 | 18 | CONTINUE |
| 037566b3 | checker | B1, started by the orchestra | opus-5-5 | low | 82 | 137 | 13 | 2 | 3.6 | 33 | 1 | 6 | DONE |
| 048c71f9 | orchestrator | BRIEF.md | opus-5-5 | low | 83 | 122 | 5 | 0 | 1.1 | 11 | 0 | 1 | ? |
| 9b1546a2 | orchestrator | mega-A.md` | opus-5-5 | medium | 0 | 148 | 138 | 19 | 44.0 | 271 | 4 | 451 | ? |
| a08076f3 | orchestrator | mega-B.md | opus-5-5 | low | 84 | 241 | 138 | 16 | 48.7 | 288 | 0 | 1316 | ? |

### By role, model and effort (median)

| role | model | effort | children | start k | end k | out k | cache-read M |
|---|---|---|---|---|---|---|---|
| builder | sonnet-5-5 | high | 13 | 83 | 228 | 57 | 13.0 |
| builder | sonnet-5-5 | medium | 3 | 83 | 249 | 55 | 11.1 |
| checker | opus-5-5 | low | 1 | 82 | 137 | 13 | 3.6 |
| checker | sonnet-5-5 | high | 2 | 83.5 | 219.5 | 47.0 | 12.6 |
| checker part A | sonnet-5-5 | high | 5 | 83 | 197 | 36 | 9.0 |
| checker part B | sonnet-5-5 | high | 4 | 83.0 | 207.5 | 34.0 | 9.45 |
| fix builder | sonnet-5-5 | high | 2 | 83.5 | 169.0 | 26.5 | 6.35 |
| orchestrator | opus-5-5 | low | 2 | 83.5 | 181.5 | 71.5 | 24.900000000000002 |
| orchestrator | opus-5-5 | medium | 1 | 0 | 148 | 138 | 44.0 |
| orchestrator | sonnet-5-5 | high | 1 | 83 | 204 | 213 | 50.2 |

Start above the fixed overhead (about 62k) is what the child read or was told before work. Cache-read M is the main cost driver of a long session.

## Orchestrator log (RUN-LOG.tsv)

Events: blocked 4, child_end 49, child_start 33, gate_fail 3, gate_pass 4, gate_wait 2, owner_decision 26, plan_done 2, stage_close 2, start_refused 4, ticket_close 7, ticket_open 8, waited 4

| role | model and effort | children | median 5-hour points | total points |
|---|---|---|---|---|
| builder | opus-5.5 low | 2 | 10.0 | 20.0 |
| builder | opus-5.5-medium | 2 | 12.5 | 25.0 |
| builder | sonnet-5.5 high | 1 | 6.0 | 6.0 |
| builder | sonnet-5.5 low | 14 | 7.0 | 106.0 |
| builder | sonnet-5.5 medium | 3 | 10.0 | 28.0 |
| builder | sonnet-5.5-medium | 1 | 7.0 | 7.0 |
| builder-fix | sonnet-5.5 high | 1 | 15.0 | 15.0 |
| checker | opus-5.5 low | 1 | 8.0 | 8.0 |
| checker | opus-5.5 medium | 1 | 11.0 | 11.0 |
| checker | sonnet-5.5 high | 3 | 5.0 | 17.0 |
| checker | sonnet-5.5-high | 1 | 6.0 | 6.0 |
| fixer | sonnet-5.5 low | 1 | 7.0 | 7.0 |

| ticket | estimate | actual | planned side effects | surprises found | bug rounds |
|---|---|---|---|---|---|
| A | ? | ? | ? | ? | ? |
| A1 | 4 | 4 | 4 | 3 | 0 |
| A2 | 6 | 5 | 4 | 4 | 0 |
| A3 | 4 | ? | ? | ? | ? |
| A4 | ? | ? | ? | ? | ? |
| B1 | 4 |  | 4 | 8 | 0; |
| B2 | 4 | ? | ? | ? | 0 |
| B3 | 6 | ? | ? | ? | ? |
| C4 | 10 | ? | ? | ? | ? |

Plan: tickets=17 needs_yes_questions=23 assumed_questions=4; tickets=4 needs_yes_questions=7 assumed_questions=4 (look round: C1 done by owner on prototype)

Blocked:
- B1 builder: Rally Editor must close before clone move; close denied by permission check; owner must close it
- B1 builder: Rally Editor not answering CLI after unfiltered 2400-test run; orchestrator polling up to 90 min, then resume
- B3 orchestrator: Steam open + Auto-Cloud makes player runs unsafe; Steam close denied
- B4 orchestrator: not run: BX2, BX4 not PASS

## Check rows by kind and result (CHECKS.md)

| kind | PASS | FAIL | UNVERIFIED | NEEDS BUILD | OWNER |
|---|---|---|---|---|---|
| BUILD | 5 | 0 | 0 | 0 | 0 |
| PLAY | 1 | 0 | 0 | 0 | 0 |
| REVIEW | 1 | 0 | 0 | 0 | 0 |
| TEST | 10 | 0 | 0 | 0 | 0 |


Saved: C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab\LocalPackages\AbstractPixelLibrary\Modules\SaveSystem\AgentContext\Wayfinder\RUN-REPORT-2026-12-03.md
