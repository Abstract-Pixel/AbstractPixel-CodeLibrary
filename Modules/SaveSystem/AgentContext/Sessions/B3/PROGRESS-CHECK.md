# B3 checker progress
- BX1 PASS
- BX4 stopped (Steam incident) ctx 191k
- BX5 PASS
- Row 3 NEEDS BUILD; Row 2 PARTLY
- BX2 not run
## Handover
- Owner rule now: Rally players only with Steam closed (DECISIONS-FOR-OWNER.md). BX4 with Steam -> owner walk sheet.
- Left: BX2 relaunch check of FOV 96%, rebind UI, ghost race still, achievement state, simulated gamepad pass. Start the player with -WorkingDirectory = Builds/GmDogfood/Dev.
- ctx ~220k
- Run 4: FOV kept after relaunch PASS; save restored (save-backup-b3chk3-20261202-102312), hashes match. Gamepad eval did not compile. ctx ~245k, WRAP: stopped.
- Next checker: rebind UI (click.sh), ghost race still, achievements screen, gamepad (fix the eval: Input System types, or use rt.sh raw simulate_key for keyboard only).
- Second checker (runs 5-6): rebind PASS, gamepad PASS (virtual), achievements PASS, ghost race NOT POSSIBLE UNATTENDED. Save restored, hashes match.
