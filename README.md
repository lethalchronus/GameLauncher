<div align="center">

<img width="1920" height="501" alt="{4D41EE24-BF0C-414E-B8FE-C5E560F0CC42}" src="https://github.com/user-attachments/assets/68d0c41f-cfdb-443e-8193-b9e93c5a6f06" />

**A small, portable game launcher for Windows.**
Add your games from Steam, Epic, Xbox, GOG, Ubisoft and EA, or drop shortcuts into a folder, and get a console-style capsule-art library with automatic SteamGridDB artwork, full gamepad support and an on-screen keyboard.

[![Buy me a coffee](https://img.shields.io/badge/☕_Buy_me_a_coffee-Ko--fi-FF5E5B?style=for-the-badge&logo=ko-fi&logoColor=white&labelColor=29abe0)](https://ko-fi.com/payaso13th)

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

- **Add games from your launchers:** the **+** button (`Ctrl+O`) lists Steam, Epic Games, Xbox / Game Pass, GOG Galaxy, Ubisoft Connect and the EA app. Each one finds its installed games by itself (no login, no key). Tick the ones you want and a clean shortcut is created for each. You can also add a folder of games, a program (`.exe`), or a link or game ID.
- **Shortcut-based library:** every `.lnk`, `.url`, `.exe`, `.bat`, `.cmd` or `.appref-ms` in the `Shortcuts` folder becomes a tile, and the list updates live.
- **Launcher tabs:** filter your library by where each game comes from (All, Steam, Epic, GOG, Ubisoft, Xbox, EA, General). Only launchers that have games get a tab.
- **Automatic artwork:** capsule art comes from [SteamGridDB](https://www.steamgriddb.com/). Names are matched smartly: the full title first, then without subtitle or edition words, then with trailing words dropped (e.g. "Tekken 6 Native Online" finds "Tekken 6"). Steam games are looked up by their Steam ID. Generic shortcut names like "Game", "Launcher" or "Play" fall back to the program's product name or folder name.
- **Fix wrong art in seconds:** right-click a tile to choose artwork from thumbnails, cycle to the next artwork, re-download, search with a different name, or use a SteamGridDB game ID.
- **Full gamepad support:** navigate, launch, favorite, sort, switch tabs, search and change settings with an Xbox or any XInput controller. A hint bar at the bottom shows what each button does where you are, and you can choose how buttons are drawn: Xbox, PlayStation, Nintendo or plain.
- **Exit a game from the pad:** hold Back + Start (or `Ctrl+Alt+Q`) while a game is running to get a small "Do you want to exit the game?" card, then return to the launcher.
- **Stays out of the way:** after a game starts, the window of Steam, Epic, GOG Galaxy, Ubisoft Connect, the EA app or the Xbox app is minimized so it does not pop up over your game. Steam Input's extra key presses can be ignored so one press never counts twice.
- **First-run setup wizard:** a short guided setup for the API key, accent colour, background, sounds, intro video, controller and more. It can be run again from Settings.
- **On-screen keyboard:** opens automatically when you need to type with a controller or touch (search, API key, rename, game ID).
- **Favorites and sorting:** sort A-Z, Recently played, or Favorites only. Favorites show a star on their tile. The launcher opens on the game you were on last.
- **Flexible launch behavior:** keep the launcher open, minimize it and have it return when the game exits, or close it. It brings itself back to the front when the game closes.
- **Start with Windows (optional):** one switch opens the launcher when you sign in. It only uses your own account's startup entry (no administrator rights, no scheduled task) and is off by default. It also removes Windows' built-in startup delay for your account, see [Start with Windows](#start-with-windows).
- **Smooth UI:** pre-rendered tiles (including the selected one) and frames paced by your monitor's refresh rate for fluid scrolling (plain GDI+, nothing extra to install), Immersive and Compact layouts, adjustable text size, custom background with dimming, accent colours (including one taken from your background), and optional interface sounds.
- **Optional polish:** soft fades for menus, windows, the intro and game launch, and a light dimming of the launcher behind open menus. Both are off by default.
- **Intro video:** a short built-in intro, or your own (mp4, m4v, mov, wmv, avi, mkv). It can be switched off.
- **Windowed or fullscreen:** toggle with `F11` or in Settings.
- **Safe by design:** "Delete from list" removes only the shortcut, never the game, and asks first. For real `.exe` / `.bat` files in the `Shortcuts` folder it only hides them and never deletes the file. An unreadable `library.json` is kept as `library.json.bad` instead of being overwritten.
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

1. On first start, the setup wizard walks you through the basics. You can skip it and change everything later in Settings.
2. Add games with the **+** button (`Ctrl+O`), or put your shortcuts and game files in the `Shortcuts` folder.
3. Open **Settings** (bottom-left button, `Ctrl+,`, or the pad's Back button) and paste your SteamGridDB API key. If `SteamGridDB-API.txt` sits next to the exe, the key is imported automatically.
4. Click a tile or press `Enter` to launch.

## Adding games

Click **+** in the header (`Ctrl+O`, or A on it with the pad). The **Add games from** menu has one entry per launcher: Steam, Epic Games, Xbox / Game Pass, GOG Galaxy, Ubisoft Connect and the EA app. A launcher that is not detected on your PC is greyed out as "Not detected", but you can still click it in case it lives somewhere unusual.

| Launcher | Where it looks |
|---|---|
| Steam | Its install and every library folder |
| Epic Games | Epic's own manifests, on any drive |
| Xbox / Game Pass | The `XboxGames` folders on every drive |
| GOG Galaxy | The GOG registry, then the usual GOG folders |
| Ubisoft Connect | The Ubisoft registry |
| EA app | EA's registry entries, then the usual EA folders |

The games are listed with a tickbox, and each row shows which launcher it came from. Ticked games get a clean shortcut in the `Shortcuts` folder. Nothing is installed, moved or deleted, and games that already have a shortcut show "Added".

**More ways to add:**
- **A folder of games** (Battle.net, itch or any folder with one sub-folder per game): pick the folder and tick the games.
- **A program (`.exe`):** pick the game's `.exe`, type its name, and a shortcut is created.
- **A link or game ID:** paste a link that starts the game, such as a `steam://` link, an Epic, GOG, Ubisoft or Xbox link, or a web address. A plain number is taken as a Steam game ID.

You can also drop files into the `Shortcuts` folder yourself. `.exe`, `.bat`, `.cmd` and `.appref-ms` files are the real thing, not shortcuts, so they start in their own folder and "Remove from list" only hides them.

## Launcher tabs

A slim line of text tabs next to the search box filters the list by the launcher a game comes from. The line is hidden while everything comes from one place.

- Click a tab, press `Ctrl+Tab` / `Ctrl+Shift+Tab`, or press LB / RB on the pad.
- Changing tab selects the first game of that tab and scrolls to the top.
- Search and Sort work inside the chosen tab, and your choice is remembered.
- A game's launcher is read from its link (`steam://`, Epic, `uplay://`, `shell:AppsFolder` and so on) or from the folder a `.lnk` points into. Anything else is "General".

## Controls

| Action | Keyboard / Mouse | Gamepad |
|---|---|---|
| Move | Arrows, Home/End, PageUp/PageDown | D-pad / left stick |
| Launch | `Enter` or click | A |
| Back / cancel | `Esc` | B |
| Search | Just start typing, or `Ctrl+F` | RT, or A on the search box |
| Clear search | `Esc` | n/a |
| Options menu | Right-click a tile | Start |
| Toggle favorite | Context menu | X |
| Cycle sort | Sort button | Y |
| Previous / next launcher tab | `Ctrl+Tab` / `Ctrl+Shift+Tab` | LB / RB |
| Settings | `Ctrl+,` | Back (Select) |
| Jump to Exit / Settings buttons | `Tab` | LT |
| Add games | `Ctrl+O` | A on the **+** button |
| Fullscreen toggle | `F11` | n/a |
| Rescan and retry missing art | `F5` | n/a |
| Exit the launcher | `Ctrl+Q` | n/a |
| Exit the running game | Hold `Ctrl+Alt+Q` | Hold Back + Start |

Launching shows a "Launching" card in the middle of the screen for 1.5 seconds; `Esc` or B cancels it. `Ctrl` + mouse wheel intentionally does nothing (no accidental zooming); tile size comes from **Layout** in Settings. The pad is ignored while another window (your game) has focus, and the mouse pointer hides while you use the pad or arrow keys.

With only one launcher (no tabs), LB / RB page up and down instead.

### Exiting a game

While a game started from the launcher is running, hold **Back + Start** on the pad, or **Ctrl+Alt+Q** on the keyboard, for 1.5 seconds. A card appears on top of the game: "Do you want to exit the game?", with a reminder to save first, and Yes / No (it starts on No). Yes asks the game to close like a normal window and, if it is still running after 5 seconds, ends only that game's own process. Then the launcher comes back to the front. This works with **Keep open** and **Minimize** (with **Close**, the launcher is gone). A game running as administrator can only be closed if the launcher runs as administrator too.

### On-screen keyboard (controller / touch)

D-pad moves, A types, X deletes, Y adds a space, LB / RB move the cursor, Back (Select) toggles shift, Start confirms, B cancels. The Paste key inserts the clipboard, handy for the API key. With a real keyboard and mouse you simply type.

## Settings

| Section | Options |
|---|---|
| **Theme** | Accent colour, text size, layout (Immersive / Compact), background picture and dimming, dim behind menus, fade menus |
| **Sound and intro** | Interface sounds, play intro video on/off, custom video, reset to default |
| **Controller** | Game controller on/off, button glyphs (Minimal / Xbox / PlayStation / Nintendo) |
| **Behavior** | Display mode, after launching (Keep open / Minimize / Close), exit game shortcut, start with Windows |
| **Games and launchers** | Hide launcher windows, block Steam Input double presses |
| **Artwork** | SteamGridDB API key |
| **Setup** | Run the setup wizard again |
| **Debug** | Startup self-check, detailed log |

In Settings, `Esc` or B **saves** and closes; **Discard** throws changes away. On small screens (720p, or 150% scaling and up) the window scrolls, while Exit, Cancel and Save stay visible at the bottom.

**Button glyphs** only change how buttons are *shown*. The launcher always reads the pad as an Xbox (XInput) pad, so the bottom button always selects, whatever glyph set you pick.

**Hide launcher windows** minimizes the window of Steam, Epic, GOG Galaxy, Ubisoft Connect, the EA app, the Xbox app or Battle.net for a while after a game from that launcher starts. Only those launcher windows are touched, never the game, and each one is minimized at most three times, so you can still open it yourself.

**Block Steam Input double presses** ignores the keyboard keys and mouse clicks that Steam Input sends for a held pad button while Steam is running, so one press no longer arrives twice. Steam itself is not changed.

### Start with Windows

Turn on **Start with Windows** in Settings > Behavior (or on page 5 of the setup wizard) to open the launcher when you sign in. It is off by default.

- It adds one value to your own `HKCU` Run key. No administrator rights, no scheduled task, nothing system-wide. Turning it off removes the value.
- It also sets Windows' own `StartupDelayInMSec` to 0 for your account, so the launcher opens as soon as the desktop has loaded instead of about 10 seconds later. **This applies to your other startup apps too** and takes effect at the next sign-in. Turning the switch off removes the 0 again, but only if it is 0, so a delay you set yourself is never touched.
- If you switched the entry off in Task Manager > Startup apps, turning the switch on here turns it on again.
- If you move or rename the folder, the stored path is corrected at the next start.
- Windows starts these items after the desktop has loaded, so the launcher cannot appear before the taskbar. Its fullscreen window covers the taskbar as soon as it is up.

### Extra `config.ini` options

| Key | Meaning |
|---|---|
| `ReturnDelay=2` | Seconds to wait after the game closes before the launcher returns (1-15) |
| `StartWithWindows=1` | Open the launcher when you sign in to Windows (off by default) |
| `SmoothScroll=0` | Use the older timer-based frame loop instead of monitor-synced frames (default 1) |
| `FadeMenus=1` | Soft fades for menus, windows, the intro and game launch (off by default) |
| `DimDialogs=1` | Darken the launcher behind open menus (off by default) |
| `Glyphs=Xbox` | How controller buttons are shown: `Minimal`, `Xbox`, `PlayStation` or `Nintendo` |
| `HideLaunchers=0` | Do not minimize the Steam / Epic / ... window after a game starts |
| `BlockSteamInput=0` | Do not ignore the keys and clicks Steam Input adds to a pad button |
| `ExitCombo=0` | Turn off the exit-game card (Back + Start / `Ctrl+Alt+Q`) |
| `HideCursor=0` | Keep the mouse pointer visible while using the pad or keyboard |
| `TestLog=1` | Startup self-check: a PASS / WARN / FAIL checklist in `log.txt` |
| `Debug=1` | Detailed log, also records every pad button press (leave at 0 normally) |
| `PerfLog=1` | Logs frame timing while the list scrolls |
| `Sounds=0` | Turns off interface sounds |

## Files

Everything lives next to the exe:

| File / folder | Purpose |
|---|---|
| `config.ini` | Settings (API key, sort, tile size, window position, accent colour, and so on) |
| `library.json` | Per-game choices (art picks, name overrides, last played, hidden files) |
| `background.*` | Your chosen background picture |
| `Cache\covers\` | Downloaded artwork |
| `log.txt` | Small rolling log (start-up settings, launches, artwork matches and failures, errors) |
| `Shortcuts\` | Your shortcuts and game files |

## Troubleshooting

- **Wrong art on a game:** right-click it and choose **Next artwork** or **Search with a different name**.
- **A tile looks wrong:** press `F5` to rescan.
- **No artwork at all:** check that your SteamGridDB API key is set in Settings, then see `log.txt` for which search term matched or failed.
- **A launcher shows "Not detected" or lists no games:** you can still click it and choose the folder where its games are installed.
- **A game launches twice, or a menu opens and closes by itself:** Steam Input may be turning pad buttons into keys. Make sure **Block Steam Input double presses** is on in Settings.
- **A launcher window pops up over the game:** make sure **Hide launcher windows** is on in Settings.
- **Intro video doesn't play:** if it can't start within 8 seconds the launcher starts normally; `log.txt` says why.
- **Launcher doesn't return after a game closes:** check `log.txt` for what it tracked, and try increasing `ReturnDelay`.
- **Something doesn't work and you're not sure why:** switch on **Startup self-check** in Settings > Debug and restart. `log.txt` then lists what passed and what didn't.
- **Start with Windows does nothing:** check Task Manager > Startup apps. If the entry is switched off there, turn Start with Windows off and on again in Settings. If you moved the folder, start the launcher once from its new location so the path is corrected.
- **Scrolling stutters on your PC:** set `SmoothScroll=0` in `config.ini` to use the older frame loop, and switch on **Detailed log** in Settings > Debug. The "Perf setup" line in `log.txt` shows which frame loop is used.
- **SmartScreen warning:** Windows may warn about an unsigned exe. Click **More info** > **Run anyway** if you trust the source.

## Community and support

Questions, bug reports or ideas? Join the Discord:

[![Discord](https://img.shields.io/badge/Discord-Join%20the%20server-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://discord.gg/tTUCbmvF8a)

You can also open an [issue](https://github.com/lethalchronus/GameLauncher/issues) on GitHub. If you attach `log.txt`, check it first, since it can contain file paths.

## Credits

Artwork provided by [SteamGridDB](https://www.steamgriddb.com/).
