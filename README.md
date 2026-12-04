<div align="center">

# Game Launcher

**A small, portable game launcher for Windows.**
Drop your shortcuts into a folder and get a console-style capsule-art library with automatic SteamGridDB artwork, full gamepad support and an on-screen keyboard.

[![release](https://img.shields.io/github/v/release/lethalchronus/GameLauncher?style=flat-square)](https://github.com/lethalchronus/GameLauncher/releases)
[![downloads](https://img.shields.io/github/downloads/lethalchronus/GameLauncher/total?style=flat-square)](https://github.com/lethalchronus/GameLauncher/releases)
[![stars](https://img.shields.io/github/stars/lethalchronus/GameLauncher?style=flat-square)](https://github.com/lethalchronus/GameLauncher/stargazers)
[![last commit](https://img.shields.io/github/last-commit/lethalchronus/GameLauncher?style=flat-square)](https://github.com/lethalchronus/GameLauncher/commits/main)
![platform](https://img.shields.io/badge/platform-Windows-0078D4?style=flat-square&logo=windows&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![gamepad](https://img.shields.io/badge/gamepad-XInput-107C10?style=flat-square&logo=xbox&logoColor=white)
[![Discord](https://img.shields.io/badge/Discord-Join-5865F2?style=flat-square&logo=discord&logoColor=white)](https://discord.gg/tTUCbmvF8a)

[![Download](https://img.shields.io/badge/Download-GameLauncher.exe-2ea44f?style=for-the-badge&logo=github&logoColor=white)](https://github.com/lethalchronus/GameLauncher/releases)
[![Join our Discord](https://img.shields.io/badge/Discord-Join%20the%20community-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://discord.gg/tTUCbmvF8a)

<!-- Add screenshots here, for example:
![Library view](screenshots/library.png)
![Settings](screenshots/settings.png)
-->

https://github.com/user-attachments/assets/0196f3b6-031a-4949-93b8-014907025b19

</div>

---

## Features

- **Shortcut-based library:** every `.lnk` or `.url` in the `Shortcuts` folder becomes a tile, and the list updates live. You can also click **+** (`Ctrl+O`), pick a game's `.exe`, type a name, and the shortcut is created for you.
- **Automatic artwork:** capsule art comes from [SteamGridDB](https://www.steamgriddb.com/). Names are matched smartly: the full title first, then without subtitle or edition words, then with trailing words dropped (e.g. "Tekken 6 Native Online" finds "Tekken 6"). Generic shortcut names like "Game", "Launcher" or "Play" fall back to the program's product name or folder name.
- **Fix wrong art in seconds:** right-click a tile to choose artwork from thumbnails, cycle to the next artwork, re-download, search with a different name, or use a SteamGridDB game ID.
- **Full gamepad support:** navigate, launch, favorite, sort, search and change settings with an Xbox or any XInput controller.
- **On-screen keyboard:** opens automatically when you need to type with a controller or touch (search, API key, rename, game ID).
- **Favorites and sorting:** sort A-Z, Recently played, or Favorites only. Favorites show a star on their tile.
- **Flexible launch behavior:** keep the launcher open, minimize it and have it return when the game exits, or close it. It brings itself back to the front when the game closes.
- **Smooth UI:** pre-rendered tiles for fluid scrolling (plain GDI+, nothing extra to install), Immersive and Compact layouts, adjustable text size, custom background with dimming, accent colours (including one taken from your background), and optional interface sounds.
- **Intro video:** a short built-in intro, or your own (mp4, m4v, mov, wmv, avi, mkv). It can be switched off.
- **Windowed or fullscreen:** toggle with `F11` or in Settings.
- **Safe by design:** "Delete from list" removes only the shortcut, never the game, and asks first. An unreadable `library.json` is kept as `library.json.bad` instead of being overwritten.
- **Single instance:** starting the launcher again just brings the running copy to the front.

## Requirements

- Windows
- A free [SteamGridDB](https://www.steamgriddb.com/) API key for artwork
- A writable folder (not `Program Files`)
- Optional: the WPF media player that ships with Windows, for the intro video (`build.bat` enables it automatically when found)

## Download or build

**Download:** grab `GameLauncher.exe` from the [Releases](https://github.com/lethalchronus/GameLauncher/releases) page and put it in its own folder.

**Build it yourself:** double-click `build.bat`. It uses the `csc.exe` that ships with Windows, so nothing needs to be installed. Place an `intro.mp4` next to `build.bat` first if you want it compiled in as the default intro. If the launcher from the same folder is still running, `build.bat` closes it first and retries once if the file is still locked.

## Getting started

1. Put your `.lnk` / `.url` shortcuts in the `Shortcuts` folder, or use the **+** button.
2. Open **Settings** (bottom-left button, `Ctrl+,`, or the pad's Back button) and paste your SteamGridDB API key. If `SteamGridDB-API.txt` sits next to the exe, the key is imported automatically.
3. Click a tile or press `Enter` to launch.

## Controls

| Action | Keyboard / Mouse | Gamepad |
|---|---|---|
| Move | Arrows, Home/End, PageUp/PageDown | D-pad / left stick |
| Launch | `Enter` or click | A |
| Back / cancel | `Esc` | B |
| Search | Just start typing, or `Ctrl+F` | A on the search box |
| Clear search | `Esc` | n/a |
| Options menu | Right-click a tile | Start |
| Toggle favorite | Context menu | X |
| Cycle sort | Sort button | Y |
| Page up / down | PageUp / PageDown | LB / RB |
| Settings | `Ctrl+,` | Back (Select) |
| Jump to Exit / Settings buttons | `Tab` | LT |
| Add game from `.exe` | `Ctrl+O` | n/a |
| Fullscreen toggle | `F11` | n/a |
| Rescan and retry missing art | `F5` | n/a |
| Exit | `Ctrl+Q` | n/a |

Launching shows "Launching" in the middle of the screen for 1.5 seconds; `Esc` or B cancels it. `Ctrl` + mouse wheel intentionally does nothing (no accidental zooming); tile size comes from **Layout** in Settings. The pad is ignored while another window (your game) has focus.

### On-screen keyboard (controller / touch)

D-pad moves, A types, X deletes, Y adds a space, LB / RB move the cursor, Back (Select) toggles shift, Start confirms, B cancels. The Paste key inserts the clipboard, handy for the API key. With a real keyboard and mouse you simply type.

## Settings

| Section | Options |
|---|---|
| **Theme** | Accent colour, text size, layout (Immersive / Compact), background picture and dimming |
| **Behavior** | Display mode, after launching (Keep open / Minimize / Close), game controller on/off, interface sounds |
| **Artwork** | SteamGridDB API key |
| **Intro** | Play intro video on/off, custom video, reset to default |
| **Debug** | Performance log, verbose log |

In Settings, `Esc` or B **saves** and closes; **Discard** throws changes away. On small screens (720p, or 150% scaling and up) the window scrolls, while Exit, Cancel and Save stay visible at the bottom.

### Extra `config.ini` options

| Key | Meaning |
|---|---|
| `ReturnDelay=2` | Seconds to wait after the game closes before the launcher returns (1-15) |
| `Debug=1` | Verbose log, also records every pad button press (leave at 0 normally) |
| `PerfLog=1` | Logs frame timing while the list scrolls |
| `Sounds=0` | Turns off interface sounds |

## Files

Everything lives next to the exe:

| File / folder | Purpose |
|---|---|
| `config.ini` | Settings (API key, sort, tile size, window position, accent colour) |
| `library.json` | Per-game choices (art picks, name overrides, last played) |
| `background.*` | Your chosen background picture |
| `Cache\covers\` | Downloaded artwork |
| `log.txt` | Small rolling log (start-up settings, launches, artwork matches and failures, errors) |
| `Shortcuts\` | Your shortcuts |

## Troubleshooting

- **Wrong art on a game:** right-click it and choose **Next artwork** or **Search with a different name**.
- **A tile looks wrong:** press `F5` to rescan.
- **No artwork at all:** check that your SteamGridDB API key is set in Settings, then see `log.txt` for which search term matched or failed.
- **Intro video doesn't play:** if it can't start within 8 seconds the launcher starts normally; `log.txt` says why.
- **Launcher doesn't return after a game closes:** check `log.txt` for what it tracked, and try increasing `ReturnDelay`.
- **SmartScreen warning:** Windows may warn about an unsigned exe. Click **More info** > **Run anyway** if you trust the source.

## Community and support

Questions, bug reports or ideas? Join the Discord:

[![Discord](https://img.shields.io/badge/Discord-Join%20the%20server-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://discord.gg/tTUCbmvF8a)

You can also open an [issue](https://github.com/lethalchronus/GameLauncher/issues) on GitHub. If you attach `log.txt`, check it first, since it can contain file paths.

## License

Add your license here (e.g. MIT) and include a `LICENSE` file.

## Credits

Artwork provided by [SteamGridDB](https://www.steamgriddb.com/).
