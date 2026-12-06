<div align="center">
  
<img width="1920" height="501" alt="{4D41EE24-BF0C-414E-B8FE-C5E560F0CC42}" src="https://github.com/user-attachments/assets/68d0c41f-cfdb-443e-8193-b9e93c5a6f06" />

**A small, portable game launcher for Windows.**
One exe, one folder, nothing to install. Add your games from Steam, Epic, Xbox, GOG, Ubisoft and EA, or drop shortcuts into a folder, and get a console-style capsule-art library with automatic SteamGridDB artwork, full gamepad support and an on-screen keyboard.

[![Buy me a coffee](https://img.shields.io/badge/☕_Buy_me_a_coffee-Ko--fi-FF5E5B?style=for-the-badge&logo=ko-fi&logoColor=white&labelColor=29abe0)](https://ko-fi.com/payaso13th)

[![release](https://img.shields.io/github/v/release/lethalchronus/GameLauncher?style=flat-square)](https://github.com/lethalchronus/GameLauncher/releases)
[![downloads](https://img.shields.io/github/downloads/lethalchronus/GameLauncher/total?style=flat-square)](https://github.com/lethalchronus/GameLauncher/releases)
[![stars](https://img.shields.io/github/stars/lethalchronus/GameLauncher?style=flat-square)](https://github.com/lethalchronus/GameLauncher/stargazers)
[![last commit](https://img.shields.io/github/last-commit/lethalchronus/GameLauncher?style=flat-square)](https://github.com/lethalchronus/GameLauncher/commits/main)
[![license](https://img.shields.io/badge/license-MIT-blue?style=flat-square)](LICENSE)
![platform](https://img.shields.io/badge/platform-Windows-0078D4?style=flat-square&logo=windows&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![gamepad](https://img.shields.io/badge/gamepad-XInput-107C10?style=flat-square&logo=xbox&logoColor=white)
[![Discord](https://img.shields.io/badge/Discord-Join-5865F2?style=flat-square&logo=discord&logoColor=white)](https://discord.gg/ufbWKYmd5P)

[![Download](https://img.shields.io/badge/Download-GameLauncher.exe-2ea44f?style=for-the-badge&logo=github&logoColor=white)](https://github.com/lethalchronus/GameLauncher/releases)
[![Join our Discord](https://img.shields.io/badge/Discord-Join%20the%20community-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://discord.gg/ufbWKYmd5P)

<!-- Add screenshots here, for example:
![Library view](screenshots/library.png)
![Settings](screenshots/settings.png)
-->

https://github.com/user-attachments/assets/5ebc332d-c4d5-41c3-b9ff-0ba73188cbba

</div>

---

<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/39c99695-520c-4a1f-b04b-d9c8a2c6f84f" />

## About this project

GameLauncher started as a personal app that I made for my own PC. I wanted my games to feel like a console library, with controller support, without installing another big launcher or having more things running in the background.

I have been using it every day, but it only runs on my PC with my library, so I realized that if I want it to get better, lighter and less buggy, I need other people to try it. So I am sharing it. It is free and you are welcome to use it however you like.

It was **built with AI assistance**. I guided the design, tested it and decided what stays. If you find anything sloppy, unsafe or wrong, please open an [issue](https://github.com/lethalchronus/GameLauncher/issues) or tell me on [Discord](https://discord.gg/ufbWKYmd5P). I really appreciate it.

## Features

- **Portable and light:** one `GameLauncher.exe`. No installer and no dependencies. Everything it saves (settings, library, artwork, shortcuts, log) stays in the folder next to the exe, so you can move the folder anywhere, or delete it when you are done.
- **Add games from your launchers:** the **+** button (`Ctrl+O`) lists Steam, Epic Games, Xbox / Game Pass, GOG Galaxy, Ubisoft Connect and the EA app, or **All launchers** in one list. Each one finds its installed games by itself (no login, no key). Tick the ones you want and a clean shortcut is created for each. You can also add a folder of games, a program (`.exe`), or a link or game ID.
- **Shortcut-based library:** every `.lnk`, `.url`, `.exe`, `.bat`, `.cmd` or `.appref-ms` in the `Shortcuts` folder becomes a tile, and the list updates live.
- **Launcher tabs:** filter your library by where each game comes from (All, Steam, Epic, GOG, Ubisoft, Xbox, EA, General). Only launchers that have games get a tab.
- **Automatic artwork:** capsule art comes from [SteamGridDB](https://www.steamgriddb.com/). Names are matched smartly: the full title first, then without subtitle or edition words, then with trailing words dropped (e.g. "Tekken 6 Native Online" finds "Tekken 6"). Steam games are looked up by their Steam ID. Generic shortcut names like "Game", "Launcher" or "Play" fall back to the program's product name or folder name.
- **Game logos:** the "Launching" card shows the game's title logo, fetched and cached together with the capsule art. You can pick a different logo from a picker.
- **Fix wrong art in seconds:** open a game's menu and choose artwork from thumbnails, or use the repair tools (try the next artwork, download again, search by another name, use a SteamGridDB game ID, reset).
- **Full gamepad support:** navigate, launch, favorite, sort, switch tabs, search and change settings with an Xbox or any XInput controller. A hint bar at the bottom shows what each button does where you are, and you can choose how buttons are drawn: Xbox, PlayStation, Nintendo or plain.
- **Exit a game from the pad:** hold Back + Start (or `Ctrl+Alt+Q`) while a game is running to get a small "Do you want to exit the game?" card, then return to the launcher.
- **Stays out of the way:** after a game starts, the window of Steam, Epic, GOG Galaxy, Ubisoft Connect, the EA app or the Xbox app is minimized so it does not pop up over your game. Steam Input's extra key presses can be ignored so one press never counts twice.
- **First-run setup wizard:** a short guided setup for the API key, accent colour, background, sounds, intro video, controller and more. It can be run again from Settings.
- **On-screen keyboard:** opens automatically when you need to type with a controller or touch (search, API key, rename, game ID).
- **Favorites and sorting:** sort A-Z, Recently played, or Favorites only. Favorites show a star on their tile. The launcher opens on the game you were on last.
- **Flexible launch behavior:** keep the launcher open, minimize it and have it return when the game exits, or close it. It brings itself back to the front when the game closes.
- **Dark, Light or System:** choose a colour mode in Settings, plus Immersive and Compact layouts, adjustable text size, a custom background with dimming, and accent colours (including one taken from your background).
- **Smooth scrolling:** tiles are pre-rendered and the list glides with a spring that follows your monitor's refresh rate (plain GDI+, nothing extra to install).
- **Battery icon:** on a laptop or handheld, a small battery in the header shows the charge level and whether the charger is plugged in. On a desktop PC nothing is drawn.
- **Start with Windows (optional):** one switch opens the launcher when you sign in. It only uses your own account's startup entry (no administrator rights, no scheduled task) and is off by default. It also removes Windows' built-in startup delay for your account, see [Start with Windows](#start-with-windows).
- **Updates and rollback:** Settings can check for a newer release, update the exe in place, or go back to an older one. Your files are never touched, see [Updates](#updates).
- **Optional polish:** soft fades for menus, windows, the intro and game launch, and a light dimming of the launcher behind open menus. Both are off by default.
- **Intro video:** a short built-in intro, or your own (mp4, m4v, mov, wmv, avi, mkv). It can be switched off.
- **Windowed or fullscreen:** toggle with `F11` or in Settings.
- **Safe by design:** "Delete from list" removes only the shortcut, never the game, and asks first. For real `.exe` / `.bat` files in the `Shortcuts` folder it only hides them and never deletes the file. An unreadable `library.json` is kept as `library.json.bad` instead of being overwritten.
- **Single instance:** starting the launcher again just brings the running copy to the front.

## Requirements

- Windows with the .NET Framework 4.x that ships with it
- A free [SteamGridDB](https://www.steamgriddb.com/) API key for artwork
- A writable folder (not `Program Files`)
- Optional: the WPF media player that ships with Windows, for the intro video (`build.bat` enables it automatically when found)

## Download or build

**Download:** grab `GameLauncher.exe` from the [Releases](https://github.com/lethalchronus/GameLauncher/releases) page and put it in its own folder.

**Build it yourself:** double-click `build.bat`. It uses the `csc.exe` that ships with Windows, so nothing needs to be installed. Place an `intro.mp4` next to `build.bat` first if you want it compiled in as the default intro. If the launcher from the same folder is still running, `build.bat` closes it first and retries once if the file is still locked.

## Getting started

1. On first start, the setup wizard walks you through the basics. You can skip it and change everything later in Settings.
2. Add games with the **+** button (`Ctrl+O`), or put your shortcuts and game files in the `Shortcuts` folder.
3. Open **Settings** (bottom-right button, `Ctrl+,`, or the pad's Back button) and paste your SteamGridDB API key. If `SteamGridDB-API.txt` sits next to the exe, the key is imported automatically.
4. Click a tile or press `Enter` to launch.

## Adding games

Click **+** in the header (`Ctrl+O`, or A on it with the pad). The **Add games from** menu starts with **All launchers**, then has one entry per launcher: Steam, Epic Games, Xbox / Game Pass, GOG Galaxy, Ubisoft Connect and the EA app. Launchers found on your PC come first. The ones that are not detected sit below a divider, greyed out as "Not detected", but you can still click them in case they live somewhere unusual.

| Launcher | Where it looks |
|---|---|
| Steam | Its install and every library folder |
| Epic Games | Epic's own manifests, on any drive |
| Xbox / Game Pass | The `XboxGames` folders on every drive |
| GOG Galaxy | The GOG registry, then the usual GOG folders |
| Ubisoft Connect | The Ubisoft registry |
| EA app | EA's registry entries, then the usual EA folders |

The games are listed with a tickbox, and each row shows which launcher it came from. Ticked games get a clean shortcut in the `Shortcuts` folder. Nothing is installed, moved or deleted, and games that already have a shortcut show "Added".

**Big lists:** when a list has more than 10 games, you also get:
- **Search:** just type. It ignores spaces and punctuation, so "counter strike" finds "Counter-Strike 2". `Y` opens the on-screen keyboard on a pad.
- **Hide added** (`Tab`, D-pad Left, or click the chip): games that already have a shortcut leave the list.
- **LT / RT** on the pad jump to the previous / next letter.
- `X` ticks or clears only the games shown, and **Add** adds every ticked game.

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
| Game menu | Right-click a tile | Start |
| Toggle favorite | Game menu | X |
| Cycle sort | Sort button | Y |
| Previous / next launcher tab | `Ctrl+Tab` / `Ctrl+Shift+Tab` | LB / RB |
| Settings | `Ctrl+,` | Back (Select) |
| Jump to Exit / Minimize / Settings buttons | `Tab` | LT |
| Add games | `Ctrl+O` | A on the **+** button |
| Fullscreen toggle | `F11` | n/a |
| Rescan and retry missing art | `F5` | n/a |
| Exit the launcher at once | `Ctrl+Q` | n/a |
| Exit the running game | Hold `Ctrl+Alt+Q` | Hold Back + Start |

Launching shows a "Launching" card in the middle of the screen for 1.5 seconds; `Esc` or B cancels it. `Ctrl` + mouse wheel intentionally does nothing (no accidental zooming); tile size comes from **Layout** in Settings. The pad is ignored while another window (your game) has focus, and the mouse pointer hides while you use the pad or arrow keys.

With only one launcher (no tabs), LB / RB page up and down instead.

### Game menu

Right-click a tile (or press Start on the pad) for a short menu: **Launch**, **Add / Remove favorites**, **Change artwork**, **More artwork options**, **Show in folder** and **Remove / Delete from list**. The repair tools (change logo, try the next artwork, download artwork again, search by another name, use a SteamGridDB game ID, reset artwork) are on the **More artwork options** page.

### Exit, Minimize and Settings

The footer has three buttons: **Exit**, **Minimize** and **Settings**. Exit opens a card with **Restart PC**, **Shut down PC** and **Exit launcher**. Restart and Shut down ask first (the answer starts on No), and programs can still ask you to save. `Ctrl+Q` and **Exit launcher** in Settings close the launcher at once.

### Exiting a game

While a game started from the launcher is running, hold **Back + Start** on the pad, or **Ctrl+Alt+Q** on the keyboard, for 1.5 seconds. A card appears on top of the game: "Do you want to exit the game?", with a reminder to save first, and Yes / No (it starts on No). Yes asks the game to close like a normal window and, if it is still running after 5 seconds, ends only that game's own process. Then the launcher comes back to the front. This works with **Keep open** and **Minimize** (with **Close**, the launcher is gone). A game running as administrator can only be closed if the launcher runs as administrator too.

### On-screen keyboard (controller / touch)

D-pad moves, A types, X deletes, Y adds a space, LB / RB move the cursor, Back (Select) toggles shift, Start confirms, B cancels. The Paste key inserts the clipboard, handy for the API key. With a real keyboard and mouse you simply type.

## Settings

| Section | Options |
|---|---|
| **Appearance** | Color mode (Dark / Light / System), accent colour, text size, layout (Immersive / Compact), background picture and dimming, dim behind menus, fade menus |
| **Sound and intro** | Interface sounds, play intro video on/off, custom video, reset to default |
| **Controller** | Game controller on/off, button glyphs (Minimal / Xbox / PlayStation / Nintendo) |
| **Behavior** | Display mode, after launching (Keep open / Minimize / Close), exit game shortcut, start with Windows |
| **Games and launchers** | Hide launcher windows, block Steam Input double presses |
| **Artwork** | SteamGridDB API key |
| **Setup** | Run the setup wizard again |
| **Troubleshooting** | Startup self-check, detailed log |
| **Updates** | New update check, Update, Rollback |
| **About** | Version, and a "Buy me a coffee" button |

In Settings, `Esc` or B **saves** and closes; **Discard** throws changes away. On small screens (720p, or 150% scaling and up) the window scrolls, while Exit, Cancel and Save stay visible at the bottom. Down / Up (or `Tab` and the D-pad) move through every control, down to the About row.

**Color mode** applies when you save Settings. **System** follows the Windows app mode.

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
- **Turn it off before you delete the folder**, so no startup entry is left behind.

### Updates

Opening Settings reads the GitHub releases of this project once (cached for 10 minutes). Nothing runs by itself in the background.

- A newer release shows **New Update** and an **Update** button. It asks Yes / No first, then downloads `GameLauncher.exe` and checks it (https, size, MZ header, and SHA-256 when GitHub provides one). The running exe is renamed to `.old` (never overwritten) and the launcher restarts.
- **Rollback** goes back to the newest release older than the build you run, the same way.
- Your `config.ini`, `library.json`, `Cache\` and `Shortcuts\` are never touched.

### Extra `config.ini` options

| Key | Meaning |
|---|---|
| `ColorMode=Dark` | `Dark`, `Light` or `System` (follows the Windows app mode) |
| `ReturnDelay=2` | Seconds to wait after the game closes before the launcher returns (1-15) |
| `StartWithWindows=1` | Open the launcher when you sign in to Windows (off by default) |
| `SmoothScroll=0` | Sleep for one refresh between frames instead of waiting for the monitor (default 1) |
| `FadeMenus=1` | Soft fades for menus, windows, the intro and game launch (off by default) |
| `DimDialogs=1` | Darken the launcher behind open menus (off by default) |
| `Glyphs=Xbox` | How controller buttons are shown: `Minimal`, `Xbox`, `PlayStation` or `Nintendo` |
| `HideLaunchers=0` | Do not minimize the Steam / Epic / ... window after a game starts |
| `BlockSteamInput=0` | Do not ignore the keys and clicks Steam Input adds to a pad button |
| `ExitCombo=0` | Turn off the exit-game card (Back + Start / `Ctrl+Alt+Q`) |
| `HideCursor=0` | Keep the mouse pointer visible while using the pad or keyboard |
| `TestLog=1` | Startup self-check: a PASS / WARN / FAIL checklist in `log.txt` |
| `Debug=1` | Detailed log, also records every pad button press (leave at 0 normally) |
| `PerfLog=1` | Also turns on the detailed log |
| `Sounds=0` | Turns off interface sounds |

## Files

Everything lives next to the exe:

| File / folder | Purpose |
|---|---|
| `config.ini` | Settings (API key, color mode, sort, tile size, window position, accent colour, and so on) |
| `library.json` | Per-game choices (art and logo picks, name overrides, last played, hidden files, and games SteamGridDB has no art for, which are remembered for 14 days) |
| `background.*` | Your chosen background picture |
| `Cache\covers\` | Downloaded capsule artwork |
| `Cache\logos\` | Downloaded game logos |
| `log.txt` | Small rolling log (start-up settings, launches, artwork matches and failures, errors) |
| `Shortcuts\` | Your shortcuts and game files |
| `GameLauncher.exe.old` | Only after an update or rollback: the previous exe |

## Troubleshooting

- **Wrong art on a game:** open its menu, then **More artwork options**, and choose **Try the next artwork** or **Search by another name**.
- **A tile looks wrong:** press `F5` to rescan. It also asks SteamGridDB again about games that had no art.
- **No artwork at all:** check that your SteamGridDB API key is set in Settings, then see `log.txt` for which search term matched or failed.
- **A launcher shows "Not detected" or lists no games:** you can still click it and choose the folder where its games are installed.
- **A game launches twice, or a menu opens and closes by itself:** Steam Input may be turning pad buttons into keys. Make sure **Block Steam Input double presses** is on in Settings.
- **A launcher window pops up over the game:** make sure **Hide launcher windows** is on in Settings.
- **Intro video doesn't play:** if it can't start within 8 seconds the launcher starts normally; `log.txt` says why.
- **Launcher doesn't return after a game closes:** check `log.txt` for what it tracked, and try increasing `ReturnDelay`.
- **Something doesn't work and you're not sure why:** switch on **Startup self-check** in Settings > Troubleshooting and restart. `log.txt` then lists what passed and what didn't.
- **Start with Windows does nothing:** check Task Manager > Startup apps. If the entry is switched off there, turn Start with Windows off and on again in Settings. If you moved the folder, start the launcher once from its new location so the path is corrected.
- **Scrolling stutters on your PC:** try `SmoothScroll=0` in `config.ini`, and switch on **Detailed log** in Settings > Troubleshooting so `log.txt` has more to show.
- **Update or Rollback shows nothing:** it needs an internet connection and a release that has an asset named `GameLauncher.exe`. See `log.txt` for details.
- **SmartScreen warning:** Windows may warn about an unsigned exe. Click **More info** > **Run anyway** if you trust the source, or build it yourself with `build.bat`.

## Privacy

GameLauncher only connects to the internet to look up artwork on `www.steamgriddb.com` (with your own API key) and to check for or download a release from GitHub when you open Settings or choose Update / Rollback. Everything it saves stays in its own folder.

## Community and support

Questions, bug reports or ideas? Join the Discord:

[![Discord](https://img.shields.io/badge/Discord-Join%20the%20server-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://discord.gg/ufbWKYmd5P)

You can also open an [issue](https://github.com/lethalchronus/GameLauncher/issues) on GitHub. If you attach `log.txt`, check it first, since it can contain file paths.

## Contributing

Ideas and fixes are welcome. For anything bigger than a small fix, please ask first (on Discord or in an issue) so we can make sure it does not break anything that already works. Read [CONTRIBUTING.md](CONTRIBUTING.md) for the details.

## License

GameLauncher is free software released under the [MIT License](LICENSE). You are free to use, copy, modify and share it. The license covers the code only. See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for artwork, trademark and service notices. The software is provided "as is", without warranty.

## Credits

Artwork provided by [SteamGridDB](https://www.steamgriddb.com/) and its contributors. The artwork belongs to its creators and the game publishers, and is not part of this project.

Steam, Epic Games, GOG, Ubisoft, Xbox, EA and other names belong to their owners. This project is an independent hobby project and is not affiliated with or endorsed by any of them.
