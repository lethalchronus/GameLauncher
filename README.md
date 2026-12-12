<div align="center">

https://github.com/user-attachments/assets/5ebc332d-c4d5-41c3-b9ff-0ba73188cbba

# SimpleLauncher

**Your games, laid out like a console. One exe, one folder, nothing to install.**

A small portable launcher for Windows that gathers games from Steam, Epic, Xbox, GOG, Ubisoft and EA into one capsule-art library. It has a Home screen with a big clock and your pinned games, automatic SteamGridDB artwork, full gamepad control, an on-screen keyboard, the ability to pause a game, jump back to the launcher and pick it up again, and optional per-game Lossless Scaling profiles for people who own it.

[![Buy me a coffee](https://img.shields.io/badge/☕_Buy_me_a_coffee-Ko--fi-FF5E5B?style=for-the-badge&logo=ko-fi&logoColor=white&labelColor=29abe0)](https://ko-fi.com/payaso13th)

[![release](https://img.shields.io/github/v/release/lethalchronus/SimpleLauncher?style=flat-square)](https://github.com/lethalchronus/SimpleLauncher/releases)
[![downloads](https://img.shields.io/github/downloads/lethalchronus/SimpleLauncher/total?style=flat-square)](https://github.com/lethalchronus/SimpleLauncher/releases)
[![stars](https://img.shields.io/github/stars/lethalchronus/SimpleLauncher?style=flat-square)](https://github.com/lethalchronus/SimpleLauncher/stargazers)
[![last commit](https://img.shields.io/github/last-commit/lethalchronus/SimpleLauncher?style=flat-square)](https://github.com/lethalchronus/SimpleLauncher/commits/main)
[![license](https://img.shields.io/badge/license-MIT-blue?style=flat-square)](LICENSE)
![platform](https://img.shields.io/badge/platform-Windows-0078D4?style=flat-square&logo=windows&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![gamepad](https://img.shields.io/badge/gamepad-XInput-107C10?style=flat-square&logo=xbox&logoColor=white)
[![Discord](https://img.shields.io/badge/Discord-Join-5865F2?style=flat-square&logo=discord&logoColor=white)](https://discord.gg/ufbWKYmd5P)

[![Download](https://img.shields.io/badge/Download-SimpleLauncher.exe-2ea44f?style=for-the-badge&logo=github&logoColor=white)](https://github.com/lethalchronus/SimpleLauncher/releases)
[![Join our Discord](https://img.shields.io/badge/Discord-Join%20the%20community-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://discord.gg/ufbWKYmd5P)

<img width="1800" height="5673" alt="SimpleLauncher-showcase" src="https://github.com/user-attachments/assets/a22ef77e-c110-459a-8402-a270a803ff58" />

</div>

---

## Contents

[Why SimpleLauncher](#why-simplelauncher) · [Highlights](#highlights) · [Quick start](#quick-start) · [Home](#home) · [Adding games](#adding-games) · [Playing, pausing and switching](#playing-pausing-and-switching) · [Controls](#controls) · [Settings](#settings) · [Xbox Mode](#xbox-mode) · [Lossless Scaling](#lossless-scaling) · [Backup and repair](#backup-and-repair) · [config.ini](#configini-options) · [Files](#files) · [Files outside the folder](#files-outside-the-folder) · [Troubleshooting](#troubleshooting) · [Privacy](#privacy)

## Why SimpleLauncher

I wanted my PC games to feel like a console library, with controller support, without installing another big launcher or having one more thing running in the background. SimpleLauncher is a single `SimpleLauncher.exe`. Everything it saves (settings, library, artwork, shortcuts, log) stays in the folder next to it, so you can move the folder anywhere, or delete it when you are done. The only exceptions are options you turn on yourself (Start with Windows, Xbox Mode, Lossless Scaling), listed under [Files outside the folder](#files-outside-the-folder).

It was **built with AI assistance**. I guided the design, tested it every day and decided what stays. If you find anything sloppy, unsafe or wrong, please open an [issue](https://github.com/lethalchronus/SimpleLauncher/issues) or tell me on [Discord](https://discord.gg/ufbWKYmd5P).

## Highlights

**A library that feels like a console**
- **Home screen:** a big clock and date, your pinned games, and every game you currently have open. Three layouts: Immersive, Spotlight and Marquee.
- **Capsule-art tiles** with smooth, spring-driven scrolling that follows your monitor's refresh rate.
- **Launcher tabs:** All, Steam, Epic, GOG, Ubisoft, Xbox, EA and Others. Only launchers that have games get a tab.
- **Favorites, sorting and search:** A-Z, Recently played or Favorites only, with a star on favorites. It opens on the game you were on last.
- **Dark, Light or System** color mode, three layouts, three text sizes, your own background picture with dimming, and accent colors (including one taken from your wallpaper).
- **Battery icon** on laptops and handhelds. Nothing is drawn on a desktop PC.

**Made for the couch**
- **Full gamepad support** with any XInput controller. Button icons can be drawn as Xbox, PlayStation, Nintendo or plain.
- **Controls guide** drawn by the launcher itself: press `F1` or hold L3 + R3.
- **On-screen keyboard** that opens by itself when you need to type with a pad or touch.
- **Pause and resume:** hold Back to leave a game for the launcher. The game is paused, and you can resume it later from its tile.
- **Several games at once:** switch between running and paused games without closing anything.
- **Lossless Scaling, per game** (optional, for people who own it): its own page for each game, started and closed with the game. See [Lossless Scaling](#lossless-scaling).

**Artwork that mostly takes care of itself**
- Capsule art and title logos from [SteamGridDB](https://www.steamgriddb.com/), matched by smart name search: the full title first, then without edition words, then with trailing words dropped. Steam games are found by their Steam ID.
- Pick another cover or logo from thumbnails, or use the repair tools (next artwork, download again, search by another name, SteamGridDB game ID, reset).

**Light on your system**
- No installer, no dependencies, no background service.
- The launcher windows of Steam, Epic, GOG Galaxy, Ubisoft Connect, the EA app, the Xbox app and Battle.net are minimized after a game starts, so they do not pop up over your game.
- Steam Input's extra key presses can be ignored so one press never counts twice.
- Optional start with Windows, optional daily backup, optional update check.
- While artwork downloads, the launcher holds still so a big library does not stutter.

**Safe by design**
- "Remove from list" removes only the shortcut, never the game, and asks first. Real `.exe` / `.bat` files in `Shortcuts` are only hidden, never deleted.
- **Delete shortcuts** (duplicates, broken, a whole tab, everything) can only remove a `.lnk` / `.url` in `Shortcuts` and the launcher's own saved artwork, saves a safety copy first, and never opens a game for writing.
- A damaged `library.json` is kept as `library.json.bad` instead of being overwritten.
- Updates keep your files and the old exe (`.old`), and you can roll back.
- Closing the launcher from the taskbar opens its own Exit card instead of killing it by accident.

## Quick start

1. Download `SimpleLauncher.exe` from [Releases](https://github.com/lethalchronus/SimpleLauncher/releases) and put it in **its own folder** (a writable one, not `Program Files`).
2. Run it. The first-run setup wizard walks you through look, artwork key, background, sound and intro, behavior, launchers and updates. You can skip it and change everything later in Settings.
3. Add games with the **+** button (`Ctrl+O`), or drop shortcuts into the `Shortcuts` folder.
4. Open **Settings** and paste your free [SteamGridDB](https://www.steamgriddb.com/) API key. If `SteamGridDB-API.txt` sits next to the exe, the key is imported automatically. Without a key your games still show up, just without cover art.
5. Click a tile or press `Enter` / A to play.

**Requirements:** Windows with the .NET Framework 4.x that ships with it. The intro video uses the WPF media player that ships with Windows. Xbox Mode needs Windows 11 24H2 or later, see [Xbox Mode](#xbox-mode).

**Build it yourself:** double-click `build.bat`. It uses the `csc.exe` that ships with Windows, so nothing needs to be installed. Keep `app.manifest` next to `build.bat`, and add an `intro.mp4` there if you want it compiled in as the default intro. If the launcher from the same folder is running, `build.bat` closes it first.

## Home

Home is the first tab and the screen the launcher opens on.

- A large **time and date** sit above your games.
- **Pinned games:** open any game's menu in All and choose **Pin to Home**. Immersive holds 3 pinned games, Spotlight and Marquee hold 4, kept in the order you pinned them. Each layout keeps its own pins, so switching layout never loses one.
- **Running and paused games** always get a card too, even if they are not pinned, with a **Running** (green dot) or **Paused** pill. Pinned games keep their places; when more cards exist than fit, the row glides sideways with the selection and a slim bar shows where you are.
- **Recent games** fill any places that are still free.
- Under the selected card you see its title, a line such as *Played 3 days ago* or *Paused 3 min ago*, and a capsule that says **Launch**, **Resume** or **Switch**.
- When you come back to the launcher from a game, it jumps to Home with that game selected.
- Prefer to start on the last tab you used? Set `OpenOnHome=0`.

### Layouts

Settings > Look > Layout changes how Home looks. The other tabs stay the same.

| Layout | Home |
|---|---|
| **Immersive** | Big clock and date in the middle, four large covers |
| **Spotlight** | Time and date at the top right, the selected game's logo and *Played...* line top left, the covers lower, see-through header |
| **Marquee** | No big clock (a small one sits in the header), the selected game's logo centred above the covers, see-through header |

An older `Layout=Compact` opens as Immersive.

## Adding games

Click **+** (`Ctrl+O`, or A on it with the pad). The **Add games from** menu starts with **All launchers**, then one entry per launcher. Launchers found on your PC come first. Ones that are not detected sit below a divider as "Not detected", but you can still click them if they live somewhere unusual.

| Launcher | Where it looks |
|---|---|
| Steam | Its install and every library folder |
| Epic Games | Epic's own manifests, on any drive |
| Xbox / Game Pass | The `XboxGames` folders on every drive |
| GOG Galaxy | The GOG registry, then the usual GOG folders |
| Ubisoft Connect | The Ubisoft registry |
| EA app | EA's registry entries, then the usual EA folders |

Tick the games you want and a clean shortcut is created for each. Nothing is installed, moved or deleted, and games that already have a shortcut show **Added**.

**Big lists** (more than 10 games) add:
- **Search:** just type. It ignores spaces and punctuation, so "counter strike" finds "Counter-Strike 2".
- **Hide added** (`Tab`, D-pad Left, or click the chip).
- **LT / RT** jump to the previous / next letter.
- `X` ticks or clears only the games shown.

**More ways to add:**
- **A program (`.exe`):** pick the game's `.exe`, type a name, done.
- **A folder of games** (Battle.net, itch, or any folder with one sub-folder per game).
- **A link or game ID:** a `steam://`, Epic, GOG, Ubisoft or Xbox link, or a web address. A plain number is taken as a Steam game ID.

You can also drop files into `Shortcuts` yourself: `.lnk`, `.url`, `.exe`, `.bat`, `.cmd` and `.appref-ms` all become tiles, and the list updates live. A game's launcher is read from its link (`steam://`, Epic, `uplay://`, `shell:AppsFolder` and so on) or from the folder a `.lnk` points into. Anything else is **Others**.

### Game menu

Right-click a tile, or press Start on the pad:

- **Launch** (or **Resume game** / **Switch to game**, **Pause game**, **Close game…** for a game that is already open)
- **Add / Remove from favorites**
- **Pin to Home / Unpin from Home**
- **Change artwork…** and **More artwork options…** (change logo, try the next artwork, download again, search by another name, use a SteamGridDB game ID, reset)
- **Show in folder**
- **Remove from list…**

## Playing, pausing and switching

When you launch a game, a "Launching" card with the game's logo shows for 1.5 seconds (`Esc` or B cancels it). Depending on **After launching a game** the launcher stays open, minimizes and returns when the game closes, or closes itself.

**Leave a game without closing it.** Hold **Back** on the pad, or **Ctrl + Alt + Q** on the keyboard, for 1.5 seconds while a game is running. The game's windows go to the taskbar, the game is paused, and the launcher fades in with that game's tile selected. Press A on the tile to resume.
- The letter in Ctrl + Alt + letter is yours to choose in Settings and in the setup wizard.
- Programs that must keep running in the background (Lossless Scaling and similar) are never frozen. Add your own with `BackgroundApps=` in `config.ini`.
- Pausing is all or nothing. If any part of a game refuses (a game running as administrator, for example), everything already paused is released and the game keeps running.
- **Auto-pause when I leave** is one row in a game's menu: **On**, **Off** or **Ask first**. The switch for all games is in Settings > Play > Pausing games (`PauseOnLeave=0` keeps every game running when you go to the launcher).
- **Online and anti-cheat games** that dislike being frozen are not paused on their own. The first time you leave a game from the built-in list, a card asks **Pause it** or **Keep running** and remembers your answer. The list is not complete, so use the game's row for any other game. Settings > Play > Pausing games > **Games not paused** lists them, with **Reset all**.

**Several games at once.** Launching a second game while one is open asks whether to pause the first, run both, or cancel (`AskBeforePause=0` pauses the first without asking). Choosing a running game's tile brings it forward instead of starting a second copy.

**Close a game.** Use **Close game…** in its menu. It asks first, closes the game like a normal window, and ends only that game's own processes if it does not exit in time. The launcher then returns to the front. A game running as administrator can only be closed if the launcher runs as administrator too.

**Leaving the launcher.** The footer has **Exit**, **Minimize** and **Settings**. Exit opens a card with **Restart PC**, **Shut down PC** and **Exit launcher**; Restart and Shut down ask first, and the answer starts on No. If games are still open the launcher warns you and closes the ones it started. `Ctrl+Q` exits at once. Closing the launcher from the taskbar (thumbnail X, right-click, `Alt+F4`) opens the same Exit card instead of closing it.

If a launcher is ever killed from outside while games are paused, it releases them on its next start.

## Controls

| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Move | Arrows, Home/End, PageUp/PageDown | D-pad / left stick |
| Launch / resume | `Enter` or click | A |
| Back / cancel | `Esc` | B |
| Search | Just type, or `Ctrl+F` | RT, or A on the search box |
| Game menu | Right-click a tile | Start |
| Toggle favorite | Game menu | X |
| Cycle sort | Sort button | Y |
| Previous / next tab | `Ctrl+Tab` / `Ctrl+Shift+Tab` | LB / RB |
| Settings | `Ctrl+,` | Back (Select), tap |
| Jump to Exit / Minimize / Settings | `Tab` | LT |
| Add games | `Ctrl+O` | A on the **+** button |
| Controls guide | `F1` | Hold L3 + R3 |
| Fullscreen toggle | `F11` | n/a |
| Rescan and retry missing art | `F5` | n/a |
| Exit the launcher | `Ctrl+Q` | n/a |
| Leave a running game | Hold `Ctrl+Alt+Q` (letter is configurable) | Hold Back |

The pad is ignored while another window (your game) has focus, and the mouse pointer hides while you use the pad or arrow keys. `Ctrl` + mouse wheel intentionally does nothing, so you never zoom by accident. While artwork downloads, input is paused for a moment, and `Ctrl+Q` still exits. While a card or menu is open, `Alt+Tab` and the Windows keys are ignored on purpose, against accidental presses.

**On-screen keyboard:** D-pad moves, A types, X deletes, Y adds a space, LB / RB move the cursor, Back toggles shift, Start confirms, B cancels. The Paste key inserts the clipboard, handy for the API key.

## Settings

Open it from the footer, with `Ctrl+,`, or with the pad's Back button. It has five tabs, switched by clicking, `Ctrl+Tab`, or LB / RB. `Esc` or B **saves** and closes; **Discard** throws changes away. On small screens (720p, or 150% scaling and up) it scrolls while Exit, Cancel and Save stay visible.

| Tab | What is in it |
|---|---|
| **Look** | Accent color, text size, text shadow, color mode, layout, background picture and darkness, darken behind menus, fade menus, battery percentage, every sound (interface sounds, sound when scaling starts), intro video |
| **Play** | Display mode, after launching a game, exit shortcut and its letter, start with Windows, hide launcher windows, pausing games |
| **Input** | Game controller on/off, button icons, controls guide, fix double button presses (Steam Input) |
| **Library** | SteamGridDB API key, setup wizard, automatic backup and restore, delete shortcuts, artwork cache |
| **More** | Xbox Mode, Lossless Scaling, startup self-check, detailed log, updates and rollback, About with the Disclaimer and a "Buy me a coffee" button |

**Hide launcher windows** minimizes the window of Steam, Epic, GOG Galaxy, Ubisoft Connect, the EA app, the Xbox app or Battle.net for a while after a game from that launcher starts. Only those windows are touched, never the game, and each one at most three times, so you can still open it yourself.

**Fix double button presses** (Block Steam Input double presses) ignores the keyboard keys and mouse clicks that Steam Input sends for a held pad button while Steam is running. Steam itself is not changed.

**Button icons** only change how buttons are *shown*. The launcher always reads the pad as an Xbox (XInput) pad.

### Start with Windows

Off by default. When on, it adds one value to your own `HKCU` Run key: no administrator rights, no scheduled task, nothing system-wide. It also sets Windows' `StartupDelayInMSec` to 0 for your account so the launcher opens as soon as the desktop has loaded. **That applies to your other startup apps too** and takes effect at the next sign-in. Turning the switch off removes the 0 again, but only if it is 0, so a delay you set yourself is never touched. If you move or rename the folder, the stored path is corrected at the next start. **Turn it off before you delete the folder.**

### Updates

- The launcher looks for a new release **once a day** at start-up (switch it off in Settings > More, or `AutoUpdateCheck=0`). A small dot on Settings tells you when one is waiting. With the check off, it only looks when you open Settings.
- **Update** asks first, then downloads `SimpleLauncher.exe` and checks it (https, size, MZ header, and SHA-256 when GitHub provides one). The running exe is renamed to `.old`, never overwritten, and the launcher restarts. You can also choose to not be reminded about a version.
- **Rollback** goes back to the newest release older than the one you run, the same way.
- Your `config.ini`, `library.json`, `Cache\` and `Shortcuts\` are never touched.

## Xbox Mode

On Windows 11 handhelds and PCs with Xbox mode, SimpleLauncher can be added to Windows' **Choose home app** list. Find it in **Settings > More > Xbox Mode**.

- Windows only lists packaged apps, so **Add** registers a small loose package next to the exe (the exe is not copied or moved). That needs one administrator (UAC) prompt, and it is the only time the launcher asks for it.
- Before anything changes, the launcher saves the affected registry values to `Backup\XboxHome-registry.reg`, a normal `.reg` file you can double-click to put things back by hand.
- **Restore** needs no administrator. If SimpleLauncher is your home app, it puts your previous choice back first, then removes the package and the generated files.
- The launcher never sets the home app itself. You pick it in Windows Settings > Gaming > Xbox mode.
- Needs Windows 11 24H2 or later with Xbox mode. On other versions the section says so plainly.

## Lossless Scaling

Optional, for people who own [Lossless Scaling](https://store.steampowered.com/app/993090/Lossless_Scaling/). SimpleLauncher is independent of it and is not endorsed by its makers.

- **Off by default.** Turn it on in **Settings > More > Lossless Scaling**. A short notice opens first (what it changes, independent tool, own risk) with Cancel selected.
- Then open a game's menu and choose **Lossless Scaling** to give that game its own page: **Use for this game**, **Frame generation** (x2, x3, x4 or Adaptive with a Target FPS), **Flow scale**, **FPS counter**, **Performance mode**, scaling type and sharpness, **Scaling delay**, **Capture method** and more. Rows apply at once, and options you do not change follow Lossless Scaling's own Default profile (**Default settings** at the end of the list opens the app).
- The launcher finds Lossless Scaling wherever it is installed, writes the game's profile, starts it quietly with the game, restarts it fresh when you resume a game, and closes it when the game ends. If scaling does not begin, it nudges the game window to the front.
- **Sound when scaling starts** (Settings > Look) plays one short chime when Lossless Scaling's scaling window comes up.
- Covers of games that use it get an **LS** tag. **Games using it** lists them, with **Reset all**.
- It edits Lossless Scaling's `Settings.xml` (see [Files outside the folder](#files-outside-the-folder)). The profiles it adds are listed in `lossless-profiles.txt` and removed when you turn the option off.
- Some online and anti-cheat games do not like Lossless Scaling, pausing or administrator rights. Check the game's rules.

## Backup and repair

- **Automatic backup** (off by default; Settings > Library): once a day at start-up, if your shortcuts changed, `config.ini`, `library.json` and the shortcut files are copied to `Backup\Auto\<date>`. The newest 5 are kept.
- A safety copy is **always** made before a bulk repair or a restore, whatever the switch says.
- **Restore shortcuts** puts your shortcuts back from an earlier copy. Nothing is deleted.
- **Moved games:** if a shortcut's game moved to another drive letter, the launcher offers to repair it, then offers to repair every other shortcut that moved the same way.

### Delete shortcuts

**Settings > Library > Delete shortcuts** tidies a big library. Each action asks first, saves a safety copy (so **Restore shortcuts** can undo it) and happens at once, even if you press Discard.

- **Duplicates:** shortcuts that start the same thing count as one game; all but one are removed, keeping the favorite, then a pinned one, then the one played last.
- **By tab:** removes every shortcut of one launcher tab.
- **Broken shortcuts:** `.lnk` files whose game file is really gone from a drive that is plugged in.
- **Hidden games:** shows the programs you removed from the list earlier.
- **All shortcuts:** asks twice.

Only a `.lnk` / `.url` sitting directly in `Shortcuts` and the launcher's own saved capsules and logos can be deleted. A program (`.exe`, `.bat`, `.cmd`, `.appref-ms`) is only hidden, a running game is left alone, and a game's files are never touched.

## `config.ini` options

Everything in Settings is saved here, next to the exe. These are the ones worth knowing about:

| Key | Meaning |
|---|---|
| `ColorMode=Dark` | `Dark`, `Light` or `System` (follows the Windows app mode) |
| `TileWidth=200` | Tile width in pixels (120-360) |
| `OpenOnHome=1` | Open on Home. `0` opens on the tab you used last |
| `ReturnDelay=2` | Seconds to wait after a game closes before the launcher returns (1-15) |
| `ExitKey=Q` | The letter of Ctrl + Alt + letter (A-Z) |
| `ExitCombo=1` | `0` turns off the hold-to-leave-a-game shortcut |
| `PauseOnLeave=1` | `0` leaves the game running instead of pausing it when you go to the launcher (replaces `GoToLauncherSuspends=` and `PauseGameOnCard=`) |
| `AskBeforePause=1` | `0` pauses the open game without asking when you start another |
| `UseLosslessScaling=0` | `1` turns on the Lossless Scaling feature |
| `ScalerChime=1` | Sound when scaling starts (on for new folders) |
| `Layout=Immersive` | `Immersive`, `Spotlight` or `Marquee` |
| `TextSize=Medium` | `Small`, `Medium` (shown as Normal in Settings) or `Large` |
| `TextShadow=1` | `0` turns the soft text shadow off |
| `BatteryPercent=0` | `1` shows the battery percentage |
| `PauseNavOnFetch=1` | `0` lets you move around while artwork downloads |
| `BackgroundApps=` | Extra programs, separated by commas, that must keep running and are never paused |
| `StartWithWindows=0` | Open the launcher when you sign in |
| `AutoUpdateCheck=1` | Daily check for a new release |
| `AutoBackup=0` | Daily backup of shortcuts at start-up |
| `FadeMenus=1` / `DimDialogs=1` | Soft fades, and darkening behind open menus |
| `Glyphs=Xbox` | `Minimal`, `Xbox`, `PlayStation` or `Nintendo` |
| `HideLaunchers=1` | Minimize Steam / Epic / ... windows after a game starts |
| `BlockSteamInput=1` | Ignore the keys and clicks Steam Input adds to a pad button |
| `HideCursor=1` | `0` keeps the mouse pointer visible while using the pad or keyboard |
| `SmoothScroll=1` | `0` makes the frame loop sleep one refresh instead of waiting for the monitor |
| `Sounds=1` | `0` turns off interface sounds |
| `TestLog=1` | Startup self-check: a PASS / WARN / FAIL checklist in `log.txt` |
| `Debug=1` | Detailed log, also records every pad button press (leave at 0 normally) |
| `PerfLog=1` | Frame-timing lines in `log.txt` |

## Files

Everything lives next to the exe:

| File / folder | Purpose |
|---|---|
| `config.ini` | Settings (API key, color mode, sort, tile size, window position, accent color, and so on) |
| `library.json` | Per-game choices: art and logo picks, name overrides, last played, favorites, pins, hidden files, and games SteamGridDB has no art for (remembered for 14 days) |
| `background.*` | Your chosen background picture |
| `Cache\covers\`, `Cache\logos\` | Downloaded capsule artwork and game logos |
| `Shortcuts\` | Your shortcuts and game files |
| `Backup\` | Automatic and safety copies, and the Xbox Mode registry backup |
| `lossless-profiles.txt` | Only while Lossless Scaling is on: the profiles the launcher added to Lossless Scaling's file |
| `log.txt` | Small rolling log: start-up settings, launches, artwork matches, errors |
| `suspended.txt` | Only while games are paused: lets the next start release them if the launcher was killed |
| `SimpleLauncher.exe.old` | Only after an update or rollback: the previous exe |

### Files outside the folder

Only while you have the option on. Everything else stays in the launcher folder. The same list is on the Disclaimer page (Settings > More > About).

| Option | What goes outside the folder |
|---|---|
| Start with Windows | One startup entry (`HKCU\...\Run`, value `SimpleLauncher`) and Windows' startup delay (`StartupDelayInMSec = 0`). Turning it off removes both. |
| Xbox Mode | A package registered with Windows, Developer Mode on for one step and put back (administrator permission), and a spare copy of `Backup\XboxHome-registry.reg` in `%LOCALAPPDATA%\SimpleLauncher`. Turn off puts everything back. |
| Lossless Scaling | One profile per game in `%LOCALAPPDATA%\Lossless Scaling\Settings.xml`, plus two safety copies beside it. Removed when you turn the option off. |
| Restart as administrator | Nothing is written. Games started while it runs may run as administrator too. |

To remove SimpleLauncher completely, turn those options off first, then delete the folder.

## Troubleshooting

- **Wrong art on a game:** open its menu, choose **More artwork options…**, then **Try the next artwork** or **Search by another name**.
- **A tile looks wrong, or art is missing:** press `F5`. It rescans and asks SteamGridDB again about games that had no art.
- **No artwork at all:** check that your API key is set in Settings > Library, then see `log.txt` for which search term matched or failed.
- **A launcher shows "Not detected" or lists no games:** click it anyway and choose the folder where its games live.
- **A game launches twice, or a menu opens and closes by itself:** Steam Input may be turning pad buttons into keys. Turn on **Fix double button presses** in Settings > Input.
- **A launcher window pops up over the game:** turn on **Hide launcher windows**.
- **A game would not pause:** games running as administrator cannot be paused unless the launcher runs as administrator too.
- **Launcher does not return after a game closes:** check `log.txt` for what it tracked, and try a larger `ReturnDelay`.
- **The controller stops responding:** the log says why. Switch on **Detailed log** in Settings > More and try again.
- **Intro video does not play:** if it cannot start within 8 seconds the launcher starts normally. `log.txt` says why.
- **Start with Windows does nothing:** check Task Manager > Startup apps. If the entry is off there, turn the switch off and on again in Settings > Play.
- **The launcher will not respond for a moment:** while artwork downloads, input is paused on purpose. It ends when the downloads end (`PauseNavOnFetch=0` turns it off).
- **Lossless Scaling does not scale a game:** check that the game's page says **Use for this game**, then switch on **Detailed log** in Settings > More and look for the `[switch]` lines in `log.txt`.
- **Scrolling stutters:** try `SmoothScroll=0` and switch on **Detailed log**.
- **Update or Rollback shows nothing:** it needs an internet connection and a release with an asset named `SimpleLauncher.exe`. See `log.txt`.
- **Not sure what is wrong:** switch on **Startup self-check** in Settings > More and restart. `log.txt` then lists what passed and what did not.
- **SmartScreen warning:** Windows may warn about an unsigned exe. Click **More info** > **Run anyway** if you trust the source, or build it yourself with `build.bat`.

## Privacy

SimpleLauncher connects to the internet only to look up artwork on `www.steamgriddb.com` (with your own API key) and to check for, or download, a release from GitHub (a daily check by default, plus when you open Settings or choose Update / Rollback). Nothing runs in the background otherwise. Everything it saves stays in its own folder, except for the optional files listed under [Files outside the folder](#files-outside-the-folder).

## Community and support

Questions, bug reports or ideas? Join the Discord:

[![Discord](https://img.shields.io/badge/Discord-Join%20the%20server-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://discord.gg/ufbWKYmd5P)

You can also open an [issue](https://github.com/lethalchronus/SimpleLauncher/issues). If you attach `log.txt`, check it first, since it can contain file paths.

## Contributing

Ideas and fixes are welcome. For anything bigger than a small fix, please ask first (on Discord or in an issue) so we can make sure it does not break anything that already works. Read [CONTRIBUTING.md](CONTRIBUTING.md) for the details.

## License

SimpleLauncher is free software released under the [MIT License](LICENSE). You are free to use, copy, modify and share it. The license covers the code only. See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for artwork, trademark and service notices. The software is provided "as is", without warranty.

## Credits

Artwork provided by [SteamGridDB](https://www.steamgriddb.com/) and its contributors. The artwork belongs to its creators and the game publishers, and is not part of this project.

The optional per-game scaling feature works with [Lossless Scaling](https://store.steampowered.com/app/993090/Lossless_Scaling/), a separate program by its own author. It is not included with SimpleLauncher, and you need your own copy to use it.

Steam, Epic Games, GOG, Ubisoft, Xbox, EA, Lossless Scaling and other names belong to their owners. This project is an independent hobby project and is not affiliated with or endorsed by any of them.
