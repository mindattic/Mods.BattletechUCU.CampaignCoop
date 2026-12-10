# Changes

## Renamed (2026-12-10)
- The MechCommander part is gone from every name: the mod is now `Mods.BattletechUCU.CampaignCoop` (repo, folder, DLL, log, namespace) and the download `CampaignCoop.<UCU release>.zip`. Installing it removes the Mods.BattletechUCU.MechCommander.CampaignCoop folder.

## v2.4.4-5B (for UCU 2.4.4-5B)
- **First release of CampaignCoop.** SeamlessCoop is split in two: CampaignCoop switches on Campaign co-op, CareerCoop Career co-op. The co-op itself is unchanged and lives in MechCommander Shared, compiled into each. Install one or both; with both, one co-op core runs for both modes (never patched twice).
- With only CampaignCoop installed, Career keeps UCU's own MULTIPLAYER button, no automatic hosting and no players list; Campaign has everything SeamlessCoop had.
- Installing CampaignCoop removes SeamlessCoop (`Mods.BattletechUCU.MechCommander.SeamlessCoop` and its older folders) from the game's Mods folder. Saved choices (players-list position, Skip Intros) carry over.
- The COOP message now names the mods installed: "CampaignCoop v2.4.4-5B uses Steam Invite ...".
- Kept up to date by MechCommander's nightly UCU watch: a new UCU release is built, tested, pushed and installed automatically when no code has to change.
- SeamlessCoop's history, up to its last release, is in [its repo](https://github.com/mindattic/Mods.BattletechUCU.MechCommander.SeamlessCoop/blob/main/release/CHANGES.md).
