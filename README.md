# Shmee's DS Launcher

[Website](https://shmees.dev/ds-launcher.html) · [Download for Windows](https://github.com/ShmeeMcgee/ShmeesDSLauncher/releases/latest/download/ShmeesDSLauncher-Windows-x64.zip) · [Releases](https://github.com/ShmeeMcgee/ShmeesDSLauncher/releases)

![DS Launcher logo](assets/DSLauncherLogo.png)

A branded Windows desktop library for your own Nintendo DS games. Browse local box art, search or filter the collection, and click a cover to play in portable melonDS. Favorites and saves live with the collection.

## Use a prepared collection

Open `Shmees DS Launcher.exe`. Click a cover to play. Close the game's melonDS window to return to the library. Save normally inside the game.

To move a collection to another computer, keep its launcher, `Windows`, and `Games` folders together. Open `Install Shmees DS Launcher.exe`, choose a new empty install folder, and click **Install to this PC**. Installation copies the local collection and existing saves, checks every copied file with SHA-256, and creates a desktop shortcut. It does not overwrite existing folders. After completion, close programs still running from the USB and eject it. The desktop shortcut uses the installed HDD copy.

## Build

Windows 10/11 with .NET Framework 4.x. No NuGet packages are required.

```powershell
.\build.ps1
# Also download the pinned official melonDS release and prepare an empty library:
.\build.ps1 -IncludeEmulator
```

Build output is `dist/`. Supply your own `.nds` files in `dist/Games/ROMs/NintendoDS`. Cover PNGs use the ROM basename in `dist/Windows/DSLibrary/covers`. No ROMs, Nintendo system dumps, saves, or third-party box art are included in this repository.

## Layout

```text
Shmees DS Launcher.exe
Install Shmees DS Launcher.exe
Games/ROMs/NintendoDS/             # your own .nds files
Windows/melonDS/melonDS.exe
Windows/melonDS/portable/          # config, saves, states, cheats
Windows/DSLibrary/covers/          # local cover PNGs
Windows/DSLibrary/favorites.txt
```

The launcher always sets melonDS's working directory before launching a ROM. Relative save paths therefore resolve inside the installed collection, including after a drive-letter change. An installed desktop shortcut is specific to its installed folder. Only one melonDS game is started at a time.

## Controls

Arrow keys: D-pad. X/Z: DS A/B. S/A: DS X/Y. Q/W: L/R. Enter: Start. Backspace: Select. Click the lower screen for touch input. Configure a controller in melonDS's input settings.

## Third-party components

melonDS is a separate GPL-3.0-or-later project: https://github.com/melonDS-emu/melonDS . The optional build download is pinned to release 1.1 and verified against its published SHA-256 digest. Its license and source link are included with the prepared build. Standard DS mode uses its built-in BIOS replacement; DSi mode is not preconfigured.

Cover-art source used for the private local library: https://github.com/libretro-thumbnails/Nintendo_-_Nintendo_DS . Game artwork belongs to the relevant rights holders and is not part of the launcher source distribution. The source package contains the user-provided Shmees branding.

See `docs/VALIDATION.md` for testing and `docs/WEBSITE-HANDOFF.md` for the website source and deployment layout.
