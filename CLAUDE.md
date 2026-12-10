# Mods.BattletechUCU.MechCommander.CampaignCoop

MechCommander CampaignCoop: Campaign co-op for up to four players in BATTLETECH UCU (owner, 2026-12-10: SeamlessCoop split into CampaignCoop and CareerCoop, both built on MechCommander Shared).

- **All co-op code, its rules, tests, NOTES.md and the owner's co-op rules live in Mods.BattletechUCU.MechCommander.Shared** (`src\Coop`, `tests\`, `CLAUDE.md`). Read Shared's CLAUDE.md and NOTES.md before any co-op change, and make the change there: it reaches both co-op mods. Shared needs `/crossrepo` from this window.
- This repo holds only: `src\Main.cs` (ModTek entry: `CoopCore.Start("Mods.BattletechUCU.MechCommander.CampaignCoop", ..., CoopMode.Campaign)`), `mod.json` (settings identical to CareerCoop's), `TARGET_VERSION.txt`, `dist\`, docs, and the thin `build.ps1` / `test.ps1` that call Shared's `tools\build-mod.ps1` / `tools\test-mod.ps1`.
- The csproj imports Shared's `build\Mod.targets` (Shared must be beside this folder; build.ps1 clones it). Shared's `src\Common` and `src\Coop` are compiled into this DLL: there is no Shared DLL.
- With CareerCoop installed too, the first to load runs the co-op core for both modes (`CoopModes`, an AppDomain list); the other only adds its mode. Never patch twice.
- Name, version and dist: `Mods.BattletechUCU.MechCommander.CampaignCoop` for repo, game folder, DLL, log; version = the UCU release (`TARGET_VERSION.txt` first line, mod.json Version); `dist\` holds only `MechCommander.CampaignCoop.<UCU release>.zip`. Deploy installs into `<GameDir>\Mods\Mods.BattletechUCU.MechCommander.CampaignCoop` and removes SeamlessCoop's old folders.
- Kept on UCU's newest release by Shared's nightly UCU watch (`tools\ucu-watch.ps1`, Scheduler `\MindAttic\Scheduler\MechCommander\UcuWatch`): bump, build, test, push to main and deploy when no code changes; otherwise a Claude port on `auto/ucu-<release>` with a pull request.
- Works alone and with any combination of MechCommander mods (no references, no DependsOn).
