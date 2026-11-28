# Validation

2026-11-28 local Windows test:

- All 32 supplied ROMs were copied to the USB and verified with SHA-256.
- Every ROM has a matched, decoded local cover PNG, with source attribution recorded in the local artwork manifest.
- Cover-gallery UI and title search were inspected; single-click activation opened melonDS with the correct ROM path.
- An isolated installation fixture containing the actual app, artwork, melonDS, one real ROM, and the existing save files was copied to a local HDD folder by the real CopyPackage method. 49 files were checked, with only the intentionally normalized config excluded from byte comparison.
- Existing saves were identical after installation. Recent-ROM history was reset and save paths remained relative to the HDD collection.
- Nonempty target directories were rejected.
- The installed app launched Super Mario 64 DS from its local HDD path and reached the touch-to-start screen at 60 FPS. Closing melonDS returned the launcher.
- Installer UI was visually inspected. Desktop-shortcut creation uses the same COM mechanism previously verified in the launcher.

This is not a completed-game compatibility audit or a new in-game save/reload round-trip for every title. Installer testing used an isolated one-ROM payload; the real private USB still contains all 32 games. The friend’s own PC still needs its first launch test.

`tests/TestInstall.cs` is an integration harness for the public CopyPackage and ValidateTarget methods. Supply a prepared source directory and a new empty destination as arguments; it verifies copying and rejection of an existing destination. Do not include private test ROMs or saves in Git.

Website/release publication on November 28, 2026: clean ZIP inventory audited, published ZIP downloaded and SHA-256 matched; dedicated page and homepage card checked locally, phone width 390px had no horizontal document overflow; deployed page, homepage and logo matched canonical staged bytes over live HTTPS.
