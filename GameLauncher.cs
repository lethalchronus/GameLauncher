// GameLauncher - portable shortcut launcher with SteamGridDB capsule art.
// Everything it reads or writes lives next to the exe (config.ini, library.json, Cache\, Shortcuts\, log.txt).
// Compile with build.bat (csc.exe from .NET Framework 4.x). Source is C# 5 compatible on purpose.
//
// ======================================================================================================================
//  >>> AI / ASSISTANT: READ THIS FIRST <<<
//  This file carries its own version number and its own working rules, so you do not need to be told them.
//
//  VERSION 2.42.0 (Stable)              <- the single source of truth is AppInfo.Version / AppInfo.Channel below
//
//  BEFORE YOU EDIT
//   1. Tell the user which VERSION you are working from. If the user mentions a different or newer version number than the
//      one above, STOP and ask for the newest file: a file cannot know whether a newer copy exists somewhere else.
//   2. Keep this header. Update it, never delete it. The label in brackets (AppInfo.Channel, now "Stable") is the user's call:
//      do not change it unless the user asks.
//
//  WHEN YOU CHANGE ANYTHING
//   3. Bump AppInfo.Version + the two assembly version lines, update the VERSION line above, and add a line to
//      the CHANGELOG below (newest first). Patch = fixes / docs, minor = new features, major = big redesign.
//   4. Keep it C# 5 (no ?., no $"", no nameof, no expression-bodied members, no out var): build.bat uses the .NET 4 csc.exe.
//      Compile-check before handing it over, and say plainly what you could not test.
//   5. Everything UI-sized goes through Theme.Scale (the real window DPI), never DeviceDpi directly.
//   6. Keep the version in step in: this header, AppInfo, the assembly attributes, and README.txt (first line).
//      It also shows in log.txt (first line of every start), the Settings title bar, the main window title and the exe's properties.
//   7. Hand back the COMPLETE GameLauncher.cs (and README.txt / build.bat if they changed), never fragments, and end your reply
//      by stating the new version number.
// ======================================================================================================================
//
//  CHANGELOG (newest first; version numbers only, no dates)
//   2.42.0 Update check on by default, setup wizard switch, bigger battery (minor; no new config key; NOT compiled or run where it was written: please build and try it).
//          (1) "Check automatically" (AutoUpdateCheck) is now ON when config.ini has no AutoUpdateCheck= line, i.e. for a new install and for a config.ini written before v2.41.0.
//          A config.ini that already says AutoUpdateCheck=0 or =1 is respected as it is. Settings > UPDATES shows the switch as saved.
//          (2) The same switch is now on setup wizard page 6 ("Games, launchers and updates"; page 5 had no room left). The Ready line of page 7 shows it, Finish saves it,
//          and when the wizard is run again from Settings and the switch goes from off to on, the check runs at once (still at most once a day).
//          (3) The header battery is bigger (34 x 17 px at 100 % instead of 24 x 12), has a clearer outline and a larger bolt. While the charger is connected the fill is
//          the accent colour and the bolt is drawn in black or white, whichever reads better on it, with a thin outline so it stays visible at any level.
//          The room reserved for it in the header grew to match; a PC without a battery is still drawn exactly as before.
//   2.41.1 Automatic update check reuses a fresh answer (patch; no new config key; NOT compiled or run where it was written: please build and try it). Found in a log: opening Settings and then switching
//          "Check automatically" on asked GitHub twice within a minute (Settings had just read the release list). The automatic check now uses that answer when it is less than 10 minutes old (the same cache
//          Settings uses) instead of a second request; otherwise it behaves exactly as in 2.41.0.
//   2.41.0 Optional automatic update check (minor; three new config keys: AutoUpdateCheck=, LastUpdateCheck=, UpdateSeen=; NOT compiled or run where it was written: please build and try it).
//          Before, a new release was only noticed when Settings was opened, so someone who set the launcher up once never heard about updates. Now Settings > UPDATES has a switch "Check automatically"
//          (OFF by default, so nothing changes for anyone who does not turn it on, and the README promise that only cover art uses the network is kept for them). When it is on, the launcher asks GitHub
//          for the release list ONCE A DAY, in a low-priority background thread, after the intro fade has finished and never in a way that can delay start-up or a launch. If a newer release exists a small amber dot
//          appears on the footer Settings button; nothing pops up and nothing is downloaded. Opening Settings then works as before (the card "Update to vX?" and the Update button). The dot respects
//          "Don't remind me about this version", and it goes away by itself once that version is installed or the switch is turned off. A failed check (no connection) is silent, is not counted as done and is
//          tried again at the next start. LastUpdateCheck (UTC ticks) and UpdateSeen (newest tag found) are saved like SkipUpdateVersion: they are not a look / behaviour change and do not redraw the launcher.
//          Turning the switch on checks at once (when Settings is saved). Update, rollback, checksum and download code are not touched.
//   2.40.1 Clearer toggles, safer launcher-window minimizing (patch; no new config key; NOT compiled or run where it was written: please build and try it).
//          (1) TOGGLES (ToggleControl, drawing only). The focus ring of a switch that is ON was drawn in the accent colour on an accent-coloured track, so it could not be seen, and half of its width was cut off by the
//          control edge. Now the focused switch is drawn slightly inset so the whole ring fits, the ring is the text colour on an ON switch (accent on an OFF one) and a little thicker, an OFF switch has a raised grey
//          track (Theme.Surface2) with a clearer outline instead of a track that was almost the card colour, and the knob keeps the same size and place whether focused or not. Behaviour, keys, pad and mouse are unchanged.
//          (2) HIDE LAUNCHER WINDOWS (Native.MinimizeWindowsOf). It minimized with ShowWindow, which waits for the other program to answer; a launcher that is busy or hung while it starts (Steam, Epic) could freeze this
//          launcher's window for as long. It now uses ShowWindowAsync (the request is only posted). If Windows refuses it (the launcher window runs as administrator and this one does not) the window is skipped for good and
//          the Detailed log says so, instead of logging "minimized" three times for a window that never moved. Which programs are watched, the timing and the limits are unchanged.
//   2.40.0 Big libraries in the game lists (minor; look and mouse only, no new config key; NOT compiled or run where it was written: please build and try it). The list that opens after you pick a launcher (SteamPickForm) gets an A-Z rail on its right edge when it needs scrolling: click or drag a letter to jump there, the current letter is lit. The footer hints of that list and of the cover picker (ArtPickerForm) now use the same controller / key pictures as the other cards (Glyphs.DrawHint), following the chosen glyph set; if a line is too wide it falls back to a shorter one.
//   2.39.0 Add games card tidy-up (minor; look and menu order only, no new config key; NOT compiled or run where it was written: please build and try it). "A program (.exe)" moved down to just above "More ways to add". Each launcher row now has its own small rounded letter tile (S, E, X, G, U, EA) in a soft tint instead of the same gamepad icon; these are plain letters, not the real logos. Not-detected launchers have a faded tile. Hints: "Everything new" is now "Scan all", "Manual" is now "Pick a file". "All launchers" is selected when the card opens.
//   2.38.0 "A program (.exe)" first in Add games (minor; menu order only, no new config key; NOT compiled or run where it was written: please build and try it). In the + menu "Add games from", "A program (.exe)..." is now the first entry (tagged "Manual" on the right), with its own divider underneath, above "All launchers". It moved out of "More ways to add", which keeps "A folder of games" and "A link or game ID".
//   2.37.1 Build warnings (patch; no behaviour change). Two methods of the new update card were called Move and Activate, which hid Control.Move and Form.Activate (CS0108); they are now MoveSel and ActivateSel.
//   2.37.0 Exit-game fix, update card, Launching card fades with the launcher (minor; one new config key: SkipUpdateVersion=; NOT compiled or run where it was written: please build and try it).
//          (1) EXIT THE GAME. Yes, exit used to ask only the tracked processes to close (CloseMainWindow, i.e. just the "main window") and, after 5 s, ended only those. A game that ignored the request,
//          a game process that had not been tracked, and above all a game's own launcher / helper (not tracked, or started again by the game while it closed) stayed running, and the launcher
//          kept waiting for it and never came back by itself. Now: every tracked process AND everything it started is asked to close (WM_CLOSE to every visible window of those processes,
//          ProcTree), what is still running after 5 s is ended, for 4 more seconds a program the closing game starts again (same program name, or started by it) is ended too, and the launcher
//          forgets processes that are gone at once (so the return takes the usual ReturnDelay). Steam, Epic, GOG, Ubisoft, EA, Battle.net, Windows helpers and setup programs are never ended as a side
//          effect, and a window that appears after you said Yes is no longer taken for the game. A game running as administrator can still only be closed by an administrator launcher (the toast says so).
//          Reviewed and left as they were: the Done for now? card (restart / shut down / exit), the confirm box and the Launching card logic.
//          (2) UPDATE CARD. When Settings opens and the check finds a newer release, a card asks "Update to vX?" with Not Now and Update and a box "Don't remind me about this version". It starts on Not Now
//          (a stray Enter / A cannot start an update), Update goes straight to the download (no second Yes / No), Esc / B = Not Now. The box is remembered per version (SkipUpdateVersion= in config.ini, saved at once,
//          even if Settings is discarded); a newer version brings the card back. Settings > UPDATES still shows New Update either way. If Settings is busy with another window the card waits until it is active again.
//          It is a RevealForm like the other cards, so Fade menus fades it in and out as usual. (3) LAUNCHING CARD. The card and its dim layer used to start fading before the game was started, while the launcher
//          faded later. With After launching = Minimize or Close they now all start to fade at the same moment (same length, same curve). Keep open and a failed launch behave as before.
//   2.36.0 One look for every window (minor; no new config key; NOT compiled or run where it was written: please build and try it). Six dialogs still used a Windows title bar (with title text such as "Add games"
//          and a close button) while the menus and cards have none: the message / confirm box (ConfirmForm), the rename / ID box (PromptForm), the on-screen keyboard, Settings, the setup wizard and the artwork / logo
//          picker. They are now borderless cards like the menus: rounded corners and a thin outline (RevealForm.CardChrome), no title text and no title-bar X (every one still closes with Esc / B or its own
//          buttons). Content keeps its layout. Settings gets a little more air at the top and its scrolling area stays 1 px inside the outline. Windows' own file / folder pickers and error boxes are not touched.
//   2.35.0 New toast and a cleaner Launching card (minor; no new config key; drawing only; NOT compiled or run where it was written: please build and try it).
//          (1) Toast (the short message pill above the footer: Welcome back, Launch cancelled, Added ...): a soft shadow, a rounder and slightly taller pill, and a small tinted round icon at the left
//          (check = done, info = just so you know, warning = it did not work; TileGrid.ToastKind picks it from the text). The download line keeps its accent dot. (2) Launching card: the grey box around the
//          logo, the header with its dot and the divider are gone. The logo now sits straight on the card, large, with a very soft light from the top; underneath, a spinner turns next to "Launching" for as
//          long as the card is up. Without a logo the game name is shown large in the same place, with "Fetching logo..." / "No logo found" ... in small text under it. The card is smaller (560 px at 100 %)
//          and the same size for every game. A dark logo still gets its thin white outline. Truly see-through windows are not used (they do not mix with the fade), so the card keeps a solid, softly lit surface.
//   2.34.0 Simpler, friendlier menus and wording (minor; no new config key; text and menu structure only, no behaviour, scrolling, input or drawing code touched; NOT compiled or run where it was written: please build and try it).
//          (1) Game menu (right-click / Start): eleven entries became six: Launch, Add / Remove favorites, Change artwork..., More artwork options..., Show in folder, Remove / Delete from list.
//          The repair tools moved, unchanged, to a second page (ShowArtworkMenu, opened from More artwork options..., same pattern as More ways to add): Change logo, Try the next artwork, Download artwork again,
//          Search by another name, Use a SteamGridDB game ID, Reset artwork. (2) Exit card: the buttons now say what they act on (Restart PC, Shut down PC, Exit launcher; before, Restart / Shut down could read as
//          restarting the launcher), the heading is "Done for now?", the extra explanation line is shorter and the confirm page reads Cancel / Restart now / Shut down now. (3) Add games menu: launchers found on
//          this PC come first; the ones that were not detected sit below their own divider, greyed as before. "Every new game" reads "Everything new". (4) Settings: section THEME is APPEARANCE, DEBUG is
//          TROUBLESHOOTING, and every hint line is shorter and plainer (the same lines on the setup wizard follow). (5) The artwork / logo picker no longer shows a window title (like every other window since 2.28.1).
//   2.33.1 No text on tiles that are still loading (patch; no new config key; NOT compiled or run where it was written: please build and try it). In 2.33.0 the quiet placeholder with its two title lines was used only while the list moved fast;
//          a tile whose art was downloaded but not decoded yet (or still being fetched) showed the game name again as soon as the list slowed down. Now EVERY tile that is waiting for its cover (Pending / Fetching / Ready but not decoded)
//          shows the text-free placeholder, at any speed and at rest. The name is only written on a tile that really has no art (not found, error, no key), and on the selected / hovered tile. A favourite keeps its star on the placeholder.
//   2.33.0 Calmer placeholder tiles while covers load (minor; no new config key; NOT compiled or run where it was written: please build and try it). A tile without a cover used to be a flat grey card
//          (and, once the list slowed down, the same card with the name on it). Now every such tile is one pre-rendered surface: a soft light from above, a thin highlight along the top edge, a gentle shade towards the bottom
//          and, while the list is moving fast, two quiet rounded lines where the title will be (the usual "loading" skeleton). When the list slows down the name replaces the lines on the very same surface, so nothing jumps.
//          It is baked once (and again only when the tile size or colours change), then copied like a cover, so scrolling costs the same as before; the live placeholder is now cheaper (a copy instead of a gradient fill).
//   2.32.0 Battery icon in the header (minor; no new config key; NOT compiled or run where it was written: please build and try it). A small battery sits at the top right, just left of the clock, drawn in the same
//          thin rounded style as the rest of the header: the fill follows the charge level, turns amber at 20 % or less and red at 10 % or less, and uses the accent colour with a small bolt while the charger is plugged in.
//          It is only shown on a PC that has a battery (laptop, handheld); on a desktop PC nothing is drawn and the header is exactly as before. It is read every 15 s from Windows (SystemInformation.PowerStatus), repainting only the header and only when the level or the charger changed.
//   2.31.0 Settings: ABOUT is reachable with the keyboard and the pad, and a "Buy me a coffee" button (minor; no new config key; NOT compiled or run where it was written: please build and try it).
//          (1) Down / Up (keyboard Tab, pad D-pad) only move between controls, and the ABOUT row had none, so the end of Settings (Updates, Rollback, ABOUT) stayed out of view unless the mouse wheel was used. The ABOUT row now holds a
//          "Buy me a coffee" button; focusing it scrolls Settings to the very bottom, so the whole ABOUT section is shown. (2) The button opens the Ko-fi page in the default browser (AppInfo.SupportUrl); the address is not written anywhere on screen.
//   2.30.0 Scrolling and navigation rebuilt from scratch (minor; no new config key; NOT compiled or run where it was written: please build and try it). The whole old mechanism is gone (vsync pacing divider, frame-time snapping, slow-mode switch, timer fallback, frame profiler). One frame loop now runs only while something moves: it steps a critically damped spring by the real time since the last frame, paints, and waits for the monitor refresh (SmoothScroll=0 sleeps for one refresh instead of waiting for it). Covers are looked up only when a new row comes into view, and the selection fade touches only the two tiles that change instead of the whole library every frame. Kept as they were: tile cache, own frame buffer, art decoder, layouts, keyboard / pad / mouse behaviour and click rules. PerfLog no longer writes frame timings.
//   2.29.0 Smooth fade after the intro video, Update / Rollback in Settings, the name is GameLauncher (minor; no new config key; NOT compiled or run where it was written: please build and try it).
//          (1) THE STUTTER AFTER THE INTRO. Cause: the black cover started to fade in the very same message that still had work left to do (focus, bring to front,
//          a disk write check, log lines), while the launcher under it was still being painted and its cover art was still arriving. The fade is driven by a
//          WM_TIMER, the lowest-priority message there is, so every bit of that work held a tick back and showed up as one big hitch at the start of the fade.
//          (A manual Minimize has none of this: the window is at rest and nothing else is going on.) Now the cover stays fully black until (a) the launcher is
//          revealed and painted under it, (b) the start-up work is finished, and (c) the UI thread has answered its timer on time for 250 ms in a row. That is at
//          least 300 ms and at most 1.5 s of extra black (FadeCover.SettleMinMs / SettleQuietMs / SettleMaxMs); log.txt says how long it really waited. While the
//          cover is up, cover-art repaints are held back and the "Add games now" menu waits; both run once the cover is gone. With Fade menus on and no intro, the
//          window's own fade is also started after the rest of the start-up work. If the fade is still not smooth on your PC, raise SettleMinMs.
//          (2) New Settings > UPDATES. Opening Settings reads the GitHub releases of the project once (cached 10 minutes). A newer release shows "New Update" and an
//          Update button; Yes / No asks first, then GameLauncher.exe is downloaded (checked: https, size, MZ header, SHA-256 when GitHub gives one), swapped in
//          (the running exe is renamed to .old, never overwritten) and the launcher restarts. Rollback goes back to the newest release older than this build,
//          the same way. Your config.ini, library.json, Cache and Shortcuts are never touched. Needs a release tag like v2.30.0 with an asset GameLauncher.exe.
//          (3) The name is GameLauncher everywhere (window texts, message box titles, log, exe properties, README), not "Game Launcher".
//   2.28.4 Smoother window fades on slow / low-power PCs (patch; no new config key; NOT compiled or run where it was written: please build and try it).
//          Cause: the launcher window sat at Opacity 1 (a normal window) and every fade (Minimize, launch, coming back) first switched it to a layered
//          window and, at the end, back again. Each switch makes Windows repaint the whole window, and the grid is drawn in software, so on a low-TDP PC
//          that repaint (0.1 - 0.2 s) landed in the middle of the fade as a stutter. Now: (1) with Fade menus on the launcher window rests at 99 %
//          (RestOpacity; not visible) so it stays layered and a fade never switches mode; with the switch off it rests at 100 % as before (it is applied
//          when Settings is saved). (2) When the window is brought back from the taskbar it is painted while still fully transparent (Native.PaintNow),
//          and only then does the fade-in clock start, like the menus do.
//   2.28.3 Clicks never go through, Minimize fade (patch; no new config key; NOT compiled or run where it was written: please build and try it).
//          (1) THE BUG: a click on a footer button (Exit / Minimize / Settings) or on a card opened from it launched the game behind it. The grid acted on the
//          mouse PRESS for the footer buttons and opened the card / Settings inside that press, so the grid never saw the release and stayed "pressed";
//          the next release that reached it (the click on the card, over the tiles) then counted as a click on the tile under the card. Also, the tile click
//          never checked for the footer buttons, the hint bar, the download / message pill or the scroll bar drawn over the tiles. Now: (a) the footer buttons
//          act on RELEASE, on the same button that was pressed (TileGrid.OnMouseUp), (b) a tile only launches (or opens its menu) when the press AND the release were
//          on the same tile and neither was on a button / pill / hint bar / scroll bar (TileGrid.OverChrome, pressOk / pressIdx), (c) the banner needs its own press too,
//          (d) InputShield: for 0.35 s after any menu, card or dialog closes, the grid ignores Enter / Space and mouse presses, and the pad ignores A / X / Y /
//          Start / Back / LT / RT (a double click or a held key can no longer fall through to the list behind), (e) ClickBlocker swallows mouse presses (and their
//          releases) on the launcher window while the Launching card is up (it is click-through by design), while the window fades out for Minimize and during (d).
//          (2) The Exit card has no Minimize any more (the footer already has it beside Exit): Restart, Shut down, Exit; it starts on Exit. The card and the
//          "exit the game?" card now act on RELEASE, so the whole click stays inside the card (nothing leaks to the game or list behind).
//          (3) Minimize fades (Fade menus): the footer button, the title-bar button and a click on the taskbar icon of the active launcher all fade it out (0.22 s)
//          before minimizing, and bringing it back from the taskbar (or Alt+Tab) fades it in (0.38 s). With Fade menus off nothing fades, as before.
//   2.28.2 Exit card and a Minimize button (patch-sized; no new config key; NOT compiled or run where it was written: please build and try it). Nothing else was changed.
//          (1) The footer Exit button opens a card: Minimize, Restart, Shut down, Exit (PowerCardForm). Restart and Shut down ask Yes / No first (No is selected; Esc / B goes back);
//          shutdown.exe does the work, without /f, so programs can still ask to save. Ctrl+Q and Exit launcher in Settings still exit at once. (2) A new footer button, Minimize,
//          sits right of Exit (order: Exit, Minimize, Settings; FooterIndex 0 / 1 / 2). It fades out and minimizes like the launcher does when a game starts (the fade needs Fade menus).
//   2.28.1 Cleaner header and windows (patch; no setting, key or behaviour changed). NOT compiled or run where it was written. (1) The round gamepad logo at the left of the
//          header bar is gone; the game count now starts at the bar's left margin and the tabs moved back to where they were. (2) The window title text is gone from
//          the main window, Settings and the setup wizard (their title bars are empty); nothing in the program looked windows up by title. (3) The version now shows
//          at the bottom of Settings (new ABOUT section: "GameLauncher v2.28.1 (Stable)"); it is still in log.txt and the exe's Properties > Details.
//   2.28.0 New look, inspired by Facebook, and a Dark / Light / System colour mode (minor; one new setting: ColorMode= in config.ini, Settings > THEME > Color mode).
//          NOT compiled or run where it was written (no Windows / csc there): please build and look at both modes.
//          (1) Palette: the dark theme is now Facebook-style neutral greys (page #18191A, cards #242526, raised #3A3B3C, text #E4E6EB) and there is a matching light
//          theme (page #F0F2F5, cards white, raised #E4E6EB, text #050505). The default accent for a new config.ini is Facebook blue (1877F2, also a new first colour
//          swatch after the wallpaper one); an existing config.ini keeps its accent. The accent tint of the background (no picture) is much softer, so it reads as
//          a calm grey page with a hint of colour. (2) Header: a solid bar (Theme.Surface, thin line at the bottom, 64 px instead of 76) with a round accent "logo" at
//          the left, circular icon buttons (Sort, Refresh, Add, Settings), a pill-shaped search box and Facebook-style tabs: the active tab is accent coloured with
//          a thick underline on the bar's bottom edge, a hovered tab gets a soft rounded block. Pad / keyboard focus outlines are unchanged. (3) Footer (Exit /
//          Settings), hint bar and download / message pill use the new raised colours; the footer buttons are rounded rectangles. (4) Color mode: Dark (default),
//          Light, or System (follows the Windows app mode, read once at start and when Settings is saved). Applies when you save Settings; the title bar follows.
//          Theme.Wash(alpha) replaces the hard-coded white-alpha lines / hover washes (they turn black-alpha in Light), Theme.OnAccent picks black or white text
//          for anything drawn on the accent colour, Theme.OnDark is the fixed light text used on top of cover art (the selected tile's title), and
//          Theme.Bad / Theme.Warn are the red / amber status colours for both modes. In Light the accent is darkened a little when it is very bright.
//          Not changed: layout, scrolling, artwork, input, the setup wizard (it opens in the mode you have set), tile and menu geometry.
//   2.27.3 Covers while scrolling are back to how they behaved in 2.27.1 (patch). Points (2) and (3) of 2.27.2 are taken back: the cover decoder does NOT
//          wait for speed any more, and the blank-tile test is the old one again (step per frame > 0.2 rows). They traded visible covers for frame rate.
//          Point (1) of 2.27.2 (the grid's own frame buffer, FrameSurface) stays. Still NOT compiled or run where it was written.
//   2.27.2 Frame rate while scrolling (patch: no new setting, nothing is removed, every animation is kept). Written from the 2.27.1 log (18 fps while scrolling a
//          480-game list on a 120 Hz screen: paint 38 ms, of which the tiles 25 ms for ~14 plain 1:1 copies, i.e. ~1.9 ms per tile where ~0.3 ms is expected).
//          NOT compiled or run where it was written (no Windows / csc there): please build, then compare Settings > Debug > Detailed log "Perf scroll / Perf paint"
//          with the 2.27.1 numbers. (1) The grid drew straight onto WinForms' own back buffer, whose pixel format is not the one GDI+ blends fastest, so
//          every DrawImage of a cached tile (5 calls each) went through a slower conversion path. The grid now draws the whole frame into its own 32 bpp
//          premultiplied bitmap that lives in a GDI DIB section (FrameSurface) and copies the finished frame to the window with one BitBlt. The grid no
//          longer asks WinForms for a second buffer (OptimizedDoubleBuffer is only kept when the surface cannot be created, e.g. out of GDI handles; then
//          the old path is used for that frame). Side effect: text drawn live on the grid (hint bar, Exit / Settings, status) is anti-aliased in grey
//          instead of ClearType, because GDI+ does not do ClearType on a bitmap with an alpha channel. (2) The cover decoder only waited when the list was
//          more than 1.5 rows away from its target; a held direction keeps it about 0.6 rows away, so it never waited and decoded covers (a GDI+ job with
//          the process-wide GDI+ lock) the whole time, stalling the paint. It now also waits while the list moves faster than 3 rows per second (it
//          still lets one job through every 1.5 s, and carries on as soon as the list slows down). (3) The "fast scroll" test (blank tile instead of a
//          live placeholder) compared the step per FRAME with 0.2 rows, so on a faster frame rate it stopped triggering at the same speed; it now also
//          triggers by speed (3 rows per second). The Perf setup line now says which frame buffer is in use.
//   2.27.1 Smoother navigation and a bug hunt (patch: no new setting, nothing looks different at rest, every animation is kept). Found by reading the scroll,
//          paint, decode and input code; NOT measured on a real screen (no Windows / compiler where it was written), so please check with Settings > Debug >
//          Detailed log ("Perf scroll" / "Perf pace" lines) and compare with 2.27.0.
//          Motion: (1) The frame time was measured in WHOLE milliseconds, so on a 120 Hz screen every step was 8 or 9 ms: a 12 % wobble in the speed of each
//          frame, visible as a faint shimmer in an otherwise steady glide. It is now measured with the high-resolution counter and, while the frames are paced
//          by the monitor's refresh, snapped to the exact refresh period (or a whole multiple of it) when within 30 % of it (TileGrid.SnapFrameTime), so each
//          frame moves the list by an equal step; a real stall is not snapped. The pacing code uses the exact refresh period too (it used the rounded one:
//          7 ms at 144 Hz instead of 6.94). (2) The first frame of a move now advances by one refresh instead of by the ~0 ms since the key press, so the list
//          starts moving one frame sooner. (3) The pad is polled every 16 ms instead of 33 ms (up to two frames less delay between a press and the move; the
//          held-direction repeat is still 110 ms, now 112 instead of 132 because it can only fire on a poll). (4) The end-of-list thud, Select and Back sounds
//          are played from the thread pool; they ran PlaySound on the UI thread, which can stall the caller (the thud happens while a key is held).
//          (5) The Exit / Settings button widths were measured four times in every frame; now once per scale / text size.
//          Artwork: (6) Two more rows are prepared on the side the list is travelling towards (4 instead of 2), so covers are normally decoded before they scroll
//          in and fewer tiles show the blank placeholder. Memory / glitches: (7) A game that left the list (tab, search or sort change) kept its cover and tile in
//          memory unless the library had more than 400 games; a long session could slowly collect every cover it had shown. They are freed now. (8) A cover that
//          finished decoding after the list or the view had changed was still attached to its game, outside the window EnsureImages manages, so it was never freed;
//          it is now thrown away and asked for again only if it is still wanted. (9) The banner scrolled by a fractional offset while the tiles move by whole
//          pixels (a half-pixel drift between them). (10) The grid now frees its blank-tile bitmap and two icon fonts when it is disposed.
//   2.27.0 Big libraries, part 2: less waiting, less asking, one pass for every launcher (minor; no new settings; two new per-game keys in library.json, "nf" and "nologo").
//          Found by reading how a library of thousands of games from Steam, Epic and the others is handled:
//          (1) Negative answers were never remembered. A game SteamGridDB has no capsule (or no logo) for was asked about again at EVERY start (a search, a
//          grid list, a logo list: several requests per game, for every such game, every time). "No capsule" and "no logo" are now remembered in library.json
//          for 14 days ("nf" / "nologo", UTC seconds); the tile shows as not found at once and nothing is requested. Network errors are never remembered.
//          F5, Re-download, Reset artwork choices, Search with a different name and Use a game ID ask again immediately (F5 now also asks again about logos).
//          (2) The SteamGridDB game id the logo job found was not kept (only the capsule job kept it), so a game with no logo was name-searched at every
//          start; the logo job now keeps it too ("agid"), and the capsule job uses a kept id instead of searching again (Re-download still searches fresh).
//          (3) HTTP 429 (too many requests): only the one thread that was told waited, the other two kept sending, so a big queue ended with hundreds of
//          games stuck on "couldn't fetch". All download threads now pause together (Retry-After is honoured, up to 30 s) and a request is tried up to 5 times.
//          (4) Search in the main window ignores spaces and punctuation like the Add games list does ("counter strike" finds "Counter-Strike 2").
//          (5) Add games: new first entry "All launchers" lists every installed game of Steam, Epic, Xbox, GOG, Ubisoft and EA in ONE tick window (search,
//          Hide added, LT / RT letter jumps and X = tick all shown work as in 2.26.0), instead of six separate passes. (6) A game counts as "Added" when
//          a .url shortcut already opens its link, whatever that file is called (a "Title (Epic).url" made for a name clash is now recognised).
//          (7) Epic: the Unreal Engine and its plugin / add-on manifests are no longer listed as games.
//   2.26.0 Big libraries in Add games (minor; one window, so it covers Steam, Epic, GOG, Ubisoft, Xbox, EA and the folder scan; no new config keys, nothing is
//          written differently). The tick list used to be one long scrolling column with every game, added or not. A list of more than 10 games now also has:
//          (1) A search line: just type (letters and digits; Space still ticks, and the search ignores spaces and punctuation, so "counter strike" finds
//          "Counter-Strike 2"). Y opens the on-screen keyboard (controller / touch), Ctrl+F too when the last input was pad or touch, Backspace deletes
//          a letter, Ctrl+Backspace or the x clears it, and Esc / B clears the search first and only then closes. It also matches the launcher name
//          shown on the right of a row. (2) "Hide added" (Tab, D-pad Left or a click on the chip): games that already have a shortcut leave the list.
//          It starts ON when the list needs scrolling and some games are already added, otherwise OFF; the chip shows how many are hidden.
//          (3) LT / RT jump to the first game of the previous / next letter (lists are sorted by name). (4) Ticks are kept while the list is filtered,
//          X ticks / clears only the games shown, and Add adds every ticked game, shown or not; the title line reads "12 of 340 installed . 5 selected".
//          Lists of 10 games or fewer look and behave exactly as before. The window keeps its size while you search, so nothing jumps.
//          Only SteamPickForm changed (the shared tick window); scanning, shortcut writing and the library are untouched.
//   2.25.1 Fluid scrolling (patch: motion and scheduling only; nothing looks different at rest, no new setting). From log.txt (the long scrolls were on a
//          1920x1080 screen at 120 Hz, 150 %): frames averaged 15 ms, i.e. about 67 fps, a mix of 1, 2 and 3 refreshes (8 / 17 / 25 ms), 12 % of them
//          over 25 ms while a direction was held, and the list "lurched" at every repeat.
//          (1) The scroll no longer eases by a fixed fraction of the remaining distance per frame. That easing had no speed of its own: each key / pad
//          repeat moved the target one row and the list started again from a standstill (with a repeat every ~100 ms it nearly stopped between steps).
//          It is now a critically damped spring with a velocity (TileGrid.StepScroll, solved exactly, stable at any frame time, never overshoots), so
//          repeats blend into one steady glide and a single move eases in and out. Stiffness: TileGrid.ScrollOmega. (2) The art decoder thread now runs at
//          below-normal priority, and when the list stops every visible tile asks for its cover again. (A rule that paused the decoder while the list moved
//          fast was tried and removed: it left every tile blank for as long as a direction was held.) (3) The garbage collector runs in SustainedLowLatency mode
//          (no blocking full collections while scrolling). (4) Even frame pacing: a frame that costs more
//          than one refresh (here 9 to 11 ms against 8.3 ms at 120 Hz) used to be shown at whichever refresh came next, which made the gaps uneven.
//          The frame loop now moves to every 2nd / 3rd / 4th refresh when frames do not fit in one (TileGrid.UpdatePace, with hysteresis) and back
//          again when they do; with Perf on, log.txt gets a "Perf pace" line when that changes.
//   2.25.0 Logos: the Launching card tells you what the logo is doing, the logo job is faster and no longer gets lost, and the card looks neater.
//          (1) With a logo the card shows only "Launching" and the logo: the game name next to it was redundant and is gone (without a logo the
//          play icon and the name stay). (2) Like the capsule tiles ("Fetching art..."), a game without a cached logo shows "Fetching logo..."
//          with a small spinner on the card while the logo downloads, and "No logo found" / "Couldn't fetch logo" / "Logo needs an API key" when
//          it cannot get one; if the logo arrives while the card is up it replaces the icon. (3) Fixes: a logo requested by a launch (or by the
//          logo picker, Re-download, Next artwork) used to wait behind every capsule still queued, and was silently dropped when the game already
//          had a job; such requests now go to the front of the queue and are run right after the running job instead of being lost. The
//          SteamGridDB game id found for a game is remembered ("agid" in library.json) so a logo-only job skips the name search. A game whose
//          capsule was "not found" still gets its logo. A damaged cached logo is deleted and fetched again instead of failing on every launch.
//          (4) Logos are fetched in advance, in two phases: first every capsule, then (once none is left) the logos of all games that
//          have none, so it is normally cached before you launch; a launch still moves its own game to the front of the queue. (5) Launching card redesign: one fixed width for every game (a long name no longer stretches the card around a small
//          logo), a taller logo area with the logo drawn larger, and a dark logo gets a thin white outline instead of the hard light box behind
//          it; the accent bar is only used next to the play icon. (6) The download line at the bottom follows the two phases ("Fetching
//          artwork for N games", then "Fetching logos for N games") and has a small accent dot. N is the whole phase (every game still to do,
//          counted from the moment it is queued), so it only counts down instead of jumping with the few downloads running at a time. New state: Game.LogoState; no new setting.
//   2.24.0 Logo picker; logos are cached together with the capsule. The logo now works like the capsule: the same download job fetches both
//          (a game that already has a capsule but no logo only gets the logo, the first time it is launched), "Re-download artwork" and
//          "Reset artwork choices" cover both, and the new game menu entry "Choose logo..." opens the same picker as "Choose artwork..." (wide
//          cells, logos shown whole) and remembers the pick in library.json ("logo"). Removed again: the background look-up of the selected
//          game's logo that 2.23.0 added (it was a second mechanism next to the capsule job).
//   2.23.0 Fade back in, and game logos on the Launching card. (1) With Fade menus on, the launcher now fades in when it comes back after a
//          game exits (it already faded out when the game started); with the switch off nothing changes. (2) The "Launching" card shows the
//          game's title logo (SteamGridDB, transparent PNG, cropped to the artwork) instead of the play icon and the name; the name moves to the
//          card header. Without a logo (no API key, SteamGridDB has none, offline) the card looks as before: play icon and game name. A dark
//          logo gets a light plate so it stays readable. The logo of the selected game is fetched in the background shortly after you stop
//          on it, so it is normally cached before you press play; otherwise it is added to the card if it arrives in time. Logos are cached in
//          Cache\logos\ and refreshed by "Re-download" / "Reset artwork choices". No new setting.
//   2.22.3 Smoother scrolling (patch: performance only; looks the same at rest, no setting needed). From log.txt on a 1920x1080 / 120 Hz /
//          150 % screen: a scroll frame cost 15-23 ms and arrived every 18-26 ms (about 40 fps, worst frames 45-55 ms). Causes found and fixed:
//          (1) The selected tile (bigger, glow, shadow, title) was drawn live every frame, and during a scroll two tiles were live (the one
//          gaining and the one losing the selection), about 6 ms each. At rest the selected tile is now rendered once into a bitmap and copied,
//          like the other tiles, and while the list moves (or when frames are slow) the selection no longer eases in and out, so no tile is
//          drawn live while scrolling. (2) Frames were driven by a WM_TIMER, which is low priority, cannot tick faster than about 15 ms and
//          waits behind the previous paint. While something animates, frames are now paced by the monitor's refresh (DwmFlush from the message
//          loop's idle time); if that cannot work the old timer is used (SmoothScroll=0 in config.ini forces the timer). (3) The art decoder
//          (one background thread, GDI+, which has a single lock per process) kept decoding every row that flew past during a long scroll
//          and made the next paint wait for it; it now waits while the list is travelling more than 1.5 rows (the covers of the rows you stop
//          on fill in right after; if you keep going it still decodes one cover per 1.5 s). "Perf setup" in log.txt now says which frame loop
//          is used. New key in config.ini: SmoothScroll (default 1).
//   2.22.2 Interface polish (patch: layout, spacing and contrast only; no setting, key or behaviour changed). (1) The "Search games" hint in the
//          search box was drawn underneath the text box and never showed; it is now the text box's own hint, in the box's font, so it follows
//          Text size. (2) The tile grid shares its leftover pixels between the left and right margins (they could differ by several pixels, the
//          row looked pushed to the left). (3) Header: the clock column is as wide as the clock needs (it reserved a fixed 130 px, which left a
//          wide empty gap before the clock), and the game count and the clock now use matching text sizes. (4) The hint lines in Settings
//          are lighter (Theme.Hint) so they are readable on the dark panel, and two hints that were cut with "..." are shorter.
//          (5) The Exit / Settings footer pills have the same space left and right of their content. All sizes still go through Theme.Scale /
//          the window DPI, so 100 / 125 / 150 / 175 % keep the same proportions.
//   2.22.1 One switch for Start with Windows (patch: the second switch of 2.22.0 is gone). "Skip Windows startup delay" (StartNoDelay) was
//          redundant, so Start with Windows now does both: it adds the startup entry AND sets Windows' own StartupDelayInMSec to 0 for your
//          account, so the launcher opens as soon as the desktop has loaded instead of about 10 s later (that setting also applies to your other
//          startup apps; it takes effect at the next sign-in). Turning the switch off removes the entry and the 0 again (the 0 only if it is 0).
//          The start-up repair also adds the 0 back when the value is missing, but never replaces a delay you set yourself. An old config.ini
//          that still has StartNoDelay= is simply ignored. Settings > BEHAVIOR has one row and the wizard keeps its one row on page 5.
//   2.22.0 Start with Windows. New switch Settings > BEHAVIOR > Start with Windows (StartWithWindows=1 in config.ini, OFF by default), also on
//          page 5 of the setup wizard (Behavior) and in its summary; the wizard applies it when you press Finish, Settings when you save.
//          It adds one value to the current user's own Run key (HKCU, no administrator rights, no scheduled task, nothing system-wide), pointing at
//          this exe, so the launcher opens when you sign in; turning it off removes the value. If you switched the entry off in Task Manager >
//          Startup apps, turning the switch on here turns it on again; the repair at start-up never overrides Task Manager. If the folder is
//          moved or renamed the stored path is corrected at the next start (written to log.txt). Second switch Settings > BEHAVIOR > Skip Windows
//          startup delay (StartNoDelay=1, OFF by default): sets Windows' own StartupDelayInMSec to 0 for your account, so Windows starts all of
//          your startup apps at once instead of after about 10 s; turning it off removes that value again, but only if it is 0, so a delay you
//          set yourself is never touched. Windows starts these items after the desktop (and taskbar) has loaded; a normal program cannot run
//          before that, so the launcher's fullscreen window covers the taskbar as soon as it is up. log.txt shows "start with Windows=on/off" on
//          the Ready line and a line whenever either switch is applied. New keys in config.ini: StartWithWindows, StartNoDelay.
//   2.21.0 Dim and Fade are off by default, both are in the setup wizard, and the start-up fade is easier to see. (1) "Dim behind menus"
//          (DimDialogs) is now OFF by default, like "Fade menus" (FadeMenus). A config.ini that already has DimDialogs=0 or 1 keeps its value;
//          only a new install, or a config.ini without the key, gets the new default. (2) Both switches are on the wizard's page 3, now called
//          "Background and menus", and in its summary; Finish saves them and applies them at once. (3) The reveal of the launcher after the intro
//          (Fade menus on) now takes about 0.6 s and follows a smooth, even curve instead of the quick-then-gentle one that made most of the
//          fade happen in the first moments. (4) With Fade menus on and no intro video, the launcher window itself now fades in (about 0.5 s)
//          instead of appearing at once. With Fade menus off, start-up looks exactly as before.
//   2.20.0 Fade between the intro video and the launcher. With Settings > THEME > Fade menus on (FadeMenus=1, off by default, no new config key) the
//          intro video now fades out to black (about 0.3 s, picture and sound together) when it ends or is skipped, and the black cover behind it
//          then fades away a little slower (about 0.45 s instead of 0.3 s) to reveal the launcher. A video that failed to open or play is not faded.
//          The fade is done inside the video player (its own opacity and volume), not by changing the intro window's opacity, which does not
//          work with a hosted video. If anything goes wrong the intro window closes at once, as before. With the switch off nothing changes.
//   2.19.0 Fade when the launcher steps aside, and a bigger "Launching" card. (1) With Settings > THEME > Fade menus on (FadeMenus=1, still off by
//          default, no new config key), the launcher window itself now fades out (about 0.1 s) when a game has been started and After launching
//          is Minimize or Close, instead of vanishing at once; it is minimized / closed only after the fade, and its opacity is put back to
//          100 % while it is minimized, so it comes back normally. With the switch off, or After launching = Keep open, nothing changes. If the
//          fade cannot run for any reason the old instant minimize / close happens. (2) The "Launching" card is larger: wider (at least 720 px
//          at 100 % scale), taller header and row, bigger title / game name / play icon, rounder corners; it is still the same kind of window
//          as the menus, still never takes the focus, and the 1.5 s timer and Esc / B work as before.
//   2.18.1 Build warning fix (patch, no new features, no new config keys, nothing looks or behaves differently). The compiler warned (CS0108) that
//          ScrimForm.Leave(MethodInvoker) hides the inherited Control.Leave event. The method is renamed FadeAway (its only caller, Scrim.Release,
//          is updated); the warning is gone and the code does the same as before.
//   2.18.0 Optional fade for menus and windows, and a uniform "Launching" card. (1) New switch Settings > THEME > Fade menus (FadeMenus=1 in
//          config.ini, OFF by default, so nothing changes until you turn it on). With it on, every menu and window the launcher opens (game
//          menu, Add games, Steam pick, rename / confirm boxes, Settings, setup wizard, artwork picker, on-screen keyboard, the exit card and
//          the Launching card) fades in (150 ms) and fades out (110 ms), and so does the dim layer behind them. Windows' own file / folder
//          pickers and message boxes belong to Windows and are not touched. How it is kept free of glitches: the fade is only the window's
//          opacity (never below 0 or above 0.99, so the window stays a layered window the whole time and nothing switches mode); it is driven
//          by the clock, so a slow frame cannot stretch it; while a window fades away it takes no keyboard, mouse or pad input (a second press
//          cannot run a button twice or contradict the first one); the first answer wins, exactly as without the fade; nothing is faded when
//          the launcher itself is closing; and every step has a fallback that simply closes the window at once. With the switch off the old
//          instant behaviour is unchanged. Chained menus (a menu that opens a dialog) keep the dim layer steady instead of flickering it.
//          (2) The "Launching" card is now the same kind of window as every other menu instead of a box painted inside the tile grid: the
//          same dark rounded panel with the thin light outline, accent dot and title on top, a divider, and one highlighted row with the play
//          icon and the game name, the same fonts, the same text-size scaling, and the dim layer behind it (it follows Dim behind menus).
//          It never takes the focus and lets clicks fall through, so Esc / B and the 1.5 s timer work exactly as before. The old in-grid
//          card drawing (TileGrid.LaunchText / LaunchSub / DrawLaunch) was removed. New key in config.ini: FadeMenus.
//   2.17.4 Smoother scrolling (patch: speed only, nothing looks or behaves differently, no new config keys). The log of v2.17.3 (1920x1080 at
//          120 Hz, GDI+) showed scrolling at only 27-37 fps (about 24 ms to paint a frame, 19 ms of it the tiles; the background, which is
//          copied without blending, cost 2.4 ms for 14 times as many pixels). Every cached tile was alpha-blended pixel by pixel. Now the
//          opaque body of a tile is copied with SourceCopy (like the background) and only the rounded corners and the thin outline ring are
//          blended (TileGrid.BlitTile). A tile whose cover has see-through pixels in that body is detected when it is built and keeps the
//          old, fully blended copy, so transparent covers look exactly as before. The placeholder tile shown while covers decode uses it too.
//   2.17.3 Flash fix, part 3 (patch, no new features, no new config keys). Menus, dialogs and the dim layer no longer play the Windows
//          open / close animation (DWMWA_TRANSITIONS_FORCEDISABLED), which can look like a flash when they are opened and closed fast.
//          They appear and go away at once. Nothing else was changed; the main window keeps its normal animations.
//   2.17.2 Flash fix, part 2 (patch, no new features, no new config keys). Opening and closing menus fast (Back / B on the pad) still flashed.
//          (1) The dim layer behind menus (Scrim) is a new full-window window each time; its first, unpainted frame showed as a pale flash at
//          38 %. It is now painted black while invisible and only then given its 38 % (same idea as RevealForm). (2) Menus and dialogs are
//          painted completely, child controls included, before they appear (RedrawWindow instead of Refresh; Refresh is the fallback).
//          (3) Closing Settings with nothing changed no longer rebuilds the background picture and redraws the whole launcher (that is
//          what ran on every B press); if any setting or the background picture changed, everything is applied exactly as before.
//   2.17.1 No white flash on menus and dialogs (patch, no new features, no new config keys). Menus and dialogs opened quickly one after another
//          could show an unpainted white frame for a moment. They now stay invisible until their first paint is done and then appear finished,
//          the same way the main window already does at start-up (new base class RevealForm; no fade and no timer, so nothing is delayed by
//          more than the first paint). Applies to the game menu, Add games / Steam pick, rename and confirm boxes, exit card, Settings,
//          setup wizard, artwork picker and on-screen keyboard. The dim layer (Scrim), the intro and the Windows file pickers are unchanged.
//   2.17.0 Dim behind menus. While a menu or dialog is open over the launcher (game menu, Add games, Settings, artwork picker, confirm / rename
//          boxes, on-screen keyboard) the launcher behind it is darkened a little, so the window in front stands out. It is a separate,
//          click-through, never-focused window owned by the launcher (class Scrim), so focus and the pad routing are untouched. Not used for the
//          exit card (it sits on the game), the intro, the setup wizard or the Windows file pickers. New switch: Settings > THEME > Dim behind
//          menus (DimDialogs=1 in config.ini, on by default). Nothing else was changed.
//   2.16.3 Exit card focus fix (patch, no new features, no new config keys). With some games (HoloCure, started through Steam with its overlay) Windows
//          refused to give the "Do you want to exit the game?" card the keyboard focus: it showed on top, but the pad was ignored because the pad
//          is only read while one of our own windows is active, so Left / A / B did nothing until the card was clicked with the mouse. Now (1) the
//          card keeps retrying to take the focus for about 2 s after it opens, and (2) while the card is open the pad is always routed to it, even
//          if Windows did not hand it the focus. Everything else (when the card opens, what Yes / No do, how the game is closed) is unchanged.
//   2.16.2 Settings window tidy-up (patch: layout and wording only, no setting, key or behaviour changed). The 8-row BEHAVIOR block is split to
//          match the setup wizard: THEME, SOUND AND INTRO (Interface sounds, Play intro video, Intro video), CONTROLLER (Game controller, Button
//          glyphs), BEHAVIOR (Display mode, After launching, Exit game shortcut), GAMES AND LAUNCHERS (Hide launcher windows, Block Steam Input
//          double presses), then ARTWORK, SETUP, DEBUG as before. Rows are a little taller (44 instead of 40) and sections have a gap above them.
//          Row texts that are too long for the space left of the control are now cut with an ellipsis instead of running under it (the
//          Startup self-check hint did), and that hint is shorter. Tab / D-pad order follows the new top-to-bottom order.
//   2.16.1 Steam install-script fix (patch, no new features, no new config keys). Starting a Steam game that first runs Steam's "Running install script"
//          step (Lossless Scaling, or any game with a VC++ / .NET / DirectX redistributable) made the launcher mistake that installer for the
//          game: it tracked VC_redist / the .NET setup, saw it end after a few seconds, came back to the front, and was then minimized again
//          when the real game finally appeared. Game tracking now ignores setup / redistributable / Windows service helper processes
//          (vc_redist*, vcredist*, ndp*, dotnet*, dxsetup, msiexec, Setup, svchost, VSSVC, TrustedInstaller ... see IsSetupHelper) and keeps
//          waiting for the real game window (Steam games already wait up to 5 minutes). Nothing else about tracking was changed.
//   2.16.0 Debug section revamp: three switches became two. "Startup self-check" (the old "Function test log", same TestLog=1 key, so your
//          setting carries over) now checks much more every time the launcher starts, and when you switch it on: a second copy running,
//          config.ini readable, free disk space, background / intro video files, duplicate game names, controller and XInput, the Steam
//          Input double-press guard against Steam running, Hide launcher windows against After launching = Close, DPI / screen size, and
//          the launcher's own memory, handles and threads, plus how long the check took. "Detailed log" merges the old "Verbose log"
//          (Debug=1) and "Performance log" (PerfLog=1): one switch turns on both; an old config with either key set shows it as on.
//          Everything is off by default and costs nothing while off.
//   2.15.0 Launcher windows and Steam Input. Two new switches (Settings > BEHAVIOR, and a new setup wizard page 6 "Games and launchers" that
//          explains what each one does and why you might want it). (1) Hide launcher windows (HideLaunchers=1, on by default): for a game that
//          comes from Steam, Epic, GOG, Ubisoft, Xbox or EA, the window of that launcher (Steam, Epic Games Launcher, GOG Galaxy, Ubisoft
//          Connect, EA app, Xbox app, Battle.net) is minimized for a while after the game is started, so it does not pop up over the game or
//          over this launcher. Only windows of known launcher programs are touched, never the game; each window is minimized at most three
//          times, so you can still open it yourself. It works while this launcher stays open (After launching = Keep open or Minimize). It
//          minimizes instead of hiding to the tray because only some launchers have a tray mode. (2) Block Steam Input double presses
//          (BlockSteamInput=1, on by default): while Steam is running and a pad button is held (or was a moment ago), the keyboard keys and
//          mouse clicks that Steam Input sends for that button (Enter, Esc, arrows, clicks ...) are ignored by this launcher (SteamEchoGuard),
//          so one press no longer arrives twice. Steam itself is not changed. The setup wizard grows from six to seven pages.
//          New keys in config.ini: HideLaunchers, BlockSteamInput.
//   2.14.1 Stability and navigation patch (no new features). (1) After you ended a game through the exit card, a very short run made the
//          launcher watch for 30 s for "a launcher handing off" and minimize itself again if any new window appeared; an exit you asked for
//          no longer does that. (2) While "Launching" is counting down, the + menu, game menu, Settings and Exit / Settings buttons are
//          locked, so a dialog can no longer open under the launch and get minimized with it. (3) Pad Start only opens the game menu while a
//          tile is selected (not on the header or Exit / Settings buttons). (4) Home / End / PageUp / PageDown in the header leave it
//          instead of moving the tile selection out of sight. (5) Pad Y no longer saves and closes Settings (Start, B and Esc still do).
//          (6) A leading space no longer jumps into the search box. (7) The first mouse event after start-up no longer overrides the restored
//          selection. (8) A tab or sort change keeps the decoded covers of hidden games (only huge libraries drop them), which removes the
//          grey-tile stutter after a tab change. (9) The grid paint is guarded so one GDI+ error cannot turn it into a red X. (10) The layout is
//          skipped while minimized. (11) The Shortcuts watcher reports its errors, also watches for changed files, and a .url that was still
//          being written when it was first read is read again. (12) The process id is read once instead of leaking a handle every tracking tick.
//          (13) SteamGridDB game ids and artwork lists are cached for the session, so "- Copy" duplicates do not repeat the same lookups
//          ("Re-download" still asks again). (14) The launcher-installed check is cached for 20 s (the + menu opens faster). (15) The scroll
//          timer follows the monitor refresh rate (winmm timer resolution 1 ms) and the edge fades are a little shorter, to cut paint cost.
//          (16) The test-log counters are updated under a lock.
//   2.14.0 Button glyphs. New setting Settings > BEHAVIOR > Button glyphs (Glyphs= in config.ini: Minimal | Xbox | PlayStation | Nintendo; the
//          default is Xbox = the look of every earlier version) and a matching row on setup wizard page 4 with a live preview. It only changes how
//          controller buttons are SHOWN, never what they do: the program still reads XInput (A = bottom, B = right, X = left, Y = top).
//          Minimal = plain grey buttons, no colour. Xbox = A green, B red, X blue, Y yellow, LB RB LT RT Start Back. PlayStation = Cross, Circle,
//          Square, Triangle drawn as shapes in their colours, L1 R1 L2 R2, Options, Create. Nintendo layout = the letters follow the button
//          positions like on a Switch pad (bottom = B, right = A, left = Y, top = X), L R ZL ZR, + and -. One class (Glyphs) draws and names every
//          button: the hint bar, the LB / RB tab badges, the hint lines in the dialogs (confirm, prompt, Settings, on-screen keyboard, wizard) and
//          the texts in Settings and the wizard that name buttons. The hint-bar label "Options" next to Start is now "Menu" (so PlayStation does
//          not read "Options  Options"). The wizard's page 4 is now titled "Sound, intro and controller".
//   2.13.0 Console-style touches (no existing feature was changed). (1) The hint bar at the bottom (pad only) is drawn with little button
//          pills (A / B / X / Y in their colours, grey pills for LB / RB / LT / RT / Start / Back) and changes with where you are: one set in the
//          game list, one while the header buttons have the selection, one on Exit / Settings. (2) A short toast when the controller connects or
//          is unplugged. (3) Every tab remembers its selected game while the launcher runs (Steam > General > Steam comes back to the same
//          game); a tab you have not visited yet starts on its first game. (4) The launcher opens on the game you were on last (LastGame= in
//          config.ini; saved when you launch a game and when you exit). (5) The LB / RB badges light up for a moment when you press them.
//          (6) The count at the top left shows your position, for example "3 / 9", while a game is selected. (7) A soft low thud when Left /
//          Right / Home / End / PageUp / PageDown hits the start or end of the list (follows Interface sounds, at most once per 0.45 s).
//          (8) The mouse pointer hides while you use the pad or the arrow keys and comes back at the first real mouse movement, click or
//          wheel turn, when the window loses focus and on exit (HideCursor=0 in config.ini turns it off). The scrollbar already existed.
//   2.12.0 LB / RB switch the launcher tabs, plus a few console-style touches. (1) On the controller LB = previous tab, RB = next tab (they wrap
//          round, work from the list and from the header). While there is only one launcher (the tab line is hidden) LB / RB still page up / down
//          as before. (2) Changing tab (pad, mouse or Ctrl+Tab) now selects the first game of the new tab and scrolls to the top, instead of
//          keeping the old row number. (3) With a controller connected, small LB / RB badges sit at both ends of the tab line, and the hint
//          bar at the bottom says "LB / RB  Tabs" (or "Page" when there are no tabs). Nothing else changed; no new config keys.
//   2.11.0 Search on RT, launcher tabs, quicker exit hold. (1) RT on the controller jumps to the search (on-screen keyboard, like A on the search
//          box); RT was unused everywhere, so nothing else changed. The keyboard equivalent is the existing Ctrl+F (just typing also works).
//          (2) Launcher tabs: a slim text line in the header (All, Steam, Epic, GOG, Ubisoft, Xbox, EA, General) that filters the list by
//          the launcher each game comes from. Only launchers that have games get a tab, and the line is hidden when everything comes from one
//          place. Click a tab, Ctrl+Tab / Ctrl+Shift+Tab, or with the pad / arrows: header, Left past Search, then Left / Right.
//          The choice is remembered (Category= in config.ini). A game's launcher comes from its link (steam://, Epic, uplay://, shell:AppsFolder ...)
//          or from the folder its .lnk points into; anything else is General. Sort and search work inside the chosen tab.
//          (3) The exit-game hold (Back + Start, or Ctrl + Alt + Q) is now 1.5 s instead of 2 s (AppInfo.ExitHoldMs).
//   2.10.0 Accent-colour background and a first-run setup. (1) With no background picture the launcher no longer paints a flat dark
//          colour: the background is now a dark gradient tinted with the selected accent colour (Backdrop.DrawAccent), with a soft glow. It
//          follows the accent live, and "Background dimming" (Light / Medium / Strong) also sets how strong the tint is. The Settings
//          background preview shows it too. (2) New setup wizard (SetupForm, six short pages: Look, Cover art / API key, Background,
//          Sound and intro, Behavior, All set). It opens by itself on the first start (no config.ini yet), and also when an older config
//          has no API key. Existing setups that already have a key are marked done silently. It works with mouse, keyboard and pad, shows a
//          live preview, and writes nothing until Finish (Skip / Esc on page 1 changes nothing). Settings > SETUP > "Run..." opens it again.
//          New config key SetupDone=1. "Add games now" on the last page opens the Add games menu once the launcher appears.
//   2.9.0  Clearer "Add games" and a Function test log. (1) The + menu reads "Add games from": Steam, Epic Games, Xbox / Game Pass, GOG Galaxy,
//          Ubisoft Connect, EA app, then "More ways to add". A launcher that is not detected on this PC is greyed with "Not detected" (still
//          clickable). (2) The "I couldn't find the Xbox app" window no longer appears when the launcher IS installed but has no games: the
//          person now gets "No Xbox games yet" with OK, and the folder window is only offered (never forced). When the launcher really is not
//          found, a plain message with "Choose folder..." / "Cancel" comes first. The folder window opens on a likely folder, else This PC.
//          (3) "Shortcut test log" is now "Function test log" (same TestLog=1 switch): a PASS / WARN / FAIL / INFO checklist in log.txt
//          (folder writable, Shortcuts folder, shortcut targets, artwork key, every launcher, plus a line for each launch, artwork lookup and
//          game tracking). The detailed [test] lines are still written below it.
//   2.8.0  Exit-game card. While a game launched from here is running, holding Back + Start on the controller for 2 s, or Ctrl + Alt + Q on the
//          keyboard for 2 s, shows a small centred card on top of the game: \"Do you want to exit the game?\", a reminder to save first, and Yes / No
//          (starts on No; Esc / B = No). Yes asks the game to close normally, and ends only the game's own process(es) if it is still running
//          after 5 s, then brings the launcher back. Works with \"Keep open\" and \"Minimize\" (with Keep open the launcher now also follows the
//          game quietly, and only comes forward after an exit asked for through the card); not with \"Close\", where the launcher is gone. New
//          Settings switch \"Exit game shortcut\" (ExitCombo=1 in config.ini).
//   2.7.0  Two more launchers and a shorter + menu. New: From Ubisoft Connect (installed games from the Ubisoft registry, started with a
//          uplay://launch link) and From EA app (EA's registry entries, then the usual EA folders; each game becomes a .lnk to its main
//          program, titled from __Installer\installerdata.xml when there is one). Same behaviour as the others: found by itself, else a
//          folder window asks. The menu is now Steam, Epic, Xbox, GOG, Ubisoft, EA and \"Other\"; the folder, program and link options moved
//          into that Other submenu because they are used far less.
//   2.6.0  One entry per launcher in the + menu: From Steam, From Epic Games Store, From Xbox app (PC), From GOG Galaxy (plus From another folder,
//          From a program and From a link or game ID). Each one finds its games by itself (Steam: its install + libraries; Epic: its manifests;
//          Xbox: the XboxGames folders on every drive; GOG: the GOG registry, then the usual GOG folders). If nothing is found, a folder window
//          opens and asks where that launcher keeps its games. Then the same tick window and clean shortcuts as before.
//   2.5.1  Cleaner + menu: the four entries are now "From Steam", "From a launcher folder", "From a program (.exe)" and "From a link or game ID"
//          (the old "Other: web link, Epic, Xbox, Steam ID" label repeated names the launcher-folder entry already covers). Labels only.
//   2.5.0  Add games from another launcher's folder. The + menu has a new entry, "From a launcher folder": it asks for the folder where
//          Steam, Epic, GOG, Xbox / Game Pass, EA, Ubisoft ... installs its games (it pre-selects a likely folder), lists every game it finds
//          with a tickbox, and writes a clean shortcut into the Shortcuts folder for each ticked game. Steam libraries use steam://rungameid,
//          Epic reads its own manifests (com.epicgames.launcher link), GOG reads goggame-*.info (main exe), Xbox reads MicrosoftGame.config
//          (shell:AppsFolder link), anything else gets the best .exe of each game folder as a .lnk. Games that already have a shortcut show
//          "Added". The tick list is the same window as the Steam one; each row also shows which launcher it came from.
//   2.4.0  Steam and any-shortcut support. (1) The + button (also Ctrl+O, and Enter on it) opens a small chooser: From Steam (reads the installed
//          Steam games, tick one or many, a steam://rungameid shortcut is written for each), From a program (.exe, as before) and Other (a web link,
//          Epic, Xbox / Game Pass, GOG ... or just a Steam game ID). (2) The Shortcuts folder also accepts .exe, .bat, .cmd and .appref-ms files next
//          to .lnk and .url. Those are the real thing, not shortcuts, so "Remove from list" only HIDES them (library.json) and never deletes them,
//          and they start in their own folder. (3) Steam shortcuts look their artwork up by Steam app ID first (the name search is the fallback).
//          (4) Steam games get 5 minutes instead of 2 for the game window to appear when "return when the game exits" is tracking them.
//          (5) New Settings > Debug switch "Shortcut test log" (TestLog=1 in config.ini): writes lines starting with [test] to log.txt about the
//          Steam detection, every file the scan takes or skips, how each shortcut resolves, the artwork lookup path, every launch (with the Windows
//          error when it fails) and the process tracking, plus a snapshot of the setup whenever the switch is turned on.
//   2.3.1  The zoom out / zoom in buttons are gone from the header (also from the pad / key header navigation), and Ctrl + mouse wheel no
//          longer changes the tile size (it is ignored, so a stray Ctrl + scroll cannot zoom by accident). The tile size is now only set by
//          Layout (Immersive / Compact) and the saved TileWidth in config.ini. The header navigation order is search, sort, rescan, add.
//   2.3.0  Three additions. (1) The performance log is OFF by default (config key is now PerfLog=; an old Perf=1 is ignored). (2) A default 3 s
//          intro video ships with the launcher (intro.mp4 next to build.bat is compiled into the exe and written next to it if missing); the
//          intro options are always visible in Settings: a "Play intro video" switch, Choose and Reset (back to the default). Your own video
//          is stored as intro_custom.<ext>, so the default is never overwritten. (3) Zoom out / zoom in buttons in the header (also reachable with
//          the pad and keys); Ctrl + mouse wheel still works. The old secret combo for the intro option is gone.
//   2.2.5  Settings has a DEBUG section with two switches: "Performance log" (the frame-timing lines, Perf= in config.ini) and "Verbose log"
//          (Debug= in config.ini). Both apply as soon as Settings is saved, no restart; turn them off when you are done testing.
//   2.2.4  The 2.2.3 blank-tile shortcut never triggered while a key was held (it looked at the distance left to the target, which stays
//          small then); it now looks at the real per-frame scroll step. Movement ticks are played by one background thread, at most once
//          per 40 ms, instead of restarting the sound from the UI thread on every key repeat (sounds were being cut off / dropped when
//          scrolling very fast). The Perf paint line now also shows the average number of tiles without a cover and blank-tile copies.
//   2.2.3  Long jumps (Home / End, held keys) stay smoother while covers are still loading: tiles without a cover yet are copied from
//          one shared pre-rendered blank tile (no title text) instead of being drawn live, only while more than a screen of travel
//          is left. Normal and short scrolls, and every tile once the list settles, look exactly as before.
//   2.2.2  Holding a key or the pad D-pad no longer paints every frame twice or more: each key repeat used to queue its own full repaint
//          (which Windows delivers before the animation timer), so the timer was starved and the list ran at 7-9 fps while paints piled up.
//          The animation tick is now the only thing that paints during a key-driven scroll. Nothing else changed.
//   2.2.1  Scrolling no longer stalls while artwork loads: covers are decoded by ONE background thread instead of up to 16 at once
//          (GDI+ serialises its calls, so parallel decoders only made the UI thread wait), nearest rows first, rows that have
//          scrolled away are dropped, the file is read into a reused buffer (no large-object garbage), a finished cover no longer
//          forces an extra full repaint while the scroll animation is already painting, and the background picture is
//          copied with SourceCopy (it is opaque) instead of alpha-blended.
//   2.2.0  Much smoother scrolling, same look, still plain GDI+ (no new libraries, works on every Windows the old build ran on):
//          every resting tile is drawn once into a finished bitmap (rounded corners, border, star) and then only copied while
//          scrolling; the selected / hovered tile is still drawn live (it grows and glows). Cached tiles are built on the decode
//          thread, so scrolling does not wait for them. The soft edge fades skip the slow image-attributes path when at full
//          strength. Tiles snap to whole pixels while scrolling so cached and live tiles line up.
//   2.1.4  Diagnostics only (no visual or behaviour change): a frame profiler writes timing lines to log.txt every time the list
//          scrolls (frame pacing, paint cost split into background / tiles / fades / overlays, tiles drawn, covers not decoded
//          yet, GC, CPU use) plus a one-time "Perf setup" line (monitor, refresh rate, power state, tile sizes). Perf=0 in config.ini turns it off.
//   2.1.3  Smoother scrolling (same look): the animation is now time-based instead of per-timer-tick, so uneven timer ticks no
//          longer cause stutter; each frame is painted right away; covers use a faster resampling mode only while they move
//          (full quality at rest) and the per-tile image-attributes object is reused instead of re-created every frame.
//   2.1.2  Version number only: the build date was removed everywhere. This build is marked (Stable).
//   2.1.1  Docs only: the header now tells any AI how to treat the file (read first, bump version, keep C# 5).
//   2.1.0  Launcher is forced to the front after the intro / after a game / on a second start; generic shortcut names
//          ("Game") use the exe's product or folder name for artwork instead of matching a random entry; game tracking no
//          longer drops a running game on one odd reading; version number added.
//   2.0.1  Stability: crash-safe saves (replace, not delete+move), library.json.bad backup, single instance + "bring
//          forward", start-up error message, intro cover failsafe, grey-tile retry, quieter clock timer.
//   2.0.0  Real-DPI scaling (Theme.Scale), compact scrolling Settings, self-drawn game menu, hidden intro video, add-game
//          button, delete from list, Immersive / Compact layout, key-combo fixes.
//   1.x    Console-style redesign: gamepad + on-screen keyboard, favorites, sounds, background + accent colour, centred
//          row layout, smarter SteamGridDB title matching, return-to-launcher after a game, logging.
// ======================================================================================================================
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

[assembly: AssemblyTitle("GameLauncher")]
[assembly: AssemblyProduct("GameLauncher")]
[assembly: AssemblyVersion("2.42.0.0")]
[assembly: AssemblyFileVersion("2.42.0.0")]

namespace GameLauncher
{
    // The version of this build. Bump it (and the header comment + CHANGELOG at the top of the file) with every change.
    static class AppInfo
    {
        public const string Version = "2.42.0";
        public const int ExitHoldMs = 1500;       // how long Back + Start / Ctrl + Alt + Q must be held to ask "exit the game?"
        public const string Channel = "Stable";   // label shown after the version; only the user decides when it changes
        public const string SupportUrl = "https://ko-fi.com/payaso13th";   // opened by Settings > ABOUT > Buy me a coffee (never shown as text)
        public static string Full { get { return "v" + Version + " (" + Channel + ")"; } }
    }

    // v2.29.0: new releases of the project on GitHub: check, update, roll back. The network is only used while Settings is open (one request to
    // api.github.com, cached for 10 minutes) and when the person has said Yes to an update or a rollback. Nothing runs by itself in the background.
    static class Updater
    {
        public const string ReleasesPage = "https://github.com/lethalchronus/GameLauncher/releases";
        const string ApiUrl = "https://api.github.com/repos/lethalchronus/GameLauncher/releases?per_page=30";
        const string AssetName = "GameLauncher.exe";
        // Read when the program starts (Cleanup), i.e. before the running exe is renamed: after the rename Windows reports the new name for the process.
        static readonly string ExePath = Application.ExecutablePath;

        public class Rel
        {
            public string Tag;        // as published, e.g. "v2.30.0"
            public Version Ver;
            public string Url;        // browser_download_url of GameLauncher.exe
            public string Sha256;     // lower-case hex from the asset's digest, when GitHub gives one
        }

        public class Result
        {
            public Rel Latest;        // newest release that is newer than this build (null = none)
            public Rel Previous;      // newest release that is older than this build (null = none)
            public string Error;      // null = the list was read
            public int Tick;          // Environment.TickCount when it was read
        }

        public static volatile Result Last;   // the last successful check (cached 10 minutes by the Settings window)

        // Best-effort tidy-up at start: the previous exe left by an update / rollback and a half-finished download.
        public static void Cleanup()
        {
            try { if (File.Exists(ExePath + ".old")) File.Delete(ExePath + ".old"); } catch (Exception) { }
            try { if (File.Exists(ExePath + ".download")) File.Delete(ExePath + ".download"); } catch (Exception) { }
        }

        static Version ParseVersion(string s)
        {
            if (s == null) return null;
            Match m = Regex.Match(s.Trim(), @"^[vV]?(\d+)\.(\d+)(?:\.(\d+))?(?:\.(\d+))?");
            if (!m.Success) return null;
            try { return new Version(Part(m, 1), Part(m, 2), Part(m, 3), Part(m, 4)); }
            catch (Exception) { return null; }
        }

        // v2.41.0: true when the tag (e.g. "v2.42.0") is a newer version than this build. False for an empty or unreadable tag.
        public static bool IsNewer(string tag)
        {
            Version v = ParseVersion(tag);
            if (v == null) return false;
            Version cur = ParseVersion(AppInfo.Version);
            if (cur == null) cur = new Version(0, 0, 0, 0);
            return v > cur;
        }

        static int Part(Match m, int i)
        {
            return m.Groups[i].Success ? int.Parse(m.Groups[i].Value, CultureInfo.InvariantCulture) : 0;
        }

        static object Get(IDictionary<string, object> d, string k) { object v; return d.TryGetValue(k, out v) ? v : null; }
        static string Str(IDictionary<string, object> d, string k) { return Get(d, k) as string; }
        static bool Flag(IDictionary<string, object> d, string k) { object v = Get(d, k); return v is bool && (bool)v; }

        static bool TrustedUrl(string url)
        {
            Uri u;
            if (!Uri.TryCreate(url, UriKind.Absolute, out u)) return false;
            return u.Scheme == Uri.UriSchemeHttps && u.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase);
        }

        // Worker thread. Never throws: the result says what happened.
        public static Result Check()
        {
            Result res = new Result();
            res.Tick = Environment.TickCount;
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(ApiUrl);
                req.UserAgent = "GameLauncher/" + AppInfo.Version;
                req.Accept = "application/vnd.github+json";
                req.Timeout = 15000;
                req.ReadWriteTimeout = 15000;
                string json;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    json = sr.ReadToEnd();
                Version cur = ParseVersion(AppInfo.Version);
                if (cur == null) cur = new Version(0, 0, 0, 0);
                JavaScriptSerializer js = new JavaScriptSerializer();
                js.MaxJsonLength = int.MaxValue;
                System.Collections.IEnumerable arr = js.DeserializeObject(json) as System.Collections.IEnumerable;
                if (arr == null) throw new InvalidDataException("GitHub answered with something unexpected");
                foreach (object o in arr)
                {
                    IDictionary<string, object> d = o as IDictionary<string, object>;
                    if (d == null || Flag(d, "draft") || Flag(d, "prerelease")) continue;
                    Rel r = ReadRelease(d);
                    if (r == null) continue;
                    if (r.Ver > cur) { if (res.Latest == null || r.Ver > res.Latest.Ver) res.Latest = r; }
                    else if (r.Ver < cur) { if (res.Previous == null || r.Ver > res.Previous.Ver) res.Previous = r; }
                }
                Last = res;
                Log.Write("Update check: " + (res.Latest != null ? "new release " + res.Latest.Tag : "up to date") + (res.Previous != null ? ", earlier release " + res.Previous.Tag : ", no earlier release"));
            }
            catch (Exception ex)
            {
                res.Error = ex.Message;
                Log.Write("Update check failed: " + ex.Message);
            }
            return res;
        }

        static Rel ReadRelease(IDictionary<string, object> d)
        {
            string tag = Str(d, "tag_name");
            Version v = ParseVersion(tag);
            if (v == null) return null;
            System.Collections.IEnumerable assets = Get(d, "assets") as System.Collections.IEnumerable;
            if (assets == null) return null;
            IDictionary<string, object> pick = null;
            foreach (object ao in assets)
            {
                IDictionary<string, object> a = ao as IDictionary<string, object>;
                if (a == null) continue;
                string name = Str(a, "name");
                if (name == null) continue;
                if (name.Equals(AssetName, StringComparison.OrdinalIgnoreCase)) { pick = a; break; }
                if (pick == null && name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) pick = a;   // another name for the same program: still fine
            }
            if (pick == null) return null;
            string url = Str(pick, "browser_download_url");
            if (url == null || !TrustedUrl(url)) return null;
            Rel r = new Rel();
            r.Tag = tag.Trim();
            r.Ver = v;
            r.Url = url;
            string dg = Str(pick, "digest");
            if (dg != null && dg.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) r.Sha256 = dg.Substring(7).Trim().ToLowerInvariant();
            return r;
        }

        // Worker thread. Downloads next to the exe (same folder = same drive, so the final rename is instant). Returns the file, or null (error says why).
        public static string Download(Rel r, Func<bool> cancelled, Action<int> progress, out string error)
        {
            error = null;
            string dest = ExePath + ".download";
            string bad = null;
            string hex = null;
            try
            {
                try { if (File.Exists(dest)) File.Delete(dest); } catch (Exception) { }
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(r.Url);
                req.UserAgent = "GameLauncher/" + AppInfo.Version;
                req.Timeout = 20000;
                req.ReadWriteTimeout = 20000;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    if (resp.ResponseUri.Scheme != Uri.UriSchemeHttps) bad = "The download was redirected to an insecure address";
                    else
                    {
                        long total = resp.ContentLength;
                        using (Stream rs = resp.GetResponseStream())
                        using (FileStream fs = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None))
                        using (System.Security.Cryptography.SHA256 sha = System.Security.Cryptography.SHA256.Create())
                        {
                            byte[] buf = new byte[65536];
                            long got = 0;
                            int n, lastPct = -1;
                            while ((n = rs.Read(buf, 0, buf.Length)) > 0)
                            {
                                if (cancelled != null && cancelled()) { bad = "Cancelled"; break; }
                                got += n;
                                if (got > 300L * 1024 * 1024) { bad = "The download is far bigger than expected"; break; }
                                fs.Write(buf, 0, n);
                                sha.TransformBlock(buf, 0, n, null, 0);
                                if (total > 0 && progress != null)
                                {
                                    int pct = (int)Math.Min(100L, got * 100L / total);
                                    if (pct != lastPct) { lastPct = pct; progress(pct); }
                                }
                            }
                            if (bad == null)
                            {
                                sha.TransformFinalBlock(new byte[0], 0, 0);
                                hex = BitConverter.ToString(sha.Hash).Replace("-", "").ToLowerInvariant();
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { bad = ex.Message; }
            if (bad == null) bad = Validate(dest, r.Sha256, hex);
            if (bad != null)
            {
                try { if (File.Exists(dest)) File.Delete(dest); } catch (Exception) { }
                error = bad;
                return null;
            }
            return dest;
        }

        // null = fine, otherwise what is wrong with the downloaded file.
        static string Validate(string file, string wantSha, string gotSha)
        {
            try
            {
                FileInfo fi = new FileInfo(file);
                if (!fi.Exists || fi.Length < 100 * 1024) return "The downloaded file is too small to be the program";
                using (FileStream fs = File.OpenRead(file))
                {
                    if (fs.ReadByte() != 'M' || fs.ReadByte() != 'Z') return "The downloaded file is not a Windows program";
                }
                if (!string.IsNullOrEmpty(wantSha) && gotSha != null && wantSha != gotSha) return "The download is corrupt (checksum does not match)";
                return null;
            }
            catch (Exception ex) { return ex.Message; }
        }

        // UI thread, only after Download worked. A running exe can be renamed but not overwritten: this one becomes .old, the new one takes its place
        // (and the old one is put back if that fails).
        public static bool Install(string file, out string error)
        {
            error = null;
            string old = ExePath + ".old";
            try
            {
                if (File.Exists(old)) File.Delete(old);
                File.Move(ExePath, old);
                try { File.Move(file, ExePath); }
                catch (Exception ex2)
                {
                    try { File.Move(old, ExePath); } catch (Exception) { }
                    error = ex2.Message;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // Starts the new exe in a few seconds, once this process has gone (the single-copy check would otherwise just wake this one up).
        public static void RestartSoon()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c ping -n 4 127.0.0.1 >nul & start \"\" \"" + ExePath + "\"");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.WorkingDirectory = Path.GetDirectoryName(ExePath);
                Process.Start(psi);
            }
            catch (Exception ex) { Log.Write("Restart after the update failed (start GameLauncher.exe yourself): " + ex.Message); }
        }
    }

    // ------------------------------------------------------------------ paths / log / theme

    static class Paths
    {
        // Writes go to name.tmp first and then replace the real file in one step, so a crash or power loss mid-save
        // can never leave a missing or half-written config / library / cover.
        public static void Commit(string tmp, string dest)
        {
            if (File.Exists(dest))
            {
                try { File.Replace(tmp, dest, null); return; }
                catch (Exception ex) { Log.Write("Atomic replace failed (" + ex.Message + "), using delete + move"); }
                File.Delete(dest);
            }
            File.Move(tmp, dest);
        }

        public static readonly string AppDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
        public static readonly string Shortcuts = Path.Combine(AppDir, "Shortcuts");
        public static readonly string Cache = Path.Combine(AppDir, "Cache");
        public static readonly string Covers = Path.Combine(Cache, "covers");
        public static readonly string Logos = Path.Combine(Cache, "logos");
        public static readonly string Config = Path.Combine(AppDir, "config.ini");
        public static readonly string Library = Path.Combine(AppDir, "library.json");
        public static readonly string LogFile = Path.Combine(AppDir, "log.txt");
        public static readonly string KeyTxt = Path.Combine(AppDir, "SteamGridDB-API.txt");
    }

    // Start with Windows. Everything is in the current user's own registry: no administrator rights, no scheduled task, no service.
    //  - One value under HKCU\...\Run starts the launcher when the user signs in. Windows starts Run items once the desktop has loaded,
    //    so the taskbar is already there; the launcher's own fullscreen window then covers it.
    //  - Together with it StartupDelayInMSec = 0 under HKCU\...\Explorer\Serialize. Without it Windows waits about 10 s after the desktop
    //    appears before it starts the startup apps of that user, so the launcher opens as soon as the desktop has loaded. The value belongs
    //    to Windows (it also applies to the user's other startup apps) and is only removed again if it is 0.
    //  - StartupApproved is the on / off flag that Task Manager > Startup apps writes. It is cleared when the user turns the switch on
    //    here, and is never touched by the start-up repair, so a launcher switched off in Task Manager stays off.
    static class AutoStart
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string ApprovedKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
        const string SerializeKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize";
        const string Name = "GameLauncher";
        const string DelayName = "StartupDelayInMSec";

        static string Command()
        {
            return "\"" + Application.ExecutablePath + "\"";
        }

        static string Stored()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    string v = (k == null) ? null : k.GetValue(Name) as string;
                    return v ?? "";
                }
            }
            catch (Exception) { return ""; }
        }

        public static bool Registered()
        {
            return string.Equals(Stored(), Command(), StringComparison.OrdinalIgnoreCase);
        }

        // After the user changed the switch (Settings or the setup wizard saved it). One switch does both things: the Run entry, and the removal
        // of Windows' startup delay, so the launcher opens as soon as the desktop has loaded.
        public static void Apply(Settings cfg)
        {
            bool on = cfg.StartWithWindows;
            try
            {
                SetRun(on);
                Log.Write("Start with Windows: " + (on ? "on (" + Command() + ")" : "off"));
            }
            catch (Exception ex) { Log.Write("Start with Windows: could not be " + (on ? "turned on" : "turned off") + " (" + ex.Message + ")"); }
            try
            {
                SetNoDelay(on);
                Log.Write("Windows startup delay: " + (on ? "removed (StartupDelayInMSec = 0, takes effect at the next sign-in)" : "back to normal"));
            }
            catch (Exception ex) { Log.Write("Windows startup delay: could not be changed (" + ex.Message + ")"); }
        }

        // At every start, only while the switch is on: if the stored path is missing or points to another place (the folder was moved or
        // renamed), point it at this copy; if there is no startup-delay value at all, add the 0 again. A delay the user set themselves, and
        // the on / off flag of Task Manager, are left alone.
        public static void Heal(Settings cfg)
        {
            if (cfg == null || !cfg.StartWithWindows) return;
            try
            {
                if (!Registered())
                {
                    using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RunKey))
                    {
                        if (k == null) return;
                        k.SetValue(Name, Command(), Microsoft.Win32.RegistryValueKind.String);
                    }
                    Log.Write("Start with Windows: the stored path was updated to " + Application.ExecutablePath);
                }
            }
            catch (Exception ex) { Log.Write("Start with Windows: could not update the stored path (" + ex.Message + ")"); }
            try
            {
                if (!DelayValueExists())
                {
                    SetNoDelay(true);
                    Log.Write("Windows startup delay: removed again (StartupDelayInMSec = 0, takes effect at the next sign-in)");
                }
            }
            catch (Exception ex) { Log.Write("Windows startup delay: could not be changed (" + ex.Message + ")"); }
        }

        static bool DelayValueExists()
        {
            using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(SerializeKey, false))
            {
                return k != null && k.GetValue(DelayName) != null;
            }
        }

        static void SetRun(bool on)
        {
            using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RunKey))
            {
                if (k == null) throw new InvalidOperationException("the Run key could not be opened");
                if (on) k.SetValue(Name, Command(), Microsoft.Win32.RegistryValueKind.String);
                else if (k.GetValue(Name) != null) k.DeleteValue(Name, false);
            }
            if (on)
            {
                try
                {
                    using (Microsoft.Win32.RegistryKey a = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(ApprovedKey, true))
                    {
                        if (a != null && a.GetValue(Name) != null) a.DeleteValue(Name, false);   // switched off in Task Manager earlier: the user now wants it on
                    }
                }
                catch (Exception) { }
            }
        }

        static void SetNoDelay(bool on)
        {
            if (on)
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(SerializeKey))
                {
                    if (k == null) throw new InvalidOperationException("the Serialize key could not be opened");
                    k.SetValue(DelayName, 0, Microsoft.Win32.RegistryValueKind.DWord);
                }
            }
            else
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(SerializeKey, true))
                {
                    if (k == null) return;
                    object v = k.GetValue(DelayName);
                    if (v is int && (int)v == 0) k.DeleteValue(DelayName, false);   // only our own value (0); a delay the user set themselves stays
                }
            }
        }
    }

    static class Log
    {
        static readonly object sync = new object();
        static int writes;
        public static bool Verbose;   // Debug=1 in config.ini: also log pad buttons and other chatty events

        public static bool TestOn;    // TestLog=1 in config.ini (Function test log): [check] PASS / WARN / FAIL lines plus [test] details

        public static void Test(string msg)
        {
            if (TestOn) Write("[test] " + msg);
        }

        // Function test log checklist: status is PASS (works), WARN (works, but look at it), FAIL (broken) or INFO (for your information).
        static int chkPass, chkWarn, chkFail;
        public static void CheckReset() { chkPass = 0; chkWarn = 0; chkFail = 0; }
        public static void Check(string status, string area, string detail)
        {
            if (!TestOn) return;
            lock (sync) { if (status == "PASS") chkPass++; else if (status == "WARN") chkWarn++; else if (status == "FAIL") chkFail++; }
            Write("[check] " + status + "  " + area + (string.IsNullOrEmpty(detail) ? "" : ": " + detail));
        }
        public static void CheckSummary()
        {
            if (!TestOn) return;
            Write("[check] ----  Result: " + chkPass.ToString(CultureInfo.InvariantCulture) + " passed, " + chkWarn.ToString(CultureInfo.InvariantCulture)
                + " warning(s), " + chkFail.ToString(CultureInfo.InvariantCulture) + " failed" + (chkFail == 0 ? " (nothing is broken)" : " (see the FAIL lines above)"));
        }

        public static void Debug(string msg)
        {
            if (Verbose) Write("[dbg] " + msg);
        }

        public static void Write(string msg)
        {
            try
            {
                lock (sync)
                {
                    if ((writes++ & 31) == 0) Trim();   // size check only now and then, not on every line
                    File.AppendAllText(Paths.LogFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + "  " + msg + "\r\n");
                }
            }
            catch { }
        }

        // Keep the newest ~96 KB instead of throwing the whole log away.
        static void Trim()
        {
            FileInfo fi = new FileInfo(Paths.LogFile);
            if (!fi.Exists || fi.Length < 256 * 1024) return;
            string all = File.ReadAllText(Paths.LogFile);
            int cut = all.IndexOf('\n', Math.Max(0, all.Length - 96 * 1024));
            File.WriteAllText(Paths.LogFile, cut >= 0 ? all.Substring(cut + 1) : "");
        }
    }

    static class Theme
    {
        // v2.28.0: Facebook-style palettes. Bg = the page, Surface = cards / header / dialogs, Surface2 = raised things (buttons, fields, hover).
        // These are plain fields that ApplyMode() rewrites (Dark / Light); every control reads them when it paints, so nothing else is cached.
        public static bool Light = false;
        public static Color Bg = Color.FromArgb(24, 25, 26);
        public static Color Surface = Color.FromArgb(36, 37, 38);
        public static Color Surface2 = Color.FromArgb(58, 59, 60);
        public static Color Text = Color.FromArgb(228, 230, 235);
        public static Color Muted = Color.FromArgb(176, 179, 184);
        public static Color Dim = Color.FromArgb(138, 141, 145);
        public static Color Hint = Color.FromArgb(158, 161, 166);   // secondary text on the panels (hint lines): between Dim and Muted
        public static Color Accent = Color.FromArgb(24, 119, 242);
        public static Color Field = Color.FromArgb(58, 59, 60);     // fill of the search pill
        public static Color Btn = Color.FromArgb(58, 59, 60);       // fill of the round header buttons / footer buttons
        public static Color BtnHover = Color.FromArgb(78, 79, 80);
        public static Color Bad = Color.FromArgb(255, 125, 125);    // error text
        public static Color Warn = Color.FromArgb(255, 190, 110);   // warning text
        public static readonly Color OnDark = Color.FromArgb(242, 245, 248);   // fixed light text for use on top of cover art (never changes with the mode)
        public static float TextScale = 1f;
        public static readonly string IconFont = PickIconFont();

        static string PickIconFont()
        {
            try
            {
                foreach (FontFamily f in FontFamily.Families)
                    if (f.Name == "Segoe Fluent Icons") return f.Name;
            }
            catch { }
            return "Segoe MDL2 Assets";
        }

        // The Windows "app mode" (Settings > Personalization > Colors): true when apps should be light. Dark when it cannot be read.
        public static bool SystemIsLight()
        {
            try
            {
                object v = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", null);
                if (v is int) return (int)v != 0;
            }
            catch { }
            return false;
        }

        // mode = "Dark" | "Light" | "System". Call it before ApplyAccent (the accent is fitted to the mode).
        public static void ApplyMode(string mode)
        {
            bool light = string.Equals(mode, "Light", StringComparison.OrdinalIgnoreCase)
                || (string.Equals(mode, "System", StringComparison.OrdinalIgnoreCase) && SystemIsLight());
            Light = light;
            if (light)
            {
                Bg = Color.FromArgb(240, 242, 245);
                Surface = Color.FromArgb(255, 255, 255);
                Surface2 = Color.FromArgb(228, 230, 235);
                Text = Color.FromArgb(5, 5, 5);
                Muted = Color.FromArgb(101, 103, 107);
                Dim = Color.FromArgb(138, 141, 145);
                Hint = Color.FromArgb(118, 121, 125);
                Field = Color.FromArgb(240, 242, 245);
                Btn = Color.FromArgb(228, 230, 235);
                BtnHover = Color.FromArgb(216, 218, 221);
                Bad = Color.FromArgb(200, 35, 45);
                Warn = Color.FromArgb(176, 100, 0);
            }
            else
            {
                Bg = Color.FromArgb(24, 25, 26);
                Surface = Color.FromArgb(36, 37, 38);
                Surface2 = Color.FromArgb(58, 59, 60);
                Text = Color.FromArgb(228, 230, 235);
                Muted = Color.FromArgb(176, 179, 184);
                Dim = Color.FromArgb(138, 141, 145);
                Hint = Color.FromArgb(158, 161, 166);
                Field = Color.FromArgb(58, 59, 60);
                Btn = Color.FromArgb(58, 59, 60);
                BtnHover = Color.FromArgb(78, 79, 80);
                Bad = Color.FromArgb(255, 125, 125);
                Warn = Color.FromArgb(255, 190, 110);
            }
        }

        // A thin line / hover wash that works on both themes: white on dark, black on light (a bit weaker, black shows more).
        public static Color Wash(int alpha)
        {
            if (Light) return Color.FromArgb(Math.Max(0, Math.Min(255, alpha * 55 / 100)), 0, 0, 0);
            return Color.FromArgb(Math.Max(0, Math.Min(255, alpha)), 255, 255, 255);
        }

        // Text / icon colour for something drawn ON the accent colour: black on a bright accent, white on a dark one.
        public static Color OnAccent
        {
            get
            {
                double l = 0.299 * Accent.R + 0.587 * Accent.G + 0.114 * Accent.B;
                return l > 140 ? Color.FromArgb(14, 17, 22) : Color.White;
            }
        }

        // On the light theme a very bright accent (cyan, mint, wallpaper colours) is darkened a little so it stays readable on white.
        static Color Fit(Color c)
        {
            if (!Light) return c;
            double l = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
            if (l <= 150) return c;
            return Mix(c, Color.FromArgb(0, 0, 0), (float)Math.Min(0.4, (l - 150) / 220.0));
        }

        public static GraphicsPath Round(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0.5f) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Color ParseColor(string hex, Color fallback)
        {
            try
            {
                hex = hex.Trim().TrimStart('#');
                if (hex.Length == 6)
                    return Color.FromArgb(Convert.ToInt32(hex.Substring(0, 2), 16), Convert.ToInt32(hex.Substring(2, 2), 16), Convert.ToInt32(hex.Substring(4, 2), 16));
            }
            catch { }
            return fallback;
        }

        // Blends a toward b (t = 0 gives a, t = 1 gives b).
        public static Color Mix(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        public static Color Lighten(Color c, float k)
        {
            return Color.FromArgb(c.R + (int)((255 - c.R) * k), c.G + (int)((255 - c.G) * k), c.B + (int)((255 - c.B) * k));
        }

        // The accent colour Windows is using (Settings > Personalization > Colors), brightened a little if it is very dark.
        public static Color WindowsAccent()
        {
            try
            {
                Color c = Color.Empty;
                object v = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM", "AccentColor", null);
                if (v is int) { int a = (int)v; c = Color.FromArgb(a & 0xFF, (a >> 8) & 0xFF, (a >> 16) & 0xFF); }
                else
                {
                    v = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM", "ColorizationColor", null);
                    if (v is int) { int a = (int)v; c = Color.FromArgb((a >> 16) & 0xFF, (a >> 8) & 0xFF, a & 0xFF); }
                }
                if (!c.IsEmpty)
                {
                    double l = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
                    return l < 110 ? Lighten(c, 0.4f) : c;
                }
            }
            catch { }
            return Color.FromArgb(24, 119, 242);
        }

        public static void ApplyAccent(string v)
        {
            Color c;
            if (string.Equals(v, "Wallpaper", StringComparison.OrdinalIgnoreCase) || string.Equals(v, "Windows", StringComparison.OrdinalIgnoreCase))
                c = Backdrop.Dominant.IsEmpty ? Color.FromArgb(24, 119, 242) : Backdrop.Dominant;
            else c = ParseColor(v, Color.FromArgb(24, 119, 242));
            Accent = Fit(c);
        }

        public static int ColorRef(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }
    }

    // Optional background picture, pre-scaled to the window and dimmed so tiles stay readable.
    static class Backdrop
    {
        static Bitmap src;
        static Bitmap img;
        static Size imgSize;
        public static int Dim = 1;
        public static Color Dominant = Color.Empty;   // dominant colour of the background picture (Empty = no picture or a grey one)

        static Color FromHsv(double h, double sat, double v)
        {
            double c = v * sat, hp = h / 60.0, x = c * (1 - Math.Abs(hp % 2 - 1)), m = v - c, r = 0, g = 0, b = 0;
            if (hp < 1) { r = c; g = x; }
            else if (hp < 2) { r = x; g = c; }
            else if (hp < 3) { g = c; b = x; }
            else if (hp < 4) { g = x; b = c; }
            else if (hp < 5) { r = x; b = c; }
            else { r = c; b = x; }
            return Color.FromArgb((int)((r + m) * 255), (int)((g + m) * 255), (int)((b + m) * 255));
        }

        // Most prominent hue of a small copy of the picture, made bright and saturated enough to work as an accent on the dark theme.
        static Color Compute(Bitmap t)
        {
            double[] ws = new double[36], rs = new double[36], gs = new double[36], bs = new double[36];
            for (int y = 0; y < t.Height; y++)
                for (int x = 0; x < t.Width; x++)
                {
                    Color c = t.GetPixel(x, y);
                    float l = c.GetBrightness(), sat = c.GetSaturation();
                    if (l < 0.12f || l > 0.92f || sat < 0.2f) continue;
                    double chroma = sat * (1.0 - Math.Abs(2.0 * l - 1.0));
                    int bin = ((int)(c.GetHue() / 10f)) % 36;
                    ws[bin] += chroma;
                    rs[bin] += c.R * chroma;
                    gs[bin] += c.G * chroma;
                    bs[bin] += c.B * chroma;
                }
            int best = -1;
            double bestScore = 0;
            for (int i = 0; i < 36; i++)
            {
                double sc = ws[i] + 0.5 * (ws[(i + 35) % 36] + ws[(i + 1) % 36]);
                if (sc > bestScore) { bestScore = sc; best = i; }
            }
            if (best < 0 || bestScore < 8.0) return Color.Empty;
            double w = 0, r = 0, g = 0, b = 0;
            for (int d = -1; d <= 1; d++)
            {
                int k = (best + d + 36) % 36;
                w += ws[k]; r += rs[k]; g += gs[k]; b += bs[k];
            }
            if (w <= 0) return Color.Empty;
            Color avg = Color.FromArgb((int)(r / w), (int)(g / w), (int)(b / w));
            int mx = Math.Max(avg.R, Math.Max(avg.G, avg.B)), mn = Math.Min(avg.R, Math.Min(avg.G, avg.B));
            double s = mx == 0 ? 0 : (mx - mn) / (double)mx;
            return FromHsv(avg.GetHue(), Math.Max(0.55, Math.Min(1.0, s)), 0.92);
        }

        public static Color DominantOfFile(string file)
        {
            try
            {
                using (Image i = Image.FromFile(file))
                using (Bitmap t = new Bitmap(i, 48, 48))
                    return Compute(t);
            }
            catch { return Color.Empty; }
        }

        public static void Load(string file)
        {
            Dominant = Color.Empty;
            if (src != null) { src.Dispose(); src = null; }
            Rebuild();
            if (string.IsNullOrEmpty(file)) return;
            try
            {
                using (Image i = Image.FromFile(file))
                {
                    float k = Math.Min(1f, 2560f / i.Width);
                    src = new Bitmap(i, Math.Max(1, (int)(i.Width * k)), Math.Max(1, (int)(i.Height * k)));
                }
                using (Bitmap t = new Bitmap(src, 48, 48)) Dominant = Compute(t);
                Log.Write("Background loaded: " + Path.GetFileName(file) + (Dominant.IsEmpty ? "" : " (dominant colour #" + Dominant.R.ToString("X2") + Dominant.G.ToString("X2") + Dominant.B.ToString("X2") + ")"));
            }
            catch (Exception ex) { Log.Write("Background load failed: " + ex.Message); src = null; }
        }

        public static void Rebuild()
        {
            if (img != null) { img.Dispose(); img = null; }
        }

        // Dark background tinted with the accent colour: used whenever there is no background picture.
        // dim = the Background dimming setting (0 Light = stronger tint, 1 Medium, 2 Strong = calmer tint).
        public static void DrawAccent(Graphics g, Rectangle r, Color accent, int dim)
        {
            if (r.Width < 2 || r.Height < 2) return;
            float k = dim <= 0 ? 1.25f : (dim == 1 ? 1.0f : 0.7f);
            float tint = Theme.Light ? 0.05f : AccentTint;
            Color c1 = Theme.Mix(Theme.Bg, accent, Math.Min(0.5f, tint * k));
            Color c2 = Theme.Mix(Theme.Bg, accent, Math.Min(0.5f, tint * 0.3f * k));
            using (LinearGradientBrush lb = new LinearGradientBrush(r, c1, c2, 55f))
                g.FillRectangle(lb, r);
            // a soft glow from the top, so the colour does not look like a flat fill
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(r.X - r.Width * 0.2f, r.Y - r.Height * 0.7f, r.Width * 1.4f, r.Height * 1.5f);
                using (PathGradientBrush pb = new PathGradientBrush(gp))
                {
                    pb.CenterColor = Color.FromArgb(Math.Min(255, (int)((Theme.Light ? 16 : 34) * k)), accent);
                    pb.SurroundColors = new Color[] { Color.FromArgb(0, accent) };
                    g.FillPath(pb, gp);
                }
            }
        }

        // How strongly the accent colour tints the background when there is no picture (0 = plain dark, 0.5 = very colourful).
        const float AccentTint = 0.10f;   // v2.28.0: was 0.40; the Facebook-style page is a calm grey with only a hint of the accent
        static int builtAccent;
        static bool builtLight;

        static void Build(Size sz)
        {
            int acc = Theme.Accent.ToArgb();
            if (img != null && imgSize == sz && builtLight == Theme.Light && (src != null || builtAccent == acc)) return;
            if (img != null) img.Dispose();
            img = new Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppPArgb);
            imgSize = sz;
            builtAccent = acc;
            builtLight = Theme.Light;
            ver++;
            using (Graphics g = Graphics.FromImage(img))
            {
                g.Clear(Theme.Bg);
                if (src == null)
                {
                    DrawAccent(g, new Rectangle(0, 0, sz.Width, sz.Height), Theme.Accent, Dim);
                    return;
                }
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                float da = sz.Width / (float)sz.Height, sa = src.Width / (float)src.Height;
                RectangleF r;
                if (sa > da) { float w = src.Height * da; r = new RectangleF((src.Width - w) / 2f, 0, w, src.Height); }
                else { float h = src.Width / da; r = new RectangleF(0, (src.Height - h) / 2f, src.Width, h); }
                g.DrawImage(src, new RectangleF(0, 0, sz.Width, sz.Height), r, GraphicsUnit.Pixel);
                int a = Dim <= 0 ? 140 : (Dim == 1 ? 188 : 226);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(a, Theme.Bg))) g.FillRectangle(b, 0, 0, sz.Width, sz.Height);
            }
        }

        // Soft fades at the top and bottom edges of the game list: the background (without tiles) is laid over the tiles with a
        // gradient from opaque to transparent, so artwork scrolling off melts into the header / footer instead of being cut by a hard line.
        class FadeStrip
        {
            public Bitmap Bmp;
            public int W, H, Bg, Ver, Y, Solid;
            public Point O;
            public bool Pic;
        }
        static readonly FadeStrip fadeTop = new FadeStrip();
        static readonly FadeStrip fadeBottom = new FadeStrip();
        static int ver;
        static bool fadeFailLogged;

        public static void PaintFade(Graphics g, Control c, int h, float strength, bool bottom, int solid)
        {
            if (strength <= 0.01f || h < 2) return;
            Form f = c.FindForm();
            if (f == null) return;
            int w = c.Width;
            h = Math.Min(h, c.Height);
            if (w < 1 || h < 2) return;
            solid = Math.Max(0, Math.Min(solid, h - 2));   // length of the fully opaque part at the outer edge (the clean band behind the footer)
            bool pic = f.ClientSize.Width >= 1 && f.ClientSize.Height >= 1;   // always true now: with no picture the background is the accent-colour gradient
            if (pic) Build(f.ClientSize);
            Point o = (c == f) ? Point.Empty : f.PointToClient(c.PointToScreen(Point.Empty));
            int y0 = bottom ? c.Height - h : 0;          // where the strip sits inside the control
            int bgArgb = Theme.Bg.ToArgb();
            FadeStrip fs = bottom ? fadeBottom : fadeTop;
            if (fs.Bmp == null || fs.W != w || fs.H != h || fs.Y != y0 || fs.Solid != solid || fs.O != o || fs.Ver != ver || fs.Bg != bgArgb || fs.Pic != pic)
            {
                if (fs.Bmp != null) { fs.Bmp.Dispose(); fs.Bmp = null; }
                Bitmap bmp = null;
                try
                {
                    bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
                    using (Graphics bg = Graphics.FromImage(bmp))
                    {
                        if (pic) bg.DrawImage(img, new Rectangle(0, 0, w, h), o.X, o.Y + y0, w, h, GraphicsUnit.Pixel);
                        else bg.Clear(Theme.Bg);
                    }
                    BitmapData d = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
                    try
                    {
                        int stride = d.Stride;
                        byte[] buf = new byte[Math.Abs(stride) * h];
                        Marshal.Copy(d.Scan0, buf, 0, buf.Length);
                        float ramp = Math.Max(1f, h - 1 - solid);
                        for (int y = 0; y < h; y++)
                        {
                            float t = Math.Min(1f, y / ramp);         // bottom strip: transparent at its top, opaque for the last "solid" px
                            if (!bottom) t = 1f - t;                  // top strip: opaque at its top edge, transparent at its bottom
                            float k = t * t * (3f - 2f * t);          // smooth ramp
                            int row = y * stride;
                            for (int x = 0; x < w; x++)
                            {
                                int i = row + x * 4;
                                buf[i] = (byte)(buf[i] * k + 0.5f);
                                buf[i + 1] = (byte)(buf[i + 1] * k + 0.5f);
                                buf[i + 2] = (byte)(buf[i + 2] * k + 0.5f);
                                buf[i + 3] = (byte)(buf[i + 3] * k + 0.5f);
                            }
                        }
                        Marshal.Copy(buf, 0, d.Scan0, buf.Length);
                    }
                    finally { bmp.UnlockBits(d); }
                }
                catch (Exception ex)
                {
                    if (bmp != null) bmp.Dispose();
                    if (!fadeFailLogged) { fadeFailLogged = true; Log.Write("Edge fade failed (the soft fade is skipped): " + ex.Message); }
                    return;
                }
                fs.Bmp = bmp; fs.W = w; fs.H = h; fs.Y = y0; fs.Solid = solid; fs.O = o; fs.Ver = ver; fs.Bg = bgArgb; fs.Pic = pic;
            }
            if (strength >= 0.99f)
            {
                // full strength: a plain 1:1 copy (the image-attributes path is several times slower)
                InterpolationMode prevIm = g.InterpolationMode;
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(fs.Bmp, new Rectangle(0, y0, fs.W, fs.H), 0, 0, fs.W, fs.H, GraphicsUnit.Pixel);
                g.InterpolationMode = prevIm;
                return;
            }
            using (ImageAttributes ia = new ImageAttributes())
            {
                ColorMatrix cm = new ColorMatrix();
                cm.Matrix33 = strength;
                ia.SetColorMatrix(cm);
                ia.SetWrapMode(WrapMode.TileFlipXY);
                g.DrawImage(fs.Bmp, new Rectangle(0, y0, fs.W, fs.H), 0, 0, fs.W, fs.H, GraphicsUnit.Pixel, ia);
            }
        }

        public const int HeaderPx = 64;   // v2.28.0: height of the header bar at 100 % scale (was 76)

        // Paint() and then the solid header bar over the part of this control that lies in the top HeaderPx of the window: Surface colour and one thin
        // line on its bottom edge. The header buttons, search box and tabs call this instead of Paint() so they sit on the bar, not on the page.
        public static void PaintBar(Graphics g, Control c)
        {
            Paint(g, c);
            Form f = c.FindForm();
            if (f == null || f.ClientSize.Width < 1 || f.ClientSize.Height < 1) return;
            float sc = Native.Dpi(c) / 96f;
            int hh = (int)(HeaderPx * sc);
            int oy = (c == f) ? 0 : f.PointToClient(c.PointToScreen(Point.Empty)).Y;
            int h = Math.Min(hh - oy, c.Height);
            if (h <= 0) return;
            using (SolidBrush b = new SolidBrush(Theme.Surface)) g.FillRectangle(b, 0, 0, c.Width, h);
            int ly = hh - oy - 1;
            if (ly >= 0 && ly < c.Height)
                using (Pen pen = new Pen(Theme.Wash(40), 1f)) g.DrawLine(pen, 0, ly, c.Width, ly);
        }

        public static void Paint(Graphics g, Control c)
        {
            Form f = c.FindForm();
            if (f == null || f.ClientSize.Width < 1 || f.ClientSize.Height < 1) { g.Clear(Theme.Bg); return; }
            Build(f.ClientSize);
            Point o = (c == f) ? Point.Empty : f.PointToClient(c.PointToScreen(Point.Empty));
            CompositingMode oldMode = g.CompositingMode;
            g.CompositingMode = CompositingMode.SourceCopy;   // the picture is fully opaque: a plain copy is much cheaper than alpha blending
            g.DrawImage(img, new Rectangle(0, 0, c.Width, c.Height), o.X, o.Y, c.Width, c.Height, GraphicsUnit.Pixel);
            g.CompositingMode = oldMode;
        }
    }

    // Short UI sounds synthesised in memory (no files). Used by the Settings dialog; turn off with Sounds=0 in config.ini.
    static class Sfx
    {
        public static bool Enabled = false;
        static System.Media.SoundPlayer nav, ok, back, edge;
        static bool ready;

        static byte[] Wav(double f1, double f2, int durMs, double vol)
        {
            int rate = 22050, n = rate * durMs / 1000, dataLen = n * 2;
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter w = new BinaryWriter(ms))
            {
                w.Write(Encoding.ASCII.GetBytes("RIFF"));
                w.Write(36 + dataLen);
                w.Write(Encoding.ASCII.GetBytes("WAVE"));
                w.Write(Encoding.ASCII.GetBytes("fmt "));
                w.Write(16);
                w.Write((short)1);
                w.Write((short)1);
                w.Write(rate);
                w.Write(rate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(Encoding.ASCII.GetBytes("data"));
                w.Write(dataLen);
                double phase = 0;
                for (int i = 0; i < n; i++)
                {
                    double p = i / (double)n;
                    phase += 2 * Math.PI * (f1 + (f2 - f1) * p) / rate;
                    double env = Math.Min(1.0, i / (rate * 0.003)) * Math.Pow(1.0 - p, 2.0);
                    w.Write((short)(Math.Sin(phase) * env * vol * 32767));
                }
                w.Flush();
                return ms.ToArray();
            }
        }

        static System.Media.SoundPlayer Make(double f1, double f2, int ms, double vol)
        {
            System.Media.SoundPlayer sp = new System.Media.SoundPlayer(new MemoryStream(Wav(f1, f2, ms, vol)));
            sp.Load();
            return sp;
        }

        public static void Warm()
        {
            if (ready || !Enabled) return;
            ready = true;
            try
            {
                nav = Make(1150, 950, 35, 0.22);
                ok = Make(900, 1400, 85, 0.28);
                back = Make(720, 460, 75, 0.25);
                edge = Make(240, 170, 60, 0.24);
            }
            catch (Exception ex) { Log.Write("Sound init failed: " + ex.Message); }
        }

        static void Play(System.Media.SoundPlayer p)
        {
            if (!Enabled) return;
            Warm();
            try { if (p != null) p.Play(); }
            catch { }
        }

        // Movement ticks: Windows plays only ONE sound per process at a time and PlaySound can stall the caller for a moment while it
        // swaps sounds, so a burst of key repeats used to cut ticks off and cost UI time. Now the UI thread only raises a flag; one
        // background thread plays a tick at most once per ~40 ms, so each one is heard in full and none is started while another is cut.
        static readonly AutoResetEvent tickSignal = new AutoResetEvent(false);
        static readonly object tickLock = new object();
        static Thread tickThread;

        public static void Tick()
        {
            if (!Enabled) return;
            Warm();
            lock (tickLock)
            {
                if (tickThread == null)
                {
                    tickThread = new Thread(TickLoop);
                    tickThread.IsBackground = true;
                    tickThread.Name = "Tick sound";
                    tickThread.Start();
                }
            }
            tickSignal.Set();
        }

        static void TickLoop()
        {
            while (true)
            {
                tickSignal.WaitOne();
                Play(nav);
                Thread.Sleep(40);   // a tick lasts 35 ms; a repeat that arrives meanwhile is played right after
            }
        }
        // v2.27.1: these three used to call PlaySound on the UI thread, which (see the note above Tick) can stall the caller for a moment: the
        // end-of-list thud is played while a key is held, i.e. in the middle of the scroll. They now play from the thread pool.
        static void PlayOff(System.Media.SoundPlayer p)
        {
            if (!Enabled || p == null) return;
            try { ThreadPool.QueueUserWorkItem(delegate { Play(p); }); }
            catch (Exception) { }
        }
        public static void Select() { Warm(); PlayOff(ok); }
        public static void Back() { Warm(); PlayOff(back); }
        public static void Edge() { Warm(); PlayOff(edge); }   // soft low thud: you are at the start / end of the list
    }

    static class Native
    {
        [DllImport("user32.dll")]
        static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

        // Paints a window and all its child windows right now, not at the next idle moment of the message loop.
        // Returns false if that did not work (the caller then falls back to Refresh).
        public static bool PaintNow(Control c)
        {
            try
            {
                if (c == null || c.IsDisposed || !c.IsHandleCreated) return false;
                return RedrawWindow(c.Handle, IntPtr.Zero, IntPtr.Zero, 0x0001 | 0x0004 | 0x0080 | 0x0100);   // INVALIDATE | ERASE | ALLCHILDREN | UPDATENOW
            }
            catch (Exception) { return false; }
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr processId);
        [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
        [DllImport("user32.dll")] static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool attach);
        [DllImport("user32.dll")] static extern bool BringWindowToTop(IntPtr hWnd);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int cmd);
        [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr hWnd, int cmd);
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr hWnd);

        [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
        [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint ms);

        // 1 ms system timer resolution while the launcher runs, so the scroll timer can tick at the monitor refresh rate instead of every ~15.6 ms.
        public static void HighResTimer(bool on)
        {
            try { if (on) timeBeginPeriod(1); else timeEndPeriod(1); }
            catch { }
        }

        public static bool IsForeground(IntPtr h) { return h != IntPtr.Zero && GetForegroundWindow() == h; }

        delegate bool EnumWindowsProc(IntPtr h, IntPtr l);
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumWindowsProc cb, IntPtr l);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern int GetWindowTextLength(IntPtr h);
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint cmd);
        [DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")] static extern uint GetWindowPid(IntPtr h, out uint pid);

        // Minimizes (without stealing focus) every visible, titled, top-level window that belongs to one of the named programs.
        // done counts how often each window was minimized already (at most 3, so a window you open yourself is not fought forever).
        // seen caches process names per pid between calls (looking a name up is the costly part). Returns the names of the programs whose windows were minimized, or null when nothing was.
        public static string MinimizeWindowsOf(HashSet<string> names, Dictionary<IntPtr, int> done, Dictionary<uint, string> seen, int selfPid)
        {
            List<string> hit = new List<string>();
            if (done.Count > 200) done.Clear();
            if (seen.Count > 400) seen.Clear();
            EnumWindows(delegate(IntPtr h, IntPtr l)
            {
                try
                {
                    int count;
                    if (done.TryGetValue(h, out count) && count >= 3) return true;
                    if (!IsWindowVisible(h) || IsIconic(h)) return true;
                    if (GetWindow(h, 4) != IntPtr.Zero) return true;      // GW_OWNER: a dialog owned by another window
                    if (GetWindowTextLength(h) == 0) return true;
                    uint pid;
                    GetWindowPid(h, out pid);
                    if (pid == 0 || pid == (uint)selfPid) return true;
                    string name;
                    if (!seen.TryGetValue(pid, out name))
                    {
                        name = null;
                        try { using (Process p = Process.GetProcessById((int)pid)) name = p.ProcessName; }
                        catch (Exception) { }
                        seen[pid] = name;
                    }
                    if (name == null || !names.Contains(name)) return true;
                    // v2.40.1: posted, not waited for (a busy or hung launcher window must not freeze this launcher). 7 = SW_SHOWMINNOACTIVE.
                    if (ShowWindowAsync(h, 7))
                    {
                        done[h] = count + 1;
                        hit.Add(name);
                    }
                    else
                    {
                        done[h] = 3;   // refused (usually: that launcher runs as administrator and this one does not), so do not try again
                        Log.Debug("Hide launcher windows: Windows refused to minimize a " + name + " window (is it running as administrator?)");
                    }
                }
                catch (Exception) { }
                return true;
            }, IntPtr.Zero);
            return hit.Count == 0 ? null : string.Join(", ", hit.ToArray());
        }

        // Windows refuses a plain SetForegroundWindow from a window that is not already in front (e.g. right after the intro
        // video closed). Briefly sharing the input queue of the current foreground window is the standard way around that.
        public static bool ForceForeground(IntPtr h)
        {
            try
            {
                if (IsIconic(h)) ShowWindow(h, 9);   // SW_RESTORE
                IntPtr fg = GetForegroundWindow();
                uint fgThread = fg == IntPtr.Zero ? 0 : GetWindowThreadProcessId(fg, IntPtr.Zero);
                uint me = GetCurrentThreadId();
                bool attached = fgThread != 0 && fgThread != me && AttachThreadInput(me, fgThread, true);
                BringWindowToTop(h);
                SetForegroundWindow(h);
                if (attached) AttachThreadInput(me, fgThread, false);
            }
            catch (Exception ex) { Log.Write("ForceForeground failed: " + ex.Message); }
            return IsForeground(h);
        }

        [DllImport("user32.dll")]
        static extern uint GetDpiForWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern uint GetDpiForSystem();

        static int SystemDpi()
        {
            try { uint d = GetDpiForSystem(); if (d >= 72 && d <= 480) return (int)d; }
            catch { }
            try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) { int d = (int)Math.Round(g.DpiX); if (d >= 72 && d <= 480) return d; } }
            catch { }
            return 96;
        }

        // The DPI the window is really drawn at. WinForms' own DeviceDpi can stay at 96 here (e.g. after the Windows scale was
        // changed without signing out again), while text is already drawn at the new scale: that made the layout cramped.
        // Windows that already have a handle ask Windows directly; a window that is not shown yet uses the last value seen.
        static int lastDpi = SystemDpi();
        public static int Dpi(Control c)
        {
            try
            {
                if (c != null && c.IsHandleCreated)
                {
                    uint d = GetDpiForWindow(c.Handle);
                    if (d >= 72 && d <= 480) { lastDpi = (int)d; return (int)d; }
                }
            }
            catch { }      // older Windows without GetDpiForWindow, or a call from another thread
            return lastDpi;
        }

        // No Windows open / close animation for this window (silently ignored where it does not exist). The zoom / fade that Windows plays
        // when a window appears or goes away can look like a flash when menus are opened and closed fast.
        public static void NoTransitions(Form f)
        {
            try
            {
                int on = 1;
                DwmSetWindowAttribute(f.Handle, 3, ref on, 4);   // DWMWA_TRANSITIONS_FORCEDISABLED
            }
            catch { }
        }

        // Dark title bar + matching caption colour on Windows 11 (silently ignored elsewhere).
        public static void StyleWindow(Form f)
        {
            try
            {
                int on = Theme.Light ? 0 : 1;   // v2.28.0: dark title bar only in the dark theme
                DwmSetWindowAttribute(f.Handle, 20, ref on, 4);
                int cap = Theme.ColorRef(Theme.Surface);   // v2.28.0: the title bar has the colour of the header bar under it
                DwmSetWindowAttribute(f.Handle, 35, ref cap, 4);
                int txt = Theme.ColorRef(Theme.Text);
                DwmSetWindowAttribute(f.Handle, 36, ref txt, 4);
            }
            catch { }
        }
    }

    // ------------------------------------------------------------------ controller button glyphs
    // The pictures used for controller buttons (hint bar, LB / RB tab badges, hint lines in dialogs, setup wizard) and the names used in texts.
    // The program always thinks in Xbox / XInput names: A = bottom button, B = right, X = left, Y = top. A glyph set only changes how a
    // button is SHOWN, never what it does:
    //   Minimal      plain grey buttons, no colour (A B X Y, LB RB LT RT, Start, Back)
    //   Xbox         A green, B red, X blue, Y yellow (the look of every earlier version)
    //   PlayStation  Cross, Circle, Square, Triangle drawn as shapes in their colours, L1 R1 L2 R2, Options, Create
    //   Nintendo     the Nintendo layout: letters follow the button positions like on a Switch pad (bottom = B, right = A, left = Y, top = X),
    //                L R ZL ZR, + and -
    // Callers pass the logical Xbox name ("A", "LB", "Start" ...); anything else (Enter, Esc, D-pad ...) is shown as it is.
    static class Glyphs
    {
        public const int Minimal = 0, Xbox = 1, PlayStation = 2, Nintendo = 3;
        public static readonly string[] Names = { "Minimal", "Xbox", "PlayStation", "Nintendo" };
        public static int Style = Xbox;     // the set in use everywhere in the main window (MainForm copies Settings.GlyphSet here)

        static readonly string[] EntrySep = { "     " };   // hint lines: entries are separated by five spaces, a key and its label by two
        static readonly string[] KeySep = { " / " };

        static int Fix(int s) { return (s < 0 || s >= Names.Length) ? Xbox : s; }

        public static int FromName(string v)
        {
            if (v == null) return Xbox;
            v = v.Trim();
            for (int i = 0; i < Names.Length; i++)
                if (string.Equals(Names[i], v, StringComparison.OrdinalIgnoreCase)) return i;
            if (string.Equals(v, "PS", StringComparison.OrdinalIgnoreCase)) return PlayStation;
            if (string.Equals(v, "Switch", StringComparison.OrdinalIgnoreCase)) return Nintendo;
            return Xbox;
        }

        public static string NameOf(int style) { return Names[Fix(style)]; }

        public static bool IsFace(string key) { return key == "A" || key == "B" || key == "X" || key == "Y"; }

        // The letter that names the button in this position. Nintendo swaps A with B and X with Y.
        static string FaceName(string key, int style)
        {
            if (style == Nintendo)
            {
                switch (key)
                {
                    case "A": return "B";
                    case "B": return "A";
                    case "X": return "Y";
                    case "Y": return "X";
                }
            }
            return key;
        }

        // Text that goes inside a button picture ("L1", "ZR", "+" ...). Several keys joined with " / " are handled one by one.
        public static string Display(string key, int style)
        {
            style = Fix(style);
            if (key == null) return "";
            if (key.IndexOf(" / ", StringComparison.Ordinal) >= 0)
            {
                string[] parts = key.Split(KeySep, StringSplitOptions.None);
                for (int i = 0; i < parts.Length; i++) parts[i] = Display(parts[i], style);
                return string.Join(" / ", parts);
            }
            if (IsFace(key)) return FaceName(key, style);
            switch (style)
            {
                case PlayStation:
                    switch (key)
                    {
                        case "LB": return "L1";
                        case "RB": return "R1";
                        case "LT": return "L2";
                        case "RT": return "R2";
                        case "Start": return "Options";
                        case "Back": return "Create";
                    }
                    break;
                case Nintendo:
                    switch (key)
                    {
                        case "LB": return "L";
                        case "RB": return "R";
                        case "LT": return "ZL";
                        case "RT": return "ZR";
                        case "Start": return "+";
                        case "Back": return "\u2212";
                    }
                    break;
            }
            return key;
        }

        // The same button as a word, for sentences ("Cross", "Minus" ...).
        public static string Text(string key, int style)
        {
            style = Fix(style);
            if (key == null) return "";
            if (style == PlayStation && IsFace(key))
            {
                switch (key)
                {
                    case "A": return "Cross";
                    case "B": return "Circle";
                    case "X": return "Square";
                    default: return "Triangle";
                }
            }
            if (style == Nintendo)
            {
                if (key == "Start") return "Plus";
                if (key == "Back") return "Minus";
            }
            return Display(key, style);
        }

        public static string Text(string key) { return Text(key, Style); }

        // "Hold Back + Start, or Ctrl + Alt + Q, for 1.5 s during a game" with the button names of the given set.
        public static string ExitHint(int style)
        {
            return "Hold " + Text("Back", style) + " + " + Text("Start", style) + ", or Ctrl + Alt + Q, for 1.5 s during a game";
        }

        // Face-button colour for the sets that have colours (Xbox, PlayStation). key is the logical (Xbox) name.
        static bool FaceTint(string key, int style, out Color c)
        {
            c = Color.Empty;
            if (style == Xbox)
            {
                switch (key)
                {
                    case "A": c = Color.FromArgb(96, 196, 108); return true;
                    case "B": c = Color.FromArgb(224, 90, 90); return true;
                    case "X": c = Color.FromArgb(88, 148, 236); return true;
                    case "Y": c = Color.FromArgb(236, 196, 70); return true;
                }
            }
            else if (style == PlayStation)
            {
                switch (key)
                {
                    case "A": c = Color.FromArgb(118, 160, 232); return true;   // Cross
                    case "B": c = Color.FromArgb(238, 104, 116); return true;   // Circle
                    case "X": c = Color.FromArgb(228, 148, 204); return true;   // Square
                    case "Y": c = Color.FromArgb(88, 204, 164); return true;    // Triangle
                }
            }
            return false;
        }

        static float TextW(Graphics g, string s, Font f)
        {
            return g.MeasureString(s, f, 100000, StringFormat.GenericTypographic).Width;
        }

        public static float KeyD(Graphics g, Font keyFont, float sc) { return Math.Max(22f * sc, keyFont.GetHeight(g) + 6f * sc); }

        // Width of one button picture: face buttons are round (d wide), everything else is a pill that fits its text.
        public static float KeyWidth(Graphics g, string key, Font f, float d, float sc, int style)
        {
            if (string.IsNullOrEmpty(key)) return 0f;
            if (IsFace(key)) return d;
            return Math.Max(d, TextW(g, Display(key, Fix(style)), f) + 16f * sc);
        }

        // Draws one button picture into r (r.Width from KeyWidth, r.Height = KeyD).
        public static void DrawKey(Graphics g, string key, RectangleF r, Font f, int style)
        {
            style = Fix(style);
            bool face = IsFace(key);
            Color tint = Color.Empty;
            if (face) FaceTint(key, style, out tint);
            bool shape = face && style == PlayStation;
            bool hasBorder = true;
            Color fill, border, ink;
            if (face && style == Xbox) { fill = tint; border = Color.Empty; hasBorder = false; ink = Color.FromArgb(14, 17, 22); }
            else if (face && style == Nintendo) { fill = Color.FromArgb(232, 234, 238); border = Color.Empty; hasBorder = false; ink = Color.FromArgb(30, 34, 42); }
            else if (face && style == Minimal) { fill = Color.FromArgb(235, 62, 70, 84); border = Theme.Wash(80); ink = Theme.OnDark; }
            else if (shape) { fill = Color.FromArgb(235, 44, 50, 62); border = Theme.Wash(90); ink = Theme.OnDark; }
            else { fill = Color.FromArgb(235, Theme.Surface2); border = Theme.Wash(60); ink = Theme.Text; }

            SmoothingMode oldSm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.Round(r, r.Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                if (hasBorder)
                {
                    using (Pen pen = new Pen(border, 1f)) g.DrawPath(pen, p);
                }
            }
            if (shape) DrawShape(g, key, r, tint);
            else
            {
                using (StringFormat sf = new StringFormat(StringFormat.GenericTypographic))
                using (SolidBrush tb = new SolidBrush(ink))
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(Display(key, style), f, tb, r, sf);
                }
            }
            g.SmoothingMode = oldSm;
        }

        // PlayStation face buttons are drawn as shapes (no font needed): A = Cross, B = Circle, X = Square, Y = Triangle.
        static void DrawShape(Graphics g, string key, RectangleF r, Color c)
        {
            float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f;
            float s = r.Height * 0.2f;
            float pw = Math.Max(1.4f, r.Height * 0.085f);
            using (Pen pen = new Pen(c, pw))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                switch (key)
                {
                    case "A":
                        g.DrawLine(pen, cx - s, cy - s, cx + s, cy + s);
                        g.DrawLine(pen, cx - s, cy + s, cx + s, cy - s);
                        break;
                    case "B":
                        g.DrawEllipse(pen, cx - s * 1.1f, cy - s * 1.1f, s * 2.2f, s * 2.2f);
                        break;
                    case "X":
                        g.DrawRectangle(pen, cx - s, cy - s, s * 2f, s * 2f);
                        break;
                    default:
                        g.DrawPolygon(pen, new PointF[] { new PointF(cx, cy - s * 1.2f), new PointF(cx + s * 1.15f, cy + s * 0.85f), new PointF(cx - s * 1.15f, cy + s * 0.85f) });
                        break;
                }
            }
        }

        static void ParseEntry(string part, out string key, out string label)
        {
            string p = part.Trim();
            int sp = p.IndexOf("  ", StringComparison.Ordinal);
            key = sp > 0 ? p.Substring(0, sp) : "";
            label = sp > 0 ? p.Substring(sp).Trim() : p;
        }

        static float SlashW(Graphics g, Font lf, float sc) { return TextW(g, "/", lf) + 8f * sc; }

        // Width of a hint line such as "A  Select     B  Back" drawn with DrawHint (keys as pictures, then their labels).
        // A key part like "Enter / A" is drawn as two pictures with a slash between them.
        public static float MeasureHint(Graphics g, string hint, Font lf, Font kf, float sc, int style)
        {
            if (string.IsNullOrEmpty(hint)) return 0f;
            style = Fix(style);
            float d = KeyD(g, kf, sc);
            string[] parts = hint.Split(EntrySep, StringSplitOptions.RemoveEmptyEntries);
            float total = 0f;
            for (int i = 0; i < parts.Length; i++)
            {
                string key, label;
                ParseEntry(parts[i], out key, out label);
                float kw = 0f;
                if (key.Length > 0)
                {
                    string[] ks = key.Split(KeySep, StringSplitOptions.None);
                    for (int j = 0; j < ks.Length; j++)
                    {
                        if (j > 0) kw += SlashW(g, lf, sc);
                        kw += KeyWidth(g, ks[j], kf, d, sc, style);
                    }
                }
                total += kw + (kw > 0f ? 6f * sc : 0f) + TextW(g, label, lf);
                if (i < parts.Length - 1) total += 20f * sc;
            }
            return total;
        }

        // Draws a hint line starting at x, vertically centred on cy. lf = label font, kf = font inside the button pictures.
        public static void DrawHint(Graphics g, string hint, Font lf, Font kf, Color labelColor, float x, float cy, float sc, int style)
        {
            if (string.IsNullOrEmpty(hint)) return;
            style = Fix(style);
            float d = KeyD(g, kf, sc);
            string[] parts = hint.Split(EntrySep, StringSplitOptions.RemoveEmptyEntries);
            using (StringFormat sf = new StringFormat(StringFormat.GenericTypographic))
            using (SolidBrush lb = new SolidBrush(labelColor))
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;
                sf.FormatFlags |= StringFormatFlags.NoWrap;
                for (int i = 0; i < parts.Length; i++)
                {
                    string key, label;
                    ParseEntry(parts[i], out key, out label);
                    if (key.Length > 0)
                    {
                        string[] ks = key.Split(KeySep, StringSplitOptions.None);
                        for (int j = 0; j < ks.Length; j++)
                        {
                            if (j > 0)
                            {
                                float slw = SlashW(g, lf, sc);
                                g.DrawString("/", lf, lb, new RectangleF(x + 4f * sc, cy - d / 2f, slw, d), sf);
                                x += slw;
                            }
                            float kw = KeyWidth(g, ks[j], kf, d, sc, style);
                            DrawKey(g, ks[j], new RectangleF(x, cy - d / 2f, kw, d), kf, style);
                            x += kw;
                        }
                        x += 6f * sc;
                    }
                    float lw = TextW(g, label, lf);
                    g.DrawString(label, lf, lb, new RectangleF(x, cy - d / 2f, lw + 8f * sc, d), sf);
                    x += lw + 20f * sc;
                }
            }
        }
    }

    // ------------------------------------------------------------------ gamepad (XInput, polled on the UI thread)

    enum PadBtn { Up = 0, Down = 1, Left = 2, Right = 3, A = 4, B = 5, X = 6, Y = 7, LB = 8, RB = 9, Start = 10, Back = 11, LT = 12, RT = 13 }

    static class XInput
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct GamepadState { public ushort Buttons; public byte LT; public byte RT; public short LX; public short LY; public short RX; public short RY; }
        [StructLayout(LayoutKind.Sequential)]
        public struct State { public uint Packet; public GamepadState Pad; }

        [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
        static extern uint Get14(uint user, out State s);
        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")]
        static extern uint Get91(uint user, out State s);

        static int mode;   // 0 unknown, 1 = xinput1_4, 2 = xinput9_1_0, -1 = unavailable

        public static uint Get(int user, out State s)
        {
            s = new State();
            if (mode == 0 || mode == 1)
            {
                try
                {
                    uint r = Get14((uint)user, out s);
                    if (mode == 0) { mode = 1; Log.Write("XInput: using xinput1_4.dll"); }
                    return r;
                }
                catch (DllNotFoundException) { mode = 2; }
                catch (EntryPointNotFoundException) { mode = 2; }
            }
            if (mode == 2)
            {
                try
                {
                    uint r = Get91((uint)user, out s);
                    return r;
                }
                catch (DllNotFoundException) { mode = -1; Log.Write("XInput: no usable xinput dll, controller support off"); }
                catch (EntryPointNotFoundException) { mode = -1; Log.Write("XInput: no usable xinput dll, controller support off"); }
            }
            return 1167;   // ERROR_DEVICE_NOT_CONNECTED
        }
    }

    class PadInput
    {
        public bool Enabled = true;
        public Func<bool> Gate;
        public event Action<PadBtn> Pressed;
        public event Action<bool> ConnectionChanged;
        public event Action ExitHold;   // Back + Start held for 1.5 s (also raised while a game has focus)
        int holdTick;
        bool holdFired;
        readonly WinTimer timer = new WinTimer();
        readonly int[] nextRepeat = new int[16];
        int slot = -1;
        uint prev;

        public bool Connected { get { return slot >= 0; } }

        int anyDownTick;

        // True while any pad button is held (read fresh from XInput right now) or was held within the last ms milliseconds.
        // SteamEchoGuard uses it to tell a key / click that Steam Input adds on top of a pad button from real typing.
        public bool ActiveWithin(int ms)
        {
            int s = slot;
            if (s < 0) return false;
            int now = Environment.TickCount;
            try
            {
                XInput.State st;
                if (XInput.Get(s, out st) == 0)
                {
                    const int zone = 16000;
                    if ((st.Pad.Buttons & 0xF33F) != 0 || st.Pad.LT > 120 || st.Pad.RT > 120 || Math.Abs((int)st.Pad.LX) > zone || Math.Abs((int)st.Pad.LY) > zone)
                        anyDownTick = now | 1;
                }
            }
            catch (Exception) { }
            return anyDownTick != 0 && unchecked(now - anyDownTick) <= ms;
        }

        public PadInput()
        {
            timer.Interval = 1000;   // slow while no controller is connected; speeds up when one is
            timer.Tick += Poll;
        }

        public void Start() { timer.Start(); }
        public void Stop() { timer.Stop(); }

        void SetInterval(int ms)
        {
            if (timer.Interval != ms) timer.Interval = ms;
        }

        void SetSlot(int n)
        {
            bool was = slot >= 0;
            slot = n;
            prev = 0;
            bool now = slot >= 0;
            SetInterval(now ? 16 : 1000);
            if (was != now)
            {
                Log.Write(now ? "Controller connected (XInput slot " + n.ToString(CultureInfo.InvariantCulture) + ")" : "Controller disconnected");
                if (ConnectionChanged != null) ConnectionChanged(now);
            }
        }

        static void Bit(ref uint m, PadBtn b, bool on) { if (on) m |= 1u << (int)b; }

        void Poll(object sender, EventArgs e)
        {
            if (!Enabled) { if (slot >= 0) SetSlot(-1); SetInterval(2000); return; }
            XInput.State st;
            if (slot < 0)
            {
                for (int i = 0; i < 4; i++)
                    if (XInput.Get(i, out st) == 0) { SetSlot(i); break; }
                if (slot < 0) return;
            }
            if (XInput.Get(slot, out st) != 0) { SetSlot(-1); return; }

            const int dz = 16000;
            ushort b = st.Pad.Buttons;
            uint m = 0;
            Bit(ref m, PadBtn.Up, (b & 0x0001) != 0 || st.Pad.LY > dz);
            Bit(ref m, PadBtn.Down, (b & 0x0002) != 0 || st.Pad.LY < -dz);
            Bit(ref m, PadBtn.Left, (b & 0x0004) != 0 || st.Pad.LX < -dz);
            Bit(ref m, PadBtn.Right, (b & 0x0008) != 0 || st.Pad.LX > dz);
            Bit(ref m, PadBtn.Start, (b & 0x0010) != 0);
            Bit(ref m, PadBtn.Back, (b & 0x0020) != 0);
            Bit(ref m, PadBtn.LB, (b & 0x0100) != 0);
            Bit(ref m, PadBtn.RB, (b & 0x0200) != 0);
            Bit(ref m, PadBtn.A, (b & 0x1000) != 0);
            Bit(ref m, PadBtn.B, (b & 0x2000) != 0);
            Bit(ref m, PadBtn.X, (b & 0x4000) != 0);
            Bit(ref m, PadBtn.Y, (b & 0x8000) != 0);
            Bit(ref m, PadBtn.LT, st.Pad.LT > 120);
            Bit(ref m, PadBtn.RT, st.Pad.RT > 120);

            // Ignore the pad while another window (a running game) has focus.
            // (poll slowly while another window has focus: nothing to react to, and it saves battery)
            // Back + Start held together for 1.5 s (checked before the focus gate, so it also works over a game)
            if (m != 0) anyDownTick = Environment.TickCount | 1;   // read by SteamEchoGuard
            bool exitNow = false;
            if ((m & (1u << (int)PadBtn.Back)) != 0 && (m & (1u << (int)PadBtn.Start)) != 0)
            {
                if (holdTick == 0) { holdTick = Environment.TickCount | 1; holdFired = false; }
                else if (!holdFired && Environment.TickCount - holdTick >= AppInfo.ExitHoldMs) { holdFired = true; exitNow = true; }
            }
            else { holdTick = 0; holdFired = false; }

            bool active = Gate == null || Gate();
            SetInterval(active ? 16 : 250);
            if (!active) { prev = m; if (exitNow && ExitHold != null) ExitHold(); return; }

            int now = Environment.TickCount;
            uint fired = 0;
            for (int i = 0; i < 14; i++)
            {
                uint bit = 1u << i;
                bool down = (m & bit) != 0, was = (prev & bit) != 0;
                bool fire = false;
                if (down && !was) { fire = true; nextRepeat[i] = now + 400; }
                else if (down && was && i <= 3 && now - nextRepeat[i] >= 0) { fire = true; nextRepeat[i] = now + 110; }
                if (fire) fired |= bit;
            }
            // Remember the new state BEFORE raising events. A handler may open a modal dialog (nested message loop)
            // or call ShellExecute, and the timer keeps ticking inside that: with the old state still stored, a held A
            // looked like a brand-new press and hit the dialog (it opened and instantly closed) or launched twice.
            prev = m;
            if (exitNow && ExitHold != null) ExitHold();
            if (fired == 0 || Pressed == null) return;
            for (int i = 0; i < 14; i++)
                if ((fired & (1u << i)) != 0) Pressed((PadBtn)i);
        }
    }

    // Steam Input can turn a controller into keyboard keys and mouse clicks (its "desktop layout") while this launcher also reads the pad
    // itself, so one press arrives twice: a game starts twice, a menu opens and closes again ... Steam cannot be switched off from the
    // outside, so this filter ignores the echo instead: while Steam is running and a pad button is held (or was a moment ago), the
    // navigation keys and mouse clicks Windows delivers to this program are dropped. Typing letters / numbers, and a mouse used without
    // the pad, are never touched. Switch: BlockSteamInput in config.ini (Settings > Games and launchers).
    sealed class SteamEchoGuard : IMessageFilter
    {
        public bool Enabled = true;
        readonly PadInput pad;
        readonly Dictionary<int, int> eaten = new Dictionary<int, int>();   // key code -> when its key-down was dropped (its repeats and key-up go too)
        int eatenMouse;                 // bit 1 = left button, bit 2 = right button
        int steamCheckTick;
        bool steamOn;
        int dropped;

        public SteamEchoGuard(PadInput p) { pad = p; }

        bool SteamRunning()
        {
            int now = Environment.TickCount;
            if (steamCheckTick != 0 && unchecked(now - steamCheckTick) < 4000) return steamOn;
            steamCheckTick = now | 1;
            bool on = false;
            try
            {
                Process[] ps = Process.GetProcessesByName("steam");
                on = ps.Length > 0;
                foreach (Process p in ps) p.Dispose();
            }
            catch (Exception) { }
            steamOn = on;
            return on;
        }

        // The keys a controller layout normally sends: Enter, Space, Esc, Backspace, Tab, PageUp / Down, End, Home, arrows.
        static bool Echoable(int vk)
        {
            switch (vk)
            {
                case 0x0D: case 0x20: case 0x1B: case 0x08: case 0x09:
                case 0x21: case 0x22: case 0x23: case 0x24:
                case 0x25: case 0x26: case 0x27: case 0x28:
                    return true;
            }
            return false;
        }

        bool Echo()
        {
            return pad != null && pad.Connected && pad.ActiveWithin(250) && SteamRunning();
        }

        void Note(string what)
        {
            dropped++;
            if (dropped <= 8) Log.Write("Steam Input guard: ignored " + what + " that Steam added to a pad press" + (dropped == 8 ? " (more are only logged in the verbose log)" : ""));
            else Log.Debug("Steam Input guard: ignored " + what);
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (!Enabled) return false;
            int msg = m.Msg;
            int now = Environment.TickCount;
            switch (msg)
            {
                case 0x0100:   // WM_KEYDOWN
                    {
                        int vk = (int)(m.WParam.ToInt64() & 0xFF);
                        int when;
                        if (eaten.TryGetValue(vk, out when))
                        {
                            if (unchecked(now - when) < 4000) return true;   // a repeat of a key already dropped
                            eaten.Remove(vk);
                        }
                        if (!Echoable(vk) || !Echo()) return false;
                        eaten[vk] = now;
                        Note("key " + ((Keys)vk).ToString());
                        return true;
                    }
                case 0x0101:   // WM_KEYUP
                    return eaten.Remove((int)(m.WParam.ToInt64() & 0xFF));
                case 0x0201:   // WM_LBUTTONDOWN
                case 0x0204:   // WM_RBUTTONDOWN
                    if (!Echo()) return false;
                    eatenMouse |= (msg == 0x0201 ? 1 : 2);
                    Note("mouse click");
                    return true;
                case 0x0202:   // WM_LBUTTONUP
                    if ((eatenMouse & 1) == 0) return false;
                    eatenMouse &= ~1;
                    return true;
                case 0x0205:   // WM_RBUTTONUP
                    if ((eatenMouse & 2) == 0) return false;
                    eatenMouse &= ~2;
                    return true;
            }
            return false;
        }
    }

    // ------------------------------------------------------------------ settings + library data

    class Settings
    {
        public string ApiKey = "";
        public string AfterLaunch = "Stay";   // Stay | Minimize | Close
        public string Category = "All";       // All | Steam | Epic | GOG | Ubisoft | Xbox | EA | General (the header tab)
        public string Sort = "Name";          // Name | Recent
        public int TileWidth = 200;
        public string Accent = "1877F2";
        public string ColorMode = "Dark";         // ColorMode=: Dark | Light | System (follows the Windows app mode; Settings > THEME > Color mode)
        public bool SetupDone = false;            // SetupDone=1: the first-run setup was finished or skipped (Settings > Setup wizard runs it again)
        public int WinX = int.MinValue;
        public int WinY = int.MinValue;
        public int WinW = 1280;
        public int WinH = 800;
        public bool Maximized = false;
        public string DisplayMode = "Windowed";   // Windowed | Fullscreen
        public bool Gamepad = true;
        public string TextSize = "Medium";        // Small | Medium | Large
        public string Layout = "Immersive";       // Immersive | Compact
        public string Background = "";            // file name next to the exe, empty = none
        public int BgDim = 1;                     // 0 light, 1 medium, 2 strong
        public bool Sounds = true;                // Sounds=0: no UI sounds in Settings
        public bool ExitCombo = true;             // ExitCombo=0: no exit-game card (hold Back + Start / Ctrl + Alt + Q)
        public bool Debug = false;                // Debug=1: verbose log
        public bool Perf = false;                 // PerfLog=1: frame-timing lines in log.txt (off by default; Settings > Debug)
        public bool TestLog = false;              // TestLog=1: Function test log, a pass / fail checklist in log.txt (Settings > Debug)
        public int ReturnDelay = 2;               // seconds to wait after the game closes before the launcher returns
        public string IntroVideo = "";            // custom video file name next to the exe; empty = the built-in default intro (intro.mp4)
        public bool IntroEnabled = true;          // IntroEnabled=0: no intro video at start
        public string LastGame = "";              // shortcut file name of the game that was selected last (the launcher opens on it)
        public bool HideCursor = true;            // HideCursor=0: keep the mouse pointer visible while using the pad / keyboard
        public bool SmoothScroll = true;          // SmoothScroll=0: the frame loop sleeps for one refresh instead of waiting for the monitor's refresh (only if that wait misbehaves)
        public bool DimDialogs = false;           // DimDialogs=1: darken the launcher behind menus and dialogs (off by default; Settings > THEME > Dim behind menus)
        public bool FadeMenus = false;            // FadeMenus=1: menus and windows fade in and out (off by default; Settings > THEME > Fade menus)
        public bool StartWithWindows = false;     // StartWithWindows=1: start the launcher as soon as Windows has loaded your desktop after you sign in (off by default; Settings > BEHAVIOR, setup wizard page 5)
        public bool HideLaunchers = true;         // HideLaunchers=0: do not minimize the Steam / Epic / ... window after a launcher game starts
        public bool BlockSteamInput = true;       // BlockSteamInput=0: do not ignore the keys / clicks Steam Input adds to a pad button
        public string GlyphSet = "Xbox";          // Glyphs=: how controller buttons are shown: Minimal | Xbox | PlayStation | Nintendo
        public bool AutoUpdateCheck = true;       // AutoUpdateCheck=0: do not look for a new release once a day at start-up (on by default since v2.42.0; Settings > UPDATES, setup wizard page 6)
        public long LastUpdateCheck = 0;          // LastUpdateCheck=: UTC ticks of the last automatic check that reached GitHub (saved without counting as a Settings change)
        public string UpdateSeen = "";            // UpdateSeen=: the newest release tag the last automatic check found ("" = none), so the dot shows again after a restart without asking GitHub
        public string SkipUpdate = "";            // SkipUpdateVersion=: the release tag (e.g. v2.38.0) the person asked not to be reminded about; "" = remind

        static int ToInt(string v, int def)
        {
            int n;
            if (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) return n;
            return def;
        }

        public static Settings Load()
        {
            Settings s = new Settings();
            try
            {
                if (!File.Exists(Paths.Config)) return s;
                foreach (string raw in File.ReadAllLines(Paths.Config))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] == ';' || line[0] == '#' || line[0] == '[') continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    switch (k.ToLowerInvariant())
                    {
                        case "apikey": s.ApiKey = v; break;
                        case "setupdone": s.SetupDone = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "afterlaunch": if (v == "Stay" || v == "Minimize" || v == "Close") s.AfterLaunch = v; break;
                        case "sort": if (v == "Name" || v == "Recent" || v == "Favorites") s.Sort = v; break;
                        case "category": if (CategoryTabs.Valid(v)) s.Category = v; break;
                        case "lastgame": s.LastGame = v; break;
                        case "hidecursor": s.HideCursor = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "smoothscroll": s.SmoothScroll = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "glyphs": s.GlyphSet = Glyphs.NameOf(Glyphs.FromName(v)); break;
                        case "skipupdateversion": s.SkipUpdate = v; break;
                        case "autoupdatecheck": s.AutoUpdateCheck = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "lastupdatecheck": { long lu; if (long.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out lu) && lu > 0) s.LastUpdateCheck = lu; } break;
                        case "updateseen": s.UpdateSeen = v; break;
                        case "dimdialogs": s.DimDialogs = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "fademenus": s.FadeMenus = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "startwithwindows": s.StartWithWindows = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "hidelaunchers": s.HideLaunchers = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "blocksteaminput": s.BlockSteamInput = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "tilewidth": s.TileWidth = Math.Max(120, Math.Min(360, ToInt(v, 200))); break;
                        case "colormode": if (v == "Dark" || v == "Light" || v == "System") s.ColorMode = v; break;
                        case "accent": s.Accent = string.Equals(v, "Windows", StringComparison.OrdinalIgnoreCase) ? "Wallpaper" : v; break;
                        case "displaymode": if (v == "Windowed" || v == "Fullscreen") s.DisplayMode = v; break;
                        case "textsize": if (v == "Small" || v == "Medium" || v == "Large") s.TextSize = v; break;
                        case "layout": if (v == "Immersive" || v == "Compact") s.Layout = v; break;
                        case "background": s.Background = v; break;
                        case "introvideo": s.IntroVideo = v; break;
                        case "introenabled": s.IntroEnabled = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "sounds": s.Sounds = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "exitcombo": s.ExitCombo = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "debug": s.Debug = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "perflog": s.Perf = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "testlog": case "selfcheck": s.TestLog = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "bgdim": s.BgDim = Math.Max(0, Math.Min(2, ToInt(v, 1))); break;
                        case "returndelay": s.ReturnDelay = Math.Max(1, Math.Min(15, ToInt(v, 2))); break;
                        case "gamepad": s.Gamepad = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "x": s.WinX = ToInt(v, int.MinValue); break;
                        case "y": s.WinY = ToInt(v, int.MinValue); break;
                        case "w": s.WinW = ToInt(v, 1280); break;
                        case "h": s.WinH = ToInt(v, 800); break;
                        case "maximized": s.Maximized = (v == "1" || v.ToLowerInvariant() == "true"); break;
                    }
                }
            }
            catch (Exception ex) { Log.Write("Load config failed: " + ex.Message); }
            return s;
        }

        // The settings as the text Save writes; also used to tell whether the Settings window changed anything.
        public string BuildIni() { return Build(true); }

        // Same text without the update-reminder choice: that one is saved at once (even if Settings is discarded) and is not a look / behaviour change,
        // so it must not count as "Settings changed" (which redraws the whole launcher).
        public string Fingerprint() { return Build(false); }

        string Build(bool withSkip)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("[Settings]");
            sb.AppendLine("ApiKey=" + ApiKey);
            sb.AppendLine("AfterLaunch=" + AfterLaunch);
            sb.AppendLine("Sort=" + Sort);
            sb.AppendLine("Category=" + Category);
            sb.AppendLine("LastGame=" + LastGame);
            sb.AppendLine("HideCursor=" + (HideCursor ? "1" : "0"));
            sb.AppendLine("SmoothScroll=" + (SmoothScroll ? "1" : "0"));
            sb.AppendLine("Glyphs=" + GlyphSet);
            sb.AppendLine("DimDialogs=" + (DimDialogs ? "1" : "0"));
            sb.AppendLine("FadeMenus=" + (FadeMenus ? "1" : "0"));
            sb.AppendLine("StartWithWindows=" + (StartWithWindows ? "1" : "0"));
            sb.AppendLine("HideLaunchers=" + (HideLaunchers ? "1" : "0"));
            sb.AppendLine("BlockSteamInput=" + (BlockSteamInput ? "1" : "0"));
            sb.AppendLine("TileWidth=" + TileWidth.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("Accent=" + Accent);
            sb.AppendLine("ColorMode=" + ColorMode);
            sb.AppendLine("SetupDone=" + (SetupDone ? "1" : "0"));
            sb.AppendLine("DisplayMode=" + DisplayMode);
            sb.AppendLine("Gamepad=" + (Gamepad ? "1" : "0"));
            sb.AppendLine("TextSize=" + TextSize);
            sb.AppendLine("Layout=" + Layout);
            sb.AppendLine("Sounds=" + (Sounds ? "1" : "0"));
            sb.AppendLine("ExitCombo=" + (ExitCombo ? "1" : "0"));
            sb.AppendLine("Debug=" + (Debug ? "1" : "0"));
            sb.AppendLine("PerfLog=" + (Perf ? "1" : "0"));
            sb.AppendLine("TestLog=" + (TestLog ? "1" : "0"));
            sb.AppendLine("Background=" + Background);
            sb.AppendLine("IntroVideo=" + IntroVideo);
            sb.AppendLine("IntroEnabled=" + (IntroEnabled ? "1" : "0"));
            sb.AppendLine("BgDim=" + BgDim.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("ReturnDelay=" + ReturnDelay.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("AutoUpdateCheck=" + (AutoUpdateCheck ? "1" : "0"));
            if (withSkip) sb.AppendLine("SkipUpdateVersion=" + (SkipUpdate ?? "").Replace("\r", "").Replace("\n", ""));
            if (withSkip) sb.AppendLine("LastUpdateCheck=" + LastUpdateCheck.ToString(CultureInfo.InvariantCulture));
            if (withSkip) sb.AppendLine("UpdateSeen=" + (UpdateSeen ?? "").Replace("\r", "").Replace("\n", ""));
            sb.AppendLine();
            sb.AppendLine("[Window]");
            sb.AppendLine("X=" + WinX.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("Y=" + WinY.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("W=" + WinW.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("H=" + WinH.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("Maximized=" + (Maximized ? "1" : "0"));
            return sb.ToString();
        }

        public void Save()
        {
            try
            {
                string tmp = Paths.Config + ".tmp";
                File.WriteAllText(tmp, BuildIni(), new UTF8Encoding(false));
                Paths.Commit(tmp, Paths.Config);
            }
            catch (Exception ex) { Log.Write("Save config failed: " + ex.Message); }
        }
    }

    // Per-game data (art choice, search override, last played). Keyed by the shortcut file name.
    class LibraryData
    {
        readonly Dictionary<string, Dictionary<string, object>> map =
            new Dictionary<string, Dictionary<string, object>>(StringComparer.OrdinalIgnoreCase);
        public bool Dirty;

        public void Load()
        {
            try
            {
                if (!File.Exists(Paths.Library)) return;
                JavaScriptSerializer ser = new JavaScriptSerializer();
                ser.MaxJsonLength = int.MaxValue;
                Dictionary<string, object> top = ser.DeserializeObject(File.ReadAllText(Paths.Library, Encoding.UTF8)) as Dictionary<string, object>;
                if (top == null) return;
                lock (map)
                {
                    foreach (KeyValuePair<string, object> kv in top)
                    {
                        Dictionary<string, object> inner = kv.Value as Dictionary<string, object>;
                        if (inner != null) map[kv.Key] = new Dictionary<string, object>(inner);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Write("Load library failed: " + ex.Message + " (a copy is kept as library.json.bad)");
                try { File.Copy(Paths.Library, Paths.Library + ".bad", true); } catch { }
            }
        }

        public void Save()
        {
            try
            {
                string json;
                lock (map)
                {
                    if (!Dirty) return;
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    ser.MaxJsonLength = int.MaxValue;
                    json = ser.Serialize(map);
                    Dirty = false;
                }
                string tmp = Paths.Library + ".tmp";
                File.WriteAllText(tmp, json, new UTF8Encoding(false));
                Paths.Commit(tmp, Paths.Library);
            }
            catch (Exception ex) { Log.Write("Save library failed: " + ex.Message); }
        }

        public string GetString(string key, string name)
        {
            lock (map)
            {
                Dictionary<string, object> e;
                object v;
                if (map.TryGetValue(key, out e) && e.TryGetValue(name, out v) && v != null)
                    return Convert.ToString(v, CultureInfo.InvariantCulture);
            }
            return null;
        }

        public long GetLong(string key, string name, long def)
        {
            lock (map)
            {
                Dictionary<string, object> e;
                object v;
                if (map.TryGetValue(key, out e) && e.TryGetValue(name, out v) && v != null)
                {
                    try { return Convert.ToInt64(v, CultureInfo.InvariantCulture); }
                    catch { }
                }
            }
            return def;
        }

        public void Set(string key, string name, object value)
        {
            lock (map)
            {
                Dictionary<string, object> e;
                if (!map.TryGetValue(key, out e))
                {
                    if (value == null) return;
                    e = new Dictionary<string, object>();
                    map[key] = e;
                }
                if (value == null)
                {
                    e.Remove(name);
                    if (e.Count == 0) map.Remove(key);
                }
                else e[name] = value;
                Dirty = true;
            }
        }

        public void Remove(string key)
        {
            lock (map)
            {
                if (map.Remove(key)) Dirty = true;
            }
        }
    }

    // ------------------------------------------------------------------ model

    enum ArtState { Pending, Fetching, Ready, NotFound, Error, NoKey }

    class ArtCandidate
    {
        public string Url;
        public string Thumb;
        public double Score;
        public int W;
        public int H;
    }

    class Game
    {
        public string FullPath;
        public string FileName;
        public string Name;
        public string CachePath;
        public string LogoPath;   // cached title logo (PNG with transparency), shown on the Launching card
        public volatile bool NoLogo;   // SteamGridDB has no logo for this game (this session; "Re-download" asks again)
        public volatile ArtState LogoState = ArtState.Pending;   // Pending = not tried yet, Fetching = a download is running, Ready = cached, NotFound / Error / NoKey = why there is none
        public object AgainJob;   // ArtService: a user request that arrived while the game's job was running; it runs right after it
        public long LastPlayed;
        public string NameHint;   // better title for the artwork search when the shortcut name is generic (from the exe)
        public string NameKey;    // the name in lower case without spaces and punctuation (the search ignores them)
        public bool Favorite;
        public DateTime Stamp;    // last write time of the shortcut file when it was read (a changed file is read again)
        public volatile ArtState State = ArtState.Pending;
        public bool Queued;
        public volatile bool Removed;
        public int GameId;
        public int SteamAppId;    // from a steam://rungameid/<id> .url shortcut (0 = not a Steam shortcut); used for the artwork lookup
        public bool SteamLink;    // the shortcut opens a steam:// link (the game window can take a while to appear)
        public string Source = "General";   // which launcher the game comes from: Steam | Epic | GOG | Ubisoft | Xbox | EA | General (header tabs)
        public List<ArtCandidate> Candidates;
        public List<ArtCandidate> LogoCandidates;
        public volatile int ArtVersion;

        // UI-thread only
        public Bitmap Bmp;
        public bool Decoding;
        public int BmpVersion;
        public int BmpTargetW;
        public float Hover;

        // Finished (rounded, bordered, starred) copy of the tile at rest, built from Bmp; see TileGrid.BuildTile. UI-thread only.
        public Bitmap Tile;
        public Bitmap TileSrc;        // the Bmp this Tile was built from (a new Bmp makes it stale)
        public Bitmap TileBad;        // a Bmp the Tile could not be built from (so it is not retried every frame)
        public int TileW, TileH, TileAccent;
        public bool TileFav;
        public float TileSc;

        // Frees the decoded cover and the cached tile together.
        public void DropBmp()
        {
            if (Bmp != null) { Bmp.Dispose(); Bmp = null; }
            if (Tile != null) { Tile.Dispose(); Tile = null; }
            TileSrc = null;
            TileBad = null;
        }
    }

    // ------------------------------------------------------------------ shortcut kinds / Steam library

    static class ShortcutKinds
    {
        static readonly Regex SteamUrl = new Regex(@"^steam://(?:rungameid|run|launch|nav/games/details)/(\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Everything the Shortcuts folder accepts. .lnk and .url are shortcuts; the others are real files (see IsRealFile).
        public static bool IsLaunchable(string ext)
        {
            return ext == ".lnk" || ext == ".url" || ext == ".exe" || ext == ".bat" || ext == ".cmd" || ext == ".appref-ms";
        }

        // A shortcut can be deleted without harm. A .exe / .bat / .cmd / .appref-ms in the folder is the real thing: it is never deleted, only hidden.
        public static bool IsRealFile(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            return ext != ".lnk" && ext != ".url";
        }

        // The URL= line of an Internet shortcut (.url file), or null.
        public static string UrlOf(string urlFile)
        {
            try
            {
                foreach (string raw in File.ReadAllLines(urlFile))
                {
                    string line = raw.Trim();
                    if (line.StartsWith("URL=", StringComparison.OrdinalIgnoreCase)) return line.Substring(4).Trim();
                }
            }
            catch (Exception ex) { Log.Test("Shortcut: couldn't read " + Path.GetFileName(urlFile) + " (" + ex.Message + ")"); }
            return null;
        }

        // 1245620 from steam://rungameid/1245620 (also run/ and launch/). 0 for anything else, including the huge ids of non-Steam games.
        public static int SteamId(string url)
        {
            if (string.IsNullOrEmpty(url)) return 0;
            Match m = SteamUrl.Match(url);
            int id;
            if (m.Success && int.TryParse(m.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out id) && id > 0) return id;
            return 0;
        }
    }

    class SteamGame
    {
        public int AppId;
        public string Name;
        public bool Added;     // already has a shortcut in the Shortcuts folder
        public bool Checked;   // ticked in the picker
        // Used by "From a launcher folder" (LauncherScan). Steam-only lists leave these empty.
        public string Source;  // "Epic", "GOG", "Xbox", "Steam", "Folder": shown on the row
        public string Url;     // a launcher link to write as .url (Epic, Xbox), or null
        public string Exe;     // a program to write as .lnk (GOG, generic folders), or null
    }

    // Finds Steam and lists the installed games from Steam's own files (no login, no API key).
    static class SteamLib
    {
        static readonly Regex PathKey = new Regex("\"path\"\\s+\"([^\"]*)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        static readonly Regex OldKey = new Regex("^\\s*\"\\d+\"\\s+\"([^\"]+)\"\\s*$", RegexOptions.Multiline | RegexOptions.Compiled);
        static readonly Regex ToolName = new Regex("^(Proton\\b|Steam Linux Runtime|Steamworks Common Redistributables|Steam Controller Configs)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        static string Unescape(string s)
        {
            return s.Replace("\\\\", "\\").Replace("\\\"", "\"");
        }

        // Value of the first  "key"  "value"  pair in a Steam text file (.acf / .vdf), or null.
        static string Val(string text, string key)
        {
            Match m = Regex.Match(text, "\"" + key + "\"\\s+\"((?:[^\"\\\\]|\\\\.)*)\"", RegexOptions.IgnoreCase);
            return m.Success ? Unescape(m.Groups[1].Value) : null;
        }

        // The Steam folder, or null when Steam is not installed.
        public static string FindSteamPath()
        {
            string[] places = {
                @"HKEY_CURRENT_USER\Software\Valve\Steam|SteamPath",
                @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam|InstallPath",
                @"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam|InstallPath" };
            foreach (string place in places)
            {
                try
                {
                    int bar = place.IndexOf('|');
                    string p = Microsoft.Win32.Registry.GetValue(place.Substring(0, bar), place.Substring(bar + 1), null) as string;
                    Log.Test("Steam: registry " + place.Replace("|", "  value ") + " = " + (string.IsNullOrEmpty(p) ? "(not set)" : p));
                    if (string.IsNullOrEmpty(p)) continue;
                    p = p.Replace('/', '\\');
                    if (Directory.Exists(p)) return p;
                    Log.Test("Steam: that folder does not exist");
                }
                catch (Exception ex) { Log.Test("Steam: registry read failed (" + ex.Message + ")"); }
            }
            string[] common = { @"C:\Program Files (x86)\Steam", @"C:\Program Files\Steam" };
            foreach (string c in common)
                if (Directory.Exists(c)) { Log.Test("Steam: found at the usual place " + c); return c; }
            Log.Test("Steam: not found (registry and the usual folders)");
            return null;
        }

        // The Steam folder plus every extra library folder listed in libraryfolders.vdf.
        static List<string> Libraries(string steam)
        {
            List<string> libs = new List<string>();
            libs.Add(steam);
            string vdf = Path.Combine(steam, "steamapps\\libraryfolders.vdf");
            try
            {
                if (!File.Exists(vdf)) Log.Test("Steam: libraryfolders.vdf not found at " + vdf);
                else
                {
                    string text = File.ReadAllText(vdf);
                    List<string> found = new List<string>();
                    foreach (Match m in PathKey.Matches(text)) found.Add(m.Groups[1].Value);    // current format:  "path"  "D:\\SteamLibrary"
                    foreach (Match m in OldKey.Matches(text)) found.Add(m.Groups[1].Value);     // old format:  "1"  "D:\\SteamLibrary"
                    foreach (string raw in found)
                    {
                        string p = Unescape(raw);
                        if (!Path.IsPathRooted(p) || !Directory.Exists(p)) continue;   // the old format also has "appid" "size" pairs: those are not folders
                        bool dup = false;
                        foreach (string have in libs)
                            if (string.Equals(have.TrimEnd('\\'), p.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) dup = true;
                        if (!dup) libs.Add(p);
                    }
                }
            }
            catch (Exception ex) { Log.Test("Steam: couldn't read libraryfolders.vdf (" + ex.Message + ")"); }
            foreach (string l in libs) Log.Test("Steam: library folder " + l);
            return libs;
        }

        // App ids that already have a steam:// shortcut in the Shortcuts folder.
        static HashSet<int> AddedIds()
        {
            HashSet<int> ids = new HashSet<int>();
            try
            {
                if (Directory.Exists(Paths.Shortcuts))
                    foreach (string f in Directory.GetFiles(Paths.Shortcuts, "*.url"))
                    {
                        int id = ShortcutKinds.SteamId(ShortcutKinds.UrlOf(f));
                        if (id > 0) ids.Add(id);
                    }
            }
            catch (Exception ex) { Log.Test("Steam: couldn't check the Shortcuts folder (" + ex.Message + ")"); }
            return ids;
        }

        // Fully installed Steam games (tools like Proton and the Steam runtimes left out), sorted by name.
        public static List<SteamGame> Installed(string steam)
        {
            List<SteamGame> res = new List<SteamGame>();
            HashSet<int> seen = new HashSet<int>();
            HashSet<int> have = AddedIds();
            int manifests = 0, skipped = 0;
            foreach (string folder in Libraries(steam))
            {
                string apps = Path.Combine(folder, "steamapps");
                string[] files;
                try { files = Directory.GetFiles(apps, "appmanifest_*.acf"); }
                catch (Exception ex) { Log.Test("Steam: can't list " + apps + " (" + ex.Message + ")"); continue; }
                Log.Test("Steam: " + files.Length.ToString(CultureInfo.InvariantCulture) + " manifest(s) in " + apps);
                foreach (string f in files)
                {
                    manifests++;
                    try
                    {
                        string text = File.ReadAllText(f);
                        string name = Val(text, "name");
                        int id, flags;
                        if (!int.TryParse(Val(text, "appid"), NumberStyles.None, CultureInfo.InvariantCulture, out id) || id <= 0 || string.IsNullOrWhiteSpace(name))
                        {
                            Log.Test("Steam: skipped " + Path.GetFileName(f) + " (no app id or no name in it)");
                            skipped++;
                            continue;
                        }
                        if (seen.Contains(id)) continue;
                        if (int.TryParse(Val(text, "StateFlags"), NumberStyles.None, CultureInfo.InvariantCulture, out flags) && (flags & 4) == 0)
                        {
                            Log.Test("Steam: skipped '" + name + "' (" + id.ToString(CultureInfo.InvariantCulture) + "): not fully installed (StateFlags " + flags.ToString(CultureInfo.InvariantCulture) + ")");
                            skipped++;
                            continue;
                        }
                        if (ToolName.IsMatch(name))
                        {
                            Log.Test("Steam: skipped '" + name + "' (" + id.ToString(CultureInfo.InvariantCulture) + "): a Steam tool, not a game");
                            skipped++;
                            continue;
                        }
                        seen.Add(id);
                        SteamGame g = new SteamGame();
                        g.AppId = id;
                        g.Name = name.Trim();
                        g.Added = have.Contains(id);
                        res.Add(g);
                    }
                    catch (Exception ex2)
                    {
                        Log.Test("Steam: couldn't read " + Path.GetFileName(f) + " (" + ex2.Message + ")");
                        skipped++;
                    }
                }
            }
            res.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            Log.Test("Steam: " + res.Count.ToString(CultureInfo.InvariantCulture) + " game(s) listed, " + skipped.ToString(CultureInfo.InvariantCulture) + " skipped, "
                + manifests.ToString(CultureInfo.InvariantCulture) + " manifest(s) read, " + have.Count.ToString(CultureInfo.InvariantCulture) + " app(s) already have a shortcut");
            return res;
        }

        // Writes Shortcuts\<name>.url for a Steam game. Returns the file name, or null when that game already has one.
        public static string MakeShortcut(SteamGame sg)
        {
            string id = sg.AppId.ToString(CultureInfo.InvariantCulture);
            string name = sg.Name;
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c.ToString(), "");
            name = name.Trim().TrimEnd('.');
            if (name.Length == 0) name = "Steam game " + id;
            string path = Path.Combine(Paths.Shortcuts, name + ".url");
            if (File.Exists(path) || File.Exists(Path.Combine(Paths.Shortcuts, name + ".lnk")))
            {
                if (ShortcutKinds.SteamId(ShortcutKinds.UrlOf(path)) == sg.AppId) return null;   // this very game is already there
                path = Path.Combine(Paths.Shortcuts, name + " (" + id + ").url");                  // same title, another game (or a .lnk): keep both
                if (File.Exists(path)) return null;
            }
            File.WriteAllText(path, "[InternetShortcut]\r\nURL=steam://rungameid/" + id + "\r\n", new UTF8Encoding(false));
            return Path.GetFileName(path);
        }
    }


    // Finds the games in a folder that another launcher installs into (Epic Games, GOG Games, XboxGames, a Steam library, EA, Ubisoft ...).
    // Nothing is written here: it only builds the list that the tick window shows.
    static class LauncherScan
    {
        static readonly Regex SkipExe = new Regex(@"^(unins\w*|uninstall\w*|setup\w*|install\w*|vc_?redist\S*|vcredist\S*|dxsetup|dxwebsetup|dotnet\S*|ndp\S*|crash\S*|unitycrash\S*|ue4prereq\S*|ueprereq\S*|oalinst|notification_helper|cefsubprocess|updater\S*|redist\S*|7z\S*|launcherhelper|easyanticheat\S*|eac\S*|battleye\S*|be_setup|touchup|cleanup)\.exe$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        static readonly Regex SkipDir = new Regex(@"^(_?commonredist|redist\w*|support|installers?|downloads|temp|directx|dotnet|vcredist|engine|plugins|__installer|\$.*|system volume information|steamapps|\.egstore|\.gog)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        static readonly Regex XIdentity = new Regex("<Identity\\b[^>]*\\bName\\s*=\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        static readonly Regex XAppId = new Regex("<Application\\b[^>]*\\bId\\s*=\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        static readonly Regex XExe = new Regex("<Executable\\b[^>]*\\bName\\s*=\\s*\"([^\"]+\\.exe)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        static readonly Regex XTitle = new Regex("<ShellVisuals\\b[^>]*\\bDefaultDisplayName\\s*=\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // A file-name-safe version of a game title (same rules as the other add-game flows).
        public static string SafeName(string name)
        {
            if (name == null) return "";
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c.ToString(), "");
            return name.Trim().TrimEnd('.');
        }

        static string Norm(string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in (s ?? "").ToLowerInvariant()) if (char.IsLetterOrDigit(c)) sb.Append(c);
            return sb.ToString();
        }

        static bool InShortcuts(string name)
        {
            string n = SafeName(name);
            if (n.Length == 0) return false;
            try
            {
                return File.Exists(Path.Combine(Paths.Shortcuts, n + ".url")) || File.Exists(Path.Combine(Paths.Shortcuts, n + ".lnk"));
            }
            catch (Exception) { return false; }
        }

        // The links of the .url shortcuts that exist: a game is "Added" when a shortcut opens its link, whatever the file is called.
        static HashSet<string> LinksInShortcuts()
        {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (Directory.Exists(Paths.Shortcuts))
                    foreach (string f in Directory.GetFiles(Paths.Shortcuts, "*.url"))
                    {
                        string u = ShortcutKinds.UrlOf(f);
                        if (!string.IsNullOrEmpty(u)) set.Add(u.Trim());
                    }
            }
            catch (Exception ex) { Log.Test("Folder scan: couldn't read the links in the Shortcuts folder (" + ex.Message + ")"); }
            return set;
        }

        static Dictionary<string, object> Json(string file)
        {
            try { return new JavaScriptSerializer().DeserializeObject(File.ReadAllText(file)) as Dictionary<string, object>; }
            catch (Exception ex) { Log.Test("Folder scan: couldn't read " + file + " (" + ex.Message + ")"); return null; }
        }

        static string Str(Dictionary<string, object> d, string key)
        {
            object v;
            if (d == null || !d.TryGetValue(key, out v) || v == null) return null;
            return v.ToString();
        }

        static bool Under(string root, string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            string r = root.TrimEnd('\\') + "\\";
            string p = path.TrimEnd('\\') + "\\";
            return p.StartsWith(r, StringComparison.OrdinalIgnoreCase);
        }

        // A sensible folder to open the folder chooser on: the first usual launcher folder found on any fixed drive, or null.
        public static string GuessFolder()
        {
            string[] names = { @"Program Files\Epic Games", @"Epic Games", @"GOG Games", @"XboxGames", @"Program Files (x86)\GOG Galaxy\Games",
                @"Program Files (x86)\Steam\steamapps\common", @"SteamLibrary\steamapps\common", @"Program Files (x86)\Ubisoft\Ubisoft Game Launcher\games",
                @"Program Files\EA Games", @"Program Files (x86)\EA Games" };
            try
            {
                foreach (DriveInfo di in DriveInfo.GetDrives())
                {
                    if (di.DriveType != DriveType.Fixed || !di.IsReady) continue;
                    foreach (string n in names)
                    {
                        string p = Path.Combine(di.RootDirectory.FullName, n);
                        if (Directory.Exists(p)) return p;
                    }
                }
            }
            catch (Exception ex) { Log.Test("Folder scan: guessing a folder failed (" + ex.Message + ")"); }
            return null;
        }

        // How the launcher is called in sentences ("the Xbox app") and in short ("Xbox").
        public static string AppName(string kind)
        {
            switch (kind)
            {
                case "Epic": return "the Epic Games Store";
                case "Xbox": return "the Xbox app";
                case "GOG": return "GOG Galaxy";
                case "Ubisoft": return "Ubisoft Connect";
                case "EA": return "the EA app";
                default: return "Steam";
            }
        }

        public static string ShortName(string kind)
        {
            return kind == "Epic" ? "Epic" : kind;
        }

        static bool RegKeyExists(Microsoft.Win32.RegistryHive hive, string path)
        {
            foreach (Microsoft.Win32.RegistryView view in new Microsoft.Win32.RegistryView[] { Microsoft.Win32.RegistryView.Registry64, Microsoft.Win32.RegistryView.Registry32 })
            {
                try
                {
                    using (Microsoft.Win32.RegistryKey bk = Microsoft.Win32.RegistryKey.OpenBaseKey(hive, view))
                    using (Microsoft.Win32.RegistryKey k = bk.OpenSubKey(path))
                        if (k != null) return true;
                }
                catch (Exception) { }
            }
            return false;
        }

        // True when a Store / MSIX package whose name starts with prefix is installed (the package lists in the registry can be read without admin rights).
        static bool PackageInstalled(string prefix)
        {
            string[] places = {
                @"HKCU|Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages",
                @"HKLM|SOFTWARE\Microsoft\Windows\CurrentVersion\Appx\AppxAllUserStore\Applications" };
            foreach (string place in places)
            {
                try
                {
                    int bar = place.IndexOf('|');
                    Microsoft.Win32.RegistryHive hive = place.Substring(0, bar) == "HKCU" ? Microsoft.Win32.RegistryHive.CurrentUser : Microsoft.Win32.RegistryHive.LocalMachine;
                    using (Microsoft.Win32.RegistryKey bk = Microsoft.Win32.RegistryKey.OpenBaseKey(hive, Microsoft.Win32.RegistryView.Registry64))
                    using (Microsoft.Win32.RegistryKey k = bk.OpenSubKey(place.Substring(bar + 1)))
                    {
                        if (k == null) continue;
                        foreach (string n in k.GetSubKeyNames())
                            if (n.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return true;
                    }
                }
                catch (Exception) { }
            }
            return false;
        }

        static bool FolderOnDrives(string rel)
        {
            foreach (string drive in FixedDrives())
                if (Directory.Exists(Path.Combine(drive, rel))) return true;
            return false;
        }

        // Is the launcher itself on this PC? Only quick checks (registry keys, packages, folders), no game scan. Best effort: a launcher in an
        // unusual place can be missed, which is why a "not detected" launcher is still clickable in the + menu.
        static readonly Dictionary<string, KeyValuePair<int, bool>> installedCache = new Dictionary<string, KeyValuePair<int, bool>>();

        // Cached for 20 s: the + menu and the function check ask for every launcher, and each check reads several registry lists.
        public static bool IsInstalled(string kind)
        {
            lock (installedCache)
            {
                KeyValuePair<int, bool> hit;
                if (installedCache.TryGetValue(kind, out hit) && unchecked(Environment.TickCount - hit.Key) < 20000) return hit.Value;
            }
            bool r = IsInstalledNow(kind);
            lock (installedCache) { installedCache[kind] = new KeyValuePair<int, bool>(Environment.TickCount, r); }
            return r;
        }

        static bool IsInstalledNow(string kind)
        {
            Microsoft.Win32.RegistryHive lm = Microsoft.Win32.RegistryHive.LocalMachine;
            bool r;
            switch (kind)
            {
                case "Steam":
                    r = SteamLib.FindSteamPath() != null;
                    break;
                case "Epic":
                    r = Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Epic\EpicGamesLauncher"))
                        || RegKeyExists(lm, @"SOFTWARE\Epic Games\EpicGamesLauncher")
                        || FolderOnDrives(@"Program Files (x86)\Epic Games\Launcher") || FolderOnDrives(@"Program Files\Epic Games\Launcher");
                    break;
                case "Xbox":
                    // the Xbox app is the Microsoft.GamingApp package (older Windows: Microsoft.XboxApp); its app alias and the XboxGames folder are backups
                    r = PackageInstalled("Microsoft.GamingApp_") || PackageInstalled("Microsoft.XboxApp_")
                        || File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WindowsApps\XboxPcApp.exe"))
                        || FolderOnDrives("XboxGames");
                    break;
                case "GOG":
                    r = RegKeyExists(lm, @"SOFTWARE\GOG.com\GalaxyClient") || RegKeyExists(lm, @"SOFTWARE\GOG.com\Games")
                        || FolderOnDrives(@"Program Files (x86)\GOG Galaxy") || FolderOnDrives(@"Program Files\GOG Galaxy");
                    break;
                case "Ubisoft":
                    r = RegKeyExists(lm, @"SOFTWARE\Ubisoft\Launcher")
                        || FolderOnDrives(@"Program Files (x86)\Ubisoft\Ubisoft Game Launcher") || FolderOnDrives(@"Program Files\Ubisoft\Ubisoft Game Launcher");
                    break;
                case "EA":
                    r = RegKeyExists(lm, @"SOFTWARE\Electronic Arts\EA Desktop") || RegKeyExists(lm, @"SOFTWARE\EA Games")
                        || FolderOnDrives(@"Program Files\Electronic Arts\EA Desktop") || FolderOnDrives(@"Program Files (x86)\Origin");
                    break;
                default:
                    r = false;
                    break;
            }
            Log.Test("Installed check: " + kind + " = " + (r ? "yes" : "no"));
            return r;
        }

        // The folder the launcher usually installs games into (first one that exists on any fixed drive), or null. Used to open the folder window in a sensible place.
        public static string LikelyFolder(string kind)
        {
            string[] rels;
            switch (kind)
            {
                case "Epic": rels = new string[] { @"Program Files\Epic Games", @"Epic Games" }; break;
                case "Xbox": rels = new string[] { "XboxGames" }; break;
                case "GOG": rels = new string[] { "GOG Games", @"Program Files (x86)\GOG Galaxy\Games", @"Games\GOG Galaxy\Games" }; break;
                case "Ubisoft": rels = new string[] { @"Program Files (x86)\Ubisoft\Ubisoft Game Launcher\games", @"Program Files\Ubisoft\Ubisoft Game Launcher\games", @"Ubisoft\Ubisoft Game Launcher\games" }; break;
                case "EA": rels = new string[] { @"Program Files\EA Games", @"Program Files (x86)\EA Games", @"EA Games" }; break;
                default: return null;
            }
            foreach (string drive in FixedDrives())
                foreach (string rel in rels)
                {
                    string p = Path.Combine(drive, rel);
                    if (Directory.Exists(p)) return p;
                }
            return null;
        }

        // Every game found under root, sorted by name. Games that already have a shortcut come back with Added = true.
        public static List<SteamGame> Scan(string root)
        {
            List<SteamGame> res = new List<SteamGame>();
            HashSet<string> claimed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            root = root.TrimEnd('\\');
            Log.Test("Folder scan: " + root);

            // 1. A Steam library (the folder that holds steamapps, or steamapps / steamapps\common itself)
            string lib = SteamLibOf(root);
            if (lib != null)
            {
                List<SteamGame> sg = SteamLib.Installed(lib);
                if (sg.Count > 0)
                {
                    foreach (SteamGame g in sg) g.Source = "Steam";
                    Log.Test("Folder scan: Steam library " + lib + ", " + sg.Count.ToString(CultureInfo.InvariantCulture) + " game(s)");
                    return sg;
                }
            }

            // 2. Epic Games: the launcher keeps one manifest per installed game (the folder alone does not say how to start it)
            EpicGames(root, res, claimed);

            // 3. One game per sub-folder (GOG, Xbox, EA, Ubisoft, anything else)
            List<string> dirs = new List<string>();
            try { dirs.AddRange(Directory.GetDirectories(root)); }
            catch (Exception ex) { Log.Test("Folder scan: can't list " + root + " (" + ex.Message + ")"); }
            foreach (string dir in dirs)
            {
                string leaf = Path.GetFileName(dir);
                if (SkipDir.IsMatch(leaf) || claimed.Contains(dir.TrimEnd('\\'))) continue;
                try
                {
                    SteamGame g = GogGame(dir) ?? XboxGame(dir, leaf) ?? FolderGame(dir, leaf);
                    if (g == null) { Log.Test("Folder scan: nothing launchable in " + dir); continue; }
                    g.Added = InShortcuts(g.Name);
                    res.Add(g);
                    Log.Test("Folder scan: " + g.Source + " game '" + g.Name + "' -> " + (g.Url ?? g.Exe));
                }
                catch (Exception ex) { Log.Test("Folder scan: skipped " + dir + " (" + ex.Message + ")"); }
            }

            // 4. The chosen folder may itself be one game's folder
            if (res.Count == 0)
            {
                string leaf = Path.GetFileName(root);
                SteamGame g = GogGame(root) ?? XboxGame(root, leaf) ?? FolderGame(root, leaf);
                if (g != null) { g.Added = InShortcuts(g.Name); res.Add(g); }
            }

            res.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            Log.Test("Folder scan: " + res.Count.ToString(CultureInfo.InvariantCulture) + " game(s) found");
            return res;
        }

        // The Steam library folder that root is (or sits in), or null.
        static string SteamLibOf(string root)
        {
            try
            {
                DirectoryInfo di = new DirectoryInfo(root);
                if (Directory.Exists(Path.Combine(root, "steamapps"))) return root;
                if (di.Name.Equals("common", StringComparison.OrdinalIgnoreCase) && di.Parent != null
                    && di.Parent.Name.Equals("steamapps", StringComparison.OrdinalIgnoreCase) && di.Parent.Parent != null) return di.Parent.Parent.FullName;
                if (di.Name.Equals("steamapps", StringComparison.OrdinalIgnoreCase) && di.Parent != null) return di.Parent.FullName;
            }
            catch (Exception ex) { Log.Test("Folder scan: Steam check failed (" + ex.Message + ")"); }
            return null;
        }

        // Epic also keeps manifests for the Unreal Engine and its plugins: their AppCategories have "engine" / "plugins" and no "games".
        static bool EpicNotAGame(Dictionary<string, object> d)
        {
            object o;
            if (!d.TryGetValue("AppCategories", out o) || o == null || o is string) return false;
            System.Collections.IEnumerable en = o as System.Collections.IEnumerable;
            if (en == null) return false;
            bool games = false, other = false;
            foreach (object x in en)
            {
                string c = Convert.ToString(x, CultureInfo.InvariantCulture);
                if (c == null) continue;
                c = c.Trim().ToLowerInvariant();
                if (c == "games") games = true;
                else if (c == "engine" || c == "plugins" || c == "plugins/engine") other = true;
            }
            return other && !games;
        }

        // Epic Games: every installed game from Epic's manifests. root = only the games installed under that folder; null = all of them.
        static void EpicGames(string root, List<SteamGame> res, HashSet<string> claimed)
        {
            try
            {
                string man = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Epic\EpicGamesLauncher\Data\Manifests");
                if (!Directory.Exists(man)) { Log.Test("Folder scan: no Epic manifests folder at " + man); return; }
                foreach (string f in Directory.GetFiles(man, "*.item"))
                {
                    Dictionary<string, object> d = Json(f);
                    if (d == null) continue;
                    string name = Str(d, "DisplayName"), loc = Str(d, "InstallLocation"), app = Str(d, "AppName");
                    string ns = Str(d, "CatalogNamespace"), cat = Str(d, "CatalogItemId"), main = Str(d, "MainGameAppName");
                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrEmpty(app) || string.IsNullOrEmpty(ns) || string.IsNullOrEmpty(cat)) continue;
                    if (string.IsNullOrEmpty(loc) || !Directory.Exists(loc)) continue;
                    if (root != null && !Under(root, loc)) continue;
                    if (!string.IsNullOrEmpty(main) && !main.Equals(app, StringComparison.OrdinalIgnoreCase)) continue;   // DLC / add-on
                    if (EpicNotAGame(d)) { Log.Test("Folder scan: Epic item '" + name + "' skipped (engine / plugin, not a game)"); continue; }
                    if (claimed.Contains(loc.TrimEnd('\\'))) continue;
                    claimed.Add(loc.TrimEnd('\\'));
                    SteamGame g = new SteamGame();
                    g.Name = name.Trim();
                    g.Source = "Epic";
                    g.Url = "com.epicgames.launcher://apps/" + Uri.EscapeDataString(ns) + "%3A" + Uri.EscapeDataString(cat) + "%3A" + Uri.EscapeDataString(app) + "?action=launch&silent=true";
                    g.Added = InShortcuts(g.Name);
                    res.Add(g);
                    Log.Test("Folder scan: Epic game '" + g.Name + "' at " + loc);
                }
            }
            catch (Exception ex) { Log.Test("Folder scan: Epic check failed (" + ex.Message + ")"); }
        }

        // The fixed drives of this PC.
        static List<string> FixedDrives()
        {
            List<string> l = new List<string>();
            try
            {
                foreach (DriveInfo di in DriveInfo.GetDrives())
                    if (di.DriveType == DriveType.Fixed && di.IsReady) l.Add(di.RootDirectory.FullName);
            }
            catch (Exception ex) { Log.Test("Folder scan: can't list the drives (" + ex.Message + ")"); }
            return l;
        }

        // GOG Galaxy registers every installed game in the registry (gameName, path, exe).
        static void GogRegistry(List<SteamGame> res)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey bk = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry32))
                using (Microsoft.Win32.RegistryKey k = bk.OpenSubKey(@"SOFTWARE\GOG.com\Games"))
                {
                    if (k == null) { Log.Test("Folder scan: no GOG games key in the registry"); return; }
                    foreach (string id in k.GetSubKeyNames())
                    {
                        using (Microsoft.Win32.RegistryKey gk = k.OpenSubKey(id))
                        {
                            if (gk == null) continue;
                            string name = gk.GetValue("gameName") as string, path = gk.GetValue("path") as string, exe = gk.GetValue("exe") as string;
                            string dep = gk.GetValue("dependsOn") as string;
                            if (string.IsNullOrWhiteSpace(name) || !string.IsNullOrEmpty(dep)) continue;   // no name, or a DLC of another game
                            SteamGame g = null;
                            if (!string.IsNullOrEmpty(exe) && File.Exists(exe))
                            {
                                g = new SteamGame();
                                g.Name = name.Trim();
                                g.Source = "GOG";
                                g.Exe = exe;
                            }
                            else if (!string.IsNullOrEmpty(path) && Directory.Exists(path)) g = GogGame(path);
                            if (g == null) continue;
                            res.Add(g);
                            Log.Test("Folder scan: GOG game '" + g.Name + "' -> " + g.Exe);
                        }
                    }
                }
            }
            catch (Exception ex) { Log.Test("Folder scan: GOG registry failed (" + ex.Message + ")"); }
        }

        // The game that one folder holds, read the way kind's launcher stores it: GOG info file, Xbox config, or (EA, Ubisoft ...) the best program inside.
        static SteamGame OneGame(string dir, string kind)
        {
            string leaf = Path.GetFileName(dir.TrimEnd('\\'));
            if (kind == "GOG") return GogGame(dir);
            if (kind == "Xbox") return XboxGame(dir, leaf);
            SteamGame g = FolderGame(dir, kind == "EA" ? EaTitle(dir, leaf) : leaf);
            if (g != null) g.Source = kind;
            return g;
        }

        // EA app / Origin keep the game's title in __Installer\installerdata.xml; the folder name is the fallback.
        static string EaTitle(string dir, string leaf)
        {
            try
            {
                string xml = Path.Combine(dir, @"__Installer\installerdata.xml");
                if (File.Exists(xml))
                {
                    Match m = Regex.Match(File.ReadAllText(xml), "<gameTitle[^>]*>\\s*([^<]+?)\\s*</gameTitle>", RegexOptions.IgnoreCase);
                    if (m.Success && m.Groups[1].Value.Length > 1) return m.Groups[1].Value;
                }
            }
            catch (Exception ex) { Log.Test("Folder scan: EA title failed for " + dir + " (" + ex.Message + ")"); }
            return leaf;
        }

        // Ubisoft Connect registers every installed game (id + install folder); the game starts through uplay://launch/<id>/0.
        static void UbisoftRegistry(List<SteamGame> res)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey bk = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry32))
                using (Microsoft.Win32.RegistryKey k = bk.OpenSubKey(@"SOFTWARE\Ubisoft\Launcher\Installs"))
                {
                    if (k == null) { Log.Test("Folder scan: no Ubisoft Installs key in the registry"); return; }
                    foreach (string id in k.GetSubKeyNames())
                    {
                        using (Microsoft.Win32.RegistryKey gk = k.OpenSubKey(id))
                        {
                            if (gk == null) continue;
                            string dir = gk.GetValue("InstallDir") as string;
                            if (string.IsNullOrEmpty(dir)) continue;
                            dir = dir.Replace('/', '\\').TrimEnd('\\');
                            if (!Directory.Exists(dir)) continue;
                            SteamGame g = new SteamGame();
                            g.Name = Path.GetFileName(dir).Trim();
                            g.Source = "Ubisoft";
                            g.Url = "uplay://launch/" + id + "/0";
                            res.Add(g);
                            Log.Test("Folder scan: Ubisoft game '" + g.Name + "' (" + id + ") at " + dir);
                        }
                    }
                }
            }
            catch (Exception ex) { Log.Test("Folder scan: Ubisoft registry failed (" + ex.Message + ")"); }
        }

        // EA games often write HKLM\SOFTWARE\EA Games\<title> with an "Install Dir" value.
        static void EaRegistry(List<SteamGame> res)
        {
            foreach (Microsoft.Win32.RegistryView view in new Microsoft.Win32.RegistryView[] { Microsoft.Win32.RegistryView.Registry32, Microsoft.Win32.RegistryView.Registry64 })
            {
                try
                {
                    using (Microsoft.Win32.RegistryKey bk = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, view))
                    using (Microsoft.Win32.RegistryKey k = bk.OpenSubKey(@"SOFTWARE\EA Games"))
                    {
                        if (k == null) continue;
                        foreach (string title in k.GetSubKeyNames())
                        {
                            using (Microsoft.Win32.RegistryKey gk = k.OpenSubKey(title))
                            {
                                if (gk == null) continue;
                                string dir = gk.GetValue("Install Dir") as string;
                                if (string.IsNullOrEmpty(dir)) continue;
                                dir = dir.Replace('/', '\\').TrimEnd('\\');
                                if (!Directory.Exists(dir)) continue;
                                SteamGame g = FolderGame(dir, EaTitle(dir, title));
                                if (g == null) continue;
                                g.Source = "EA";
                                res.Add(g);
                                Log.Test("Folder scan: EA game '" + g.Name + "' -> " + g.Exe);
                            }
                        }
                    }
                }
                catch (Exception ex) { Log.Test("Folder scan: EA registry failed (" + ex.Message + ")"); }
            }
        }

        // Every sub-folder of root that is a game of that launcher.
        static void KindDirs(string root, string kind, List<SteamGame> res)
        {
            string[] dirs;
            try { dirs = Directory.GetDirectories(root); }
            catch (Exception ex) { Log.Test("Folder scan: can't list " + root + " (" + ex.Message + ")"); return; }
            foreach (string dir in dirs)
            {
                string leaf = Path.GetFileName(dir);
                if (SkipDir.IsMatch(leaf)) continue;
                try
                {
                    SteamGame g = OneGame(dir, kind);
                    if (g == null) continue;
                    res.Add(g);
                    Log.Test("Folder scan: " + kind + " game '" + g.Name + "' -> " + (g.Url ?? g.Exe));
                }
                catch (Exception ex) { Log.Test("Folder scan: skipped " + dir + " (" + ex.Message + ")"); }
            }
        }

        // Marks what already has a shortcut, drops duplicate titles, sorts by name.
        static List<SteamGame> Finish(List<SteamGame> res)
        {
            List<SteamGame> outl = new List<SteamGame>();
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> links = LinksInShortcuts();
            foreach (SteamGame g in res)
            {
                if (g.AppId == 0) g.Added = g.Added || InShortcuts(g.Name) || (g.Url != null && links.Contains(g.Url.Trim()));
                if (names.Add(g.Name)) outl.Add(g);
            }
            outl.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            Log.Test("Folder scan: " + outl.Count.ToString(CultureInfo.InvariantCulture) + " game(s) listed");
            return outl;
        }

        // Finds one launcher's installed games without asking anything. kind = "Steam", "Epic", "Xbox" or "GOG". Empty list when none are found.
        public static List<SteamGame> Detect(string kind)
        {
            List<SteamGame> res = new List<SteamGame>();
            Log.Test("Detect: " + kind);
            if (kind == "Steam")
            {
                string st = SteamLib.FindSteamPath();
                if (st != null)
                {
                    res = SteamLib.Installed(st);
                    foreach (SteamGame g in res) g.Source = "Steam";
                }
            }
            else if (kind == "Epic") EpicGames(null, res, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
            else if (kind == "Xbox")
            {
                foreach (string drive in FixedDrives())
                {
                    string x = Path.Combine(drive, "XboxGames");
                    if (Directory.Exists(x)) { Log.Test("Detect: Xbox folder " + x); KindDirs(x, "Xbox", res); }
                }
            }
            else if (kind == "GOG")
            {
                GogRegistry(res);
                if (res.Count == 0)
                    foreach (string drive in FixedDrives())
                        foreach (string rel in new string[] { "GOG Games", @"Program Files (x86)\GOG Galaxy\Games", @"Games\GOG Galaxy\Games" })
                        {
                            string x = Path.Combine(drive, rel);
                            if (Directory.Exists(x)) { Log.Test("Detect: GOG folder " + x); KindDirs(x, "GOG", res); }
                        }
            }
            else if (kind == "Ubisoft")
            {
                UbisoftRegistry(res);
                if (res.Count == 0)
                    foreach (string drive in FixedDrives())
                        foreach (string rel in new string[] { @"Program Files (x86)\Ubisoft\Ubisoft Game Launcher\games", @"Program Files\Ubisoft\Ubisoft Game Launcher\games", @"Ubisoft\Ubisoft Game Launcher\games" })
                        {
                            string x = Path.Combine(drive, rel);
                            if (Directory.Exists(x)) { Log.Test("Detect: Ubisoft folder " + x); KindDirs(x, "Ubisoft", res); }
                        }
            }
            else if (kind == "EA")
            {
                EaRegistry(res);
                if (res.Count == 0)
                    foreach (string drive in FixedDrives())
                        foreach (string rel in new string[] { @"Program Files\EA Games", @"Program Files (x86)\EA Games", @"Program Files (x86)\Origin Games", @"Program Files\Electronic Arts", @"EA Games" })
                        {
                            string x = Path.Combine(drive, rel);
                            if (Directory.Exists(x)) { Log.Test("Detect: EA folder " + x); KindDirs(x, "EA", res); }
                        }
            }
            return kind == "Steam" ? res : Finish(res);
        }

        // The same, for a folder the person picked by hand.
        public static List<SteamGame> ScanKind(string root, string kind)
        {
            root = root.TrimEnd('\\');
            List<SteamGame> res = new List<SteamGame>();
            Log.Test("Scan " + kind + " in " + root);
            if (kind == "Steam")
            {
                string lib = SteamLibOf(root);
                if (lib != null)
                {
                    res = SteamLib.Installed(lib);
                    foreach (SteamGame g in res) g.Source = "Steam";
                }
                return res;
            }
            if (kind == "Epic") return Scan(root);   // Epic's manifests under that folder, then any program folders
            if (kind == "GOG" || kind == "Xbox")
            {
                SteamGame one = OneGame(root, kind);   // the chosen folder may be one game
                if (one != null) res.Add(one);
                else KindDirs(root, kind, res);
            }
            else
            {
                KindDirs(root, kind, res);             // EA, Ubisoft: one folder per game
                if (res.Count == 0) { SteamGame one = OneGame(root, kind); if (one != null) res.Add(one); }   // or the folder is the game
            }
            return Finish(res);
        }

        // GOG: goggame-<id>.info in the game folder names the game and its main program.
        static SteamGame GogGame(string dir)
        {
            string[] infos;
            try { infos = Directory.GetFiles(dir, "goggame-*.info"); } catch (Exception) { return null; }
            foreach (string f in infos)
            {
                Dictionary<string, object> d = Json(f);
                string name = Str(d, "name");
                if (string.IsNullOrWhiteSpace(name)) continue;
                string rel = null, first = null;
                object tasks;
                System.Collections.IEnumerable list = (d.TryGetValue("playTasks", out tasks)) ? tasks as System.Collections.IEnumerable : null;
                if (list != null)
                    foreach (object t in list)
                    {
                        Dictionary<string, object> td = t as Dictionary<string, object>;
                        string p = Str(td, "path");
                        if (string.IsNullOrEmpty(p)) continue;
                        string cat = Str(td, "category");
                        if (string.Equals(Str(td, "isPrimary"), "True", StringComparison.OrdinalIgnoreCase)) { rel = p; break; }
                        if (first == null && (cat == null || cat.Equals("game", StringComparison.OrdinalIgnoreCase))) first = p;
                    }
                if (rel == null) rel = first;
                string exe = null;
                try { if (rel != null) exe = Path.Combine(dir, rel); } catch (Exception) { }
                if (exe == null || !File.Exists(exe)) exe = BestExe(dir, name);
                if (exe == null) continue;
                SteamGame g = new SteamGame();
                g.Name = name.Trim();
                g.Source = "GOG";
                g.Exe = exe;
                return g;
            }
            return null;
        }

        // Xbox / Game Pass: MicrosoftGame.config (in the folder or in its Content folder) holds the package name; the package family
        // name is completed from the installed-packages key in the registry, and the game starts through shell:AppsFolder.
        static SteamGame XboxGame(string dir, string leaf)
        {
            string cfg = Path.Combine(dir, "MicrosoftGame.config");
            if (!File.Exists(cfg)) cfg = Path.Combine(dir, @"Content\MicrosoftGame.config");
            if (!File.Exists(cfg)) return null;
            string text = File.ReadAllText(cfg);
            Match mi = XIdentity.Match(text), ma = XAppId.Match(text), mt = XTitle.Match(text), me = XExe.Match(text);
            string ident = mi.Success ? mi.Groups[1].Value : null;
            string appId = ma.Success ? ma.Groups[1].Value : "Game";
            string name = (mt.Success && mt.Groups[1].Value.IndexOf("ms-resource", StringComparison.OrdinalIgnoreCase) < 0) ? mt.Groups[1].Value : leaf;
            SteamGame g = new SteamGame();
            g.Name = name.Trim();
            g.Source = "Xbox";
            string pfn = ident == null ? null : PackageFamily(ident);
            if (pfn != null) { g.Url = "shell:AppsFolder\\" + pfn + "!" + appId; return g; }
            // The package is not registered (moved or half-installed): fall back to the program itself
            string exeDir = Path.GetDirectoryName(cfg);
            if (me.Success && File.Exists(Path.Combine(exeDir, me.Groups[1].Value))) { g.Exe = Path.Combine(exeDir, me.Groups[1].Value); return g; }
            Log.Test("Folder scan: Xbox game '" + g.Name + "' has no registered package and no program: skipped");
            return null;
        }

        // Name_publisherId of an installed Store package, from "Name_1.2.3.4_x64__publisherId".
        static string PackageFamily(string identityName)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages"))
                {
                    if (k == null) return null;
                    foreach (string sub in k.GetSubKeyNames())
                    {
                        if (!sub.StartsWith(identityName + "_", StringComparison.OrdinalIgnoreCase)) continue;
                        int i = sub.LastIndexOf("__", StringComparison.Ordinal);
                        if (i < 0 || i + 2 >= sub.Length) continue;
                        return sub.Substring(0, identityName.Length) + "_" + sub.Substring(i + 2);
                    }
                }
            }
            catch (Exception ex) { Log.Test("Folder scan: package lookup failed (" + ex.Message + ")"); }
            return null;
        }

        // Anything else: the game's name is the folder name and its program is the most likely .exe inside.
        static SteamGame FolderGame(string dir, string leaf)
        {
            string exe = BestExe(dir, leaf);
            if (exe == null) return null;
            SteamGame g = new SteamGame();
            g.Name = leaf.Trim();
            g.Source = "Folder";
            g.Exe = exe;
            return g;
        }

        static void Collect(string dir, int depth, List<string> into)
        {
            try { into.AddRange(Directory.GetFiles(dir, "*.exe")); } catch (Exception) { return; }
            if (depth >= 3) return;
            try
            {
                foreach (string sub in Directory.GetDirectories(dir))
                    if (!SkipDir.IsMatch(Path.GetFileName(sub))) Collect(sub, depth + 1, into);
            }
            catch (Exception) { }
        }

        // The program that most likely starts the game: not an installer / uninstaller / crash handler, named like the folder,
        // close to the top of the folder, and big.
        static string BestExe(string dir, string folderName)
        {
            List<string> files = new List<string>();
            Collect(dir, 0, files);
            string fn = Norm(folderName);
            string best = null;
            double bestScore = double.MinValue;
            foreach (string f in files)
            {
                string file = Path.GetFileName(f);
                if (SkipExe.IsMatch(file)) continue;
                string en = Norm(Path.GetFileNameWithoutExtension(file));
                double score = 0;
                if (en.Length > 0 && fn.Length > 0 && (en == fn || fn.IndexOf(en, StringComparison.Ordinal) >= 0 || en.IndexOf(fn, StringComparison.Ordinal) >= 0)) score += 1000;
                int depth = f.Substring(dir.Length).Split('\\').Length - 2;
                score -= 150 * Math.Max(0, depth);
                try { score += Math.Min(300, new FileInfo(f).Length / 1048576.0); } catch (Exception) { }
                if (score > bestScore) { bestScore = score; best = f; }
            }
            return best;
        }
    }

    static class NameUtil
    {
        static readonly Regex Brackets = new Regex(@"[\(\[\{][^\)\]\}]*[\)\]\}]", RegexOptions.Compiled);
        static readonly Regex Spaces = new Regex(@"\s+", RegexOptions.Compiled);

        // "Hades - Shortcut" -> "Hades"
        public static string Display(string fileNameNoExt)
        {
            string s = fileNameNoExt ?? "";
            while (true)
            {
                string t = s.TrimEnd();
                if (t.EndsWith(" - Shortcut", StringComparison.OrdinalIgnoreCase)) s = t.Substring(0, t.Length - 11);
                else break;
            }
            s = s.Trim();
            return s.Length == 0 ? (fileNameNoExt ?? "") : s;
        }

        public static string SearchTerm(string display)
        {
            string s = (display ?? "").Replace('_', ' ');
            s = Brackets.Replace(s, " ");
            s = s.Replace("\u00AE", "").Replace("\u2122", "").Replace("\u00A9", "");
            s = s.Replace('/', ' ').Replace('\\', ' ').Replace('?', ' ').Replace('#', ' ').Replace('%', ' ');
            s = Spaces.Replace(s, " ").Trim();
            return s.Length == 0 ? (display ?? "") : s;
        }

        // "Game: Subtitle" -> "Game"
        public static string Shorten(string term)
        {
            int i = term.IndexOf(':');
            if (i > 2) return term.Substring(0, i).Trim();
            i = term.IndexOf(" - ", StringComparison.Ordinal);
            if (i > 2) return term.Substring(0, i).Trim();
            return null;
        }

        static readonly Regex Noise = new Regex(@"\b(definitive|complete|ultimate|deluxe|goty|game of the year|remastered|remaster|enhanced|anniversary|directors? cut|edition|collection)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        static readonly HashSet<string> GenericNames = new HashSet<string>(new string[] {
            "game", "games", "launcher", "play", "start", "run", "main", "app", "application", "client", "setup", "install",
            "installer", "shortcut", "new", "test", "exe", "program", "default", "game launcher", "the game" });

        // "Game", "Launcher", "Play" ... say nothing about which game it is, so they must not be searched for as a title.
        public static bool IsGeneric(string term)
        {
            return string.IsNullOrWhiteSpace(term) || GenericNames.Contains(term.Trim().ToLowerInvariant());
        }

        public static string StripNoise(string s)
        {
            return Spaces.Replace(Noise.Replace(s ?? "", " "), " ").Trim();
        }

        static HashSet<string> Tokens(string s)
        {
            HashSet<string> set = new HashSet<string>();
            StringBuilder sb = new StringBuilder();
            foreach (char c in (s ?? "") + " ")
            {
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
                else if (sb.Length > 0) { set.Add(sb.ToString()); sb.Length = 0; }
            }
            return set;
        }

        // Share of words two titles have in common (0..1).
        public static double Overlap(string a, string b)
        {
            HashSet<string> ta = Tokens(a), tb = Tokens(b);
            if (ta.Count == 0 || tb.Count == 0) return 0;
            int common = ta.Count(x => tb.Contains(x));
            return common / (double)Math.Max(ta.Count, tb.Count);
        }

        // Search terms to try in order: the full title, then without the subtitle, without edition words,
        // then dropping trailing words one at a time ("Tekken 6 Native Online" -> "Tekken 6 Native" -> "Tekken 6").
        static readonly HashSet<string> StopTail = new HashSet<string>(new string[] { "of", "the", "and", "a", "an", "in", "to", "for", "de", "la", "vs", "on", "at" });

        public static List<string> Variants(string term)
        {
            List<string> res = new List<string>();
            Action<string> add = delegate(string v)
            {
                if (string.IsNullOrWhiteSpace(v)) return;
                v = v.Trim().TrimEnd('-', ':', '\u2013', '\u2014').Trim();
                if (v.Length < 2) return;
                // a cut-down title must not end in a dangling word ("Beast of", "The Legend of")
                if (res.Count > 0 && StopTail.Contains(v.Substring(v.LastIndexOf(' ') + 1).ToLowerInvariant())) return;
                if (!res.Contains(v, StringComparer.OrdinalIgnoreCase)) res.Add(v);
            };
            add(term);
            string sh = Shorten(term);
            if (sh != null) add(sh);
            string ns = StripNoise(term);
            if (ns != term) add(ns);
            if (sh != null) add(StripNoise(sh));
            // then drop trailing words one at a time, but never down to a short generic name ("Final Fantasy", "Resident Evil"):
            // the result needs 3+ words or a number in it ("Tekken 6")
            string baseTerm = sh != null ? StripNoise(sh) : ns;
            string[] w = baseTerm.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int n = w.Length - 1; n >= 2; n--)
            {
                string cand = string.Join(" ", w, 0, n);
                if (n < 3 && !cand.Any(char.IsDigit)) continue;
                add(cand);
            }
            return res;
        }

        public static string Norm(string s)
        {
            if (s == null) return "";
            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        public static string SafeFile(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s;
        }
    }

    // ------------------------------------------------------------------ images

    static class ImageUtil
    {
        static ImageCodecInfo jpeg;

        static void SaveJpeg(Image img, string path, long quality)
        {
            if (jpeg == null)
            {
                foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders())
                    if (c.MimeType == "image/jpeg") { jpeg = c; break; }
            }
            EncoderParameters ep = new EncoderParameters(1);
            ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
            img.Save(path, jpeg, ep);
        }

        // Decode a downloaded image, flatten it to <=600px wide and store it as JPEG in the cache.
        public static bool SaveCover(byte[] data, string path)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(data))
                using (Image src = Image.FromStream(ms))
                {
                    int w = src.Width, h = src.Height;
                    if (w <= 0 || h <= 0) return false;
                    int tw = Math.Min(w, 600);
                    int th = (int)Math.Round(h * (tw / (double)w));
                    using (Bitmap bmp = new Bitmap(tw, th, PixelFormat.Format24bppRgb))
                    {
                        using (Graphics g = Graphics.FromImage(bmp))
                        using (ImageAttributes ia = new ImageAttributes())
                        {
                            ia.SetWrapMode(WrapMode.TileFlipXY);
                            g.Clear(Color.FromArgb(18, 23, 34));
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.CompositingQuality = CompositingQuality.HighQuality;
                            g.DrawImage(src, new Rectangle(0, 0, tw, th), 0, 0, w, h, GraphicsUnit.Pixel, ia);
                        }
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                        string tmp = path + ".tmp";
                        SaveJpeg(bmp, tmp, 90L);
                        Paths.Commit(tmp, path);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Write("SaveCover failed: " + ex.Message);
                return false;
            }
        }

        // Bounding box of the visible (not transparent) pixels, so a logo with a wide empty margin is cropped to the artwork itself.
        static Rectangle OpaqueBounds(Bitmap bmp)
        {
            int w = bmp.Width, h = bmp.Height;
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = bd.Stride;
                byte[] buf = new byte[stride * h];
                System.Runtime.InteropServices.Marshal.Copy(bd.Scan0, buf, 0, buf.Length);
                int minX = w, minY = h, maxX = -1, maxY = -1;
                for (int y = 0; y < h; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        if (buf[row + x * 4 + 3] > 24)
                        {
                            if (x < minX) minX = x;
                            if (x > maxX) maxX = x;
                            if (y < minY) minY = y;
                            if (y > maxY) maxY = y;
                        }
                    }
                }
                if (maxX < minX || maxY < minY) return Rectangle.Empty;
                return new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
            }
            finally { bmp.UnlockBits(bd); }
        }

        // Decode a downloaded logo, crop the transparent margin, limit it to 900x360 and store it as PNG (keeps the transparency).
        public static bool SaveLogo(byte[] data, string path)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(data))
                using (Image src = Image.FromStream(ms))
                {
                    int w = src.Width, h = src.Height;
                    if (w <= 0 || h <= 0 || (long)w * h > 40000000L) return false;
                    using (Bitmap full = new Bitmap(w, h, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics g = Graphics.FromImage(full))
                            g.DrawImage(src, new Rectangle(0, 0, w, h), 0, 0, w, h, GraphicsUnit.Pixel);
                        Rectangle r = OpaqueBounds(full);
                        if (r.Width < 8 || r.Height < 8) return false;
                        double sc = Math.Min(1.0, Math.Min(900.0 / r.Width, 360.0 / r.Height));
                        int tw = Math.Max(1, (int)Math.Round(r.Width * sc));
                        int th = Math.Max(1, (int)Math.Round(r.Height * sc));
                        using (Bitmap outb = new Bitmap(tw, th, PixelFormat.Format32bppArgb))
                        {
                            using (Graphics g = Graphics.FromImage(outb))
                            using (ImageAttributes ia = new ImageAttributes())
                            {
                                ia.SetWrapMode(WrapMode.TileFlipXY);
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                                g.CompositingMode = CompositingMode.SourceCopy;
                                g.DrawImage(full, new Rectangle(0, 0, tw, th), r.X, r.Y, r.Width, r.Height, GraphicsUnit.Pixel, ia);
                            }
                            Directory.CreateDirectory(Path.GetDirectoryName(path));
                            string tmp = path + ".tmp";
                            outb.Save(tmp, ImageFormat.Png);
                            Paths.Commit(tmp, path);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Write("SaveLogo failed: " + ex.Message);
                return false;
            }
        }

        // Load a cached logo for drawing (UI thread, small file). The caller owns the bitmap. null = missing or unreadable.
        public static Bitmap LoadLogo(string path)
        {
            try
            {
                byte[] data = File.ReadAllBytes(path);
                using (MemoryStream ms = new MemoryStream(data))
                using (Image src = Image.FromStream(ms))
                {
                    Bitmap bmp = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppPArgb);
                    using (Graphics g = Graphics.FromImage(bmp))
                        g.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel);
                    return bmp;
                }
            }
            catch (Exception ex)
            {
                Log.Write("LoadLogo failed: " + ex.Message);
                return null;
            }
        }

        [ThreadStatic] static byte[] readBuf;   // only the single art-decoder thread uses LoadScaled

        // Load a cached cover scaled down for display (premultiplied alpha = fastest to draw).
        public static Bitmap LoadScaled(string path, int maxW)
        {
            try
            {
                int got = 0;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    int len = (int)fs.Length;
                    if (readBuf == null || readBuf.Length < len) readBuf = new byte[Math.Max(len, 262144)];   // reused: no large allocation per cover
                    while (got < len)
                    {
                        int n = fs.Read(readBuf, got, len - got);
                        if (n <= 0) break;
                        got += n;
                    }
                }
                using (MemoryStream ms = new MemoryStream(readBuf, 0, got, false))
                using (Image src = Image.FromStream(ms))
                {
                    int tw = Math.Min(src.Width, Math.Max(120, maxW));
                    int th = (int)Math.Round(src.Height * (tw / (double)src.Width));
                    Bitmap bmp = new Bitmap(tw, th, PixelFormat.Format32bppPArgb);
                    using (Graphics g = Graphics.FromImage(bmp))
                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetWrapMode(WrapMode.TileFlipXY);
                        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(src, new Rectangle(0, 0, tw, th), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel, ia);
                    }
                    return bmp;
                }
            }
            catch (Exception ex)
            {
                Log.Write("LoadScaled failed: " + ex.Message);
                return null;
            }
        }
    }

    // ------------------------------------------------------------------ SteamGridDB client

    static class Sgdb
    {
        const string Base = "https://www.steamgriddb.com/api/v2";
        public static volatile bool KeyRejected;

        // After an HTTP 429 EVERY download thread pauses (not only the one that was told), so the queue does not keep hammering the server.
        static int coolUntil;      // Environment.TickCount at which requests may go on
        static bool cooling;
        static readonly object coolLock = new object();

        static void Cooldown(int ms)
        {
            lock (coolLock)
            {
                int until = unchecked(Environment.TickCount + ms);
                if (!cooling || unchecked(until - coolUntil) > 0) coolUntil = until;
                cooling = true;
            }
        }

        static void WaitCooldown()
        {
            while (true)
            {
                int left;
                lock (coolLock)
                {
                    if (!cooling) return;
                    left = unchecked(coolUntil - Environment.TickCount);
                    if (left <= 0) { cooling = false; return; }
                }
                Thread.Sleep(Math.Min(left, 1000));
            }
        }

        static Dictionary<string, object> ParseObj(string json)
        {
            try
            {
                JavaScriptSerializer ser = new JavaScriptSerializer();
                ser.MaxJsonLength = int.MaxValue;
                return ser.DeserializeObject(json) as Dictionary<string, object>;
            }
            catch { return null; }
        }

        static List<object> AsList(Dictionary<string, object> d, string key)
        {
            List<object> res = new List<object>();
            object o;
            if (!d.TryGetValue(key, out o) || o == null || o is string) return res;
            System.Collections.IEnumerable en = o as System.Collections.IEnumerable;
            if (en == null) return res;
            foreach (object x in en) res.Add(x);
            return res;
        }

        static string Str(Dictionary<string, object> d, string key)
        {
            object o;
            if (d.TryGetValue(key, out o) && o != null) return Convert.ToString(o, CultureInfo.InvariantCulture);
            return null;
        }

        static double Num(Dictionary<string, object> d, string key)
        {
            object o;
            if (d.TryGetValue(key, out o) && o != null)
            {
                try { return Convert.ToDouble(o, CultureInfo.InvariantCulture); }
                catch { }
            }
            return 0;
        }

        // Returns the body, or null on failure (status says why; 0 = network problem).
        public static string GetJson(string url, string key, out HttpStatusCode status)
        {
            status = 0;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                WaitCooldown();
                try
                {
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                    req.UserAgent = "GameLauncher/1.0";
                    req.Accept = "application/json";
                    req.Headers["Authorization"] = "Bearer " + key;
                    req.Timeout = 20000;
                    req.ReadWriteTimeout = 20000;
                    using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    {
                        status = resp.StatusCode;
                        using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                            return sr.ReadToEnd();
                    }
                }
                catch (WebException ex)
                {
                    HttpWebResponse r = ex.Response as HttpWebResponse;
                    if (r != null)
                    {
                        status = r.StatusCode;
                        string retryAfter = r.Headers["Retry-After"];   // read before Close: a closed response refuses its headers
                        r.Close();
                        if ((int)status == 429)
                        {
                            int secs;
                            int ms = 3000 * (attempt + 1);
                            if (int.TryParse(retryAfter, NumberStyles.None, CultureInfo.InvariantCulture, out secs) && secs > 0) ms = Math.Min(secs, 30) * 1000;
                            Log.Debug("SteamGridDB: HTTP 429, all downloads pause for " + (ms / 1000).ToString(CultureInfo.InvariantCulture) + " s");
                            Cooldown(ms);
                            continue;
                        }
                        return null;
                    }
                    if (attempt >= 2) return null;
                    Thread.Sleep(800);
                }
                catch (Exception ex)
                {
                    Log.Write("GetJson error: " + ex.Message);
                    return null;
                }
            }
            return null;
        }

        public static byte[] Bytes(string url)
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = "GameLauncher/1.0";
                req.Timeout = 30000;
                req.ReadWriteTimeout = 30000;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream s = resp.GetResponseStream())
                using (MemoryStream ms = new MemoryStream())
                {
                    byte[] buf = new byte[16384];
                    int n;
                    while ((n = s.Read(buf, 0, buf.Length)) > 0)
                    {
                        ms.Write(buf, 0, n);
                        if (ms.Length > 20 * 1024 * 1024) return null;
                    }
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                Log.Write("Download failed: " + ex.Message);
                return null;
            }
        }

        // >0 SteamGridDB game id for a Steam app, 0 = SteamGridDB does not know it, -1 = error (status says why).
        public static int GameBySteam(int appId, string key, out HttpStatusCode status)
        {
            string json = GetJson(Base + "/games/steam/" + appId.ToString(CultureInfo.InvariantCulture), key, out status);
            if (json == null) return (int)status == 404 ? 0 : -1;
            Dictionary<string, object> root = ParseObj(json);
            if (root == null) return -1;
            object o;
            if (!root.TryGetValue("data", out o)) return 0;
            Dictionary<string, object> d = o as Dictionary<string, object>;
            if (d == null) return 0;
            int id = (int)Num(d, "id");
            return id > 0 ? id : 0;
        }
        // >0 game id, 0 = no match, -1 = error. strict = only accept results whose words closely match the term.
        public static int Search(string term, string key, out HttpStatusCode status, bool strict = false)
        {
            string json = GetJson(Base + "/search/autocomplete/" + Uri.EscapeDataString(term), key, out status);
            if (json == null) return -1;
            Dictionary<string, object> root = ParseObj(json);
            if (root == null) return -1;
            string want = NameUtil.Norm(term);
            int first = 0, best = 0, count = 0;
            double bs = 0;
            foreach (object o in AsList(root, "data"))
            {
                Dictionary<string, object> d = o as Dictionary<string, object>;
                if (d == null) continue;
                int id = (int)Num(d, "id");
                if (id <= 0) continue;
                if (first == 0) first = id;
                string nm = Str(d, "name");
                if (NameUtil.Norm(nm) == want) return id;
                if (count++ < 8)
                {
                    double sc = NameUtil.Overlap(term, nm);
                    if (sc > bs) { bs = sc; best = id; }
                }
            }
            if (strict) return bs >= 0.6 ? best : 0;
            return best > 0 ? best : first;
        }

        static List<ArtCandidate> ParseGrids(string json, bool portraitOnly = true)
        {
            if (json == null) return null;
            Dictionary<string, object> root = ParseObj(json);
            if (root == null) return null;
            List<ArtCandidate> res = new List<ArtCandidate>();
            foreach (object o in AsList(root, "data"))
            {
                Dictionary<string, object> d = o as Dictionary<string, object>;
                if (d == null) continue;
                ArtCandidate c = new ArtCandidate();
                c.Url = Str(d, "url");
                if (string.IsNullOrEmpty(c.Url)) continue;
                c.Thumb = Str(d, "thumb");
                c.W = (int)Num(d, "width");
                c.H = (int)Num(d, "height");
                c.Score = Num(d, "score");
                string mime = Str(d, "mime");
                if (mime != null && mime.IndexOf("webp", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (c.Url.EndsWith(".webp", StringComparison.OrdinalIgnoreCase)) continue;
                if (portraitOnly && c.W > 0 && c.H > 0 && c.H <= c.W) continue;   // portrait capsules only
                res.Add(c);
            }
            return res.OrderByDescending(x => x.Score).ToList();
        }

        // Portrait capsules (600x900 and the other common Steam sizes), best-rated first. null = error.
        public static List<ArtCandidate> Grids(int gameId, string key, out HttpStatusCode status)
        {
            string id = gameId.ToString(CultureInfo.InvariantCulture);
            List<ArtCandidate> list = ParseGrids(GetJson(Base + "/grids/game/" + id + "?dimensions=600x900,342x482,660x930&types=static", key, out status));
            if (list != null && list.Count == 0)
                list = ParseGrids(GetJson(Base + "/grids/game/" + id + "?types=static", key, out status));
            return list;
        }

        // Title logos (transparent PNG), best-rated first. null = error (status says why; 404 = none).
        public static List<ArtCandidate> Logos(int gameId, string key, out HttpStatusCode status)
        {
            string id = gameId.ToString(CultureInfo.InvariantCulture);
            List<ArtCandidate> list = ParseGrids(GetJson(Base + "/logos/game/" + id + "?types=static&mimes=image/png", key, out status), false);
            if (list != null && list.Count == 0)
                list = ParseGrids(GetJson(Base + "/logos/game/" + id + "?types=static", key, out status), false);
            return list;
        }
    }

    // "SteamGridDB has no capsule / no logo for this game" is remembered in library.json ("nf" / "nologo" = UTC seconds) for 14 days, so a
    // big library is not asked the same questions again at every start. Errors (no network, HTTP 429) are never remembered.
    static class NegCache
    {
        const long TtlSeconds = 14L * 24L * 3600L;
        static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static long Now()
        {
            return (long)(DateTime.UtcNow - Epoch).TotalSeconds;
        }

        public static bool Fresh(LibraryData lib, string file, string key)
        {
            long t = lib.GetLong(file, key, 0);
            if (t <= 0) return false;
            long age = Now() - t;
            return age >= 0 && age < TtlSeconds;
        }
    }

    // Background worker pool that fetches art. Idle threads block, so there is no CPU use when nothing is queued.
    class ArtService
    {
        class Job
        {
            public Game G;
            public bool Force;
            public bool Next;
            public bool Pick;
            public bool LogoPick;   // apply the logo index chosen in the picker (cover untouched)
            public bool LogoOnly;   // a launch asked for the logo: the capsule is not touched
            public bool LogoFirst;  // do the logo before the capsule (a launch is waiting for it)
            public bool CoverOnly;  // background job: only the capsule; the logos follow as a second phase once every capsule is done
        }

        // The waiting jobs. A job started by the user (launch, picker, Re-download, Next artwork) goes to the FRONT, so it does not wait behind
        // the capsules of the whole library; the start-up jobs go to the back in order.
        readonly LinkedList<Job> pending = new LinkedList<Job>();
        readonly object qlock = new object();

        // Session caches: duplicates ("- Copy", "- Copy (2)") and repeated lookups ask SteamGridDB only once.
        static readonly Dictionary<string, int> gidCache = new Dictionary<string, int>();
        static readonly Dictionary<int, List<ArtCandidate>> gridCache = new Dictionary<int, List<ArtCandidate>>();

        static int GidCacheGet(string k)
        {
            lock (gidCache) { int v; return gidCache.TryGetValue(k, out v) ? v : 0; }
        }

        static void GidCachePut(string k, int v)
        {
            lock (gidCache) { gidCache[k] = v; }
        }

        // fresh = ask SteamGridDB again (Re-download / Next artwork); the answer is stored for the others.
        static List<ArtCandidate> GridsCached(int gid, string key, out HttpStatusCode status, bool fresh)
        {
            if (!fresh)
                lock (gridCache)
                {
                    List<ArtCandidate> hit;
                    if (gridCache.TryGetValue(gid, out hit)) { status = HttpStatusCode.OK; return hit; }
                }
            List<ArtCandidate> l = Sgdb.Grids(gid, key, out status);
            if (l != null && l.Count > 0) lock (gridCache) { gridCache[gid] = l; }
            return l;
        }
        readonly LibraryData lib;
        readonly Func<string> getKey;
        public Action<Game> OnChanged;
        static readonly Dictionary<int, List<ArtCandidate>> logoCache = new Dictionary<int, List<ArtCandidate>>();

        // Same as GridsCached, for title logos.
        static List<ArtCandidate> LogosCached(int gid, string key, out HttpStatusCode status, bool fresh)
        {
            if (!fresh)
                lock (logoCache)
                {
                    List<ArtCandidate> hit;
                    if (logoCache.TryGetValue(gid, out hit)) { status = HttpStatusCode.OK; return hit; }
                }
            List<ArtCandidate> l = Sgdb.Logos(gid, key, out status);
            if (l != null) lock (logoCache) { logoCache[gid] = l; }
            return l;
        }

        public ArtService(LibraryData lib, Func<string> getKey)
        {
            this.lib = lib;
            this.getKey = getKey;
            for (int i = 0; i < 3; i++)
            {
                Thread t = new Thread(Run);
                t.IsBackground = true;
                t.Start();
            }
        }

        // user = a request from a person (front of the queue; kept and run right after the game's running job instead of being dropped).
        // A plain background request (user = false) is ignored when the game already has a job, as before.
        void Submit(Job j, bool user)
        {
            Game g = j.G;
            bool parked = false;
            lock (g)
            {
                if (g.Queued)
                {
                    if (!user) return;
                    if (g.AgainJob == null || !j.LogoOnly) g.AgainJob = j;
                    parked = true;
                }
                else g.Queued = true;
            }
            lock (qlock)
            {
                if (parked)
                {
                    // the game's own job may still be waiting in line: bring it forward too
                    for (LinkedListNode<Job> n = pending.First; n != null; n = n.Next)
                    {
                        if (n.Value.G != g) continue;
                        if (j.LogoOnly) n.Value.LogoFirst = true;
                        pending.Remove(n);
                        pending.AddFirst(n);
                        break;
                    }
                    return;
                }
                if (user) pending.AddFirst(j); else pending.AddLast(j);
                Monitor.Pulse(qlock);
            }
        }

        public void Enqueue(Game g, bool force, bool next)
        {
            Job j = new Job();
            j.G = g;
            j.Force = force;
            j.Next = next;
            j.CoverOnly = !force && !next;   // start-up / rescan: covers first, then the logos (see MainForm.TryStartLogoPhase)
            Submit(j, force || next);
        }

        // Re-apply the cover (or, with logo, the logo) chosen in the picker without searching again.
        public void EnqueuePick(Game g, bool logo)
        {
            Job j = new Job();
            j.G = g;
            j.Force = true;
            j.Pick = !logo;
            j.LogoPick = logo;
            Submit(j, true);
        }

        // Background fill: fetch the logo of a game that already has its capsule, at the back of the queue (nothing waits for it).
        public void EnqueueLogoLater(Game g)
        {
            Job j = new Job();
            j.G = g;
            j.LogoOnly = true;
            Submit(j, false);
        }

        // A launch needs the game's logo now: only the logo is fetched (the capsule is left alone), first in line.
        public void EnqueueLogo(Game g)
        {
            Job j = new Job();
            j.G = g;
            j.LogoOnly = true;
            j.LogoFirst = true;
            Submit(j, true);
        }

        int FindGameId(Game g, string key, out HttpStatusCode status)
        {
            status = 0;
            string term = lib.GetString(g.FileName, "search");
            if (string.IsNullOrEmpty(term) && g.SteamAppId > 0)
            {
                // a Steam shortcut knows its exact game: ask SteamGridDB for that Steam app instead of guessing from the name
                int sid = GidCacheGet("S" + g.SteamAppId.ToString(CultureInfo.InvariantCulture));
                if (sid > 0) status = HttpStatusCode.OK;
                else
                {
                    sid = Sgdb.GameBySteam(g.SteamAppId, key, out status);
                    if (sid > 0) GidCachePut("S" + g.SteamAppId.ToString(CultureInfo.InvariantCulture), sid);
                }
                Log.Test("Art: '" + g.Name + "' is Steam app " + g.SteamAppId.ToString(CultureInfo.InvariantCulture) + " -> SteamGridDB id " + sid.ToString(CultureInfo.InvariantCulture)
                    + " (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + (sid > 0 ? ", match by Steam app id" : ", falling back to the name search") + ")");
                if (sid > 0)
                {
                    Log.Write("Art match: '" + g.Name + "' -> id " + sid.ToString(CultureInfo.InvariantCulture) + " via Steam app " + g.SteamAppId.ToString(CultureInfo.InvariantCulture));
                    Log.Check("PASS", "Artwork lookup", "'" + g.Name + "' matched by its Steam app id");
                    return sid;
                }
                if (Rejected(status)) return -1;
            }
            if (string.IsNullOrEmpty(term))
            {
                term = NameUtil.SearchTerm(g.Name);
                if (NameUtil.IsGeneric(term))
                {
                    if (!string.IsNullOrEmpty(g.NameHint)) term = g.NameHint;
                    else
                    {
                        Log.Write("Art: '" + g.Name + "' is too generic to search for; rename the shortcut or use 'Search with a different name'");
                        Log.Check("WARN", "Artwork lookup", "'" + g.Name + "' is too generic to search for (rename it or use 'Search with a different name')");
                        return 0;
                    }
                }
            }
            Log.Test("Art: searching SteamGridDB by name for '" + term + "' (shortcut '" + g.Name + "')");
            List<string> vars = NameUtil.Variants(term);
            int gid = 0;
            for (int i = 0; i < vars.Count; i++)
            {
                string ck = "N" + (i > 0 ? "s:" : "l:") + vars[i].ToLowerInvariant();
                gid = GidCacheGet(ck);
                if (gid > 0) status = HttpStatusCode.OK;
                else
                {
                    gid = Sgdb.Search(vars[i], key, out status, i > 0);
                    if (gid > 0) GidCachePut(ck, gid);
                }
                if (gid != 0)
                {
                    if (gid > 0)
                    {
                        Log.Write("Art match: '" + g.Name + "' -> id " + gid.ToString(CultureInfo.InvariantCulture) + " via '" + vars[i] + "'");
                        Log.Check("PASS", "Artwork lookup", "'" + g.Name + "' matched via '" + vars[i] + "'");
                    }
                    break;
                }
            }
            if (gid == 0)
            {
                Log.Write("Art match: nothing found for '" + g.Name + "' (tried " + vars.Count.ToString(CultureInfo.InvariantCulture) + " search terms)");
                Log.Check("WARN", "Artwork lookup", "nothing found for '" + g.Name + "' (tried " + vars.Count.ToString(CultureInfo.InvariantCulture) + " search terms)");
            }
            return gid;
        }

        // Candidate artwork for the picker (cached on the game after the first fetch).
        public List<ArtCandidate> LoadCandidates(Game g, bool logos)
        {
            List<ArtCandidate> have = logos ? g.LogoCandidates : g.Candidates;
            if (have != null) return have;
            string key = getKey();
            if (string.IsNullOrEmpty(key)) return null;
            HttpStatusCode st;
            int gid = (int)lib.GetLong(g.FileName, "gid", 0);
            if (gid <= 0) gid = (int)lib.GetLong(g.FileName, "agid", 0);
            if (gid <= 0) gid = FindGameId(g, key, out st);
            if (gid <= 0) return null;
            g.GameId = gid;
            List<ArtCandidate> c = logos ? LogosCached(gid, key, out st, false) : GridsCached(gid, key, out st, false);
            if (c != null) { if (logos) g.LogoCandidates = c; else g.Candidates = c; }
            return c;
        }

        void Notify(Game g)
        {
            Action<Game> cb = OnChanged;
            if (cb != null) cb(g);
        }

        void Run()
        {
            while (true)
            {
                Job j;
                lock (qlock)
                {
                    while (pending.Count == 0) Monitor.Wait(qlock);
                    j = pending.First.Value;
                    pending.RemoveFirst();
                }
                try { Process(j); }
                catch (Exception ex)
                {
                    Log.Write("Art job failed for " + j.G.Name + ": " + ex.Message);
                    if (!j.LogoPick && !j.LogoOnly) j.G.State = ArtState.Error;
                    if (j.G.LogoState == ArtState.Fetching) j.G.LogoState = ArtState.Error;
                    Notify(j.G);
                }
                finally
                {
                    Job again = null;
                    lock (j.G) { j.G.Queued = false; again = j.G.AgainJob as Job; j.G.AgainJob = null; }
                    if (again == null && j.G.LogoState == ArtState.Fetching)
                    {
                        j.G.LogoState = File.Exists(j.G.LogoPath) ? ArtState.Ready : ArtState.Pending;   // nothing was left to fetch: take it out of the count
                        Notify(j.G);
                    }
                    if (again != null && !j.G.Removed) Submit(again, true);   // the request that arrived while this job ran
                }
            }
        }

        static bool Rejected(HttpStatusCode s)
        {
            return (int)s == 401 || (int)s == 403;
        }

        // One job caches both pictures of a game: the capsule and, right after it, the title logo (best effort; the capsule decides the job's state).
        // A cached capsule is not fetched again, and a game that has one but no logo yet (added before logos existed) only gets the logo.
        void Process(Job j)
        {
            Game g = j.G;
            if (g.Removed) return;
            bool cover = !j.LogoPick && !j.LogoOnly && (j.Force || j.Next || !File.Exists(g.CachePath));
            bool logo = j.LogoPick || (!j.Pick && !j.Next && !j.CoverOnly && (j.Force || (!g.NoLogo && !File.Exists(g.LogoPath))));
            if (logo && j.LogoFirst) { ProcessLogo(j); logo = false; }   // a launch is waiting for it
            if (cover)
            {
                if (!ProcessCover(j))
                {
                    // no portrait capsule, but SteamGridDB does know the game: its logo may still exist
                    if (logo && !g.Removed && g.State == ArtState.NotFound && g.GameId > 0) ProcessLogo(j);
                    return;
                }
            }
            else if (!j.LogoPick && !j.LogoOnly)
            {
                g.State = ArtState.Ready;
                Notify(g);
            }
            if (logo && !g.Removed) ProcessLogo(j);
        }

        bool ProcessCover(Job j)
        {
            Game g = j.G;
            string key = getKey();
            if (string.IsNullOrEmpty(key) || Sgdb.KeyRejected)
            {
                g.State = ArtState.NoKey;
                Notify(g);
                return false;
            }

            g.State = ArtState.Fetching;
            Notify(g);
            HttpStatusCode status = 0;

            List<ArtCandidate> cands = g.Candidates;
            if (cands == null || (j.Force && !j.Next && !j.Pick))
            {
                int gid = (int)lib.GetLong(g.FileName, "gid", 0);
                if (gid <= 0 && !j.Force) gid = (int)lib.GetLong(g.FileName, "agid", 0);   // found earlier (by the logo job or a former run): no new search
                if (gid <= 0)
                {
                    gid = FindGameId(g, key, out status);
                    if (gid > 0) lib.Set(g.FileName, "agid", (long)gid);   // remembered for the logo job (a "gid" typed by the user stays the only one that overrides a search)
                    else if (gid == 0) lib.Set(g.FileName, "agid", null);
                }
                if (Rejected(status)) { Sgdb.KeyRejected = true; Log.Write("SteamGridDB rejected the API key (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ")"); Log.Check("FAIL", "Artwork key", "SteamGridDB rejected the key"); g.State = ArtState.NoKey; Notify(g); return false; }
                if (gid < 0) { Log.Write("Art: search failed for '" + g.Name + "' (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ")"); g.State = ArtState.Error; Notify(g); return false; }
                if (gid == 0) { g.GameId = 0; g.State = ArtState.NotFound; lib.Set(g.FileName, "nf", NegCache.Now()); Notify(g); return false; }
                g.GameId = gid;

                cands = GridsCached(gid, key, out status, j.Force);
                if (Rejected(status)) { Sgdb.KeyRejected = true; Log.Write("SteamGridDB rejected the API key (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ")"); Log.Check("FAIL", "Artwork key", "SteamGridDB rejected the key"); g.State = ArtState.NoKey; Notify(g); return false; }
                if (cands == null) { Log.Write("Art: couldn't list artwork for '" + g.Name + "' (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ")"); g.State = ((int)status == 404) ? ArtState.NotFound : ArtState.Error; if (g.State == ArtState.NotFound) lib.Set(g.FileName, "nf", NegCache.Now()); Notify(g); return false; }
                g.Candidates = cands;
            }

            if (cands.Count == 0) { Log.Write("Art: no portrait artwork for '" + g.Name + "'"); g.State = ArtState.NotFound; lib.Set(g.FileName, "nf", NegCache.Now()); Notify(g); return false; }

            int idx = (int)lib.GetLong(g.FileName, "art", 0);
            if (j.Next) idx++;
            idx = ((idx % cands.Count) + cands.Count) % cands.Count;

            bool saved = false;
            int tries = Math.Min(cands.Count, 6);
            for (int n = 0; n < tries && !saved; n++)
            {
                int k = (idx + n) % cands.Count;
                byte[] data = Sgdb.Bytes(cands[k].Url);
                if (data == null) continue;
                if (ImageUtil.SaveCover(data, g.CachePath))
                {
                    saved = true;
                    lib.Set(g.FileName, "art", k == 0 ? null : (object)(long)k);
                }
            }

            if (saved)
            {
                g.ArtVersion = g.ArtVersion + 1;
                g.State = ArtState.Ready;
                lib.Set(g.FileName, "nf", null);
            }
            else { g.State = ArtState.Error; Log.Write("Art: couldn't download or save artwork for '" + g.Name + "'"); }
            Notify(g);
            return saved;
        }

        // The title logo, chosen the same way as the capsule: the index in library.json ("logo"), the candidates kept on the game for the picker.
        void ProcessLogo(Job j)
        {
            Game g = j.G;
            string key = getKey();
            if (string.IsNullOrEmpty(key) || Sgdb.KeyRejected) { g.LogoState = ArtState.NoKey; Notify(g); return; }
            g.LogoState = ArtState.Fetching;
            HttpStatusCode status = 0;
            List<ArtCandidate> list = g.LogoCandidates;
            if (list == null || (j.Force && !j.LogoPick))
            {
                int gid = (int)lib.GetLong(g.FileName, "gid", 0);
                if (gid <= 0 && !j.Force) gid = (int)lib.GetLong(g.FileName, "agid", 0);   // the id the capsule job found: no new name search
                if (gid <= 0)
                {
                    gid = FindGameId(g, key, out status);
                    if (gid > 0) lib.Set(g.FileName, "agid", (long)gid);   // kept: the next start does not search the name again
                }
                if (Rejected(status)) { Sgdb.KeyRejected = true; g.LogoState = ArtState.NoKey; Notify(g); return; }
                if (gid < 0) { g.LogoState = ArtState.Error; Notify(g); return; }
                if (gid == 0) { g.NoLogo = true; g.LogoState = ArtState.NotFound; lib.Set(g.FileName, "nologo", NegCache.Now()); Notify(g); return; }
                g.GameId = gid;
                list = LogosCached(gid, key, out status, j.Force);
                if (list == null)
                {
                    if ((int)status == 404) { g.NoLogo = true; g.LogoState = ArtState.NotFound; lib.Set(g.FileName, "nologo", NegCache.Now()); }
                    else g.LogoState = ArtState.Error;
                    Notify(g);
                    return;
                }
                g.LogoCandidates = list;
            }
            if (list.Count == 0)
            {
                g.NoLogo = true;
                g.LogoState = ArtState.NotFound;
                lib.Set(g.FileName, "nologo", NegCache.Now());
                try { if (File.Exists(g.LogoPath)) File.Delete(g.LogoPath); } catch { }   // a different game now: the old logo would be wrong
                Log.Write("Logo: none on SteamGridDB for '" + g.Name + "'");
                Notify(g);
                return;
            }
            g.NoLogo = false;
            lib.Set(g.FileName, "nologo", null);
            int idx = (int)lib.GetLong(g.FileName, "logo", 0);
            idx = ((idx % list.Count) + list.Count) % list.Count;
            bool saved = false;
            int tries = Math.Min(list.Count, 4);
            for (int n = 0; n < tries && !saved; n++)
            {
                int k = (idx + n) % list.Count;
                byte[] data = Sgdb.Bytes(list[k].Url);
                if (data == null) continue;
                if (ImageUtil.SaveLogo(data, g.LogoPath))
                {
                    saved = true;
                    lib.Set(g.FileName, "logo", k == 0 ? null : (object)(long)k);
                }
            }
            if (saved) g.LogoState = ArtState.Ready;
            else
            {
                g.LogoState = ArtState.Error;
                Log.Write("Logo: couldn't download or save a logo for '" + g.Name + "'");
            }
            Notify(g);
        }
    }

    // ------------------------------------------------------------------ controls

    class FlatButton : Control
    {
        public string Glyph = "\uE713";
        bool nav;
        public bool NavSelected { get { return nav; } set { if (nav != value) { nav = value; Invalidate(); } } }
        bool hover;
        bool down;
        readonly Font iconFont = new Font(Theme.IconFont, 12f);

        public FlatButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Backdrop.PaintBar(g, this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Theme.Round(r, Math.Min(r.Width, r.Height) / 2f))   // v2.28.0: a round button, like Facebook's header icons
            {
                Color fill = (down || nav || hover) ? Theme.BtnHover : Theme.Btn;
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                if (nav)
                    using (Pen pen = new Pen(Theme.Accent, 2f)) g.DrawPath(pen, p);
            }
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush((hover || nav) ? Theme.Text : Theme.Muted))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(Glyph, iconFont, tb, new RectangleF(0, 0, Width, Height), sf);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) iconFont.Dispose();
            base.Dispose(disposing);
        }
    }

    class SearchBox : Control
    {
        public readonly TextBox Box = new TextBox();
        readonly Font iconFont = new Font(Theme.IconFont, 11f);
        Font hintFont = new Font("Segoe UI", 11f);

        public SearchBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Box.BorderStyle = BorderStyle.None;
            Box.BackColor = Theme.Field;
            Box.ForeColor = Theme.Text;
            Box.Font = new Font("Segoe UI", 11f);
            Controls.Add(Box);
            Box.HandleCreated += delegate { SetCue(); };
            Box.GotFocus += delegate { Invalidate(); };
            Box.LostFocus += delegate { Invalidate(); };
            Box.TextChanged += delegate { Invalidate(); };
        }

        float Sc { get { return Native.Dpi(this) / 96f; } }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        // The text box covers the whole input area, so a hint painted by this control is hidden behind it. The box's own hint
        // (EM_SETCUEBANNER, wParam 1 = also shown while the box has the focus) is drawn by Windows in the box's font.
        void SetCue()
        {
            try { SendMessage(Box.Handle, 0x1501, (IntPtr)1, "Search games"); }
            catch { }
        }

        bool nav;
        public bool NavSelected { get { return nav; } set { if (nav != value) { nav = value; Invalidate(); } } }

        // v2.28.0: the colours of the text box are set once, so a change of Color mode has to set them again.
        public void RefreshColors()
        {
            Box.BackColor = Theme.Field;
            Box.ForeColor = Theme.Text;
            Invalidate();
        }

        public void ApplyTextScale()
        {
            hintFont.Dispose();
            hintFont = new Font("Segoe UI", 11f * Theme.TextScale);
            Font oldBoxFont = Box.Font;
            Box.Font = new Font("Segoe UI", 11f * Theme.TextScale);
            if (oldBoxFont != null) oldBoxFont.Dispose();
            OnResize(EventArgs.Empty);
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            int left = (int)(42 * Sc);
            Box.Left = left;
            Box.Width = Math.Max(20, Width - left - (int)(14 * Sc));
            Box.Top = Math.Max(0, (Height - Box.Height) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Backdrop.PaintBar(g, this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Theme.Round(r, Height / 2f))   // v2.28.0: a pill, like Facebook's search field
            {
                using (SolidBrush b = new SolidBrush(Theme.Field)) g.FillPath(b, p);
                bool f = Box.Focused;
                using (Pen pen = new Pen((f || nav) ? Theme.Accent : Theme.Wash(0), (f || nav) ? 1.8f : 1f)) g.DrawPath(pen, p);
            }
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (StringFormat sf = new StringFormat())
            {
                sf.LineAlignment = StringAlignment.Center;
                using (SolidBrush ib = new SolidBrush(Box.Focused ? Theme.Accent : Theme.Muted))
                    g.DrawString("\uE721", iconFont, ib, new RectangleF(14 * Sc, 0, 26 * Sc, Height), sf);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { iconFont.Dispose(); hintFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // Slim text tabs in the header: All, Steam, Epic ... (only the launchers that have games). Plain text, the active tab is underlined in the
    // accent colour; with the pad / keyboard cursor on it (NavSelected) it gets the same outline as the header buttons.
    class CategoryTabs : Control
    {
        public static readonly string[] Order = { "Steam", "Epic", "GOG", "Ubisoft", "Xbox", "EA", "General" };
        public static bool Valid(string k) { return k == "All" || Array.IndexOf(Order, k) >= 0; }

        public event Action<string> Picked;
        readonly List<string> keys = new List<string>();
        string current = "All";
        bool nav;
        int hover = -1;
        Font font;
        float fontSize;
        Rectangle[] rects = new Rectangle[0];
        int offset;
        int inset;          // room kept free at both ends for the LB / RB badges (0 when no controller is connected)
        bool padHints;
        Font badgeFont;
        int flashSide;              // -1 = LB badge lit, 1 = RB badge lit, 0 = none (a short flash when the button is pressed)
        WinTimer flashTimer;

        public CategoryTabs()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);   // clicking a tab must not take the keyboard focus away from the list
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        public bool NavSelected { get { return nav; } set { if (nav != value) { nav = value; Invalidate(); } } }
        // True while a controller is connected: small LB / RB badges are drawn at both ends of the tab line.
        public bool PadHints { get { return padHints; } set { if (padHints != value) { padHints = value; DoLayout(); Invalidate(); } } }
        float Sc { get { return Native.Dpi(this) / 96f; } }

        // Lights the LB (side -1) or RB (side 1) badge for a moment, so a press visibly registers. Only while the badges are shown.
        public void Flash(int side)
        {
            if (!padHints) return;
            flashSide = side;
            if (flashTimer == null)
            {
                flashTimer = new WinTimer();
                flashTimer.Interval = 140;
                flashTimer.Tick += delegate { flashTimer.Stop(); flashSide = 0; Invalidate(); };
            }
            flashTimer.Stop();
            flashTimer.Start();
            Invalidate();
        }

        public void SetItems(List<string> k, string cur)
        {
            keys.Clear();
            keys.AddRange(k);
            current = cur;
            hover = -1;
            DoLayout();
            Invalidate();
        }

        // Moves to the next (d = 1) or previous (d = -1) tab. With wrap the ends join up (Ctrl+Tab); without it false means "already at the end".
        public bool Step(int d, bool wrap)
        {
            if (keys.Count == 0) return false;
            int i = keys.IndexOf(current);
            if (i < 0) i = 0;
            int n = i + d;
            if (n < 0 || n >= keys.Count)
            {
                if (!wrap) return false;
                n = (n + keys.Count) % keys.Count;
            }
            Pick(keys[n]);
            return true;
        }

        void Pick(string k)
        {
            if (k == current) return;
            current = k;
            DoLayout();
            Invalidate();
            if (Picked != null) Picked(k);
        }

        void DoLayout()
        {
            float sc = Sc;
            float fs = 10.5f * Theme.TextScale;
            if (font == null || Math.Abs(fs - fontSize) > 0.01f)
            {
                if (font != null) font.Dispose();
                font = new Font("Segoe UI Semibold", fs);
                fontSize = fs;
                if (badgeFont != null) badgeFont.Dispose();
                badgeFont = new Font("Segoe UI Semibold", fs * 0.8f);
            }
            inset = padHints ? (int)(36 * sc) : 0;
            int pad = (int)(14 * sc);
            int x = inset;
            rects = new Rectangle[keys.Count];
            for (int i = 0; i < keys.Count; i++)
            {
                Size ts = TextRenderer.MeasureText(keys[i], font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                int w = ts.Width + pad * 2;
                rects[i] = new Rectangle(x, 0, w, Height);
                x += w;
            }
            // when the whole line does not fit, slide it so the active tab stays visible
            offset = 0;
            int ci = keys.IndexOf(current);
            int viewR = Width - inset;
            if (x > viewR && ci >= 0) offset = Math.Max(0, rects[ci].Right - viewR);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            DoLayout();
        }

        int HitTest(Point p)
        {
            for (int i = 0; i < rects.Length; i++)
            {
                Rectangle r = rects[i];
                r.X -= offset;
                if (r.Contains(p)) return i;
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int h = HitTest(e.Location);
            if (h != hover) { hover = h; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (hover != -1) { hover = -1; Invalidate(); }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            int h = HitTest(e.Location);
            if (h >= 0 && h < keys.Count && e.Button == MouseButtons.Left) Pick(keys[h]);
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Backdrop.PaintBar(g, this);
            if (keys.Count == 0) return;
            DoLayout();
            float sc = Sc;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (inset > 0) g.SetClip(new Rectangle(inset, 0, Math.Max(0, Width - inset * 2), Height));
            for (int i = 0; i < keys.Count && i < rects.Length; i++)
            {
                Rectangle r = rects[i];
                r.X -= offset;
                if (r.Right < 0 || r.X > Width) continue;
                bool sel = keys[i] == current;
                if (i == hover && !sel)
                {
                    // v2.28.0: a hovered tab gets a soft rounded block, like the icons in Facebook's header
                    float bh = 40 * sc;
                    RectangleF hr = new RectangleF(r.X + 2 * sc, (Height - bh) / 2f, r.Width - 4 * sc, bh);
                    using (GraphicsPath hp = Theme.Round(hr, 8 * sc))
                    using (SolidBrush hb = new SolidBrush(Theme.Btn)) g.FillPath(hb, hp);
                }
                if (sel && nav)
                {
                    RectangleF rr = new RectangleF(r.X + 1.5f, Height * 0.16f, r.Width - 3f, Height * 0.68f);
                    using (GraphicsPath p = Theme.Round(rr, rr.Height / 3f))
                    {
                        using (SolidBrush b = new SolidBrush(Theme.Surface2)) g.FillPath(b, p);
                        using (Pen pen = new Pen(Theme.Accent, 2f)) g.DrawPath(pen, p);
                    }
                }
                Color c = sel ? (nav ? Theme.Text : Theme.Accent) : (i == hover ? Theme.Text : Theme.Muted);
                TextRenderer.DrawText(g, keys[i], font, r, c, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                if (sel && !nav)
                {
                    // v2.28.0: the active tab is underlined on the bottom edge of the header bar (this control is as tall as the bar)
                    int pad = (int)(4 * sc);
                    int th = Math.Max(3, (int)(3 * sc));
                    using (SolidBrush ub = new SolidBrush(Theme.Accent))
                        g.FillRectangle(ub, r.X + pad, Height - th, Math.Max(1, r.Width - pad * 2), th);
                }
            }
            if (inset > 0)
            {
                g.ResetClip();
                int bw = (int)(30 * sc);
                int lastRight = rects.Length > 0 ? rects[rects.Length - 1].Right - offset : Width - inset;
                int rx = Math.Min(Width - bw, lastRight + (int)(6 * sc));
                DrawBadge(g, "LB", 0, sc, flashSide < 0);
                DrawBadge(g, "RB", Math.Max(inset, rx), sc, flashSide > 0);
            }
        }

        // A small rounded "LB" / "RB" pill (shows which controller buttons change the tab).
        void DrawBadge(Graphics g, string t, int x, float sc, bool lit)
        {
            if (badgeFont == null) return;
            int w = (int)(30 * sc), h = (int)(20 * sc);
            Rectangle r = new Rectangle(x, (Height - h) / 2, w, h);
            using (GraphicsPath p = Theme.Round(new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f), h / 2f))
            {
                using (SolidBrush b = new SolidBrush(lit ? Color.FromArgb(235, Theme.Accent) : Color.FromArgb(150, Theme.Surface2))) g.FillPath(b, p);
                using (Pen pen = new Pen(lit ? Color.FromArgb(235, Theme.Accent) : Theme.Wash(70), 1f)) g.DrawPath(pen, p);
            }
            TextRenderer.DrawText(g, Glyphs.Display(t, Glyphs.Style), badgeFont, r, lit ? Theme.OnAccent : Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && font != null) font.Dispose();
            if (disposing && badgeFont != null) badgeFont.Dispose();
            if (disposing && flashTimer != null) flashTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    // Refresh rate of a monitor (the grid's frame loop uses it as its fallback period).
    static class Monitors
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
            public short dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
            public int dmFields;
            public int dmPositionX, dmPositionY, dmDisplayOrientation, dmDisplayFixedOutput;
            public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
            public short dmLogPixels;
            public int dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
            public int dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
        }

        [DllImport("user32.dll", CharSet = CharSet.Ansi)]
        static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

        // Refresh rate (Hz) of the given monitor, or 0 if it cannot be read.
        public static int RefreshRate(string deviceName)
        {
            try
            {
                DEVMODE dm = new DEVMODE();
                dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
                if (EnumDisplaySettings(deviceName, -1, ref dm) && dm.dmDisplayFrequency >= 24 && dm.dmDisplayFrequency <= 1000) return dm.dmDisplayFrequency;
            }
            catch { }
            return 0;
        }
    }

    // v2.27.2: the grid's own frame buffer. A 32 bpp premultiplied bitmap whose pixels live in a GDI DIB section: GDI+ draws into it with its fastest
    // path (the same format as the cached tiles and the backdrop), and the finished frame goes to the window with a single BitBlt. Everything is
    // created and used on the UI thread only. Begin() returns null when the surface cannot be made; the caller then draws the old way.
    sealed class FrameSurface : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)]
        struct BmiHeader
        {
            public int Size, Width, Height;
            public short Planes, BitCount;
            public int Compression, SizeImage, XPels, YPels, ClrUsed, ClrImportant;
        }
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr hdc, ref BmiHeader bmi, uint usage, out IntPtr bits, IntPtr section, uint offset);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] static extern bool BitBlt(IntPtr dst, int x, int y, int w, int h, IntPtr src, int sx, int sy, uint rop);
        const uint SrcCopy = 0x00CC0020;

        IntPtr memDc, dib, oldObj;
        Bitmap bmp;
        Graphics gfx;
        int w, h;

        public int Width { get { return w; } }
        public int Height { get { return h; } }

        // The surface for a w x h frame (re-made when the size changes) with the Graphics state reset to what a fresh paint starts with; null = not possible.
        public Graphics Begin(int width, int height)
        {
            if (width < 1 || height < 1) return null;
            if (gfx == null || w != width || h != height)
            {
                Release();
                if (!Create(width, height)) { Release(); return null; }
            }
            try
            {
                gfx.ResetClip();
                gfx.ResetTransform();
                gfx.CompositingMode = CompositingMode.SourceOver;
                gfx.CompositingQuality = CompositingQuality.Default;
                gfx.SmoothingMode = SmoothingMode.Default;
                gfx.PixelOffsetMode = PixelOffsetMode.Default;
                gfx.InterpolationMode = InterpolationMode.Bilinear;
                gfx.TextRenderingHint = TextRenderingHint.SystemDefault;
            }
            catch (Exception) { Release(); return null; }
            return gfx;
        }

        bool Create(int width, int height)
        {
            try
            {
                memDc = CreateCompatibleDC(IntPtr.Zero);
                if (memDc == IntPtr.Zero) return false;
                BmiHeader bi = new BmiHeader();
                bi.Size = Marshal.SizeOf(typeof(BmiHeader));
                bi.Width = width;
                bi.Height = -height;   // top-down, so row 0 is the top row like in a GDI+ bitmap
                bi.Planes = 1;
                bi.BitCount = 32;
                IntPtr bits;
                dib = CreateDIBSection(IntPtr.Zero, ref bi, 0, out bits, IntPtr.Zero, 0);
                if (dib == IntPtr.Zero || bits == IntPtr.Zero) return false;
                oldObj = SelectObject(memDc, dib);
                bmp = new Bitmap(width, height, width * 4, PixelFormat.Format32bppPArgb, bits);
                gfx = Graphics.FromImage(bmp);
                w = width; h = height;
                return true;
            }
            catch (Exception) { return false; }
        }

        // Copies the part r of the finished frame to the window's graphics (r is in control coordinates, the surface has the control's size).
        public void Present(Graphics target, Rectangle r)
        {
            if (gfx == null) return;
            r = Rectangle.Intersect(r, new Rectangle(0, 0, w, h));
            if (r.Width < 1 || r.Height < 1) return;
            try { gfx.Flush(FlushIntention.Sync); } catch (Exception) { }
            bool done = false;
            try
            {
                bool plain;
                using (Matrix m = target.Transform) plain = m.IsIdentity;
                if (plain)
                {
                    IntPtr hdc = target.GetHdc();
                    try { done = BitBlt(hdc, r.X, r.Y, r.Width, r.Height, memDc, r.X, r.Y, SrcCopy); }
                    finally { target.ReleaseHdc(hdc); }
                }
            }
            catch (Exception) { done = false; }
            if (done) return;
            CompositingMode old = target.CompositingMode;   // the same copy through GDI+ (slower, always works)
            try
            {
                target.CompositingMode = CompositingMode.SourceCopy;
                target.DrawImage(bmp, r, r.X, r.Y, r.Width, r.Height, GraphicsUnit.Pixel);
            }
            finally { target.CompositingMode = old; }
        }

        void Release()
        {
            if (gfx != null) { try { gfx.Dispose(); } catch (Exception) { } gfx = null; }
            if (bmp != null) { try { bmp.Dispose(); } catch (Exception) { } bmp = null; }
            if (memDc != IntPtr.Zero && oldObj != IntPtr.Zero) { try { SelectObject(memDc, oldObj); } catch (Exception) { } }
            oldObj = IntPtr.Zero;
            if (dib != IntPtr.Zero) { try { DeleteObject(dib); } catch (Exception) { } dib = IntPtr.Zero; }
            if (memDc != IntPtr.Zero) { try { DeleteDC(memDc); } catch (Exception) { } memDc = IntPtr.Zero; }
            w = 0; h = 0;
        }

        // True when a small surface can be made here (decides at start whether the grid still needs WinForms' own buffer).
        public static bool Works()
        {
            FrameSurface t = new FrameSurface();
            try { return t.Begin(16, 16) != null; }
            catch (Exception) { return false; }
            finally { t.Dispose(); }
        }

        public void Dispose() { Release(); }
    }

    class TileGrid : Control
    {
        public List<Game> Items = new List<Game>();
        public int TileWidthDp = 200;
        public bool Compact;                // Compact layout: smaller tiles, tighter gaps, rows scroll normally instead of centring

        float FadeH { get { return (Compact ? 36f : 44f) * Sc; } }    // soft fade at the list edges
        float BandH { get { return 80f * Sc; } }                       // clean band behind the footer pills
        public int FocusIndex = -1;
        public string Banner;
        public bool BannerClickable;
        public string StatusText;
        public string HintText;
        public string HintShort;            // shorter hint used when the full one does not fit next to the footer buttons
        public string HintHeader;           // hint while the header buttons have the selection (pad only)
        public string HintFooter;           // hint while the Exit / Settings buttons have the selection (pad only)
        public event Action FocusMoved;     // the selected tile changed (the header count follows it)
        int lastFocusShown = -2;
        int lastBump;                       // Environment.TickCount of the last end-of-list thud
        public int FooterIndex = -1;        // -1 = tiles are active, 0 = Exit, 1 = Minimize, 2 = Settings
        public bool NavAway;                // true while the header buttons have the selection
        public bool UpdateDot;              // v2.41.0: a newer release is known (automatic check): small dot on the footer Settings button
        int footHover = -1;
        readonly Font footIcon = new Font(Theme.IconFont, 11f);
        readonly Font starFont = new Font(Theme.IconFont, 10f);
        bool TileActive { get { return FooterIndex < 0 && !NavAway; } }
        Point lastMouse;
        bool mouseSeen;                     // the first mouse event only records the position (it must not override the restored selection)

        public event Action<Game> LaunchRequested;
        public event Action<Game> ContextRequested;
        public event Action BannerClicked;
        public event Action<char> TypedChar;
        public event Action UpEdge;
        public event Action<int> FooterActivated;

        float scrollY;
        bool fitsView = true;
        float targetY;
        float scrollV;                      // scroll velocity in px/s (v2.25.1: the scroll is a critically damped spring, so it keeps its speed when the target moves again)
        const float ScrollOmega = 24f;      // spring stiffness (rad/s): the list settles (95 %) in about 0.2 s; higher = snappier, lower = floatier
        int hoverIndex = -1;
        int cols = 1, tileW = 100, tileH = 150, gap = 16, padX = 30, topOffset = 10, rowH = 166;
        bool dragging;
        Rectangle bannerRect = Rectangle.Empty;
        Rectangle hintRect = Rectangle.Empty;     // v2.28.3: the hint bar and the message / download pill, as last drawn (clicks on them never reach a tile)
        Rectangle statusRect = Rectangle.Empty;
        bool pressOk;                             // the current press started on a tile and may become a click on it
        int pressIdx = -1;
        bool bannerPress;
        int footDown = -1;                        // footer button pressed (it acts on release)
        string toast;
        WinTimer toastTimer;
        // ---- frame driver (v2.30.0, rewritten from scratch). ONE loop runs only while something moves (scroll or selection fade).
        // It runs from the message loop's idle time, steps the scroll by the REAL time since the previous frame, paints, and then waits
        // for the monitor's next refresh. Nothing else: no pacing divider, no frame-time snapping, no profiler, no timer fallback.
        public static bool UseVsyncLoop = true;   // SmoothScroll=0 in config.ini: no DwmFlush, the loop sleeps for one refresh instead
        bool animOn;                              // the loop is running
        bool idleHooked;
        bool dwmOk = true;
        bool refreshRead;
        long lastFrameTs;                         // Stopwatch timestamp of the previous frame
        float refreshMs = 1000f / 60f;            // refresh interval of the monitor
        bool scrollMoving;                        // the list is travelling (cheaper image resampling, selection switches without fading)
        bool fastScroll;                          // this frame's step is large: tiles without a cover are copied from one shared blank tile
        int ensureRow = int.MinValue;             // first visible row at the last EnsureImages call (it only runs again when this changes)
        readonly List<Game> easing = new List<Game>();   // the few tiles whose selection fade is still running
        Game hoverGame;                           // the tile that currently has the selection
        volatile bool decodeHold;                 // the list is travelling far: the art decoder waits (GDI+ has one lock for the whole process)

        [StructLayout(LayoutKind.Sequential)]
        struct PeekMsg { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public int ptX, ptY; }
        [DllImport("user32.dll")] static extern bool PeekMessage(out PeekMsg msg, IntPtr hWnd, uint filterMin, uint filterMax, uint remove);
        [DllImport("dwmapi.dll")] static extern int DwmFlush();
        Font titleFont = new Font("Segoe UI Semibold", 10.5f);
        Font smallFont = new Font("Segoe UI", 9f);
        Font bannerFont = new Font("Segoe UI", 10.5f);
        Font emptyFont = new Font("Segoe UI Semibold", 15f);
        Font hintBold = new Font("Segoe UI Semibold", 8.5f);   // the letters inside the hint bar's button pills

        FrameSurface surface;                                   // v2.27.2: the grid's own frame buffer (null = WinForms' buffer is used)
        bool surfaceOk;
        bool surfaceFailLogged;

        public TileGrid()
        {
            surfaceOk = FrameSurface.Works();
            // with our own frame buffer a second one from WinForms would only add a copy; without it the grid keeps the old double buffering
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, !surfaceOk);
            TabStop = true;
            BackColor = Theme.Bg;
        }

        float Sc { get { return Native.Dpi(this) / 96f; } }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (Items.Count > 0) StartAnim();   // the first selection fade
        }

        // ---------------- layout

        void ComputeLayout()
        {
            float sc = Sc;
            gap = (int)((Compact ? 14 : 22) * sc);
            padX = (int)((Compact ? 24 : 36) * sc);
            int avail = Math.Max(100, ClientSize.Width - 2 * padX);
            int want = (int)(TileWidthDp * (Compact ? 0.78f : 1f) * sc);
            cols = Math.Max(1, (avail + gap) / (want + gap));
            tileW = (avail - gap * (cols - 1)) / cols;
            padX += Math.Max(0, avail - (cols * tileW + gap * (cols - 1))) / 2;   // the pixels left over by the rounding are shared by both sides
            tileH = (int)(tileW * 1.5f);
            rowH = tileH + gap;

            // Immersive layout: the selected row sits in the vertical middle; a short library is centred as a block.
            int rows = Math.Max(1, (Items.Count + cols - 1) / cols);
            int block = rows * rowH - gap;
            if (Compact)
            {
                // rows start at the top and scroll normally; the bottom keeps room for the footer fade + band
                topOffset = (int)((string.IsNullOrEmpty(Banner) ? 18 : 76) * sc);
                fitsView = block + topOffset + (int)(FadeH + BandH) <= Height;
                return;
            }
            int minTop = (int)((string.IsNullOrEmpty(Banner) ? 34 : 76) * sc);
            fitsView = block + minTop * 2 <= Height;
            if (fitsView) topOffset = Math.Max(minTop, (Height - block) / 2);
            else topOffset = minTop;   // a long list starts at the top, like a short one (the selected row is centred only once you scroll)
        }

        int MaxScroll()
        {
            ComputeLayout();
            if (fitsView) return 0;
            int rows = (Items.Count + cols - 1) / cols;
            // the last row ends just above the footer fade + band (no big empty space under it)
            return Math.Max(0, (int)(topOffset + rows * rowH - gap + FadeH + BandH - Height));
        }

        // Called after the layout setting changes: re-clamp the scroll position and keep the selected game in view.
        public string LayoutInfo()
        {
            ComputeLayout();
            int rows = Math.Max(1, (Items.Count + cols - 1) / cols);
            return "cols=" + cols + ", tile=" + tileW + "x" + tileH + ", rows=" + rows + ", games=" + Items.Count
                + ", view=" + Width + "x" + Height + ", " + (fitsView ? "all rows fit" : "scrolls");
        }

        // Start-up only: waits (up to maxMs) until the covers of the tiles that are on screen have been decoded,
        // so the launcher is revealed with its artwork already in place instead of grey tiles that fill in afterwards.
        public void WaitForArt(int maxMs)
        {
            int start = Environment.TickCount;
            while (unchecked(Environment.TickCount - start) < maxMs)
            {
                ComputeLayout();
                int rows = (Items.Count + cols - 1) / cols;
                int first = Math.Max(0, (int)Math.Floor((scrollY - topOffset) / rowH));
                int last = Math.Min(rows - 1, (int)Math.Floor((scrollY + Height - topOffset) / (float)rowH));
                bool busy = false;
                for (int i = first * cols; i < Items.Count && i < (last + 1) * cols; i++)
                    if (Items[i].Decoding) { busy = true; break; }
                if (!busy) break;
                Application.DoEvents();   // lets the finished decodes (BeginInvoke) run
                Thread.Sleep(5);
            }
        }

        public void ReflowView()
        {
            ComputeLayout();
            float m = MaxScroll();
            if (targetY > m) targetY = m;
            if (scrollY > m) scrollY = m;
            if (FocusIndex >= 0 && FocusIndex < Items.Count) { ScrollIntoView(FocusIndex); scrollY = targetY; }
            scrollV = 0f;
            EnsureImages();
            Invalidate();
        }

        int HitTest(Point p)
        {
            ComputeLayout();
            if (p.X < padX || p.Y < 0) return -1;
            int cx = (p.X - padX) / (tileW + gap);
            int inX = (p.X - padX) % (tileW + gap);
            if (cx >= cols || inX > tileW) return -1;
            float cy = p.Y + scrollY - topOffset;
            if (cy < 0) return -1;
            int row = (int)(cy / rowH);
            if (cy - row * rowH > tileH) return -1;
            int idx = row * cols + cx;
            return (idx >= 0 && idx < Items.Count) ? idx : -1;
        }

        public void ApplyTextScale()
        {
            titleFont.Dispose(); smallFont.Dispose(); bannerFont.Dispose(); emptyFont.Dispose(); hintBold.Dispose();
            float k = Theme.TextScale;
            hintBold = new Font("Segoe UI Semibold", 8.5f * k);
            hintCache.Clear();
            InvalidateFocusCache();
            titleFont = new Font("Segoe UI Semibold", 10.5f * k * (Compact ? 0.85f : 1f));
            smallFont = new Font("Segoe UI", 9f * k);
            bannerFont = new Font("Segoe UI", 10.5f * k);
            emptyFont = new Font("Segoe UI Semibold", 15f * k);
            Invalidate();
        }

        public void SetItems(List<Game> items)
        {
            // v2.27.1: a game that leaves the list (tab, search, sort change) keeps no cover or tile in memory; before, only libraries of more than
            // 400 games freed them, so a long session could slowly collect every cover it had ever shown
            if (items != null && Items != null && !object.ReferenceEquals(items, Items))
            {
                HashSet<Game> keep = new HashSet<Game>(items);
                int held = 0;
                foreach (Game og in Items) if (og.Bmp != null && !keep.Contains(og)) held++;
                if (held > 24) foreach (Game og in Items) if (!keep.Contains(og)) og.DropBmp();
            }
            Items = items;
            hoverIndex = -1;
            foreach (Game g in Items) g.Hover = 0f;
            easing.Clear();
            hoverGame = null;
            if (FocusIndex >= Items.Count) FocusIndex = Items.Count - 1;
            if (FocusIndex < 0 && Items.Count > 0) FocusIndex = 0;
            if (FocusIndex >= 0) ScrollIntoView(FocusIndex);
            StartAnim();
            float m = MaxScroll();
            if (targetY > m) targetY = m;
            if (scrollY > m) { scrollY = m; scrollV = 0f; }
            EnsureImages();
            Invalidate();
        }

        // ---------------- image loading (only tiles near the viewport keep a bitmap in memory)

        public void EnsureImages()
        {
            if (Items.Count == 0 || Width <= 0 || Height <= 0) return;
            ComputeLayout();
            int rows = (Items.Count + cols - 1) / cols;
            // v2.27.1: two more rows are prepared on the side the list is travelling towards, so covers are normally decoded before they scroll in
            int aheadUp = 2, aheadDown = 2;
            if (targetY - scrollY > rowH * 0.5f) aheadDown = 4;
            else if (scrollY - targetY > rowH * 0.5f) aheadUp = 4;
            int first = Math.Max(0, (int)Math.Floor((scrollY - topOffset) / rowH) - aheadUp);
            int last = Math.Min(rows - 1, (int)Math.Floor((scrollY + Height - topOffset) / (float)rowH) + aheadDown);
            viewFirst = first; viewLast = last;   // the art decoder drops jobs outside this window
            int wantW = Math.Max(300, Math.Min(600, (int)(tileW * 1.3f)));
            for (int i = 0; i < Items.Count; i++)
            {
                Game gm = Items[i];
                int row = i / cols;
                if (row >= first && row <= last)
                {
                    if (gm.Bmp != null && (gm.BmpVersion != gm.ArtVersion || wantW > gm.BmpTargetW * 1.3f))
                    {
                        gm.DropBmp();
                    }
                    if (gm.Bmp == null && !gm.Decoding && gm.State == ArtState.Ready) StartDecode(gm, wantW, i);
                }
                else if (gm.Bmp != null && (row < first - 3 || row > last + 3))
                {
                    gm.DropBmp();
                }
            }
        }

        // ---------------- art decoding: ONE background thread. GDI+ serialises its calls process-wide, so many parallel decoders did not
        // load faster, they only made the UI thread wait for the GDI+ lock (long stalls while scrolling). The nearest row to the
        // middle of the view goes first, and jobs for rows that have scrolled away are dropped without decoding.

        sealed class DecodeJob
        {
            public Game Gm;
            public int Index, Ver, WantW, Tw, Th;
            public string Path;
            public float Sc;
            public bool Fav;
            public Color Acc;
        }

        readonly List<DecodeJob> decodeJobs = new List<DecodeJob>();
        Thread decodeThread;
        volatile int viewFirst, viewLast;

        void StartDecode(Game gm, int wantW, int index)
        {
            gm.Decoding = true;
            DecodeJob job = new DecodeJob();
            job.Gm = gm;
            job.Index = index;
            job.Ver = gm.ArtVersion;
            job.WantW = wantW;
            job.Path = gm.CachePath;
            job.Tw = tileW;                       // what the tile cache is built for (checked again when it is drawn)
            job.Th = tileH;
            job.Sc = Sc;
            job.Fav = gm.Favorite;
            job.Acc = Theme.Accent;
            lock (decodeJobs)
            {
                decodeJobs.Add(job);
                if (decodeThread == null)
                {
                    decodeThread = new Thread(DecodeLoop);
                    decodeThread.IsBackground = true;
                    decodeThread.Priority = ThreadPriority.BelowNormal;   // never takes CPU from the frames (matters most on 2 to 4 core PCs)
                    decodeThread.Name = "Art decoder";
                    decodeThread.Start();
                }
                Monitor.Pulse(decodeJobs);
            }
        }

        void DecodeLoop()
        {
            int heldMs = 0;
            while (true)
            {
                DecodeJob job = null;
                lock (decodeJobs)
                {
                    while (decodeJobs.Count == 0) Monitor.Wait(decodeJobs);
                    // while the list is travelling fast the decoder stays off GDI+ (one lock for the whole process: a decode here makes the next
                    // paint wait for it); it still lets one job through every 1.5 s, and as soon as the list slows down it carries on
                    if (!decodeHold || heldMs >= 1500)
                    {
                        heldMs = 0;
                        int mid = (viewFirst + viewLast) / 2, best = 0, bestD = int.MaxValue;
                        int cc = Math.Max(1, cols);
                        for (int k = 0; k < decodeJobs.Count; k++)
                        {
                            int d = Math.Abs(decodeJobs[k].Index / cc - mid);
                            if (d < bestD) { bestD = d; best = k; }
                        }
                        job = decodeJobs[best];
                        decodeJobs.RemoveAt(best);
                    }
                }
                if (job == null) { Thread.Sleep(10); heldMs += 10; continue; }
                try { RunDecode(job); }
                catch (Exception ex) { Log.Write("Art decoder: " + ex.Message); }
            }
        }

        bool paintHeld;   // a decoded cover wanted a repaint while the intro cover was still fading

        public void ReleaseHeldPaint()
        {
            if (!paintHeld) return;
            paintHeld = false;
            Invalidate();
        }

        void RunDecode(DecodeJob job)
        {
            Game gm = job.Gm;
            int row = job.Index / Math.Max(1, cols);
            bool outdated = gm.Removed || job.Ver != gm.ArtVersion;
            if (outdated || row < viewFirst || row > viewLast)
            {
                // not needed any more: skip the decode; EnsureImages asks again if the row comes back into range
                try { BeginInvoke(new MethodInvoker(delegate { gm.Decoding = false; if (outdated && !gm.Removed) EnsureImages(); })); }
                catch { gm.Decoding = false; }
                return;
            }
            Bitmap b = ImageUtil.LoadScaled(job.Path, job.WantW);
            Bitmap t = (b != null) ? BuildTile(b, job.Tw, job.Th, job.Sc, job.Fav, job.Acc) : null;   // off the UI thread: scrolling never waits for it
            try
            {
                BeginInvoke(new MethodInvoker(delegate
                {
                    gm.Decoding = false;
                    if (b == null) { gm.State = ArtState.Error; Invalidate(); return; }
                    int jobRow = job.Index / Math.Max(1, cols);
                    bool stillThere = job.Index >= 0 && job.Index < Items.Count && object.ReferenceEquals(Items[job.Index], gm)
                        && jobRow >= viewFirst - 3 && jobRow <= viewLast + 3;   // v2.27.1: the list or the view changed while it was decoding: do not keep a cover nobody asked for
                    if (gm.Removed || job.Ver != gm.ArtVersion || !stillThere)
                    {
                        b.Dispose();
                        if (t != null) t.Dispose();
                        if (!gm.Removed) EnsureImages();
                        return;
                    }
                    gm.DropBmp();
                    gm.Bmp = b;
                    if (t != null) { gm.Tile = t; gm.TileSrc = b; gm.TileW = job.Tw; gm.TileH = job.Th; gm.TileFav = job.Fav; gm.TileAccent = job.Acc.ToArgb(); gm.TileSc = job.Sc; }
                    gm.BmpTargetW = job.WantW;
                    gm.BmpVersion = job.Ver;
                    if (!animOn) { if (Program.CoverBusy) paintHeld = true; else Invalidate(); }   // while the scroll animation runs, its next frame shows the new cover anyway; during the intro fade it waits (v2.29.0)
                }));
            }
            catch
            {
                if (b != null) b.Dispose();
                if (t != null) t.Dispose();
                gm.Decoding = false;   // let EnsureImages retry later instead of leaving a grey tile for the whole session
            }
        }

        // ---------------- animation: the single frame loop

        void StartAnim()
        {
            if (!IsHandleCreated || IsDisposed) return;   // nothing is on screen yet: the first paint shows the state at rest
            if (!refreshRead)
            {
                refreshRead = true;
                try
                {
                    int hz = Monitors.RefreshRate(Screen.FromControl(this).DeviceName);
                    if (hz >= 30) refreshMs = Math.Max(4f, Math.Min(33.4f, 1000f / hz));
                }
                catch { }
            }
            if (animOn) return;
            animOn = true;
            ensureRow = int.MinValue;
            // the first frame advances by one whole refresh (not by the ~0 ms since the key press), so the list starts moving at once
            lastFrameTs = Stopwatch.GetTimestamp() - (long)((double)refreshMs * Stopwatch.Frequency / 1000.0);
            if (!idleHooked) { idleHooked = true; Application.Idle += OnIdleFrame; }
        }

        void StopAnim()
        {
            animOn = false;
            decodeHold = false;
            if (idleHooked) { idleHooked = false; Application.Idle -= OnIdleFrame; }
        }

        // Frame after frame until everything has settled. Whenever a message is waiting (a key, the mouse, a paint) the loop steps aside so it
        // is handled first; Application.Idle brings it back right after.
        void OnIdleFrame(object sender, EventArgs e)
        {
            try
            {
                PeekMsg m;
                while (animOn && IsHandleCreated && !IsDisposed)
                {
                    if (PeekMessage(out m, IntPtr.Zero, 0, 0, 0)) return;
                    long t0 = Stopwatch.GetTimestamp();
                    Frame(t0);
                    if (!animOn) return;
                    WaitForRefresh(t0);
                }
            }
            catch (Exception ex)
            {
                Log.Write("Frame loop stopped: " + ex.Message);
                StopAnim();
                scrollMoving = false;
                fastScroll = false;
                try { Invalidate(); } catch { }
            }
        }

        // Waits for the next vertical refresh. If DwmFlush returns at once (remote session, no compositor, error) or is switched off, the rest of
        // the refresh interval is slept instead, so the loop can never spin.
        void WaitForRefresh(long frameStart)
        {
            if (UseVsyncLoop && dwmOk)
            {
                try { DwmFlush(); }
                catch (Exception) { dwmOk = false; }
            }
            double elapsed = (Stopwatch.GetTimestamp() - frameStart) * 1000.0 / Stopwatch.Frequency;
            if (elapsed < refreshMs * 0.5) Thread.Sleep(Math.Max(1, (int)(refreshMs - elapsed)));
        }

        // One frame: move the scroll by the real elapsed time, let the selection fade, draw. The motion is time-based, so a late frame simply
        // shows the list where it should be by then: slow PCs get fewer frames, never slower motion.
        void Frame(long now)
        {
            float dt = (float)((now - lastFrameTs) / (double)Stopwatch.Frequency);
            lastFrameTs = now;
            if (dt > 0.05f) dt = 0.05f;
            else if (dt < 0.001f) dt = 0.001f;

            bool busy = false;
            if (Math.Abs(targetY - scrollY) > 0.5f || Math.Abs(scrollV) > 8f)
            {
                float before = scrollY;
                StepScroll(dt);
                fastScroll = Math.Abs(scrollY - before) > rowH * 0.2f;
                scrollMoving = true;
                busy = true;
                int row = (int)Math.Floor((scrollY - topOffset) / rowH);
                if (row != ensureRow) { ensureRow = row; EnsureImages(); }   // covers are only looked up when a new row comes into view
                decodeHold = Math.Abs(targetY - scrollY) > rowH * 1.5f;
            }
            else
            {
                scrollY = targetY;
                scrollV = 0f;
                decodeHold = false;
                if (scrollMoving)
                {
                    scrollMoving = false;
                    fastScroll = false;
                    ensureRow = int.MinValue;
                    EnsureImages();   // the list has stopped: every visible tile asks for its cover
                }
            }
            if (EaseSelection(dt, scrollMoving)) busy = true;
            Invalidate();
            Update();   // paint this frame now instead of waiting behind other queued messages
            if (!busy) StopAnim();
        }

        // A critically damped spring pulling scrollY towards targetY, solved exactly (stable for any frame time, no tuning per PC). It keeps its
        // speed when the target moves again, so key / pad repeats blend into one steady glide, and it never overshoots.
        void StepScroll(float dt)
        {
            float x0 = scrollY - targetY;
            float c = scrollV + ScrollOmega * x0;
            float e = (float)Math.Exp(-ScrollOmega * dt);
            float x = (x0 + c * dt) * e;
            float v = (scrollV - ScrollOmega * c * dt) * e;
            if ((x0 > 0f && x < 0f) || (x0 < 0f && x > 0f) || float.IsNaN(x) || float.IsNaN(v) || float.IsInfinity(x) || float.IsInfinity(v))
            {
                x = 0f;   // crossed the target (or the numbers went bad): stop exactly on it
                v = 0f;
            }
            scrollY = targetY + x;
            scrollV = v;
        }

        // Selection fade. Only the tile that lost and the tile that got the selection are touched (never the whole library). While the list
        // travels the selection switches at once, which also lets the selected tile be copied from its pre-rendered bitmap.
        // Returns true while a fade is still running.
        bool EaseSelection(float dt, bool snap)
        {
            Game cur = (TileActive && FocusIndex >= 0 && FocusIndex < Items.Count) ? Items[FocusIndex] : null;
            if (!object.ReferenceEquals(cur, hoverGame))
            {
                if (hoverGame != null && !easing.Contains(hoverGame)) easing.Add(hoverGame);
                if (cur != null && !easing.Contains(cur)) easing.Add(cur);
                hoverGame = cur;
            }
            bool busy = false;
            float k = 1f - (float)Math.Pow(0.7, dt * 62.5);   // 30 % of the way per 16 ms
            for (int i = easing.Count - 1; i >= 0; i--)
            {
                Game g = easing[i];
                float t = object.ReferenceEquals(g, cur) ? 1f : 0f;
                if (snap || Math.Abs(g.Hover - t) <= 0.01f) { g.Hover = t; easing.RemoveAt(i); }
                else { g.Hover += (t - g.Hover) * k; busy = true; }
            }
            return busy;
        }

        void UpdateHover(Point p)
        {
            int idx = HitTest(p);
            bool onBanner = BannerClickable && bannerRect.Contains(p);
            Cursor = (idx >= 0 || onBanner) ? Cursors.Hand : Cursors.Default;
            if (idx != hoverIndex)
            {
                hoverIndex = idx;
                if (idx >= 0)
                {
                    FooterIndex = -1;
                    NavAway = false;
                    if (idx != FocusIndex) FocusIndex = idx;   // one selection for mouse, keyboard and pad
                }
                StartAnim();
            }
        }

        // ---------------- drawing

        protected override void OnPaintBackground(PaintEventArgs e) { }

        bool paintFailLogged;

        protected override void OnPaint(PaintEventArgs e)
        {
            // v2.27.2: the whole frame is drawn into our own surface and copied to the window at the end (see FrameSurface)
            Graphics sg = null;
            if (surfaceOk)
            {
                try
                {
                    if (surface == null) surface = new FrameSurface();
                    sg = surface.Begin(Math.Max(1, ClientSize.Width), Math.Max(1, ClientSize.Height));
                }
                catch (Exception) { sg = null; }
                if (sg == null)
                {
                    // out of GDI handles or similar: from now on the old path (WinForms' buffer) is used
                    surfaceOk = false;
                    if (surface != null) { surface.Dispose(); surface = null; }
                    SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
                    if (!surfaceFailLogged) { surfaceFailLogged = true; Log.Write("Grid frame buffer could not be created: using the WinForms buffer instead"); }
                }
            }
            Graphics g = sg != null ? sg : e.Graphics;
            // a GDI+ error inside one frame must not turn the whole control into a red X: log it once and try again next frame
            try { PaintGrid(g); }
            catch (Exception ex)
            {
                try { g.ResetClip(); } catch { }
                if (!paintFailLogged) { paintFailLogged = true; Log.Write("Grid paint failed (the frame is skipped): " + ex.Message); }
            }
            if (sg != null) surface.Present(e.Graphics, e.ClipRectangle);
        }

        void PaintGrid(Graphics g)
        {
            NoteFocus();
            Backdrop.Paint(g, this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = scrollMoving ? InterpolationMode.Bilinear : InterpolationMode.HighQualityBilinear;   // covers are pre-scaled, so the fast mode looks the same while moving
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            ComputeLayout();
            float sc = Sc;

            bannerRect = Rectangle.Empty;
            hintRect = Rectangle.Empty;
            statusRect = Rectangle.Empty;
            if (!string.IsNullOrEmpty(Banner)) DrawBanner(g, sc);

            int count = Items.Count;
            if (count == 0)
            {
                DrawEmpty(g, sc);
                DrawStatus(g, sc);
                return;
            }

            int rows = (count + cols - 1) / cols;
            int first = Math.Max(0, (int)Math.Floor((scrollY - topOffset) / rowH));
            int last = Math.Min(rows - 1, (int)Math.Floor((scrollY + Height - topOffset) / (float)rowH));
            long budgetEnd = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 125;   // at most ~8 ms of tile-cache rebuilding per frame
            for (int row = first; row <= last; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    int i = row * cols + col;
                    if (i >= count) break;
                    if (i == FocusIndex) continue;   // drawn last so the enlarged tile sits on top
                    DrawTileAuto(g, i, sc, budgetEnd);
                }
            }
            if (FocusIndex >= 0 && FocusIndex < count)
            {
                int hr = FocusIndex / cols;
                if (hr >= first && hr <= last)
                {
                    DrawTileAuto(g, FocusIndex, sc, budgetEnd);
                }
            }
            // melt tiles into the header as they scroll up under it (nothing at rest, so the first row never fades)
            float fadeH = FadeH;
            float fadeS = Math.Min(1f, Math.Max(0f, (fadeH - (topOffset - scrollY)) / fadeH));
            fadeS = Math.Min(fadeS, Math.Min(1f, scrollY / (24f * sc)));
            if (fadeS > 0.01f) Backdrop.PaintFade(g, this, (int)fadeH, fadeS, false, 0);
            // ... and the same at the bottom: a clean band behind the Exit / Settings pills and hint bar, with the fade finishing just above it
            if (!fitsView)
            {
                float bandH = BandH;
                float contentBottom = topOffset + rows * rowH - gap - scrollY;
                float fadeB = Math.Min(1f, Math.Max(0f, (contentBottom - (Height - fadeH - bandH)) / fadeH));
                if (fadeB > 0.01f) Backdrop.PaintFade(g, this, (int)(fadeH + bandH), fadeB, true, (int)bandH);
            }
            DrawScrollbar(g, sc);
            DrawHints(g, sc);
            DrawFooter(g, sc);
            DrawStatus(g, sc);
        }

        static ImageAttributes coverAttr;   // reused for every tile and frame (UI thread only)

        static void DrawCover(Graphics g, Bitmap bmp, RectangleF dst)
        {
            if (coverAttr == null)
            {
                coverAttr = new ImageAttributes();
                coverAttr.SetWrapMode(WrapMode.TileFlipXY);
            }
            DrawCover(g, bmp, dst, coverAttr);
        }

        static void DrawCover(Graphics g, Bitmap bmp, RectangleF dst, ImageAttributes ia)
        {
            float da = dst.Width / dst.Height;
            float sa = bmp.Width / (float)bmp.Height;
            RectangleF src;
            if (sa > da)
            {
                float w = bmp.Height * da;
                src = new RectangleF((bmp.Width - w) / 2f, 0, w, bmp.Height);
            }
            else
            {
                float h = bmp.Width / da;
                src = new RectangleF(0, (bmp.Height - h) / 2f, bmp.Width, h);
            }
            PointF[] pts = new PointF[] { new PointF(dst.Left, dst.Top), new PointF(dst.Right, dst.Top), new PointF(dst.Left, dst.Bottom) };
            g.DrawImage(bmp, pts, src, GraphicsUnit.Pixel, ia);
        }

        // ---------------- tile cache: a resting tile is drawn once into a finished bitmap, then only copied

        const int TileMargin = 1;   // transparent border around the cached tile, so the 1 px outline keeps both of its halves

        // ---- fast tile copy. Alpha blending every pixel of a 336 x 504 tile cost about 1 ms per tile (the background, which is copied with
        // SourceCopy, costs about 1 ns per pixel). Almost all of a tile is opaque, so that part is copied with SourceCopy and only the
        // rounded corners / outline ring are blended. A tile whose cover has see-through pixels in that opaque part is detected when it
        // is built and keeps the old, fully blended copy (so transparent covers look exactly as before).
        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Bitmap, object> opaqueTiles = new System.Runtime.CompilerServices.ConditionalWeakTable<Bitmap, object>();
        static readonly object opaqueYes = new object();

        // e = ring at the left / right edge that is blended, c = band at the top / bottom (rounded corners + outline + 2 px of anti-aliasing)
        static void TileSplit(float sc, out int e, out int c)
        {
            e = TileMargin + 2;
            c = (int)Math.Ceiling(12 * sc) + TileMargin + 2;
        }

        static bool BodyOpaque(Bitmap t, int x0, int y0, int x1, int y1)
        {
            BitmapData d = null;
            try
            {
                d = t.LockBits(new Rectangle(0, 0, t.Width, t.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
                byte[] row = new byte[(x1 - x0) * 4];
                for (int y = y0; y < y1; y++)
                {
                    Marshal.Copy(new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride + (long)x0 * 4), row, 0, row.Length);
                    for (int k = 3; k < row.Length; k += 4)
                        if (row[k] != 255) return false;
                }
                return true;
            }
            catch (Exception) { return false; }
            finally { if (d != null) { try { t.UnlockBits(d); } catch (Exception) { } } }
        }

        // Remembers that this tile bitmap may be copied with the fast path (only called for tiles built by BuildTile / the blank tile).
        static void MarkOpaque(Bitmap t, float sc)
        {
            try
            {
                int e, c;
                TileSplit(sc, out e, out c);
                if (t.Width > 2 * e + 8 && t.Height > 2 * c + 8 && BodyOpaque(t, e, c, t.Width - e, t.Height - c)) opaqueTiles.Add(t, opaqueYes);
            }
            catch (Exception) { }   // not marked = the old, fully blended copy
        }

        // Copies a cached tile 1:1 onto the frame at (x, y).
        static void BlitTile(Graphics g, Bitmap t, int x, int y, float sc)
        {
            InterpolationMode pi = g.InterpolationMode;
            PixelOffsetMode pp = g.PixelOffsetMode;
            CompositingMode pc = g.CompositingMode;
            try
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;   // 1:1 copy, no resampling
                g.PixelOffsetMode = PixelOffsetMode.Default;               // same state the background copy uses (the 1:1 fast path)
                int w = t.Width, h = t.Height, e, c;
                TileSplit(sc, out e, out c);
                object mark;
                if (w > 2 * e + 8 && h > 2 * c + 8 && opaqueTiles.TryGetValue(t, out mark))
                {
                    g.CompositingMode = CompositingMode.SourceCopy;   // the opaque body: a plain copy
                    g.DrawImage(t, new Rectangle(x + e, y + c, w - 2 * e, h - 2 * c), e, c, w - 2 * e, h - 2 * c, GraphicsUnit.Pixel);
                    g.CompositingMode = CompositingMode.SourceOver;   // the edges: blended, as before
                    g.DrawImage(t, new Rectangle(x, y + c, e, h - 2 * c), 0, c, e, h - 2 * c, GraphicsUnit.Pixel);
                    g.DrawImage(t, new Rectangle(x + w - e, y + c, e, h - 2 * c), w - e, c, e, h - 2 * c, GraphicsUnit.Pixel);
                    g.DrawImage(t, new Rectangle(x, y, w, c), 0, 0, w, c, GraphicsUnit.Pixel);
                    g.DrawImage(t, new Rectangle(x, y + h - c, w, c), 0, h - c, w, c, GraphicsUnit.Pixel);
                }
                else
                {
                    g.CompositingMode = CompositingMode.SourceOver;
                    g.DrawImage(t, new Rectangle(x, y, w, h), 0, 0, w, h, GraphicsUnit.Pixel);
                }
            }
            finally
            {
                g.CompositingMode = pc;
                g.PixelOffsetMode = pp;
                g.InterpolationMode = pi;
            }
        }

        // Same picture DrawTile makes for a tile that is neither selected nor hovered: cover clipped to the rounded rectangle,
        // favourite star, thin outline. Uses only its own GDI+ objects, so it is safe to call from a worker thread.
        static Bitmap BuildTile(Bitmap cover, int tw, int th, float sc, bool fav, Color accent)
        {
            if (cover == null || tw < 8 || th < 8) return null;
            Bitmap t = null;
            try
            {
                t = new Bitmap(tw + 2 * TileMargin, th + 2 * TileMargin, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(t))
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ia.SetWrapMode(WrapMode.TileFlipXY);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    RectangleF r = new RectangleF(TileMargin, TileMargin, tw, th);
                    using (GraphicsPath path = Theme.Round(r, 12 * sc))
                    {
                        g.SetClip(path);
                        DrawCover(g, cover, r, ia);
                        g.ResetClip();
                        if (fav)
                        {
                            float sd = 26 * sc;
                            RectangleF star = new RectangleF(r.Right - sd - 8 * sc, r.Y + 8 * sc, sd, sd);
                            using (SolidBrush bb = new SolidBrush(Color.FromArgb(190, 8, 10, 14))) g.FillEllipse(bb, star);
                            using (Font sf = new Font(Theme.IconFont, 10f))
                            using (SolidBrush sbr = new SolidBrush(accent))
                            using (StringFormat cf = new StringFormat())
                            {
                                cf.Alignment = StringAlignment.Center;
                                cf.LineAlignment = StringAlignment.Center;
                                g.DrawString("\uE735", sf, sbr, star, cf);
                            }
                        }
                        using (Pen pen = new Pen(Color.FromArgb(18, 255, 255, 255), 1f)) g.DrawPath(pen, path);
                    }
                }
                MarkOpaque(t, sc);
                return t;
            }
            catch
            {
                if (t != null) t.Dispose();
                return null;
            }
        }

        bool TileValid(Game gm, float sc)
        {
            return gm.Tile != null && gm.Bmp != null && object.ReferenceEquals(gm.TileSrc, gm.Bmp)
                && gm.TileW == tileW && gm.TileH == tileH && gm.TileFav == gm.Favorite
                && gm.TileAccent == Theme.Accent.ToArgb() && gm.TileSc == sc;
        }

        // Draws tile i from its cached bitmap when it is at rest; selected / hovered tiles (and any tile whose cache is not ready
        // and cannot be rebuilt within this frame's time budget) are drawn live exactly as before. Returns true if the cache was used.
        bool DrawTileAuto(Graphics g, int i, float sc, long budgetEnd)
        {
            Game gm = Items[i];
            // scrolling fast (more than ~1/5 of a row per frame) and no cover yet: copy one shared blank tile (no name / hint text) instead of drawing a placeholder live
            // v2.33.1: not only while scrolling fast: any tile still waiting for its cover (fetching, or downloaded but not decoded yet) shows the text-free placeholder
            if (gm.Bmp == null && (fastScroll || WaitingForCover(gm)) && gm.Hover <= 0.02f && !(i == FocusIndex && TileActive) && DrawBlankTile(g, i)) return false;
            if (gm.Bmp == null || gm.Hover > 0.02f || (i == FocusIndex && TileActive))
            {
                // the selected tile at rest (or while the list moves) is copied from its pre-rendered bitmap
                if (gm.Bmp != null && i == FocusIndex && TileActive && gm.Hover >= 0.999f && DrawFocusCached(g, i, sc)) return true;
                DrawTile(g, i, sc);
                return false;
            }
            if (!TileValid(gm, sc) && !object.ReferenceEquals(gm.TileBad, gm.Bmp) && Stopwatch.GetTimestamp() < budgetEnd)
            {
                // stale (size / accent / favourite changed) or never built: rebuild here, a few per frame at most
                Bitmap nt = BuildTile(gm.Bmp, tileW, tileH, sc, gm.Favorite, Theme.Accent);
                if (gm.Tile != null) { gm.Tile.Dispose(); gm.Tile = null; }
                if (nt != null) { gm.Tile = nt; gm.TileSrc = gm.Bmp; gm.TileW = tileW; gm.TileH = tileH; gm.TileFav = gm.Favorite; gm.TileAccent = Theme.Accent.ToArgb(); gm.TileSc = sc; }
                else gm.TileBad = gm.Bmp;
            }
            if (!TileValid(gm, sc)) { DrawTile(g, i, sc); return false; }
            int row = i / cols, col = i % cols;
            int x = padX + col * (tileW + gap) - TileMargin;
            int y = (int)(topOffset + row * rowH - (float)Math.Round(scrollY)) - TileMargin;
            BlitTile(g, gm.Tile, x, y, sc);
            return true;
        }

        // ---------------- the selected tile, pre-rendered. A selected tile is bigger and has a glow, a shadow and the title: the slowest thing to
        // draw live (rounded clip + resampled cover + gradient + text), about 6 ms a frame, twice during a scroll (the tile gaining and the tile
        // losing the selection). At rest (Hover = 1) it is drawn once into a bitmap and then only copied, exactly like the other tiles.

        Bitmap focusBmp;
        Game focusGame;
        Bitmap focusSrc, focusBad;
        string focusName;
        int focusTw, focusTh, focusAccent, focusM, focusX0, focusY0, focusX1, focusY1;
        float focusSc, focusTextK;
        bool focusFav, focusCompact, focusOpaque;

        void InvalidateFocusCache()
        {
            if (focusBmp != null) { focusBmp.Dispose(); focusBmp = null; }
            focusGame = null; focusSrc = null; focusBad = null; focusName = null;
        }

        bool FocusValid(Game gm, float sc)
        {
            return focusBmp != null && object.ReferenceEquals(focusGame, gm) && object.ReferenceEquals(focusSrc, gm.Bmp)
                && focusTw == tileW && focusTh == tileH && focusSc == sc && focusAccent == Theme.Accent.ToArgb()
                && focusFav == gm.Favorite && focusCompact == Compact && focusTextK == Theme.TextScale && focusName == gm.Name;
        }

        // Renders the selected look of the tile (Hover = 1) into focusBmp, with room around it for the growth, shadow and glow. UI thread only.
        bool BuildFocus(Game gm, float sc)
        {
            if (object.ReferenceEquals(focusBad, gm.Bmp)) return false;   // failed for this cover before: not retried every frame
            InvalidateFocusCache();
            float grow = tileW * (Compact ? 0.035f : 0.07f);
            int m = (int)Math.Ceiling(grow * 0.75f + 16f * sc) + 2;
            Bitmap t = null;
            try
            {
                t = new Bitmap(tileW + 2 * m, tileH + 2 * m, PixelFormat.Format32bppPArgb);
                using (Graphics bg = Graphics.FromImage(t))
                {
                    bg.SmoothingMode = SmoothingMode.AntiAlias;
                    bg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    bg.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    bg.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    DrawTileAt(bg, gm, m, m, sc, 1f, true);
                }
                // the part of the bitmap that is certainly opaque (inside the grown tile, clear of its rounded corners and outline) is copied
                // without blending; only the ring around it (shadow, glow, corners) is blended. A cover with see-through pixels is blended whole.
                int e = TileMargin + 2, c = (int)Math.Ceiling(12 * sc) + TileMargin + 2;
                focusX0 = (int)Math.Ceiling(m - grow / 2f) + e;
                focusY0 = (int)Math.Ceiling(m - grow * 0.75f) + c;
                focusX1 = (int)Math.Floor(m - grow / 2f + tileW + grow) - e;
                focusY1 = (int)Math.Floor(m - grow * 0.75f + tileH + grow * 1.5f) - c;
                focusOpaque = focusX1 - focusX0 > 8 && focusY1 - focusY0 > 8 && BodyOpaque(t, focusX0, focusY0, focusX1, focusY1);
                focusBmp = t;
                focusM = m;
                focusGame = gm; focusSrc = gm.Bmp; focusName = gm.Name;
                focusTw = tileW; focusTh = tileH; focusSc = sc; focusAccent = Theme.Accent.ToArgb();
                focusFav = gm.Favorite; focusCompact = Compact; focusTextK = Theme.TextScale;
                return true;
            }
            catch
            {
                if (t != null) t.Dispose();
                focusBmp = null;
                focusBad = gm.Bmp;
                return false;
            }
        }

        // Draws the selected tile i from its pre-rendered copy; false = not possible (the caller draws it live, as before).
        bool DrawFocusCached(Graphics g, int i, float sc)
        {
            Game gm = Items[i];
            if (!FocusValid(gm, sc) && !BuildFocus(gm, sc)) return false;
            int row = i / cols, col = i % cols;
            int x = padX + col * (tileW + gap);
            int y = (int)(topOffset + row * rowH - (float)Math.Round(scrollY));
            BlitFocus(g, x, y);
            return true;
        }

        // x, y = top-left corner of the tile before it grows (where DrawTile would put it).
        void BlitFocus(Graphics g, int x, int y)
        {
            Bitmap t = focusBmp;
            int dx = x - focusM, dy = y - focusM, w = t.Width, h = t.Height;
            InterpolationMode pi = g.InterpolationMode;
            PixelOffsetMode pp = g.PixelOffsetMode;
            CompositingMode pc = g.CompositingMode;
            try
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;   // 1:1 copy, no resampling
                g.PixelOffsetMode = PixelOffsetMode.Default;
                if (focusOpaque)
                {
                    int x0 = focusX0, y0 = focusY0, x1 = focusX1, y1 = focusY1;
                    g.CompositingMode = CompositingMode.SourceCopy;   // the opaque body: a plain copy
                    g.DrawImage(t, new Rectangle(dx + x0, dy + y0, x1 - x0, y1 - y0), x0, y0, x1 - x0, y1 - y0, GraphicsUnit.Pixel);
                    g.CompositingMode = CompositingMode.SourceOver;   // the ring around it: top, bottom, left, right, blended
                    g.DrawImage(t, new Rectangle(dx, dy, w, y0), 0, 0, w, y0, GraphicsUnit.Pixel);
                    g.DrawImage(t, new Rectangle(dx, dy + y1, w, h - y1), 0, y1, w, h - y1, GraphicsUnit.Pixel);
                    g.DrawImage(t, new Rectangle(dx, dy + y0, x0, y1 - y0), 0, y0, x0, y1 - y0, GraphicsUnit.Pixel);
                    g.DrawImage(t, new Rectangle(dx + x1, dy + y0, w - x1, y1 - y0), x1, y0, w - x1, y1 - y0, GraphicsUnit.Pixel);
                }
                else
                {
                    g.CompositingMode = CompositingMode.SourceOver;
                    g.DrawImage(t, new Rectangle(dx, dy, w, h), 0, 0, w, h, GraphicsUnit.Pixel);
                }
            }
            finally
            {
                g.CompositingMode = pc;
                g.PixelOffsetMode = pp;
                g.InterpolationMode = pi;
            }
        }

        // One shared, pre-rendered placeholder (same gradient, corners and outline as a live one, but without the text). UI thread only.
        // v2.33.0: two of them. blankTile = the surface with two quiet "title" lines (fast scrolling); blankBase = the same surface without the lines
        // (the placeholder at rest / slow scrolling, where the name is drawn on it). Both are copied, never drawn live.
        Bitmap blankTile, blankBase;
        int blankW, blankH, blankC1, blankC2, blankC3, blankC4;
        float blankSc;

        // Bakes the placeholder surface: soft light from above, a thin highlight along the top edge, a gentle shade towards the bottom, the 1 px outline.
        // Everything is drawn over an opaque gradient, so the body stays fully opaque and takes the fast copy path. Own GDI+ objects only.
        static Bitmap BakePlaceholder(int tw, int th, float sc, bool lines)
        {
            Bitmap t = null;
            try
            {
                t = new Bitmap(tw + 2 * TileMargin, th + 2 * TileMargin, PixelFormat.Format32bppPArgb);
                using (Graphics bg = Graphics.FromImage(t))
                {
                    bg.SmoothingMode = SmoothingMode.AntiAlias;
                    RectangleF r = new RectangleF(TileMargin, TileMargin, tw, th);
                    using (GraphicsPath path = Theme.Round(r, 12 * sc))
                    {
                        using (LinearGradientBrush lb = new LinearGradientBrush(r, Theme.Mix(Theme.Surface2, Theme.Text, 0.05f), Theme.Mix(Theme.Surface, Theme.Bg, 0.6f), 90f))
                        {
                            ColorBlend cb = new ColorBlend(3);
                            cb.Positions = new float[] { 0f, 0.55f, 1f };
                            cb.Colors = new Color[] { Theme.Mix(Theme.Surface2, Theme.Text, 0.05f), Theme.Surface, Theme.Mix(Theme.Surface, Theme.Bg, 0.6f) };
                            lb.InterpolationColors = cb;
                            bg.FillPath(lb, path);
                        }
                        bg.SetClip(path);
                        using (GraphicsPath glow = new GraphicsPath())
                        {
                            glow.AddEllipse(r.X - tw * 0.05f, r.Y + th * 0.04f, tw * 1.1f, th * 0.62f);
                            using (PathGradientBrush pg = new PathGradientBrush(glow))
                            {
                                pg.CenterColor = Color.FromArgb(18, Theme.Text);
                                pg.SurroundColors = new Color[] { Color.FromArgb(0, Theme.Text) };
                                bg.FillPath(pg, glow);
                            }
                        }
                        RectangleF hl = new RectangleF(r.X + 10 * sc, r.Y + 1f, r.Width - 20 * sc, 2f);
                        using (LinearGradientBrush hb = new LinearGradientBrush(hl, Color.FromArgb(0, Theme.Text), Color.FromArgb(0, Theme.Text), 0f))
                        {
                            ColorBlend hc = new ColorBlend(3);
                            hc.Positions = new float[] { 0f, 0.5f, 1f };
                            hc.Colors = new Color[] { Color.FromArgb(0, Theme.Text), Color.FromArgb(34, Theme.Text), Color.FromArgb(0, Theme.Text) };
                            hb.InterpolationColors = hc;
                            using (Pen hp = new Pen(hb, 1f)) bg.DrawLine(hp, hl.X, r.Y + 1.5f, hl.Right, r.Y + 1.5f);
                        }
                        if (lines)
                        {
                            float u = Math.Max(0.55f, Math.Min(1.5f, tw / 280f));
                            float m = 16 * u, bh = 10 * u, gp = 9 * u, bottom = r.Bottom - 22 * u;
                            float full = r.Width - 2 * m;
                            using (SolidBrush lbrush = new SolidBrush(Color.FromArgb(24, Theme.Text)))
                            {
                                RectangleF b2 = new RectangleF(r.X + m, bottom - bh, full * 0.38f, bh);
                                RectangleF b1 = new RectangleF(r.X + m, b2.Y - gp - bh, full * 0.66f, bh);
                                using (GraphicsPath p1 = Theme.Round(b1, bh / 2f)) bg.FillPath(lbrush, p1);
                                using (GraphicsPath p2 = Theme.Round(b2, bh / 2f)) bg.FillPath(lbrush, p2);
                            }
                        }
                        bg.ResetClip();
                        using (Pen pen = new Pen(Theme.Wash(18), 1f)) bg.DrawPath(pen, path);
                    }
                }
                MarkOpaque(t, sc);
                return t;
            }
            catch
            {
                if (t != null) t.Dispose();
                return null;
            }
        }

        void EnsureBlank(float sc)
        {
            int c1 = Theme.Surface.ToArgb(), c2 = Theme.Surface2.ToArgb(), c3 = Theme.Text.ToArgb(), c4 = Theme.Bg.ToArgb();
            if (blankW == tileW && blankH == tileH && blankSc == sc && blankC1 == c1 && blankC2 == c2 && blankC3 == c3 && blankC4 == c4) return;
            if (blankTile != null) { blankTile.Dispose(); blankTile = null; }
            if (blankBase != null) { blankBase.Dispose(); blankBase = null; }
            blankW = tileW; blankH = tileH; blankSc = sc; blankC1 = c1; blankC2 = c2; blankC3 = c3; blankC4 = c4;   // remembered even if the build fails, so it is not retried every frame
            blankTile = BakePlaceholder(tileW, tileH, sc, true);
            blankBase = BakePlaceholder(tileW, tileH, sc, false);
        }

        // True while a cover is on its way: being looked up / downloaded, or on disk and waiting to be decoded. NotFound / Error / NoKey are final (the name is shown).
        static bool WaitingForCover(Game gm)
        {
            return gm.Bmp == null && (gm.State == ArtState.Pending || gm.State == ArtState.Fetching || gm.State == ArtState.Ready);
        }

        bool DrawBlankTile(Graphics g, int i)
        {
            float sc = Sc;
            EnsureBlank(sc);
            if (blankTile == null) return false;
            int row = i / cols, col = i % cols;
            int x = padX + col * (tileW + gap) - TileMargin;
            int y = (int)(topOffset + row * rowH - (float)Math.Round(scrollY)) - TileMargin;
            BlitTile(g, blankTile, x, y, sc);
            if (Items[i].Favorite)   // the star stays on a favourite while its cover loads
            {
                float sd = 26 * sc;
                RectangleF star = new RectangleF(x + TileMargin + tileW - sd - 8 * sc, y + TileMargin + 8 * sc, sd, sd);
                using (SolidBrush bb = new SolidBrush(Color.FromArgb(190, 8, 10, 14))) g.FillEllipse(bb, star);
                using (SolidBrush sbr = new SolidBrush(Theme.Accent))
                using (StringFormat cf = new StringFormat())
                {
                    cf.Alignment = StringAlignment.Center;
                    cf.LineAlignment = StringAlignment.Center;
                    g.DrawString("\uE735", starFont, sbr, star, cf);
                }
            }
            return true;
        }

        static string HintFor(ArtState s)
        {
            switch (s)
            {
                case ArtState.Pending:
                case ArtState.Fetching: return "Fetching art\u2026";
                case ArtState.NotFound: return "No art found";
                case ArtState.Error: return "Couldn't reach SteamGridDB";
                case ArtState.NoKey: return "Add your API key in Settings";
            }
            return "";
        }

        void DrawTile(Graphics g, int i, float sc)
        {
            int row = i / cols, col = i % cols;
            float x = padX + col * (tileW + gap);
            float y = topOffset + row * rowH - (float)Math.Round(scrollY);   // whole pixels, same as the cached tiles
            DrawTileAt(g, Items[i], x, y, sc, Items[i].Hover, (i == FocusIndex) && TileActive);
        }

        // Live drawing of one tile whose top-left corner (before it grows) is at x, y. Also renders the selected tile into its cache.
        void DrawTileAt(Graphics g, Game gm, float x, float y, float sc, float h, bool focus)
        {
            RectangleF r = new RectangleF(x, y, tileW, tileH);
            float grow = tileW * (Compact ? 0.035f : 0.07f) * h;
            r.Inflate(grow / 2f, grow * 0.75f);
            bool baked = false;   // v2.33.0: the placeholder surface (with its outline) was copied from the baked bitmap

            using (GraphicsPath path = Theme.Round(r, 12 * sc))
            {
                if (h > 0.02f)
                {
                    RectangleF sr = new RectangleF(r.X - 3 * sc, r.Y + 3 * sc, r.Width + 6 * sc, r.Height + 8 * sc);
                    using (GraphicsPath sp = Theme.Round(sr, 18 * sc))
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(80 * h), 0, 0, 0)))
                        g.FillPath(sb, sp);
                }

                if (gm.Bmp != null)
                {
                    g.SetClip(path);
                    DrawCover(g, gm.Bmp, r);
                    float a = Math.Max(h, focus ? 1f : 0f);
                    if (a > 0.02f)
                    {
                        // overlap the tile edges by 1 px and flip (not wrap) the gradient at its ends, so no seam line shows at the top of the fade
                        RectangleF o = new RectangleF(r.X - 1f, r.Y + r.Height * 0.55f - 1f, r.Width + 2f, r.Height * 0.45f + 2f);
                        using (LinearGradientBrush lb = new LinearGradientBrush(o, Color.FromArgb(0, 0, 0, 0), Color.FromArgb((int)(220 * a), 0, 0, 0), 90f))
                        {
                            lb.WrapMode = WrapMode.TileFlipXY;
                            g.FillRectangle(lb, o);
                        }
                    }
                    g.ResetClip();
                    if (a > 0.02f)
                    {
                        float tm = (Compact ? 10 : 16) * sc;
                        RectangleF tr = new RectangleF(r.X + tm, r.Y + r.Height * 0.6f, r.Width - 2 * tm, r.Height * 0.4f - (Compact ? 12 : 18) * sc);
                        using (StringFormat sf = new StringFormat())
                        using (SolidBrush tb = new SolidBrush(Color.FromArgb((int)(255 * a), Theme.OnDark)))   // on top of cover art + black gradient: always light
                        {
                            sf.Alignment = StringAlignment.Near;
                            sf.LineAlignment = StringAlignment.Far;
                            sf.Trimming = StringTrimming.EllipsisWord;
                            g.DrawString(gm.Name, titleFont, tb, tr, sf);
                        }
                    }
                }
                else
                {
                    // v2.33.0: at rest / slow scrolling the same baked surface as the fast-scroll placeholder (a copy, cheaper than the gradient fill);
                    // the selected or growing tile, and the cache of the selected tile, still draw it live
                    if (h <= 0.02f && !focus)
                    {
                        EnsureBlank(sc);
                        if (blankBase != null) { BlitTile(g, blankBase, (int)Math.Round(r.X) - TileMargin, (int)Math.Round(r.Y) - TileMargin, sc); baked = true; }
                    }
                    if (!baked)
                        using (LinearGradientBrush lb = new LinearGradientBrush(r, Theme.Surface2, Theme.Surface, 90f))
                            g.FillPath(lb, path);
                    using (StringFormat sf = new StringFormat())
                    {
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        sf.Trimming = StringTrimming.EllipsisWord;
                        RectangleF tr = new RectangleF(r.X + 18 * sc, r.Y + 18 * sc, r.Width - 36 * sc, r.Height - 36 * sc);
                        using (SolidBrush tb = new SolidBrush(Color.FromArgb(220, Theme.Text)))
                            g.DrawString(gm.Name, titleFont, tb, tr, sf);
                        string hint = HintFor(gm.State);
                        if (hint.Length > 0)
                        {
                            sf.LineAlignment = StringAlignment.Far;
                            RectangleF hr = new RectangleF(r.X + 16 * sc, r.Y, r.Width - 32 * sc, r.Height - 18 * sc);
                            using (SolidBrush hb = new SolidBrush(Theme.Dim))
                                g.DrawString(hint, smallFont, hb, hr, sf);
                        }
                    }
                }

                if (gm.Favorite)
                {
                    float sd = 26 * sc;
                    RectangleF star = new RectangleF(r.Right - sd - 8 * sc, r.Y + 8 * sc, sd, sd);
                    using (SolidBrush bb = new SolidBrush(Color.FromArgb(190, 8, 10, 14))) g.FillEllipse(bb, star);
                    using (SolidBrush sbr = new SolidBrush(Theme.Accent))
                    using (StringFormat cf = new StringFormat())
                    {
                        cf.Alignment = StringAlignment.Center;
                        cf.LineAlignment = StringAlignment.Center;
                        g.DrawString("\uE735", starFont, sbr, star, cf);
                    }
                }
                if (focus)
                    using (Pen glow = new Pen(Color.FromArgb((int)(70 * h), Theme.Accent), 9f * sc)) g.DrawPath(glow, path);
                float bw = focus ? 2.5f * sc : 1f;
                Color bc = focus ? Theme.Accent : Theme.Wash(18);
                if (!baked) using (Pen pen = new Pen(bc, bw)) g.DrawPath(pen, path);
            }
        }

        void DrawBanner(Graphics g, float sc)
        {
            RectangleF r = new RectangleF(padX, 10 * sc - (float)Math.Round(scrollY), Math.Max(10, Width - 2 * padX), 46 * sc);   // whole pixels, like the tiles
            bannerRect = Rectangle.Round(r);
            if (r.Bottom < 0) return;
            using (GraphicsPath p = Theme.Round(r, 12 * sc))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(34, Theme.Accent))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(100, Theme.Accent), 1f)) g.DrawPath(pen, p);
            }
            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(Banner, bannerFont, tb, new RectangleF(r.X + 22 * sc, r.Y, r.Width - 44 * sc, r.Height), sf);
            }
        }

        void DrawEmpty(Graphics g, float sc)
        {
            float top = (string.IsNullOrEmpty(Banner) ? 0 : 60 * sc);
            RectangleF area = new RectangleF(0, top, Width, Math.Max(10, Height - top));
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                string line1 = EmptyIsFavorites ? "No favorites yet" : (EmptyIsFilter ? "No games match your search" : "No shortcuts yet");
                string line2 = EmptyIsFavorites ? "Select a game and press X, or right-click it and choose Add to favorites." : (EmptyIsFilter ? "" : "Press + to add games from Steam, or drop shortcuts (.lnk, .url, .exe) into the Shortcuts folder.");
                RectangleF a1 = new RectangleF(area.X, area.Y + area.Height / 2f - 40 * sc, area.Width, 40 * sc);
                RectangleF a2 = new RectangleF(area.X, area.Y + area.Height / 2f + 4 * sc, area.Width, 40 * sc);
                using (SolidBrush b1 = new SolidBrush(Theme.Text)) g.DrawString(line1, emptyFont, b1, a1, sf);
                if (line2.Length > 0)
                    using (SolidBrush b2 = new SolidBrush(Theme.Muted)) g.DrawString(line2, bannerFont, b2, a2, sf);
            }
        }

        public bool EmptyIsFilter;
        public bool EmptyIsFavorites;

        void DrawScrollbar(Graphics g, float sc)
        {
            int maxS = MaxScroll();
            if (maxS <= 0) return;
            float trackH = Height - 16 * sc;
            float thumbH = Math.Max(36 * sc, trackH * Height / (float)(Height + maxS));
            float ty = 8 * sc + (trackH - thumbH) * (scrollY / maxS);
            RectangleF tr = new RectangleF(Width - 10 * sc, ty, 4 * sc, thumbH);
            using (GraphicsPath p = Theme.Round(tr, 2 * sc))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(dragging ? 170 : 70, 255, 255, 255)))
                g.FillPath(b, p);
        }

        RectangleF FooterRect(int i, float sc)
        {
            float h = 40 * sc, y = Height - h - 20 * sc, x = 36 * sc;
            for (int j = 0; j < i; j++) x += FootWidth(j, sc) + 12 * sc;
            return new RectangleF(x, y, FootWidth(i, sc), h);
        }

        // Footer buttons are as wide as their text needs (so Large text never gets cramped).
        readonly float[] footW = new float[3];
        float footWSc = -1f, footWSize = -1f;

        float FootWidth(int i, float sc)
        {
            // v2.27.1: measured when the scale or the text size changes, not four times in every frame
            if (footWSc != sc || footWSize != smallFont.Size)
            {
                footWSc = sc; footWSize = smallFont.Size;
                footW[0] = 50 * sc + TextRenderer.MeasureText("Exit", smallFont).Width + 22 * sc;
                footW[1] = 50 * sc + TextRenderer.MeasureText("Minimize", smallFont).Width + 22 * sc;
                footW[2] = 50 * sc + TextRenderer.MeasureText("Settings", smallFont).Width + 22 * sc;
            }
            return footW[i];
        }

        int FooterHit(Point p)
        {
            float sc = Sc;
            for (int i = 0; i < 3; i++)
                if (FooterRect(i, sc).Contains(p.X, p.Y)) return i;
            return -1;
        }

        void DrawFooter(Graphics g, float sc)
        {
            string[] glyph = { "\uE7E8", "\uE921", "\uE713" };
            string[] text = { "Exit", "Minimize", "Settings" };
            for (int i = 0; i < 3; i++)
            {
                RectangleF r = FooterRect(i, sc);
                bool sel = FooterIndex == i, hot = footHover == i;
                using (GraphicsPath p = Theme.Round(r, 10 * sc))   // v2.28.0: rounded rectangle, raised colour, like a Facebook button
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(250, (sel || hot) ? Theme.BtnHover : Theme.Btn))) g.FillPath(b, p);
                    if (sel)
                        using (Pen pen = new Pen(Theme.Accent, 2.2f)) g.DrawPath(pen, p);
                }
                using (StringFormat sf = new StringFormat())
                using (SolidBrush tb = new SolidBrush((sel || hot) ? Theme.Text : Theme.Muted))
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(glyph[i], footIcon, tb, new RectangleF(r.X + 14 * sc, r.Y, 28 * sc, r.Height), sf);
                    sf.Alignment = StringAlignment.Near;
                    g.DrawString(text[i], smallFont, tb, new RectangleF(r.X + 50 * sc, r.Y, r.Width - 54 * sc, r.Height), sf);
                }
                if (i == 2 && UpdateDot)   // v2.41.0: "an update is waiting": amber dot at the top right of the Settings icon, ringed in the button colour so it stands out
                {
                    float dd = 9f * sc, dx = r.X + 14 * sc + 28 * sc - dd * 0.6f, dy = r.Y + r.Height * 0.5f - 14 * sc;
                    using (SolidBrush ring = new SolidBrush(Color.FromArgb(250, (sel || hot) ? Theme.BtnHover : Theme.Btn))) g.FillEllipse(ring, dx - 2f * sc, dy - 2f * sc, dd + 4f * sc, dd + 4f * sc);
                    using (SolidBrush dot = new SolidBrush(Theme.Warn)) g.FillEllipse(dot, dx, dy, dd, dd);
                }
            }
        }

        // The hint bar (pad only). A hint string is "A  Select     B  Back ...": entries are separated by five spaces, a key and its label
        // by two. Each key is drawn as a small pill (A / B / X / Y as round coloured buttons, the rest as grey pills) followed by its label.
        sealed class HintInfo
        {
            public string[] Keys, Labels;
            public float[] Kw, Lw;
            public float Total;
        }

        readonly Dictionary<string, HintInfo> hintCache = new Dictionary<string, HintInfo>();
        static readonly string[] HintSep = { "     " };

        float KeyD(Graphics g, float sc) { return Math.Max(22f * sc, hintBold.GetHeight(g) + 6f * sc); }

        static float TextW(Graphics g, string s, Font f)
        {
            return g.MeasureString(s, f, 100000, StringFormat.GenericTypographic).Width;
        }

        HintInfo GetHint(Graphics g, string text, float sc)
        {
            string ck = text + "|" + sc.ToString(CultureInfo.InvariantCulture) + "|" + smallFont.Size.ToString(CultureInfo.InvariantCulture) + "|" + Glyphs.Style.ToString(CultureInfo.InvariantCulture);
            HintInfo hi;
            if (hintCache.TryGetValue(ck, out hi)) return hi;
            if (hintCache.Count > 16) hintCache.Clear();
            string[] parts = text.Split(HintSep, StringSplitOptions.RemoveEmptyEntries);
            hi = new HintInfo();
            hi.Keys = new string[parts.Length];
            hi.Labels = new string[parts.Length];
            hi.Kw = new float[parts.Length];
            hi.Lw = new float[parts.Length];
            float d = KeyD(g, sc);
            float total = 2 * 24 * sc + (parts.Length > 1 ? (parts.Length - 1) * 24 * sc : 0);
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim();
                int sp = p.IndexOf("  ", StringComparison.Ordinal);
                hi.Keys[i] = sp > 0 ? p.Substring(0, sp) : "";
                hi.Labels[i] = sp > 0 ? p.Substring(sp).Trim() : p;
                hi.Lw[i] = TextW(g, hi.Labels[i], smallFont);
                hi.Kw[i] = Glyphs.KeyWidth(g, hi.Keys[i], hintBold, d, sc, Glyphs.Style);
                total += hi.Kw[i] + (hi.Kw[i] > 0 ? 8 * sc : 0) + hi.Lw[i];
            }
            hi.Total = total;
            hintCache[ck] = hi;
            return hi;
        }

        void DrawHints(Graphics g, float sc)
        {
            bool listMode = !NavAway && FooterIndex < 0;
            string text = NavAway ? (HintHeader ?? HintText) : (FooterIndex >= 0 ? (HintFooter ?? HintText) : HintText);
            if (string.IsNullOrEmpty(text)) return;
            float h = 40 * sc, y = Height - h - 20 * sc;
            float left = FooterRect(2, sc).Right + 28 * sc;      // keep clear of the Exit / Settings buttons
            float availW = Width - 36 * sc - left;
            HintInfo hi = GetHint(g, text, sc);
            if (hi.Total > availW && listMode && !string.IsNullOrEmpty(HintShort)) hi = GetHint(g, HintShort, sc);
            if (hi.Keys.Length == 0 || hi.Total > availW) return;
            float w = hi.Total;
            RectangleF r = new RectangleF(Width - 36 * sc - w, y, w, h);
            hintRect = Rectangle.Round(r);
            using (GraphicsPath p = Theme.Round(r, h / 2f))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(240, Theme.Surface))) g.FillPath(b, p);
                using (Pen hp = new Pen(Theme.Wash(34), 1f)) g.DrawPath(hp, p);
            }
            float d = KeyD(g, sc);
            float x = r.X + 24 * sc, cy = y + h / 2f;
            using (StringFormat sf = new StringFormat(StringFormat.GenericTypographic))
            using (SolidBrush lb = new SolidBrush(Theme.Muted))
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;
                for (int i = 0; i < hi.Keys.Length; i++)
                {
                    if (hi.Kw[i] > 0)
                    {
                        DrawKey(g, hi.Keys[i], new RectangleF(x, cy - d / 2f, hi.Kw[i], d));
                        x += hi.Kw[i] + 8 * sc;
                    }
                    g.DrawString(hi.Labels[i], smallFont, lb, new RectangleF(x, y, hi.Lw[i] + 8 * sc, h), sf);
                    x += hi.Lw[i] + 24 * sc;
                }
            }
        }

        void DrawKey(Graphics g, string key, RectangleF r)
        {
            Glyphs.DrawKey(g, key, r, hintBold, Glyphs.Style);   // Minimal / Xbox / PlayStation / Nintendo, see class Glyphs
        }

        // v2.35.0: 0 = done (check), 1 = just so you know (info), 2 = it did not work (warning). Only picks the small icon of a toast.
        static int ToastKind(string t)
        {
            if (t.IndexOf("Couldn't", StringComparison.Ordinal) >= 0 || t.IndexOf("Can't", StringComparison.Ordinal) >= 0
                || t.IndexOf("isn't", StringComparison.Ordinal) >= 0 || t.IndexOf("can't", StringComparison.Ordinal) >= 0
                || t.IndexOf("No games", StringComparison.Ordinal) >= 0 || t.IndexOf("No installed", StringComparison.Ordinal) >= 0
                || t.IndexOf("Nothing", StringComparison.Ordinal) >= 0) return 2;
            if (t.IndexOf("cancelled", StringComparison.Ordinal) >= 0 || t.IndexOf("disconnected", StringComparison.Ordinal) >= 0
                || t.StartsWith("Welcome", StringComparison.Ordinal) || t.StartsWith("Sorted", StringComparison.Ordinal)
                || t.StartsWith("Recently", StringComparison.Ordinal) || t.StartsWith("Showing", StringComparison.Ordinal)) return 1;
            return 0;
        }

        // v2.35.0: the message pill: a soft shadow, a round icon (check / info / warning, tinted) and the text. The download line keeps its accent dot.
        void DrawStatus(Graphics g, float sc)
        {
            string text = toast != null ? toast : StatusText;
            if (string.IsNullOrEmpty(text)) return;
            SizeF sz = g.MeasureString(text, smallFont);
            bool busy = toast == null;   // the download line (not a short message) gets a small accent dot in front
            int kind = busy ? 0 : ToastKind(text);
            float lead = busy ? 20 * sc : 40 * sc;
            float w = sz.Width + 56 * sc + lead, h = 46 * sc;
            RectangleF r = new RectangleF((Width - w) / 2f, Height - h - 74 * sc, w, h);
            statusRect = Rectangle.Round(r);   // sits just above the footer / hint bar
            SmoothingMode oldSm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 3; i >= 1; i--)   // soft shadow: three faint, growing rounded rectangles
            {
                RectangleF shr = RectangleF.Inflate(r, i * 3 * sc, i * 3 * sc);
                shr.Y += 5 * sc;
                using (GraphicsPath shp = Theme.Round(shr, h / 2f + i * 3 * sc))
                using (SolidBrush shb = new SolidBrush(Color.FromArgb(Theme.Light ? 12 : 22, 0, 0, 0))) g.FillPath(shb, shp);
            }
            using (GraphicsPath p = Theme.Round(r, h / 2f))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(244, Theme.Surface))) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.Wash(46), 1f)) g.DrawPath(pen, p);
            }
            if (busy)
            {
                float cx = r.X + 28 * sc + 6 * sc, cy = r.Y + h / 2f;
                using (SolidBrush ring = new SolidBrush(Color.FromArgb(55, Theme.Accent))) g.FillEllipse(ring, cx - 7 * sc, cy - 7 * sc, 14 * sc, 14 * sc);
                using (SolidBrush dot = new SolidBrush(Theme.Accent)) g.FillEllipse(dot, cx - 3.5f * sc, cy - 3.5f * sc, 7 * sc, 7 * sc);
            }
            else
            {
                Color tint = kind == 2 ? Theme.Warn : Theme.Accent;
                RectangleF ic = new RectangleF(r.X + 14 * sc, r.Y + (h - 24 * sc) / 2f, 24 * sc, 24 * sc);
                using (SolidBrush ib = new SolidBrush(Color.FromArgb(Theme.Light ? 40 : 52, tint))) g.FillEllipse(ib, ic);
                using (StringFormat isf = new StringFormat())
                using (SolidBrush gb = new SolidBrush(tint))
                {
                    isf.Alignment = StringAlignment.Center;
                    isf.LineAlignment = StringAlignment.Center;
                    g.DrawString(kind == 2 ? "\uE7BA" : (kind == 1 ? "\uE946" : "\uE73E"), footIcon, gb, ic, isf);
                }
            }
            g.SmoothingMode = oldSm;
            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(text, smallFont, tb, new RectangleF(r.X + lead, r.Y, r.Width - lead, r.Height), sf);
            }
        }

        public void ShowToast(string text)
        {
            toast = text;
            if (toastTimer == null)
            {
                toastTimer = new WinTimer();
                toastTimer.Interval = 3500;
                toastTimer.Tick += delegate { toastTimer.Stop(); toast = null; Invalidate(); };
            }
            toastTimer.Stop();
            toastTimer.Start();
            Invalidate();
        }

        // ---------------- input

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                case Keys.Home:
                case Keys.End:
                case Keys.PageUp:
                case Keys.PageDown:
                case Keys.Enter:
                    return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            float m = MaxScroll();
            if (targetY > m) targetY = m;
            if (scrollY > m) { scrollY = m; scrollV = 0f; }
            if (FocusIndex >= 0 && FocusIndex < Items.Count) { ScrollIntoView(FocusIndex); StartAnim(); }
            EnsureImages();
        }

        void ScrollIntoView(int index)
        {
            ComputeLayout();
            if (Compact)
            {
                // scroll only as far as needed to bring the row fully into the clear part of the view
                float top = topOffset + (index / cols) * rowH, bottom = top + tileH;
                float viewTop = FadeH, viewBottom = Height - (FadeH + BandH);
                float t = targetY;
                if (top - t < viewTop) t = top - viewTop;
                else if (bottom - t > viewBottom) t = bottom - viewBottom;
                float mx = MaxScroll();
                if (t > mx) t = mx;
                if (t < 0) t = 0;
                targetY = t;
                return;
            }
            float centre = topOffset + (index / cols) * rowH + tileH / 2f;
            targetY = centre - Height / 2f;
            float m = MaxScroll();
            if (targetY > m) targetY = m;
            if (targetY < 0) targetY = 0;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int n = Items.Count;
            if (InputShield.Active && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)) { e.Handled = true; return; }   // v2.28.3: the tail of the key that just closed a menu
            if (FooterIndex >= 0)
            {
                switch (e.KeyCode)
                {
                    case Keys.Left: if (FooterIndex > 0) FooterIndex--; break;
                    case Keys.Right: if (FooterIndex < 2) FooterIndex++; break;
                    case Keys.Up:
                    case Keys.Escape: FooterIndex = -1; break;
                    case Keys.Enter:
                    case Keys.Space:
                        if (FooterActivated != null) FooterActivated(FooterIndex);
                        break;
                    default: return;
                }
                e.Handled = true;
                Sfx.Tick();
                StartAnim();
                Invalidate();
                return;
            }
            if (n == 0)
            {
                if (e.KeyCode == Keys.Down) { FooterIndex = 0; e.Handled = true; Invalidate(); }
                else if (e.KeyCode == Keys.Up && UpEdge != null) { e.Handled = true; UpEdge(); }
                return;
            }
            ComputeLayout();
            int f = FocusIndex;
            int visRows = Math.Max(1, (int)((Compact ? Height - 2 * FadeH - BandH : Height) / (float)rowH));
            int pageRows = visRows >= 4 ? visRows - 1 : visRows;    // a full screen; keep one row of context when many are visible
            switch (e.KeyCode)
            {
                case Keys.Left: f = f < 0 ? 0 : Math.Max(0, f - 1); break;
                case Keys.Right: f = f < 0 ? 0 : Math.Min(n - 1, f + 1); break;
                case Keys.Up:
                    if (f >= 0 && f - cols < 0) { e.Handled = true; if (UpEdge != null) UpEdge(); return; }
                    f = f < 0 ? 0 : f - cols;
                    break;
                case Keys.Down:
                    if (f < 0) f = 0;
                    else if (f + cols < n) f += cols;
                    else if (f / cols < (n - 1) / cols) f = n - 1;
                    else { FooterIndex = 0; Sfx.Tick(); e.Handled = true; StartAnim(); Invalidate(); return; }
                    break;
                case Keys.Home: f = 0; break;
                case Keys.End: f = n - 1; break;
                case Keys.PageUp:
                case Keys.PageDown:
                    if (f < 0) { f = 0; break; }
                    int curRow = f / cols, lastRow = (n - 1) / cols;
                    int newRow = e.KeyCode == Keys.PageUp ? Math.Max(0, curRow - pageRows) : Math.Min(lastRow, curRow + pageRows);
                    f = Math.Min(n - 1, newRow * cols + (f % cols));   // same column in the new row
                    break;
                case Keys.Enter:
                    if (f >= 0 && f < n && LaunchRequested != null) LaunchRequested(Items[f]);
                    e.Handled = true;
                    return;
                default:
                    return;
            }
            e.Handled = true;
            if (f != FocusIndex) Sfx.Tick();
            else EdgeBump(e.KeyCode);
            FocusIndex = f;
            ScrollIntoView(f);
            StartAnim();   // the animation tick paints the next frame (Invalidate + Update); a second, queued repaint per key press only doubled the work
        }

        public void PadKey(Keys k) { OnKeyDown(new KeyEventArgs(k)); }

        // One press from anywhere in a long list: jump to the Exit / Settings bar (and back).
        public void ToggleFooter()
        {
            FooterIndex = FooterIndex >= 0 ? -1 : 0;
            NavAway = false;
            Sfx.Tick();
            StartAnim();
            Invalidate();
        }

        public Game FocusedGame { get { return (FocusIndex >= 0 && FocusIndex < Items.Count) ? Items[FocusIndex] : null; } }

        // Selects a game of the current list and scrolls to it (nothing happens when it is not in the list).
        public void FocusGame(Game g)
        {
            int i = Items.IndexOf(g);
            if (i < 0) return;
            FocusIndex = i;
            ScrollIntoView(i);
            StartAnim();
        }

        // Tells the window when the selected tile changed (once per change), so the position count in the header can follow it.
        void NoteFocus()
        {
            if (FocusIndex == lastFocusShown) return;
            lastFocusShown = FocusIndex;
            if (FocusMoved != null) FocusMoved();
        }

        // A soft thud when a direction key hits the start / end of the list. At most once per 0.45 s, so a held key or D-pad does not machine-gun it.
        void EdgeBump(Keys k)
        {
            if (k != Keys.Left && k != Keys.Right && k != Keys.Home && k != Keys.End && k != Keys.PageUp && k != Keys.PageDown) return;
            int now = Environment.TickCount;
            if (unchecked(now - lastBump) < 450) return;
            lastBump = now;
            Sfx.Edge();
        }

        public Point FocusedScreenPoint()
        {
            ComputeLayout();
            int i = Math.Max(0, FocusIndex);
            float x = padX + (i % cols) * (tileW + gap) + tileW * 0.6f;
            float y = topOffset + (i / cols) * rowH - scrollY + tileH * 0.5f;
            return PointToScreen(new Point((int)x, (int)y));
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (!char.IsControl(e.KeyChar) && TypedChar != null)
            {
                TypedChar(e.KeyChar);
                e.Handled = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging)
            {
                int maxS = MaxScroll();
                float trackH = Height - 16 * Sc;
                float ratio = (e.Y - 8 * Sc) / Math.Max(1f, trackH);
                ratio = Math.Max(0f, Math.Min(1f, ratio));
                scrollY = targetY = ratio * maxS;
                scrollV = 0f;
                EnsureImages();
                Invalidate();
                return;
            }
            if (!mouseSeen) { mouseSeen = true; lastMouse = e.Location; return; }
            if (e.Location == lastMouse) return;
            lastMouse = e.Location;
            int fh = FooterHit(e.Location);
            if (fh != footHover) { footHover = fh; Cursor = fh >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
            if (fh >= 0) return;
            UpdateHover(e.Location);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hoverIndex != -1) { hoverIndex = -1; StartAnim(); }
            if (footHover != -1) { footHover = -1; Invalidate(); }
            Cursor = Cursors.Default;
        }

        // v2.28.3: true where something drawn ON the grid sits over the tiles: the footer buttons (and the gaps between them), the hint bar and the
        // message / download pill. A click there belongs to that thing, never to the tile behind it.
        bool OverChrome(Point p)
        {
            float sc = Sc;
            RectangleF foot = RectangleF.Union(FooterRect(0, sc), FooterRect(2, sc));
            foot.Inflate(8 * sc, 8 * sc);
            if (foot.Contains(p.X, p.Y)) return true;
            if (!hintRect.IsEmpty)
            {
                Rectangle h = hintRect;
                h.Inflate((int)(6 * sc), (int)(6 * sc));
                if (h.Contains(p)) return true;
            }
            if (!statusRect.IsEmpty)
            {
                Rectangle s = statusRect;
                s.Inflate((int)(6 * sc), (int)(6 * sc));
                if (s.Contains(p)) return true;
            }
            return false;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            pressOk = false;
            pressIdx = -1;
            bannerPress = false;
            footDown = -1;
            if (InputShield.Active) return;   // the tail of the click that just closed a menu / card, or a double click on it
            int fh = FooterHit(e.Location);
            if (fh >= 0)
            {
                // the footer buttons act on RELEASE (OnMouseUp), on the button that was pressed: nothing opens while the mouse button is still down
                if (e.Button == MouseButtons.Left) { footDown = fh; FooterIndex = fh; Invalidate(); }
                return;
            }
            if (OverChrome(e.Location)) return;   // hint bar, pill or the gap between footer buttons: not a tile
            FooterIndex = -1;
            NavAway = false;
            if (e.Button == MouseButtons.Left && e.X >= Width - 18 * Sc && MaxScroll() > 0)
            {
                dragging = true;
                OnMouseMove(e);
                return;
            }
            if (e.Button == MouseButtons.Left && BannerClickable && bannerRect.Contains(e.Location)) bannerPress = true;
            int idx = HitTest(e.Location);
            if (idx >= 0) { FocusIndex = idx; pressIdx = idx; pressOk = true; Invalidate(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (dragging) { dragging = false; Invalidate(); }
            int fd = footDown;
            footDown = -1;
            pressOk = false;
            bannerPress = false;
            if (fd >= 0 && e.Button == MouseButtons.Left && !InputShield.Active && FooterHit(e.Location) == fd)
            {
                FooterIndex = fd;
                Invalidate();
                if (FooterActivated != null) FooterActivated(fd);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            bool ok = pressOk;
            bool bp = bannerPress;
            pressOk = false;
            bannerPress = false;
            if (InputShield.Active) return;
            if (e.Button == MouseButtons.Left && bp && BannerClickable && bannerRect.Contains(e.Location))
            {
                if (BannerClicked != null) BannerClicked();
                return;
            }
            if (!ok) return;                                  // the press was not ours (it began on a button, a card, a scroll bar ...)
            int idx = HitTest(e.Location);
            if (idx < 0 || idx != pressIdx) return;           // pressed on one tile, released on another or on nothing
            if (OverChrome(e.Location)) return;
            if (e.Button == MouseButtons.Left)
            {
                if (LaunchRequested != null) LaunchRequested(Items[idx]);
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (ContextRequested != null) ContextRequested(Items[idx]);
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if ((ModifierKeys & Keys.Control) == Keys.Control) return;   // Ctrl + wheel used to zoom: ignored on purpose, so it cannot zoom by accident
            float max = MaxScroll();
            targetY = Math.Max(0f, Math.Min(max, targetY - (e.Delta / 120f) * 120f * Sc));
            StartAnim();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StopAnim();
                InvalidateFocusCache();
                if (surface != null) { surface.Dispose(); surface = null; }
                if (blankTile != null) { blankTile.Dispose(); blankTile = null; }
                if (blankBase != null) { blankBase.Dispose(); blankBase = null; }
                footIcon.Dispose();
                starFont.Dispose();
                if (toastTimer != null) toastTimer.Dispose();
                titleFont.Dispose();
                smallFont.Dispose();
                bannerFont.Dispose();
                emptyFont.Dispose();
                hintBold.Dispose();
                foreach (Game g in Items)
                {
                    g.DropBmp();
                }
            }
            base.Dispose(disposing);
        }
    }

    // ------------------------------------------------------------------ dialogs

    class DarkColors : ProfessionalColorTable
    {
        static readonly Color Border = Color.FromArgb(60, 70, 86);
        static readonly Color Hot = Color.FromArgb(50, 61, 78);

        public override Color ToolStripDropDownBackground { get { return Theme.Surface2; } }
        public override Color MenuBorder { get { return Border; } }
        public override Color MenuItemBorder { get { return Hot; } }
        public override Color MenuItemSelected { get { return Hot; } }
        public override Color MenuItemSelectedGradientBegin { get { return Hot; } }
        public override Color MenuItemSelectedGradientEnd { get { return Hot; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Surface2; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Surface2; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Surface2; } }
        public override Color SeparatorDark { get { return Border; } }
        public override Color SeparatorLight { get { return Border; } }
    }

    class MenuEntry
    {
        public string Glyph;
        public string Text;
        public string Hint;   // small grey text at the right end of the row (optional)
        public bool Dim;      // draw the text greyed (optional); the row can still be chosen
        public MethodInvoker Action;
        public string Badge;      // v2.39.0: 1-2 letters in a small rounded tile, drawn instead of the glyph (optional)
        public Color BadgeColor;  // tint of that tile
    }

    // The game options menu: one self-drawn popup window (no ToolStrip layout involved), centred on the screen.
    // Mouse, arrow keys and the controller all work. Dark rounded panel, game name on top, icon column, soft highlight.
    class GameMenuForm : RevealForm, IPadDialog
    {
        readonly string title;
        readonly bool favorite;
        readonly List<MenuEntry> entries;                         // a null entry draws a divider line
        readonly float k;
        readonly Font itemFont, titleFont, iconFont, hintFont;
        readonly DateTime opened = DateTime.UtcNow;
        readonly List<RectangleF> rects = new List<RectangleF>(); // one per entry (a divider gets a thin rectangle)
        float padV, headerH, rowH, divH;
        int sel;
        bool closing;
        public MethodInvoker Chosen;

        public GameMenuForm(string title, bool favorite, List<MenuEntry> entries, float k, Rectangle screen)
        {
            this.title = title;
            this.favorite = favorite;
            this.entries = entries;
            this.k = k;
            itemFont = new Font("Segoe UI", Math.Min(14f, 11.5f * Theme.TextScale));
            titleFont = new Font("Segoe UI Semibold", Math.Min(15.5f, 12f * Theme.TextScale));
            iconFont = new Font(Theme.IconFont, 12f * Math.Min(1.25f, Math.Max(1f, Theme.TextScale)));
            hintFont = new Font("Segoe UI", Math.Min(12f, 9.5f * Theme.TextScale));

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;

            // ---- layout (everything derived from k, the owner window's DPI scale, and the text size)
            padV = 8 * k;
            headerH = 58 * k;
            divH = 13 * k;
            float lineH = Math.Min(14f, 11.5f * Theme.TextScale) * 1.8f * k;
            rowH = Math.Max(44 * k, lineH + 22 * k);
            int items = 0, divs = 0;
            foreach (MenuEntry en in entries) { if (en == null) divs++; else items++; }
            float fixedH = padV * 2 + headerH + 8 * k + divs * divH;
            float maxH = screen.Height * 0.92f;
            if (fixedH + items * rowH > maxH) rowH = Math.Max(34 * k, (maxH - fixedH) / Math.Max(1, items));   // very small screens: tighten the rows

            float textW = 0;
            foreach (MenuEntry en in entries)
                if (en != null)
                {
                    float tw = TextRenderer.MeasureText(en.Text, itemFont).Width;
                    if (!string.IsNullOrEmpty(en.Hint)) tw += TextRenderer.MeasureText(en.Hint, hintFont).Width + 24 * k;
                    textW = Math.Max(textW, tw);
                }
            float w = Math.Max(400 * k, textW * 1.08f + 56 * k + 36 * k);
            w = Math.Min(w, screen.Width * 0.9f);

            float y = padV + headerH + 8 * k;
            foreach (MenuEntry en in entries)
            {
                if (en == null) { rects.Add(new RectangleF(0, y, w, divH)); y += divH; }
                else { rects.Add(new RectangleF(6 * k, y, w - 12 * k, rowH)); y += rowH; }
            }
            y += padV;
            ClientSize = new Size((int)Math.Ceiling(w), (int)Math.Ceiling(y));
            Location = new Point(screen.X + (screen.Width - Width) / 2, screen.Y + (screen.Height - Height) / 2);
            sel = NextItem(-1, 1);
            if (sel < 0) sel = 0;
        }

        int NextItem(int from, int dir)
        {
            int n = entries.Count;
            for (int i = 1; i <= n; i++)
            {
                int idx = ((from + dir * i) % n + n) % n;
                if (entries[idx] != null) return idx;
            }
            return -1;
        }

        void MoveSel(int dir)
        {
            int n = NextItem(sel, dir);
            if (n < 0 || n == sel) return;
            sel = n;
            Sfx.Tick();
            Invalidate();
        }

        void Choose()
        {
            if (closing || sel < 0 || sel >= entries.Count || entries[sel] == null) return;
            closing = true;
            Chosen = entries[sel].Action;
            Sfx.Select();
            DialogResult = DialogResult.OK;
        }

        void Cancel()
        {
            if (closing) return;
            closing = true;
            Sfx.Back();
            DialogResult = DialogResult.Cancel;
        }

        public void PadPress(PadBtn b)
        {
            switch (b)
            {
                case PadBtn.Up: MoveSel(-1); break;
                case PadBtn.Down: MoveSel(1); break;
                case PadBtn.A: if ((DateTime.UtcNow - opened).TotalMilliseconds > 450) Choose(); break;   // ignore the A that opened it
                case PadBtn.B:
                case PadBtn.Start: Cancel(); break;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape: Cancel(); return true;
                case Keys.Up: MoveSel(-1); return true;
                case Keys.Down: MoveSel(1); return true;
                case Keys.Home: sel = -1; MoveSel(1); return true;
                case Keys.End: sel = 0; MoveSel(-1); return true;
                case Keys.Enter:
                case Keys.Space: Choose(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        int Hit(Point p)
        {
            for (int i = 0; i < rects.Count; i++)
                if (entries[i] != null && rects[i].Contains(p.X, p.Y)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = Hit(e.Location);
            if (h >= 0 && h != sel) { sel = h; Invalidate(); }   // hover is silent; only keys / pad tick
            Cursor = h >= 0 ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int h = Hit(e.Location);
            if (h >= 0) { sel = h; Choose(); }
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (!closing && Visible) Cancel();   // clicking anywhere else closes it, like a normal menu
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (GraphicsPath rp = Theme.Round(new RectangleF(0, 0, Width, Height), 14 * k))
                Region = new Region(rp);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (GraphicsPath bp = Theme.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 14 * k))
            using (Pen bpen = new Pen(Theme.Wash(60), 1f)) g.DrawPath(bpen, bp);

            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush ab = new SolidBrush(Theme.Accent))
            using (Pen line = new Pen(Theme.Wash(34), 1f))
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;

                // header: status dot + game name (+ a star when it is a favourite)
                float dot = 10 * k;
                g.FillEllipse(ab, 20 * k, padV + (headerH - dot) / 2f, dot, dot);
                float rightPad = favorite ? 58 * k : 22 * k;
                g.DrawString(title, titleFont, tb, new RectangleF(20 * k + dot + 14 * k, padV, Width - (20 * k + dot + 14 * k) - rightPad, headerH), sf);
                if (favorite)
                    using (StringFormat cf = new StringFormat())
                    {
                        cf.Alignment = StringAlignment.Center;
                        cf.LineAlignment = StringAlignment.Center;
                        g.DrawString("\uE735", iconFont, ab, new RectangleF(Width - 52 * k, padV, 34 * k, headerH), cf);
                    }
                g.DrawLine(line, 14 * k, padV + headerH, Width - 14 * k, padV + headerH);

                for (int i = 0; i < entries.Count; i++)
                {
                    RectangleF r = rects[i];
                    if (entries[i] == null)
                    {
                        g.DrawLine(line, 14 * k, r.Y + r.Height / 2f, Width - 14 * k, r.Y + r.Height / 2f);
                        continue;
                    }
                    bool on = i == sel;
                    if (on)
                    {
                        RectangleF hr = new RectangleF(r.X, r.Y + 1 * k, r.Width, r.Height - 2 * k);
                        using (GraphicsPath hp = Theme.Round(hr, 10 * k))
                        using (SolidBrush hb = new SolidBrush(Theme.Wash(36))) g.FillPath(hb, hp);
                        RectangleF bar = new RectangleF(hr.X + 3 * k, r.Y + r.Height / 2f - 9 * k, 3.5f * k, 18 * k);
                        using (GraphicsPath bgp = Theme.Round(bar, 2 * k)) g.FillPath(ab, bgp);
                    }
                    // icon column: the glyph is centred in a box of the same height as the row, so it lines up with the text
                    using (StringFormat cf = new StringFormat())
                    {
                        cf.Alignment = StringAlignment.Center;
                        cf.LineAlignment = StringAlignment.Center;
                        if (!string.IsNullOrEmpty(entries[i].Badge))
                        {
                            // v2.39.0: one uniform tile per launcher (same size, soft tint, letter in the tint), greyed back when not detected
                            bool faded = entries[i].Dim && !on;
                            float ts = 26 * k;
                            RectangleF tile = new RectangleF(r.X + 10 * k + (32 * k - ts) / 2f, r.Y + (r.Height - ts) / 2f, ts, ts);
                            Color bc = entries[i].BadgeColor;
                            using (GraphicsPath tp = Theme.Round(tile, 7 * k))
                            using (SolidBrush tf = new SolidBrush(Color.FromArgb(faded ? 28 : 56, bc)))
                                g.FillPath(tf, tp);
                            using (Font bf = new Font(itemFont.FontFamily, itemFont.Size * (entries[i].Badge.Length > 1 ? 0.62f : 0.74f), FontStyle.Bold))
                            using (SolidBrush bb = new SolidBrush(Color.FromArgb(faded ? 120 : 255, bc)))
                                g.DrawString(entries[i].Badge, bf, bb, tile, cf);
                        }
                        else
                            using (SolidBrush ib = new SolidBrush(on ? Theme.Accent : Theme.Muted))
                                g.DrawString(entries[i].Glyph, iconFont, ib, new RectangleF(r.X + 10 * k, r.Y, 32 * k, r.Height), cf);
                    }
                    RectangleF textBox = new RectangleF(r.X + 52 * k, r.Y, r.Width - 52 * k - 14 * k, r.Height);
                    g.DrawString(entries[i].Text, itemFont, (entries[i].Dim && !on) ? mb : tb, textBox, sf);
                    if (!string.IsNullOrEmpty(entries[i].Hint))
                        using (StringFormat hintSf = new StringFormat())
                        using (SolidBrush hintBr = new SolidBrush(Theme.Dim))
                        {
                            hintSf.Alignment = StringAlignment.Far;
                            hintSf.LineAlignment = StringAlignment.Center;
                            hintSf.FormatFlags = StringFormatFlags.NoWrap;
                            g.DrawString(entries[i].Hint, hintFont, hintBr, textBox, hintSf);
                        }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { itemFont.Dispose(); titleFont.Dispose(); iconFont.Dispose(); hintFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // Multi-select list of the installed games of one launcher (+ > From Steam / Epic / GOG ...). Click / Space / A ticks a game, X ticks all
    // (the ones shown) or none, Enter / Start adds the ticked games, Esc / B cancels. Games that already have a shortcut are greyed out.
    // Long lists (more than 10 games) also get a search line (type, or Y for the on-screen keyboard), a "Hide added" switch (Tab, D-pad Left
    // or click; on by default when the list needs scrolling) and a jump by first letter (LT / RT). Ticks are kept while the list is
    // filtered: Add adds every ticked game, shown or not. Short lists look and behave exactly as before.
    class SteamPickForm : RevealForm, IPadDialog
    {
        readonly List<SteamGame> games;
        List<SteamGame> view;                  // what is listed now: games minus the filtered-out (and, optionally, the already-added) ones
        readonly string[] normNames, normSources;
        readonly float k;
        readonly Font itemFont, titleFont, iconFont, smallFont, keyFont, railFont;
        readonly List<char> letters = new List<char>();   // v2.39.0: first letters present in the listed games (the A-Z rail)
        readonly DateTime opened = DateTime.UtcNow;
        DateTime oskClosed = DateTime.MinValue;
        float padV, headerH, toolsH, rowH, footH, listTop;
        int visibleRows, sel, top, addedCount;
        bool closing;
        readonly bool tools;                   // search line + Hide added (long lists only)
        bool hideAdded;
        string filter = "";
        RectangleF okRect, cancelRect, searchRect, chipRect, clearRect;
        public List<SteamGame> Picked = new List<SteamGame>();

        readonly string title, noun;

        public SteamPickForm(List<SteamGame> games, float k, Rectangle screen, string title, string noun)
        {
            this.title = title;
            this.noun = noun;
            this.games = games;
            this.k = k;
            itemFont = new Font("Segoe UI", Math.Min(14f, 11.5f * Theme.TextScale));
            titleFont = new Font("Segoe UI Semibold", Math.Min(15.5f, 12f * Theme.TextScale));
            smallFont = new Font("Segoe UI", Math.Min(12f, 9.5f * Theme.TextScale));
            iconFont = new Font(Theme.IconFont, 12f * Math.Min(1.25f, Math.Max(1f, Theme.TextScale)));
            keyFont = new Font("Segoe UI Semibold", 8f);
            railFont = new Font("Segoe UI Semibold", 7.5f * Math.Min(1.25f, Math.Max(1f, Theme.TextScale)));

            normNames = new string[games.Count];
            normSources = new string[games.Count];
            for (int i = 0; i < games.Count; i++)
            {
                normNames[i] = Norm(games[i].Name);
                normSources[i] = Norm(games[i].Source);
                if (games[i].Added) addedCount++;
            }
            tools = games.Count > 10;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;

            padV = 8 * k;
            headerH = 66 * k;
            toolsH = tools ? 44 * k : 0;
            footH = tools ? 120 * k : 96 * k;
            float lineH = Math.Min(14f, 11.5f * Theme.TextScale) * 1.8f * k;
            rowH = Math.Max(40 * k, lineH + 16 * k);
            float maxList = screen.Height * 0.9f - padV * 2 - headerH - toolsH - footH;
            visibleRows = Math.Max(3, Math.Min(games.Count, (int)(maxList / rowH)));
            float w = Math.Min(Math.Max(520 * k, screen.Width * 0.34f), screen.Width * 0.9f);
            listTop = padV + headerH + toolsH;
            float h = listTop + visibleRows * rowH + footH + padV;
            ClientSize = new Size((int)Math.Ceiling(w), (int)Math.Ceiling(h));
            Location = new Point(screen.X + (screen.Width - Width) / 2, screen.Y + (screen.Height - Height) / 2);

            float by = listTop + visibleRows * rowH + (footH - 52 * k);
            cancelRect = new RectangleF(w - 16 * k - 130 * k, by, 130 * k, 40 * k);
            okRect = new RectangleF(cancelRect.X - 10 * k - 190 * k, by, 190 * k, 40 * k);

            if (tools)
            {
                float ty = padV + headerH + 2 * k, th = 34 * k, chipW = 150 * k;
                chipRect = addedCount > 0 ? new RectangleF(w - 16 * k - chipW, ty, chipW, th) : RectangleF.Empty;
                float sr = addedCount > 0 ? chipRect.X - 8 * k : w - 16 * k;
                searchRect = new RectangleF(16 * k, ty, sr - 16 * k, th);
                clearRect = new RectangleF(searchRect.Right - 34 * k, ty, 32 * k, th);
                // a long list that needs scrolling starts without the games that are already there (switch it back with Tab / Left / the chip)
                hideAdded = addedCount > 0 && addedCount < games.Count && games.Count > visibleRows;
            }
            Refilter(false);   // builds the list and starts on the first game that can still be added
        }

        // Letters and digits only, lower case: "Counter-Strike 2" matches "counter strike", "counterstrike" and "strike2".
        static string Norm(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            StringBuilder sb = new StringBuilder(s.Length);
            foreach (char c in s) if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        // First letter of a name for the LT / RT jump; digits (and names with no letter) share one group.
        static char Initial(string s)
        {
            if (s != null)
                foreach (char c in s)
                {
                    if (char.IsLetter(c)) return char.ToUpperInvariant(c);
                    if (char.IsDigit(c)) return '#';
                }
            return '#';
        }

        // Rebuilds the listed games from the search text and the Hide added switch. keepSel: stay on the same game if it is still listed.
        void Refilter(bool keepSel)
        {
            SteamGame keep = (keepSel && view != null && sel >= 0 && sel < view.Count) ? view[sel] : null;
            string f = Norm(filter);
            List<SteamGame> nv = new List<SteamGame>();
            for (int i = 0; i < games.Count; i++)
            {
                SteamGame sg = games[i];
                if (hideAdded && sg.Added) continue;
                if (f.Length > 0 && normNames[i].IndexOf(f, StringComparison.Ordinal) < 0 && normSources[i].IndexOf(f, StringComparison.Ordinal) < 0) continue;
                nv.Add(sg);
            }
            view = nv;
            sel = 0;
            int ix = keep != null ? view.IndexOf(keep) : -1;
            if (ix >= 0) sel = ix;
            else
                for (int i = 0; i < view.Count; i++)
                    if (!view[i].Added) { sel = i; break; }
            top = 0;
            EnsureVisible();
            letters.Clear();
            foreach (SteamGame lg in view)
            {
                char lc = Initial(lg.Name);
                if (!letters.Contains(lc)) letters.Add(lc);
            }
        }

        // v2.39.0: a column of first letters on the right of a long list: click or drag to jump, the current letter is lit.
        bool RailOn()
        {
            return tools && view.Count > visibleRows && letters.Count >= 4 && (visibleRows * rowH) / letters.Count >= 12 * k;
        }

        RectangleF RailRect() { return new RectangleF(ClientSize.Width - 38 * k, listTop, 24 * k, visibleRows * rowH); }

        void RailJump(Point p)
        {
            if (letters.Count == 0) return;
            RectangleF rr = RailRect();
            int j = (int)((p.Y - rr.Y) / (rr.Height / letters.Count));
            j = Math.Max(0, Math.Min(letters.Count - 1, j));
            char c = letters[j];
            for (int i = 0; i < view.Count; i++)
                if (Initial(view[i].Name) == c)
                {
                    if (sel == i) return;
                    sel = i;
                    top = Math.Max(0, Math.Min(i, Math.Max(0, view.Count - visibleRows)));
                    Sfx.Tick();
                    Invalidate();
                    return;
                }
        }

        void FootHint(Graphics g, string full, string shortS, Color c, float cy, int W)
        {
            string t = Glyphs.MeasureHint(g, full, smallFont, keyFont, k, Glyphs.Style) <= W - 40 * k ? full : shortS;
            Glyphs.DrawHint(g, t, smallFont, keyFont, c, 20 * k, cy, k, Glyphs.Style);
        }

        void SetFilter(string s)
        {
            if (s == null) s = "";
            if (s == filter) return;
            filter = s;
            Refilter(false);
            Sfx.Tick();
            Invalidate();
        }

        void ToggleHide()
        {
            if (!tools || addedCount == 0) return;
            hideAdded = !hideAdded;
            Refilter(true);
            Sfx.Tick();
            Invalidate();
        }

        // The on-screen keyboard, for a controller or touch (the keyboard just types).
        void OpenSearch()
        {
            if (!tools || closing) return;
            string t = OskForm.Ask(this, "Search", "Type part of a game name", filter, false);
            oskClosed = DateTime.UtcNow;
            if (t != null) SetFilter(t.Trim());
            Invalidate();
        }

        // LT / RT: first game of the previous / next letter.
        void JumpLetter(int dir)
        {
            if (!tools || view.Count == 0) return;
            char cur = Initial(view[sel].Name);
            int n = sel;
            if (dir > 0)
            {
                while (n < view.Count && Initial(view[n].Name) == cur) n++;
                if (n >= view.Count) return;
            }
            else
            {
                int s0 = sel;
                while (s0 > 0 && Initial(view[s0 - 1].Name) == cur) s0--;
                if (s0 < sel) n = s0;                                   // back to the start of this letter
                else if (s0 > 0)                                        // already there: the start of the letter before
                {
                    char pc = Initial(view[s0 - 1].Name);
                    n = s0 - 1;
                    while (n > 0 && Initial(view[n - 1].Name) == pc) n--;
                }
                else return;
            }
            sel = n;
            EnsureVisible();
            Sfx.Tick();
            Invalidate();
        }

        int Ticked()
        {
            int n = 0;
            foreach (SteamGame sg in games) if (sg.Checked && !sg.Added) n++;
            return n;
        }

        void EnsureVisible()
        {
            if (sel < top) top = sel;
            if (sel >= top + visibleRows) top = sel - visibleRows + 1;
            top = Math.Max(0, Math.Min(top, Math.Max(0, view.Count - visibleRows)));
        }

        void Step(int delta)
        {
            if (view.Count == 0) return;
            int n = Math.Max(0, Math.Min(view.Count - 1, sel + delta));
            if (n == sel) return;
            sel = n;
            EnsureVisible();
            Sfx.Tick();
            Invalidate();
        }

        void Toggle(int i)
        {
            if (i < 0 || i >= view.Count || view[i].Added) return;
            view[i].Checked = !view[i].Checked;
            Sfx.Tick();
            Invalidate();
        }

        // Ticks every listed game that can be added, or clears them all when everything listed is already ticked.
        // While the list is filtered only the listed games change; ticks on games that are not listed stay as they are.
        void ToggleAll()
        {
            bool anyOff = false;
            foreach (SteamGame sg in view) if (!sg.Added && !sg.Checked) anyOff = true;
            foreach (SteamGame sg in view) if (!sg.Added) sg.Checked = anyOff;
            Sfx.Tick();
            Invalidate();
        }

        void Accept()
        {
            if (closing) return;
            List<SteamGame> list = new List<SteamGame>();
            foreach (SteamGame sg in games) if (sg.Checked && !sg.Added) list.Add(sg);
            if (list.Count == 0) { Sfx.Back(); return; }   // nothing ticked yet
            closing = true;
            Picked = list;
            Sfx.Select();
            DialogResult = DialogResult.OK;
        }

        void Cancel()
        {
            if (closing) return;
            closing = true;
            Sfx.Back();
            DialogResult = DialogResult.Cancel;
        }

        // Esc / B: first clear the search, then close.
        void BackOut()
        {
            if (tools && filter.Length > 0) { SetFilter(""); return; }
            Cancel();
        }

        public void PadPress(PadBtn b)
        {
            bool settled = (DateTime.UtcNow - opened).TotalMilliseconds > 450 && (DateTime.UtcNow - oskClosed).TotalMilliseconds > 450;   // ignore the press that opened this window (or closed the keyboard)
            switch (b)
            {
                case PadBtn.Up: Step(-1); break;
                case PadBtn.Down: Step(1); break;
                case PadBtn.LB: Step(-visibleRows); break;
                case PadBtn.RB: Step(visibleRows); break;
                case PadBtn.Left: ToggleHide(); break;
                case PadBtn.LT: JumpLetter(-1); break;
                case PadBtn.RT: JumpLetter(1); break;
                case PadBtn.Y: if (settled) OpenSearch(); break;
                case PadBtn.A: if (settled) Toggle(sel); break;
                case PadBtn.X: ToggleAll(); break;
                case PadBtn.Start: if (settled) Accept(); break;
                case PadBtn.B: BackOut(); break;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape: BackOut(); return true;
                case Keys.Up: Step(-1); return true;
                case Keys.Down: Step(1); return true;
                case Keys.PageUp: Step(-visibleRows); return true;
                case Keys.PageDown: Step(visibleRows); return true;
                case Keys.Home: Step(-view.Count); return true;
                case Keys.End: Step(view.Count); return true;
                case Keys.Space: Toggle(sel); return true;
                case Keys.Enter: Accept(); return true;
                case Keys.Control | Keys.A: ToggleAll(); return true;
            }
            if (tools)
            {
                switch (keyData)
                {
                    case Keys.Back: if (filter.Length > 0) SetFilter(filter.Substring(0, filter.Length - 1)); return true;
                    case Keys.Control | Keys.Back: SetFilter(""); return true;
                    case Keys.Tab: ToggleHide(); return true;
                    case Keys.Control | Keys.F: if (OskForm.PreferOsk) OpenSearch(); return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Typing on a keyboard searches (long lists only). Space still ticks; the search ignores spaces and punctuation.
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (!tools || e.Handled || char.IsControl(e.KeyChar) || char.IsWhiteSpace(e.KeyChar) || filter.Length >= 40) return;
            SetFilter(filter + e.KeyChar);
            e.Handled = true;
        }

        int RowAt(Point p)
        {
            if (p.Y < listTop || p.Y >= listTop + visibleRows * rowH) return -1;
            if (RailOn() && p.X >= ClientSize.Width - 38 * k) return -1;
            int i = top + (int)((p.Y - listTop) / rowH);
            return (i >= 0 && i < view.Count) ? i : -1;
        }

        bool OnTool(Point p)
        {
            if (!tools) return false;
            return searchRect.Contains(p.X, p.Y) || (addedCount > 0 && chipRect.Contains(p.X, p.Y));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = RowAt(e.Location);
            if (h >= 0 && h != sel) { sel = h; Invalidate(); }
            bool onRail = RailOn() && RailRect().Contains(e.X, e.Y);
            if (onRail && e.Button == MouseButtons.Left) RailJump(e.Location);
            bool onBtn = onRail || okRect.Contains(e.X, e.Y) || cancelRect.Contains(e.X, e.Y) || (tools && addedCount > 0 && chipRect.Contains(e.X, e.Y))
                || (tools && filter.Length > 0 && clearRect.Contains(e.X, e.Y));
            Cursor = (h >= 0 || onBtn) ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int h = RowAt(e.Location);
            if (h >= 0) { sel = h; Toggle(h); return; }
            if (RailOn() && RailRect().Contains(e.X, e.Y)) { RailJump(e.Location); return; }
            if (tools)
            {
                if (filter.Length > 0 && clearRect.Contains(e.X, e.Y)) { SetFilter(""); return; }
                if (addedCount > 0 && chipRect.Contains(e.X, e.Y)) { ToggleHide(); return; }
                if (searchRect.Contains(e.X, e.Y)) { if (OskForm.PreferOsk) OpenSearch(); return; }
            }
            if (okRect.Contains(e.X, e.Y)) Accept();
            else if (cancelRect.Contains(e.X, e.Y)) Cancel();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int nt = Math.Max(0, Math.Min(top + (e.Delta > 0 ? -3 : 3), Math.Max(0, view.Count - visibleRows)));
            if (nt == top) return;
            top = nt;
            if (sel < top) sel = top;
            if (sel >= top + visibleRows) sel = top + visibleRows - 1;
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (GraphicsPath rp = Theme.Round(new RectangleF(0, 0, Width, Height), 14 * k))
                Region = new Region(rp);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = ClientSize.Width, H = ClientSize.Height;

            using (GraphicsPath bp = Theme.Round(new RectangleF(0.5f, 0.5f, W - 1.5f, H - 1.5f), 14 * k))
            using (Pen bpen = new Pen(Theme.Wash(60), 1f)) g.DrawPath(bpen, bp);

            using (StringFormat sf = new StringFormat())
            using (StringFormat cf = new StringFormat())
            using (StringFormat rf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush db = new SolidBrush(Theme.Dim))
            using (SolidBrush ab = new SolidBrush(Theme.Accent))
            using (Pen line = new Pen(Theme.Wash(34), 1f))
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                cf.Alignment = StringAlignment.Center;
                cf.LineAlignment = StringAlignment.Center;
                rf.Alignment = StringAlignment.Far;
                rf.LineAlignment = StringAlignment.Center;
                rf.FormatFlags = StringFormatFlags.NoWrap;

                int ticked = Ticked();
                string total = games.Count.ToString(CultureInfo.InvariantCulture);
                string shown = view.Count == games.Count ? total : view.Count.ToString(CultureInfo.InvariantCulture) + " of " + total;
                g.DrawString(title, titleFont, tb, new RectangleF(20 * k, padV + 6 * k, W - 40 * k, 30 * k), sf);
                g.DrawString(shown + " " + noun + "  \u00B7  " + ticked.ToString(CultureInfo.InvariantCulture) + " selected",
                    smallFont, mb, new RectangleF(20 * k, padV + 36 * k, W - 40 * k, 22 * k), sf);

                if (tools)
                {
                    using (GraphicsPath sp = Theme.Round(searchRect, 9 * k))
                    using (SolidBrush sfill = new SolidBrush(Theme.Surface2)) g.FillPath(sfill, sp);
                    g.DrawString("\uE721", iconFont, mb, new RectangleF(searchRect.X + 6 * k, searchRect.Y, 28 * k, searchRect.Height), cf);
                    float tr = searchRect.Width - 40 * k - (filter.Length > 0 ? 34 * k : 8 * k);
                    RectangleF textRect = new RectangleF(searchRect.X + 38 * k, searchRect.Y, Math.Max(10 * k, tr), searchRect.Height);
                    if (filter.Length > 0)
                    {
                        g.DrawString(filter, itemFont, tb, textRect, sf);
                        g.DrawString("\uE711", iconFont, mb, clearRect, cf);
                    }
                    else g.DrawString("Type to search", itemFont, db, textRect, sf);

                    if (addedCount > 0)
                    {
                        using (GraphicsPath cpth = Theme.Round(chipRect, 9 * k))
                        using (SolidBrush chfill = new SolidBrush(hideAdded ? Color.FromArgb(48, Theme.Accent) : Theme.Surface2)) g.FillPath(chfill, cpth);
                        g.DrawString(hideAdded ? "\uE73A" : "\uE739", iconFont, hideAdded ? ab : mb, new RectangleF(chipRect.X + 6 * k, chipRect.Y, 28 * k, chipRect.Height), cf);
                        g.DrawString("Hide added  " + addedCount.ToString(CultureInfo.InvariantCulture), smallFont, hideAdded ? tb : mb,
                            new RectangleF(chipRect.X + 36 * k, chipRect.Y, chipRect.Width - 40 * k, chipRect.Height), sf);
                    }
                }
                g.DrawLine(line, 14 * k, listTop - 2 * k, W - 14 * k, listTop - 2 * k);

                bool bar = view.Count > visibleRows;
                bool rail = RailOn();
                float railW = rail ? 26 * k : 0;
                for (int n = 0; n < visibleRows; n++)
                {
                    int i = top + n;
                    if (i >= view.Count) break;
                    SteamGame sg = view[i];
                    RectangleF r = new RectangleF(6 * k, listTop + n * rowH, W - 12 * k - (bar ? 8 * k : 0) - railW, rowH);
                    if (i == sel)
                    {
                        RectangleF hr = new RectangleF(r.X, r.Y + 1 * k, r.Width, r.Height - 2 * k);
                        using (GraphicsPath hp = Theme.Round(hr, 10 * k))
                        using (SolidBrush hb = new SolidBrush(Theme.Wash(36))) g.FillPath(hb, hp);
                        RectangleF accentBar = new RectangleF(hr.X + 3 * k, r.Y + r.Height / 2f - 9 * k, 3.5f * k, 18 * k);
                        using (GraphicsPath bgp = Theme.Round(accentBar, 2 * k)) g.FillPath(ab, bgp);
                    }
                    string glyph = sg.Added ? "\uE73E" : (sg.Checked ? "\uE73A" : "\uE739");
                    SolidBrush ib = sg.Added ? db : (sg.Checked ? ab : mb);
                    g.DrawString(glyph, iconFont, ib, new RectangleF(r.X + 10 * k, r.Y, 32 * k, r.Height), cf);
                    string tag = sg.Added ? "Added" : (sg.Source ?? "");
                    float rightPad = tag.Length > 0 ? 96 * k : 14 * k;
                    g.DrawString(sg.Name, itemFont, sg.Added ? mb : tb, new RectangleF(r.X + 52 * k, r.Y, r.Width - 52 * k - rightPad, r.Height), sf);
                    if (tag.Length > 0) g.DrawString(tag, smallFont, db, new RectangleF(r.Right - 90 * k, r.Y, 78 * k, r.Height), rf);
                }

                if (view.Count == 0)
                {
                    string none = filter.Length > 0 ? "No games match \u201C" + filter + "\u201D" : "Everything here is already added";
                    g.DrawString(none, itemFont, mb, new RectangleF(20 * k, listTop, W - 40 * k, visibleRows * rowH), cf);
                }

                if (bar)
                {
                    float trackH = visibleRows * rowH;
                    float thumbH = Math.Max(24 * k, trackH * visibleRows / view.Count);
                    float span = Math.Max(1, view.Count - visibleRows);
                    float ty = listTop + (trackH - thumbH) * top / span;
                    using (GraphicsPath tp = Theme.Round(new RectangleF(W - 12 * k, ty, 4 * k, thumbH), 2 * k)) g.FillPath(db, tp);
                }

                if (rail)
                {
                    RectangleF rr = RailRect();
                    float step = rr.Height / letters.Count;
                    char curL = (sel >= 0 && sel < view.Count) ? Initial(view[sel].Name) : ' ';
                    using (SolidBrush ob = new SolidBrush(Theme.OnAccent))
                        for (int j = 0; j < letters.Count; j++)
                        {
                            RectangleF lr = new RectangleF(rr.X, rr.Y + j * step, rr.Width, step);
                            bool cur = letters[j] == curL;
                            if (cur)
                            {
                                float dd = Math.Min(step, 20 * k);
                                g.FillEllipse(ab, lr.X + (lr.Width - dd) / 2f, lr.Y + (step - dd) / 2f, dd, dd);
                            }
                            g.DrawString(letters[j].ToString(), railFont, cur ? ob : db, lr, cf);
                        }
                }

                float fy = listTop + visibleRows * rowH;
                g.DrawLine(line, 14 * k, fy + 4 * k, W - 14 * k, fy + 4 * k);
                string backWord = tools && filter.Length > 0 ? "Clear search" : "Cancel";   // v2.39.0: the same button pictures as every other card
                FootHint(g, "A / Space  Tick     X  All or none     Start / Enter  Add     B / Esc  " + backWord,
                    "A  Tick     X  All     Start  Add     B  " + (tools && filter.Length > 0 ? "Clear" : "Cancel"), Theme.Muted, fy + 23 * k, W);
                if (tools)
                    FootHint(g, addedCount > 0 ? "Y  Search     Tab  Hide added     LT / RT  By letter" : "Y  Search     LT / RT  By letter",
                        addedCount > 0 ? "Y  Search     Tab  Hide     LT / RT  Letter" : "Y  Search     LT / RT  Letter", Theme.Dim, fy + 47 * k, W);

                bool canAdd = ticked > 0;
                using (GraphicsPath cp = Theme.Round(cancelRect, 10 * k))
                using (SolidBrush cfill = new SolidBrush(Theme.Surface2)) g.FillPath(cfill, cp);
                g.DrawString("Cancel", itemFont, tb, cancelRect, cf);
                using (GraphicsPath op = Theme.Round(okRect, 10 * k))
                using (SolidBrush ofill = new SolidBrush(canAdd ? Theme.Accent : Theme.Surface2)) g.FillPath(ofill, op);
                using (SolidBrush otext = new SolidBrush(canAdd ? Theme.OnAccent : Theme.Dim))
                    g.DrawString(canAdd ? "Add " + ticked.ToString(CultureInfo.InvariantCulture) + (ticked == 1 ? " game" : " games") : "Add selected", itemFont, otext, okRect, cf);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { itemFont.Dispose(); titleFont.Dispose(); iconFont.Dispose(); smallFont.Dispose(); keyFont.Dispose(); railFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // Small text prompt (rename search / game ID). Enter or A = OK, Esc or B = cancel.
    class PromptForm : RevealForm, IPadDialog
    {
        readonly InputPill input = new InputPill();
        readonly string label;
        readonly DateTime opened = DateTime.UtcNow;

        int S(int v) { return (int)Math.Round(v * Native.Dpi(this) / 96f); }

        PromptForm(string title, string label, string initial)
        {
            this.label = label;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            Text = "";   // v2.36.0: no title text anywhere
            FormBorderStyle = FormBorderStyle.None; CardChrome = true;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;
            ClientSize = new Size(S(500), S(196));

            input.Box.Font = new Font("Segoe UI", 10.5f);
            input.Box.Text = initial ?? "";
            input.SetBounds(S(28), S(60), S(444), S(36));
            Controls.Add(input);

            SBtn ok = new SBtn();
            ok.Text = "OK";
            ok.Primary = true;
            ok.SetBounds(S(288), S(144), S(88), S(34));
            ok.Click += delegate { DialogResult = DialogResult.OK; };
            Controls.Add(ok);

            SBtn cancel = new SBtn();
            cancel.Text = "Cancel";
            cancel.SetBounds(S(384), S(144), S(88), S(34));
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; };
            Controls.Add(cancel);
        }

        public void PadPress(PadBtn b)
        {
            if (b == PadBtn.B) DialogResult = DialogResult.Cancel;
            else if ((b == PadBtn.A || b == PadBtn.Start) && (DateTime.UtcNow - opened).TotalMilliseconds > 450) DialogResult = DialogResult.OK;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { Sfx.Back(); DialogResult = DialogResult.Cancel; return true; }
            if (keyData == Keys.Enter && !(ActiveControl is SBtn)) { DialogResult = DialogResult.OK; return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.StyleWindow(this);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            input.Box.Focus();
            input.Box.SelectAll();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
                g.DrawString(label, Font, mb, S(28), S(26));
            using (Font sf = new Font("Segoe UI", 8.5f))
            using (Font gkf = new Font("Segoe UI Semibold", 8f))
                Glyphs.DrawHint(g, "Enter / A  OK     Esc / B  Cancel", sf, gkf, Theme.Dim, S(28), S(152) + sf.GetHeight(g) / 2f, Native.Dpi(this) / 96f, Glyphs.Style);
        }

        public static string Ask(IWin32Window owner, string title, string label, string initial, bool numeric = false)
        {
            if (OskForm.PreferOsk) return OskForm.Ask(owner, title, label, initial, numeric);
            using (PromptForm f = new PromptForm(title, label, initial))
            {
                DialogResult dr;
                using (Scrim.Over(owner)) { dr = f.ShowDialog(owner); }
                return dr == DialogResult.OK ? f.input.Box.Text.Trim() : null;
            }
        }
    }

    // Yes / No confirmation in the launcher's style. Pad: Left / Right choose, A selects, B = No. "No" is selected by default.
    class ConfirmForm : RevealForm, IPadDialog
    {
        readonly string head;
        readonly string body;
        readonly string noText;
        readonly SBtn yes = new SBtn();
        readonly SBtn no = new SBtn();
        readonly DateTime opened = DateTime.UtcNow;

        int S(int v) { return (int)Math.Round(v * Native.Dpi(this) / 96f); }

        ConfirmForm(string title, string head, string body, string yesText, string noText)
        {
            this.head = head;
            this.body = body;
            this.noText = noText;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            Text = "";   // v2.36.0: no title text anywhere
            FormBorderStyle = FormBorderStyle.None; CardChrome = true;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;
            ClientSize = new Size(S(520), S(214));

            yes.Text = yesText;
            yes.SetBounds(S(246), S(162), S(130), S(34));
            yes.Click += delegate { DialogResult = DialogResult.Yes; };
            Controls.Add(yes);

            no.Text = noText;
            no.Primary = true;
            no.SetBounds(S(384), S(162), S(88), S(34));
            no.Click += delegate { DialogResult = DialogResult.No; };
            Controls.Add(no);
        }

        public void PadPress(PadBtn b)
        {
            if (b == PadBtn.B) DialogResult = DialogResult.No;
            else if (b == PadBtn.Left || b == PadBtn.Right) { Sfx.Tick(); (ActiveControl == yes ? no : yes).Focus(); }
            else if (b == PadBtn.A && (DateTime.UtcNow - opened).TotalMilliseconds > 450)
            {
                IPadControl pc = ActiveControl as IPadControl;
                if (pc != null) pc.PadKey(Keys.Enter);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { Sfx.Back(); DialogResult = DialogResult.No; return true; }
            if (keyData == Keys.Left || keyData == Keys.Right) { Sfx.Tick(); (ActiveControl == yes ? no : yes).Focus(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.StyleWindow(this);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            no.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (StringFormat sf = new StringFormat())
            {
                sf.Trimming = StringTrimming.EllipsisWord;
                using (Font hf = new Font("Segoe UI Semibold", 12.5f))
                using (SolidBrush tb = new SolidBrush(Theme.Text))
                    g.DrawString(head, hf, tb, new RectangleF(S(28), S(26), S(464), S(58)), sf);
                using (SolidBrush mb = new SolidBrush(Theme.Muted))
                    g.DrawString(body, Font, mb, new RectangleF(S(28), S(90), S(464), S(60)), sf);
            }
            using (Font sf2 = new Font("Segoe UI", 8.5f))
            using (Font gkf2 = new Font("Segoe UI Semibold", 8f))
                Glyphs.DrawHint(g, "Esc / B  " + noText + "     A  Select", sf2, gkf2, Theme.Dim, S(28), S(171) + sf2.GetHeight(g) / 2f, Native.Dpi(this) / 96f, Glyphs.Style);
        }

        public static bool Ask(IWin32Window owner, string title, string head, string body, string yesText)
        {
            return Ask(owner, title, head, body, yesText, "No");
        }

        // The same with its own text on the second (default) button, e.g. "Cancel" or "OK".
        public static bool Ask(IWin32Window owner, string title, string head, string body, string yesText, string noText)
        {
            using (ConfirmForm f = new ConfirmForm(title, head, body, yesText, noText))
            {
                DialogResult dr;
                using (Scrim.Over(owner)) { dr = f.ShowDialog(owner); }
                return dr == DialogResult.Yes;
            }
        }
    }

    interface IPadControl { void PadKey(Keys k); }

    // Dialogs that the controller can drive while they are the active window.
    // Reads the real keyboard state, whichever window has focus (used for the exit-game shortcut).
    static class KeyProbe
    {
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        public static bool Down(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }
        public static IntPtr Foreground() { return GetForegroundWindow(); }
    }

    // v2.37.0: process tree helpers for "exit the game": which processes belong to a game (the ones the launcher tracked plus everything they started),
    // and a polite WM_CLOSE to every visible window of a set of processes (not only the one Windows calls the main window).
    static class ProcTree
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct ProcEntry
        {
            public uint Size;
            public uint Usage;
            public uint Pid;
            public IntPtr Heap;
            public uint ModuleId;
            public uint Threads;
            public uint ParentPid;
            public int PriClass;
            public uint Flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Exe;
        }

        delegate bool EnumProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);
        [DllImport("kernel32.dll", EntryPoint = "Process32FirstW", CharSet = CharSet.Unicode, SetLastError = true)] static extern bool Process32First(IntPtr snap, ref ProcEntry e);
        [DllImport("kernel32.dll", EntryPoint = "Process32NextW", CharSet = CharSet.Unicode, SetLastError = true)] static extern bool Process32Next(IntPtr snap, ref ProcEntry e);
        [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr lParam);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        // Every running process: id -> parent id, id -> exe name without ".exe". False if Windows would not give the list.
        public static bool Snapshot(Dictionary<int, int> parent, Dictionary<int, string> name)
        {
            IntPtr h = IntPtr.Zero;
            try
            {
                h = CreateToolhelp32Snapshot(0x00000002, 0);   // TH32CS_SNAPPROCESS
                if (h == IntPtr.Zero || h == new IntPtr(-1)) return false;
                ProcEntry e = new ProcEntry();
                e.Size = (uint)Marshal.SizeOf(typeof(ProcEntry));
                if (!Process32First(h, ref e)) return false;
                do
                {
                    int id = (int)e.Pid;
                    string n = e.Exe ?? "";
                    if (n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) n = n.Substring(0, n.Length - 4);
                    parent[id] = (int)e.ParentPid;
                    name[id] = n;
                }
                while (Process32Next(h, ref e));
                return true;
            }
            catch (Exception) { return false; }
            finally { if (h != IntPtr.Zero && h != new IntPtr(-1)) CloseHandle(h); }
        }

        // A child that is older than its "parent" only has a re-used parent id: not a child.
        static bool StartedAfter(int child, int parent)
        {
            try
            {
                using (Process c = Process.GetProcessById(child))
                using (Process p = Process.GetProcessById(parent))
                    return c.StartTime >= p.StartTime.AddSeconds(-1);
            }
            catch (Exception) { return true; }
        }

        // The roots plus everything they started (children, grandchildren ...), except this program and anything skipName says to leave alone.
        // The roots themselves are always kept. names (optional) receives the exe name of every returned process.
        public static List<int> Expand(IEnumerable<int> roots, Predicate<string> skipName, int selfPid, Dictionary<int, string> names)
        {
            List<int> res = new List<int>();
            HashSet<int> seen = new HashSet<int>();
            Queue<int> q = new Queue<int>();
            foreach (int r in roots)
                if (r != selfPid && seen.Add(r)) { res.Add(r); q.Enqueue(r); }
            Dictionary<int, int> parent = new Dictionary<int, int>();
            Dictionary<int, string> nm = new Dictionary<int, string>();
            if (Snapshot(parent, nm))
            {
                Dictionary<int, List<int>> kids = new Dictionary<int, List<int>>();
                foreach (KeyValuePair<int, int> kv in parent)
                {
                    if (kv.Key == kv.Value) continue;
                    List<int> l;
                    if (!kids.TryGetValue(kv.Value, out l)) { l = new List<int>(); kids[kv.Value] = l; }
                    l.Add(kv.Key);
                }
                while (q.Count > 0)
                {
                    int p = q.Dequeue();
                    List<int> l;
                    if (!kids.TryGetValue(p, out l)) continue;
                    foreach (int c in l)
                    {
                        if (c == selfPid || seen.Contains(c)) continue;
                        string n;
                        nm.TryGetValue(c, out n);
                        if (skipName != null && skipName(n)) continue;
                        if (!StartedAfter(c, p)) continue;
                        seen.Add(c);
                        res.Add(c);
                        q.Enqueue(c);
                    }
                }
            }
            if (names != null)
            {
                foreach (int id in res)
                {
                    string n;
                    if (nm.TryGetValue(id, out n)) names[id] = n;
                }
            }
            return res;
        }

        // WM_CLOSE to every visible top-level window of these processes: the same as clicking the window's close button.
        public static void AskToClose(ICollection<int> pids)
        {
            if (pids == null || pids.Count == 0) return;
            HashSet<int> set = new HashSet<int>(pids);
            EnumProc cb = delegate(IntPtr h, IntPtr lp)
            {
                try
                {
                    uint pid;
                    GetWindowThreadProcessId(h, out pid);
                    if (set.Contains((int)pid) && IsWindowVisible(h)) PostMessage(h, 0x0010, IntPtr.Zero, IntPtr.Zero);   // WM_CLOSE
                }
                catch (Exception) { }
                return true;
            };
            try { EnumWindows(cb, IntPtr.Zero); }
            catch (Exception) { }
            GC.KeepAlive(cb);
        }
    }

    // "Do you want to exit the game?" Yes / No, shown on top of a running game. Starts on No. Esc / B = No.
    class ExitGameForm : RevealForm, IPadDialog
    {
        readonly string game;
        readonly float k;
        readonly Font nameFont, headFont, bodyFont, btnFont;
        readonly DateTime opened = DateTime.UtcNow;
        RectangleF yesRect, noRect;
        int sel = 1;       // 0 = Yes, 1 = No
        int pressed = -1;  // v2.28.3: the button the mouse went down on (it acts on release, so the whole click stays on this card and never reaches the game)
        bool closing;
        public bool Yes;
        WinTimer fgTimer;  // keeps asking Windows for the focus for a moment (a game with an overlay can refuse the first try)
        int fgTries;

        public ExitGameForm(string game, float k, Rectangle screen)
        {
            this.game = game;
            this.k = k;
            float ts = Math.Min(1.2f, Math.Max(1f, Theme.TextScale));
            nameFont = new Font("Segoe UI Semibold", 10f * ts);
            headFont = new Font("Segoe UI Semibold", 16f * ts);
            bodyFont = new Font("Segoe UI", 11f * ts);
            btnFont = new Font("Segoe UI Semibold", 11.5f * ts);

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;

            float w = Math.Min(500 * k, screen.Width * 0.92f);
            float h = 250 * k;
            ClientSize = new Size((int)Math.Ceiling(w), (int)Math.Ceiling(h));
            Location = new Point(screen.X + (screen.Width - Width) / 2, screen.Y + (screen.Height - Height) / 2);
            float by = h - 26 * k - 46 * k;
            noRect = new RectangleF(w - 26 * k - 150 * k, by, 150 * k, 46 * k);
            yesRect = new RectangleF(noRect.X - 12 * k - 150 * k, by, 150 * k, 46 * k);
        }

        void Decide(bool yes)
        {
            if (closing) return;
            closing = true;
            Yes = yes;
            if (yes) Sfx.Select(); else Sfx.Back();
            DialogResult = yes ? DialogResult.Yes : DialogResult.No;
        }

        void Flip() { sel = 1 - sel; Sfx.Tick(); Invalidate(); }

        bool Settled() { return (DateTime.UtcNow - opened).TotalMilliseconds > 600; }   // ignore a button that is still being pressed in the game

        public void PadPress(PadBtn b)
        {
            if (b == PadBtn.B) Decide(false);
            else if (b == PadBtn.Left || b == PadBtn.Right) Flip();
            else if (b == PadBtn.A && Settled()) Decide(sel == 0);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape: Decide(false); return true;
                case Keys.Left: case Keys.Right: case Keys.Tab: Flip(); return true;
                case Keys.Enter: case Keys.Space: if (Settled()) Decide(sel == 0); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = yesRect.Contains(e.X, e.Y) ? 0 : (noRect.Contains(e.X, e.Y) ? 1 : -1);
            if (h >= 0 && h != sel) { sel = h; Invalidate(); }
            Cursor = h >= 0 ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            pressed = yesRect.Contains(e.X, e.Y) ? 0 : (noRect.Contains(e.X, e.Y) ? 1 : -1);
            if (pressed >= 0) { sel = pressed; Invalidate(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            int p = pressed;
            pressed = -1;
            if (e.Button != MouseButtons.Left || p < 0) return;
            int h = yesRect.Contains(e.X, e.Y) ? 0 : (noRect.Contains(e.X, e.Y) ? 1 : -1);
            if (h == p) Decide(p == 0);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (GraphicsPath rp = Theme.Round(new RectangleF(0, 0, Width, Height), 16 * k))
                Region = new Region(rp);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            TopMost = true;
            Native.ForceForeground(Handle);
            Activate();
            Log.Debug("Exit card: has the focus = " + (Form.ActiveForm == this));
            if (Form.ActiveForm != this)
            {
                fgTimer = new WinTimer();
                fgTimer.Interval = 150;
                fgTimer.Tick += delegate
                {
                    if (IsDisposed || closing || ++fgTries > 13 || Form.ActiveForm == this) { fgTimer.Stop(); return; }
                    Native.ForceForeground(Handle);
                };
                fgTimer.Start();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = ClientSize.Width, H = ClientSize.Height;

            using (GraphicsPath bp = Theme.Round(new RectangleF(0.5f, 0.5f, W - 1.5f, H - 1.5f), 16 * k))
            using (Pen bpen = new Pen(Theme.Wash(70), 1f)) g.DrawPath(bpen, bp);

            using (StringFormat sf = new StringFormat())
            using (StringFormat cf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush ab = new SolidBrush(Theme.Accent))
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                cf.Alignment = StringAlignment.Center;
                cf.LineAlignment = StringAlignment.Center;

                g.FillEllipse(ab, 28 * k, 31 * k, 9 * k, 9 * k);
                g.DrawString(game, nameFont, mb, new RectangleF(46 * k, 22 * k, W - 74 * k, 26 * k), sf);
                g.DrawString("Do you want to exit the game?", headFont, tb, new RectangleF(28 * k, 62 * k, W - 56 * k, 40 * k), sf);

                // the reminder, with a small accent bar like the other cards
                using (GraphicsPath rp = Theme.Round(new RectangleF(28 * k, 116 * k, 3.5f * k, 40 * k), 2 * k)) g.FillPath(ab, rp);
                using (StringFormat wf = new StringFormat())
                {
                    wf.LineAlignment = StringAlignment.Center;
                    g.DrawString("Remember to save your progress first, if the game needs it.", bodyFont, mb, new RectangleF(44 * k, 112 * k, W - 72 * k, 48 * k), wf);
                }

                DrawBtn(g, noRect, "No", sel == 1, false, cf);
                DrawBtn(g, yesRect, "Yes, exit", sel == 0, true, cf);
            }
        }

        void DrawBtn(Graphics g, RectangleF r, string text, bool selected, bool danger, StringFormat cf)
        {
            Color fill = selected ? (danger ? Color.FromArgb(214, 64, 64) : Theme.Accent) : Theme.Surface2;
            using (GraphicsPath p = Theme.Round(r, 12 * k))
            using (SolidBrush fb = new SolidBrush(fill)) g.FillPath(fb, p);
            using (SolidBrush txt = new SolidBrush(selected ? (danger ? Color.White : Theme.OnAccent) : Theme.Text))
                g.DrawString(text, btnFont, txt, r, cf);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { if (fgTimer != null) { fgTimer.Stop(); fgTimer.Dispose(); } nameFont.Dispose(); headFont.Dispose(); bodyFont.Dispose(); btnFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // v2.37.0: "A new version is available" card, shown over Settings when a newer release exists (see SettingsForm.TryShowUpdateCard).
    // Two choices, Not Now and Update, and a box "Don't remind me about this version". It starts on Not Now, so a stray Enter / A can never start an update.
    // Esc / B = Not Now (a ticked box still counts). Built like the other cards: RevealForm (so it fades in and out with Fade menus), same chrome and colours.
    class UpdateCardForm : RevealForm, IPadDialog
    {
        readonly string tag;
        readonly string current;
        readonly float k;
        readonly Font nameFont, headFont, bodyFont, btnFont, boxFont;
        readonly DateTime opened = DateTime.UtcNow;
        RectangleF laterRect, updateRect, boxRect;
        int sel;               // 0 = Not Now, 1 = Update, 2 = the checkbox
        int lastBtn;           // the button to come back to when leaving the checkbox
        int pressed = -1;      // what the mouse went down on (acts on release, so the whole click stays on this card)
        bool closing;
        bool stop;
        public bool UpdateChosen;      // Update was chosen
        public bool StopReminders;     // the box was ticked when the card closed

        public UpdateCardForm(string tag, string current, float k, Rectangle screen)
        {
            this.tag = tag ?? "";
            this.current = current ?? "";
            this.k = k;
            float ts = Math.Min(1.2f, Math.Max(1f, Theme.TextScale));
            nameFont = new Font("Segoe UI Semibold", 10f * ts);
            headFont = new Font("Segoe UI Semibold", 16f * ts);
            bodyFont = new Font("Segoe UI", 11f * ts);
            btnFont = new Font("Segoe UI Semibold", 11.5f * ts);
            boxFont = new Font("Segoe UI", 10.5f * ts);

            AutoScaleMode = AutoScaleMode.None;
            Text = "";
            FormBorderStyle = FormBorderStyle.None; CardChrome = true;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;

            float w = Math.Min(540 * k, Math.Max(320 * k, screen.Width * 0.94f));
            float h = 316 * k;
            ClientSize = new Size((int)Math.Ceiling(w), (int)Math.Ceiling(h));
            float by = h - 26 * k - 46 * k;
            updateRect = new RectangleF(w - 28 * k - 150 * k, by, 150 * k, 46 * k);
            laterRect = new RectangleF(updateRect.X - 12 * k - 150 * k, by, 150 * k, 46 * k);
            boxRect = new RectangleF(28 * k, by - 18 * k - 30 * k, w - 56 * k, 30 * k);
        }

        void Decide(bool update)
        {
            if (closing) return;
            closing = true;
            UpdateChosen = update;
            StopReminders = stop && !update;
            if (update) Sfx.Select(); else Sfx.Back();
            DialogResult = update ? DialogResult.Yes : DialogResult.No;
        }

        void Toggle() { stop = !stop; Sfx.Tick(); Invalidate(); }

        void MoveSel(int to) { if (to == sel) return; sel = to; if (sel < 2) lastBtn = sel; Sfx.Tick(); Invalidate(); }

        bool Settled() { return (DateTime.UtcNow - opened).TotalMilliseconds > 600; }   // ignore the tail of the press that opened Settings or the one before it

        void ActivateSel()
        {
            if (sel == 2) { Toggle(); return; }
            if (Settled()) Decide(sel == 1);
        }

        void Horizontal()
        {
            if (sel == 2) MoveSel(lastBtn);
            else MoveSel(1 - sel);
        }

        public void PadPress(PadBtn b)
        {
            switch (b)
            {
                case PadBtn.B: Decide(false); break;
                case PadBtn.Left: case PadBtn.Right: Horizontal(); break;
                case PadBtn.Up: if (sel < 2) MoveSel(2); break;
                case PadBtn.Down: if (sel == 2) MoveSel(lastBtn); break;
                case PadBtn.X: Toggle(); break;
                case PadBtn.A: ActivateSel(); break;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape: Decide(false); return true;
                case Keys.Left: case Keys.Right: Horizontal(); return true;
                case Keys.Up: if (sel < 2) MoveSel(2); return true;
                case Keys.Down: if (sel == 2) MoveSel(lastBtn); return true;
                case Keys.Tab: MoveSel((sel + 1) % 3); return true;
                case Keys.Enter: case Keys.Space: ActivateSel(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        int Hit(float x, float y)
        {
            if (laterRect.Contains(x, y)) return 0;
            if (updateRect.Contains(x, y)) return 1;
            if (boxRect.Contains(x, y)) return 2;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = Hit(e.X, e.Y);
            if (h >= 0 && h != sel) { sel = h; if (h < 2) lastBtn = h; Invalidate(); }
            Cursor = h >= 0 ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            pressed = Hit(e.X, e.Y);
            if (pressed >= 0) { sel = pressed; if (pressed < 2) lastBtn = pressed; Invalidate(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            int p = pressed;
            pressed = -1;
            if (e.Button != MouseButtons.Left || p < 0) return;
            if (Hit(e.X, e.Y) != p) return;
            if (p == 2) Toggle();
            else Decide(p == 1);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);   // RevealForm draws the card's outline
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = ClientSize.Width;

            using (StringFormat sf = new StringFormat())
            using (StringFormat cf = new StringFormat())
            using (StringFormat wf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush ab = new SolidBrush(Theme.Accent))
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                cf.Alignment = StringAlignment.Center;
                cf.LineAlignment = StringAlignment.Center;
                cf.Trimming = StringTrimming.EllipsisCharacter;
                cf.FormatFlags = StringFormatFlags.NoWrap;
                wf.LineAlignment = StringAlignment.Near;
                wf.Trimming = StringTrimming.EllipsisWord;

                g.FillEllipse(ab, 28 * k, 31 * k, 9 * k, 9 * k);
                g.DrawString("A new version of GameLauncher is available", nameFont, mb, new RectangleF(46 * k, 22 * k, W - 74 * k, 26 * k), sf);
                g.DrawString("Update to " + tag + "?", headFont, tb, new RectangleF(28 * k, 58 * k, W - 56 * k, 40 * k), sf);

                using (GraphicsPath rp = Theme.Round(new RectangleF(28 * k, 112 * k, 3.5f * k, 72 * k), 2 * k)) g.FillPath(ab, rp);
                g.DrawString("You're on " + current + ". GameLauncher restarts by itself after the update, and your games, settings and artwork stay as they are.",
                    bodyFont, mb, new RectangleF(44 * k, 110 * k, W - 72 * k, 78 * k), wf);

                // the checkbox row
                float bs = 20 * k;
                RectangleF box = new RectangleF(boxRect.X + 2 * k, boxRect.Y + (boxRect.Height - bs) / 2f, bs, bs);
                if (sel == 2)
                    using (GraphicsPath fp = Theme.Round(RectangleF.Inflate(boxRect, 4 * k, 2 * k), 10 * k))
                    using (Pen fpen = new Pen(Theme.Accent, 2f)) g.DrawPath(fpen, fp);
                using (GraphicsPath bp = Theme.Round(box, 5 * k))
                {
                    if (stop)
                    {
                        using (SolidBrush fb = new SolidBrush(Theme.Accent)) g.FillPath(fb, bp);
                        using (Pen cp = new Pen(Theme.OnAccent, 2.2f * k))
                        {
                            cp.StartCap = LineCap.Round; cp.EndCap = LineCap.Round; cp.LineJoin = LineJoin.Round;
                            g.DrawLines(cp, new PointF[] { new PointF(box.X + 5 * k, box.Y + 10.5f * k), new PointF(box.X + 8.6f * k, box.Y + 14 * k), new PointF(box.X + 15.2f * k, box.Y + 6.2f * k) });
                        }
                    }
                    else using (Pen op = new Pen(Theme.Wash(110), 1.6f * k)) g.DrawPath(op, bp);
                }
                g.DrawString("Don't remind me about this version", boxFont, tb, new RectangleF(box.Right + 12 * k, boxRect.Y, boxRect.Right - box.Right - 12 * k, boxRect.Height), sf);

                DrawBtn(g, laterRect, "Not Now", sel == 0, cf);
                DrawBtn(g, updateRect, "Update", sel == 1, cf);
            }
        }

        void DrawBtn(Graphics g, RectangleF r, string text, bool selected, StringFormat cf)
        {
            Color fill = selected ? Theme.Accent : Theme.Surface2;
            using (GraphicsPath p = Theme.Round(r, 12 * k))
            using (SolidBrush fb = new SolidBrush(fill)) g.FillPath(fb, p);
            using (SolidBrush txt = new SolidBrush(selected ? Theme.OnAccent : Theme.Text))
                g.DrawString(text, btnFont, txt, r, cf);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { nameFont.Dispose(); headFont.Dispose(); bodyFont.Dispose(); btnFont.Dispose(); boxFont.Dispose(); }
            base.Dispose(disposing);
        }

        // Shows the card over owner (with the dim layer, like the other dialogs). update = Update was chosen; stopReminders = "Not Now" with the box ticked.
        public static void Ask(IWin32Window owner, string tag, string current, out bool update, out bool stopReminders)
        {
            update = false;
            stopReminders = false;
            Control oc = owner as Control;
            float k = Native.Dpi(oc) / 96f;
            Rectangle scr = oc != null ? Screen.FromControl(oc).Bounds : Screen.PrimaryScreen.Bounds;
            using (UpdateCardForm f = new UpdateCardForm(tag, current, k, scr))
            {
                using (Scrim.Over(owner)) { f.ShowDialog(owner); }
                update = f.UpdateChosen;
                stopReminders = f.StopReminders;
            }
        }
    }

    enum PowerChoice { None, Restart, Shutdown, Exit }

    // v2.28.2: the card behind the footer Exit button: Restart, Shut down, Exit (v2.28.3: no Minimize here, the footer has its own button beside Exit).
    // Restart and Shut down ask Yes / No first (second page of the same card, "No" selected). Esc / B = back, then cancel.
    class PowerCardForm : RevealForm, IPadDialog
    {
        static readonly string[] Labels = { "Restart PC", "Shut down PC", "Exit launcher" };
        static readonly PowerChoice[] Picks = { PowerChoice.Restart, PowerChoice.Shutdown, PowerChoice.Exit };
        readonly string headText, subText;
        readonly float k, cw, ch;
        readonly Font nameFont, headFont, bodyFont, btnFont;
        readonly DateTime opened = DateTime.UtcNow;
        readonly RectangleF[] rects = new RectangleF[3];
        int count = 3;
        int sel = 2;              // selected button (starts on Exit)
        int pressed = -1;         // the button the mouse went down on (it acts on release)
        int stage;                // 0 = choose, 1 = Yes / No for Restart or Shut down
        PowerChoice pending;
        bool closing;
        public PowerChoice Choice = PowerChoice.None;
        WinTimer fgTimer;
        int fgTries;

        public PowerCardForm(string head, string sub, float k, Rectangle screen)
        {
            this.headText = head;
            this.subText = sub;
            this.k = k;
            float ts = Math.Min(1.2f, Math.Max(1f, Theme.TextScale));
            nameFont = new Font("Segoe UI Semibold", 10f * ts);
            headFont = new Font("Segoe UI Semibold", 16f * ts);
            bodyFont = new Font("Segoe UI", 11f * ts);
            btnFont = new Font("Segoe UI Semibold", 11f * ts);

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;

            cw = Math.Min(580 * k, screen.Width * 0.94f);
            ch = 262 * k;
            ClientSize = new Size((int)Math.Ceiling(cw), (int)Math.Ceiling(ch));
            Location = new Point(screen.X + (screen.Width - Width) / 2, screen.Y + (screen.Height - Height) / 2);
            LayoutButtons();
        }

        void LayoutButtons()
        {
            float by = ch - 26 * k - 46 * k;
            if (stage == 0)
            {
                count = 3;
                float gp = 10 * k;
                float bw = (cw - 56 * k - 2 * gp) / 3f;
                for (int i = 0; i < 3; i++) rects[i] = new RectangleF(28 * k + i * (bw + gp), by, bw, 46 * k);
            }
            else
            {
                count = 2;
                float bw = 160 * k;
                rects[1] = new RectangleF(cw - 28 * k - bw, by, bw, 46 * k);                 // Yes
                rects[0] = new RectangleF(rects[1].X - 12 * k - bw, by, bw, 46 * k);         // No
            }
        }

        bool Settled() { return (DateTime.UtcNow - opened).TotalMilliseconds > 500; }

        void Finish(PowerChoice p)
        {
            if (closing) return;
            closing = true;
            Choice = p;
            if (p == PowerChoice.None) Sfx.Back(); else Sfx.Select();
            DialogResult = p == PowerChoice.None ? DialogResult.Cancel : DialogResult.OK;
        }

        void Choose(int i)
        {
            if (closing || i < 0 || i >= count) return;
            if (stage == 0)
            {
                PowerChoice p = Picks[i];
                if (p == PowerChoice.Restart || p == PowerChoice.Shutdown)
                {
                    pending = p;
                    stage = 1;
                    sel = 0;   // "No"
                    Sfx.Select();
                    LayoutButtons();
                    Invalidate();
                    return;
                }
                Finish(p);
            }
            else
            {
                if (i == 1) Finish(pending);
                else GoBack();
            }
        }

        void GoBack()
        {
            if (closing) return;
            if (stage == 1)
            {
                sel = pending == PowerChoice.Shutdown ? 1 : 0;
                pending = PowerChoice.None;
                stage = 0;
                Sfx.Back();
                LayoutButtons();
                Invalidate();
            }
            else Finish(PowerChoice.None);
        }

        void StepSel(int d)
        {
            sel = (sel + d + count) % count;
            Sfx.Tick();
            Invalidate();
        }

        public void PadPress(PadBtn b)
        {
            if (b == PadBtn.B) GoBack();
            else if (b == PadBtn.Left) StepSel(-1);
            else if (b == PadBtn.Right) StepSel(1);
            else if (b == PadBtn.A && Settled()) Choose(sel);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape: GoBack(); return true;
                case Keys.Left: StepSel(-1); return true;
                case Keys.Right: case Keys.Tab: StepSel(1); return true;
                case Keys.Enter: case Keys.Space: if (Settled()) Choose(sel); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        int Hit(int x, int y)
        {
            for (int i = 0; i < count; i++) if (rects[i].Contains(x, y)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = Hit(e.X, e.Y);
            if (h >= 0 && h != sel) { sel = h; Invalidate(); }
            Cursor = h >= 0 ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int h = Hit(e.X, e.Y);
            pressed = h;
            if (h >= 0 && h != sel) { sel = h; Invalidate(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            int p = pressed;
            pressed = -1;
            if (e.Button != MouseButtons.Left || p < 0) return;
            if (Hit(e.X, e.Y) == p) { sel = p; Choose(p); }   // press and release on the same button: the whole click stays on this card
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (GraphicsPath rp = Theme.Round(new RectangleF(0, 0, Width, Height), 16 * k))
                Region = new Region(rp);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            TopMost = true;
            Native.ForceForeground(Handle);
            Activate();
            if (Form.ActiveForm != this)
            {
                fgTimer = new WinTimer();
                fgTimer.Interval = 150;
                fgTimer.Tick += delegate
                {
                    if (IsDisposed || closing || ++fgTries > 13 || Form.ActiveForm == this) { fgTimer.Stop(); return; }
                    Native.ForceForeground(Handle);
                };
                fgTimer.Start();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = ClientSize.Width, H = ClientSize.Height;

            using (GraphicsPath bp = Theme.Round(new RectangleF(0.5f, 0.5f, W - 1.5f, H - 1.5f), 16 * k))
            using (Pen bpen = new Pen(Theme.Wash(70), 1f)) g.DrawPath(bpen, bp);

            string head = headText, sub = subText;
            if (stage == 1)
            {
                head = pending == PowerChoice.Restart ? "Restart your PC?" : "Shut down your PC?";
                sub = "Open apps and games will be asked to close. Save your progress first.";
            }

            using (StringFormat sf = new StringFormat())
            using (StringFormat cf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush ab = new SolidBrush(Theme.Accent))
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                cf.Alignment = StringAlignment.Center;
                cf.LineAlignment = StringAlignment.Center;
                cf.Trimming = StringTrimming.EllipsisCharacter;
                cf.FormatFlags = StringFormatFlags.NoWrap;

                g.FillEllipse(ab, 28 * k, 31 * k, 9 * k, 9 * k);
                g.DrawString("GameLauncher", nameFont, mb, new RectangleF(46 * k, 22 * k, W - 74 * k, 26 * k), sf);
                g.DrawString(head, headFont, tb, new RectangleF(28 * k, 58 * k, W - 56 * k, 40 * k), sf);

                using (GraphicsPath rp = Theme.Round(new RectangleF(28 * k, 112 * k, 3.5f * k, 50 * k), 2 * k)) g.FillPath(ab, rp);
                using (StringFormat wf = new StringFormat())
                {
                    wf.LineAlignment = StringAlignment.Center;
                    wf.Trimming = StringTrimming.EllipsisWord;
                    g.DrawString(sub, bodyFont, mb, new RectangleF(44 * k, 108 * k, W - 72 * k, 58 * k), wf);
                }

                for (int i = 0; i < count; i++)
                {
                    string text;
                    bool danger;
                    if (stage == 0) { text = Labels[i]; danger = Picks[i] == PowerChoice.Restart || Picks[i] == PowerChoice.Shutdown; }
                    else { text = i == 0 ? "Cancel" : (pending == PowerChoice.Restart ? "Restart now" : "Shut down now"); danger = i == 1; }
                    DrawBtn(g, rects[i], text, sel == i, danger, cf);
                }
            }
        }

        void DrawBtn(Graphics g, RectangleF r, string text, bool selected, bool danger, StringFormat cf)
        {
            Color fill = selected ? (danger ? Color.FromArgb(214, 64, 64) : Theme.Accent) : Theme.Surface2;
            using (GraphicsPath p = Theme.Round(r, 12 * k))
            using (SolidBrush fb = new SolidBrush(fill)) g.FillPath(fb, p);
            using (SolidBrush txt = new SolidBrush(selected ? (danger ? Color.White : Theme.OnAccent) : Theme.Text))
                g.DrawString(text, btnFont, txt, r, cf);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { if (fgTimer != null) { fgTimer.Stop(); fgTimer.Dispose(); } nameFont.Dispose(); headFont.Dispose(); bodyFont.Dispose(); btnFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // v2.28.3: "the moment after". For a short time after any menu, card or dialog closes, the list behind it ignores Enter / Space, mouse presses and the
    // pad's activation buttons, so a double click, a held key or the tail of the same press can never launch or open something behind what was just closed.
    static class InputShield
    {
        static int until;
        static bool armed;
        public const int Ms = 350;
        public static void Arm() { until = unchecked(Environment.TickCount + Ms); armed = true; }
        public static bool Active { get { return armed && unchecked(until - Environment.TickCount) > 0; } }
    }

    // v2.28.3: swallows mouse presses on one window (and every control in it) while blocking() is true, together with the matching release. Used for
    // the moments when something sits in front of the launcher without a window that catches clicks (the Launching card is click-through by design).
    // Only presses are judged: a release is swallowed only if its press was, so a control never sees a press without its release (that would leave it
    // "pressed" and fire a click later) or a release without its press.
    sealed class ClickBlocker : IMessageFilter
    {
        readonly Form owner;
        readonly Func<bool> blocking;
        bool swallowL, swallowR, swallowM;

        public ClickBlocker(Form owner, Func<bool> blocking) { this.owner = owner; this.blocking = blocking; }

        public bool PreFilterMessage(ref Message m)
        {
            int msg = m.Msg;
            if (msg < 0x0201 || msg > 0x0209) return false;   // WM_LBUTTONDOWN .. WM_MBUTTONDBLCLK (client area only)
            try
            {
                Control c = Control.FromChildHandle(m.HWnd);
                if (c == null || c.FindForm() != owner) return false;
                switch (msg)
                {
                    case 0x0201: case 0x0203: swallowL = blocking(); return swallowL;
                    case 0x0202: if (swallowL) { swallowL = false; return true; } return false;
                    case 0x0204: case 0x0206: swallowR = blocking(); return swallowR;
                    case 0x0205: if (swallowR) { swallowR = false; return true; } return false;
                    case 0x0207: case 0x0209: swallowM = blocking(); return swallowM;
                    case 0x0208: if (swallowM) { swallowM = false; return true; } return false;
                }
            }
            catch (Exception) { }
            return false;
        }
    }

    // Moves a window's Opacity to a target value over a short time (ease-out). Used for the optional menu fade (Settings > THEME > Fade menus).
    // It follows the clock, not the number of ticks, so a slow frame cannot stretch it. Callers keep the opacity between 0 and 0.99, so the window
    // stays a layered window the whole time (no mode switch, no flicker). UI thread only.
    sealed class OpacityFade : IDisposable
    {
        readonly Form form;
        readonly WinTimer timer = new WinTimer();
        double fromOp, toOp;
        int startTick, durationMs;
        MethodInvoker done;

        public OpacityFade(Form f)
        {
            form = f;
            timer.Interval = 15;
            timer.Tick += OnTick;
        }

        // Fades from the current opacity to target. onDone (optional) runs once at the end; a later Run or Stop drops it.
        public void Run(double target, int ms, MethodInvoker onDone)
        {
            timer.Stop();
            fromOp = Current(target);
            toOp = target;
            durationMs = Math.Max(1, ms);
            startTick = Environment.TickCount;
            done = onDone;
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
            done = null;
        }

        double Current(double fallback)
        {
            try { return form.Opacity; }
            catch (Exception) { return fallback; }
        }

        void OnTick(object sender, EventArgs e)
        {
            if (form.IsDisposed) { Stop(); return; }
            double x = unchecked(Environment.TickCount - startTick) / (double)durationMs;
            if (x >= 1.0)
            {
                timer.Stop();
                try { form.Opacity = toOp; } catch (Exception) { }
                MethodInvoker d = done;
                done = null;
                if (d != null)
                {
                    try { d(); }
                    catch (Exception ex) { Log.Write("Fade end failed: " + ex.Message); }
                }
                return;
            }
            if (x < 0) x = 0;
            double ease = 1.0 - (1.0 - x) * (1.0 - x);   // quick at first, gentle at the end
            try { form.Opacity = fromOp + (toOp - fromOp) * ease; } catch (Exception) { }
        }

        public void Dispose()
        {
            timer.Stop();
            timer.Dispose();
        }
    }

    // Darkens the launcher behind a menu or dialog. A separate window owned by the launcher: it never takes the focus and lets clicks fall through,
    // so the pad routing and the focus handling of the dialogs are not affected. Nested dialogs share one scrim (counted).
    class ScrimForm : Form
    {
        public ScrimForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.Black;
            Opacity = 0;   // a brand-new window shows an unpainted (white) frame first; at 38 % that was a pale flash over the whole launcher
        }

        const double DimOpacity = 0.38;
        OpacityFade fader;
        bool leaving;

        OpacityFade GetFader()
        {
            if (fader == null) fader = new OpacityFade(this);
            return fader;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.NoTransitions(this);   // no Windows open / close animation (the optional fade below is ours)
        }

        // Dark first, then dim: the layer is painted black while it is still invisible and only then given its 38 % (faded in when Fade menus is on).
        protected override void OnShown(EventArgs e)
        {
            try { base.OnShown(e); }
            finally
            {
                if (!IsDisposed)
                {
                    if (!Native.PaintNow(this)) { try { Refresh(); } catch (Exception) { } }
                    if (!leaving) Appear();   // already told to go away before it was even shown: stay invisible
                }
            }
        }

        void Appear()
        {
            try
            {
                if (RevealForm.FadeEnabled) { GetFader().Run(DimOpacity, RevealForm.FadeInMs, null); return; }
            }
            catch (Exception) { }
            try { Opacity = DimOpacity; } catch (Exception) { }
        }

        // Goes away (faded out when Fade menus is on), then calls done. Without the fade done runs at once.
        public void FadeAway(MethodInvoker done)
        {
            leaving = true;
            bool fading = false;
            try
            {
                if (RevealForm.FadeEnabled && Visible && !IsDisposed)
                {
                    GetFader().Run(0, RevealForm.FadeOutMs, done);
                    fading = true;
                }
            }
            catch (Exception) { fading = false; }
            if (!fading && done != null) done();
        }

        // A new dialog opened while the layer was going away: bring it back to full dim and forget the pending close.
        public void Stay()
        {
            if (!leaving) return;
            leaving = false;
            try
            {
                if (fader != null) fader.Stop();
                if (RevealForm.FadeEnabled && !IsDisposed && Visible) { GetFader().Run(DimOpacity, 80, null); return; }
            }
            catch (Exception) { }
            try { if (!IsDisposed) Opacity = DimOpacity; } catch (Exception) { }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000 | 0x00000020 | 0x00000080;   // WS_EX_NOACTIVATE | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW
                return cp;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && fader != null) { fader.Dispose(); fader = null; }
            base.Dispose(disposing);
        }
    }

    static class Scrim
    {
        public static bool Enabled = true;
        static ScrimForm form;
        static int depth;

        class Token : IDisposable
        {
            bool done;
            public void Dispose()
            {
                if (done) return;
                done = true;
                Scrim.Release();
            }
        }

        // using (Scrim.Over(owner)) { dialog.ShowDialog(owner); }
        public static IDisposable Over(IWin32Window owner)
        {
            depth++;
            try
            {
                if (!Enabled) return new Token();
                if (form != null && form.IsDisposed) form = null;
                if (form != null)
                {
                    form.Stay();   // it may be fading out after the previous dialog (a menu that opens another dialog): keep it
                    return new Token();
                }
                Form root = owner as Form;
                if (root == null)
                {
                    Control c = owner as Control;
                    if (c != null) root = c.FindForm();
                }
                while (root != null && root.Owner != null) root = root.Owner;
                if (root == null || root.IsDisposed || !root.IsHandleCreated || !root.Visible || root.WindowState == FormWindowState.Minimized) return new Token();
                ScrimForm f = new ScrimForm();
                f.Bounds = root.Bounds;
                f.Show(root);
                form = f;
            }
            catch (Exception ex)
            {
                Log.Write("Dim behind menus failed: " + ex.Message);
                try { if (form != null) { form.Dispose(); } } catch (Exception) { }
                form = null;
            }
            return new Token();
        }

        static void Release()
        {
            if (depth > 0) depth--;
            if (depth > 0 || form == null) return;
            ScrimForm f = form;
            f.FadeAway(delegate { End(f); });   // with Fade menus on the layer fades out first; otherwise End runs at once
        }

        static void End(ScrimForm f)
        {
            if (form == f) form = null;
            try { f.Close(); f.Dispose(); }
            catch (Exception) { }
        }
    }

    // Base of the menus and dialogs: the window stays invisible until it has been painted once, then appears finished. Without it a new
    // window can show an unpainted (white) frame for a moment, which is easy to see when menus are opened one after another.
    // It waits only for the first paint (a few ms, no timer, no fade). The final opacity is 0.99, not 1: the window is layered from the
    // start, so Windows never has to switch window mode at the reveal (that switch is what can flicker); 1 % is not visible.
    //
    // Optional fade (FadeEnabled, Settings > THEME > Fade menus): the window then fades in after that first paint and, when it is closed, fades out
    // before it really closes. The close is held back for the fade (FormClosing is cancelled once and the same result is applied afterwards),
    // and while the window fades away it takes no keyboard, mouse or pad input, so a second press can neither run an action twice nor contradict
    // the first. The first answer wins, as without the fade. A close because the launcher itself is closing is never delayed.
    class RevealForm : Form
    {
        const double ShownOpacity = 0.99;
        public static bool FadeEnabled;          // Settings > THEME > Fade menus (FadeMenus=1); off = windows appear and go away at once
        public const int FadeInMs = 150;
        public const int FadeOutMs = 110;

        OpacityFade fader;
        InputBlock block;
        bool fadingOut, fadedOut;
        DialogResult pendingResult = DialogResult.None;

        public RevealForm()
        {
            Opacity = 0;
        }

        // True while the window fades away: it still exists for a moment but takes no input (the pad router checks this too).
        public bool Leaving { get { return fadingOut; } }

        OpacityFade GetFader()
        {
            if (fader == null) fader = new OpacityFade(this);
            return fader;
        }

        // v2.36.0: a dialog that sets CardChrome = true (and FormBorderStyle.None) looks like the menus and cards: no Windows title bar,
        // rounded corners and a thin outline. Content is laid out in the same client coordinates as before.
        public bool CardChrome;
        float CardRadius { get { return 16f * Native.Dpi(this) / 96f; } }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.NoTransitions(this);
            if (CardChrome)
            {
                try { using (GraphicsPath rp = Theme.Round(new RectangleF(0, 0, Width, Height), CardRadius)) Region = new Region(rp); }
                catch (Exception) { }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!CardChrome) return;
            Graphics g = e.Graphics;
            SmoothingMode oldSm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath bp = Theme.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), CardRadius))
            using (Pen bpen = new Pen(Theme.Wash(70), 1f)) g.DrawPath(bpen, bp);
            g.SmoothingMode = oldSm;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            InputShield.Arm();   // v2.28.3: nothing the same click / key does next may reach the list behind this window
            base.OnFormClosed(e);
        }

        protected override void OnShown(EventArgs e)
        {
            try { base.OnShown(e); }
            finally { Reveal(); }   // always, even if a Shown handler failed: a dialog must never stay invisible
        }

        void Reveal()
        {
            if (IsDisposed || fadingOut || fadedOut) return;   // already on its way out (closed before its first paint finished): nothing to reveal
            if (!Native.PaintNow(this)) { try { Refresh(); } catch (Exception) { } }   // paint the whole window (and its controls) now, while it is still invisible
            if (FadeEnabled && !fadingOut)
            {
                try { GetFader().Run(ShownOpacity, FadeInMs, null); return; }
                catch (Exception) { }   // no fade possible: show it at once below
            }
            try { Opacity = ShownOpacity; } catch (Exception) { }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!e.Cancel && !fadedOut)
            {
                if (fadingOut) { e.Cancel = true; return; }                  // another close request during the fade: ignored, the first one stands
                if (CanFadeOut(e) && BeginFadeOut()) { e.Cancel = true; return; }   // hold the close back until the fade is done
            }
            base.OnFormClosing(e);
        }

        bool CanFadeOut(FormClosingEventArgs e)
        {
            if (!FadeEnabled || e.CloseReason != CloseReason.UserClosing) return false;   // not when the launcher itself is closing
            if (IsDisposed || Disposing || !IsHandleCreated || !Visible) return false;
            try { return Opacity > 0.02; }
            catch (Exception) { return false; }
        }

        bool BeginFadeOut()
        {
            try
            {
                pendingResult = DialogResult;   // cancelling a close resets it to None; it is put back when the window really closes
                InputBlock b = new InputBlock(this);
                Application.AddMessageFilter(b);
                block = b;
                GetFader().Run(0, FadeOutMs, FinishClose);
                fadingOut = true;
                return true;
            }
            catch (Exception ex)
            {
                Log.Write("Menu fade-out not possible, closing at once: " + ex.Message);
                DropBlock();
                try { if (fader != null) fader.Stop(); } catch (Exception) { }
                fadingOut = false;
                return false;
            }
        }

        // The fade is done: close for real, with the result the first close request had.
        void FinishClose()
        {
            fadedOut = true;
            DropBlock();
            if (IsDisposed) return;
            DialogResult res = pendingResult == DialogResult.None ? DialogResult.Cancel : pendingResult;
            try
            {
                if (Modal) DialogResult = res;   // closes the modal loop, which asks FormClosing again (now let through)
                else Close();
            }
            catch (Exception ex)
            {
                Log.Write("Closing a menu after its fade failed: " + ex.Message);
                try { Close(); } catch (Exception) { }
            }
        }

        void DropBlock()
        {
            InputBlock b = block;
            block = null;
            if (b != null)
            {
                try { Application.RemoveMessageFilter(b); } catch (Exception) { }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DropBlock();
                if (fader != null) { fader.Dispose(); fader = null; }
            }
            base.Dispose(disposing);
        }

        // Swallows keyboard and mouse-button messages for this one window while it fades away. Everything else (other windows, mouse moves, timers, paint) passes.
        sealed class InputBlock : IMessageFilter
        {
            readonly Form owner;
            public InputBlock(Form f) { owner = f; }

            public bool PreFilterMessage(ref Message m)
            {
                int msg = m.Msg;
                bool keys = msg >= 0x0100 && msg <= 0x0109;    // WM_KEYDOWN .. WM_UNICHAR
                bool mouse = msg >= 0x0201 && msg <= 0x020A;   // button down / up / double-click, wheel
                if (!keys && !mouse) return false;
                try
                {
                    Control c = Control.FromChildHandle(m.HWnd);
                    return c != null && c.FindForm() == owner;
                }
                catch (Exception) { return false; }
            }
        }
    }

    // The "Launching" card shown while a launch is pending (1.5 s; Esc / B cancels, handled by the main window as before). It is built like the game
    // menu: the same dark rounded panel with the thin light outline, accent dot and title on top, a divider and one highlighted row (play icon + game name),
    // over the same dim layer, with the same fade. It is only a picture: it never takes the focus and lets clicks fall through.
    class LaunchCardForm : RevealForm
    {
        readonly string title;
        readonly string gameName;
        readonly float k;
        readonly Font itemFont, titleFont, iconFont, hintFont;
        readonly float padV, headerH, rowH;
        Bitmap logo;          // the game's title logo (owned by this card); null = show the play icon and the name instead
        bool logoDark;        // the logo is mostly dark: it gets a thin white outline so it stays readable on the dark card
        Bitmap logoGlow;      // white copy of the logo (same shape), drawn a few pixels around it to make that outline; null = not needed / not available
        string hint;          // without a logo: what is happening to it ("Fetching logo...", "No logo found", ...); null = nothing to say
        bool fetching;        // the logo is downloading: the hint gets a small spinner
        float hintW;          // measured width of the hint text
        float titleW;         // measured width of the title ("Launching"), to centre spinner + title as one group
        readonly System.Windows.Forms.Timer anim;   // turns the spinner while the logo downloads (runs only then)

        // logo may be null (not cached, none exists, no API key): the card then looks as it always did.
        public LaunchCardForm(string title, string gameName, Bitmap logo, float k, Rectangle screen)
        {
            this.title = title ?? "";
            this.gameName = gameName ?? "";
            this.k = k;
            SetLogo(logo);
            itemFont = new Font("Segoe UI", Math.Min(22f, 17f * Theme.TextScale));
            titleFont = new Font("Segoe UI Semibold", Math.Min(20f, 14.5f * Theme.TextScale));
            iconFont = new Font(Theme.IconFont, 19f * Math.Min(1.25f, Math.Max(1f, Theme.TextScale)));
            hintFont = new Font("Segoe UI", Math.Min(15f, 12f * Theme.TextScale));
            anim = new System.Windows.Forms.Timer();
            anim.Interval = 40;
            anim.Tick += delegate { if (IsHandleCreated) Invalidate(Rectangle.Ceiling(RectangleF.Inflate(SpinnerRect(), 4 * this.k, 4 * this.k))); };

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;

            // v2.35.0: the logo on top, "Launching" with a turning spinner beneath it; no inner box, no header, no divider.
            // padV = space above the logo area, rowH = the logo area, headerH = the footer line (spinner + title). The size is fixed so a late logo does not resize the card.
            titleW = TextRenderer.MeasureText(this.title, titleFont).Width;
            padV = 30 * k;
            rowH = 150 * k;
            headerH = 62 * k;
            float w = Math.Min(560 * k, screen.Width * 0.9f);   // one fixed width for every game (a long name is cut with "..." instead of stretching the card)
            float h = padV + rowH + headerH + 8 * k;
            ClientSize = new Size((int)Math.Ceiling(w), (int)Math.Ceiling(h));
            Location = new Point(screen.X + (screen.Width - Width) / 2, screen.Y + (screen.Height - Height) / 2);
            anim.Start();   // the spinner turns for as long as the card is up (Dispose stops it)
        }

        public bool HasLogo { get { return logo != null; } }

        // Tells the card what is happening to the logo while there is none (Fetching = spinner; NotFound / Error / NoKey = a short reason).
        public void SetLogoStatus(ArtState s)
        {
            string h = null;
            bool f = false;
            if (logo == null)
            {
                switch (s)
                {
                    case ArtState.Fetching: h = "Fetching logo\u2026"; f = true; break;
                    case ArtState.NotFound: h = "No logo found"; break;
                    case ArtState.Error: h = "Couldn't fetch logo"; break;
                    case ArtState.NoKey: h = "Logo needs an API key"; break;
                }
            }
            hint = h;
            fetching = f;
            hintW = h == null ? 0f : TextRenderer.MeasureText(h, hintFont).Width;
            if (IsHandleCreated) Invalidate();
        }

        // Where the spinner sits: left of the title, the two centred together in the footer line under the logo.
        RectangleF SpinnerRect()
        {
            float d = 20 * k, gap = 12 * k;
            float total = d + gap + titleW;
            return new RectangleF((Width - total) / 2f, padV + rowH + (headerH - d) / 2f, d, d);
        }

        // Gives the card its logo (takes ownership of the bitmap) and redraws. Safe to call while the card is showing; UI thread only.
        public void SetLogo(Bitmap b)
        {
            Bitmap old = logo;
            logo = b;
            logoDark = b != null && IsMostlyDark(b);
            Bitmap oldGlow = logoGlow;
            logoGlow = logoDark ? MakeWhiteCopy(b) : null;
            if (b != null) { hint = null; fetching = false; }
            if (old != null && old != b) old.Dispose();
            if (oldGlow != null) oldGlow.Dispose();
            if (IsHandleCreated) Invalidate();
        }

        // The logo painted solid white with its own transparency (so it has exactly the logo's shape). null if it cannot be made.
        static Bitmap MakeWhiteCopy(Bitmap src)
        {
            Bitmap w = null;
            try
            {
                w = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(w))
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ColorMatrix cm = new ColorMatrix(new float[][]
                    {
                        new float[] { 0, 0, 0, 0, 0 },
                        new float[] { 0, 0, 0, 0, 0 },
                        new float[] { 0, 0, 0, 0, 0 },
                        new float[] { 0, 0, 0, 1, 0 },
                        new float[] { 1, 1, 1, 0, 1 }
                    });
                    ia.SetColorMatrix(cm);
                    g.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel, ia);
                }
                return w;
            }
            catch (Exception)
            {
                if (w != null) w.Dispose();
                return null;
            }
        }

        // Average brightness of the visible pixels (sampled), 0..1. Below about a third the logo would vanish on the dark card.
        static bool IsMostlyDark(Bitmap b)
        {
            try
            {
                int stepX = Math.Max(1, b.Width / 40), stepY = Math.Max(1, b.Height / 40);
                double sum = 0, wsum = 0;
                for (int y = 0; y < b.Height; y += stepY)
                    for (int x = 0; x < b.Width; x += stepX)
                    {
                        Color c = b.GetPixel(x, y);   // GetPixel un-premultiplies
                        if (c.A < 40) continue;
                        double lum = (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;
                        sum += lum * c.A;
                        wsum += c.A;
                    }
                return wsum > 0 && (sum / wsum) < 0.35;
            }
            catch (Exception) { return false; }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000 | 0x00000020 | 0x00000080;   // WS_EX_NOACTIVATE | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (GraphicsPath rp = Theme.Round(new RectangleF(0, 0, Width, Height), 20 * k))
                Region = new Region(rp);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // a very soft light from the top, then the thin outline; the logo sits straight on the card
            using (LinearGradientBrush glow = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), Theme.Wash(24), Color.FromArgb(0, Theme.Wash(24)), LinearGradientMode.Vertical))
                g.FillRectangle(glow, 0, 0, Width, Height);
            using (GraphicsPath bp = Theme.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 22 * k))
            using (Pen bpen = new Pen(Theme.Wash(60), 1f)) g.DrawPath(bpen, bp);

            using (StringFormat cf = new StringFormat())
            using (StringFormat lf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush hb = new SolidBrush(Theme.Hint))
            {
                cf.Alignment = StringAlignment.Center;
                cf.LineAlignment = StringAlignment.Center;
                cf.Trimming = StringTrimming.EllipsisCharacter;
                cf.FormatFlags = StringFormatFlags.NoWrap;
                lf.Alignment = StringAlignment.Near;
                lf.LineAlignment = StringAlignment.Center;
                lf.FormatFlags = StringFormatFlags.NoWrap;

                RectangleF area = new RectangleF(0, padV, Width, rowH);
                if (logo != null && logo.Width > 0 && logo.Height > 0)
                {
                    // the logo, centred, as large as fits (never enlarged much beyond its own size, so it stays sharp)
                    float boxW = area.Width - 2 * 60 * k, boxH = area.Height - 2 * 4 * k;
                    float sc = Math.Min(Math.Min(boxW / logo.Width, boxH / logo.Height), 2f * k);
                    float lw = logo.Width * sc, lh = logo.Height * sc;
                    RectangleF dst = new RectangleF(area.X + (area.Width - lw) / 2f, area.Y + (area.Height - lh) / 2f, lw, lh);
                    InterpolationMode oldMode = g.InterpolationMode;
                    PixelOffsetMode oldOff = g.PixelOffsetMode;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    if (logoDark && logoGlow != null)
                    {
                        // a dark logo (black / deep colours) would vanish on the dark card: a thin white outline, made from white copies
                        // shifted a couple of pixels in 12 directions, lifts it off the card without a box behind it
                        float o = Math.Max(1.5f, 2.2f * k);
                        for (int a = 0; a < 12; a++)
                        {
                            double ang = a * Math.PI / 6.0;
                            g.DrawImage(logoGlow, new RectangleF(dst.X + (float)Math.Cos(ang) * o, dst.Y + (float)Math.Sin(ang) * o, dst.Width, dst.Height));
                        }
                    }
                    g.DrawImage(logo, dst);
                    g.InterpolationMode = oldMode;
                    g.PixelOffsetMode = oldOff;
                }
                else
                {
                    // no logo (yet): the game name, large, and under it what is happening to the logo
                    float nameH = hint != null ? area.Height * 0.64f : area.Height;
                    g.DrawString(gameName, itemFont, tb, new RectangleF(40 * k, area.Y, Width - 80 * k, nameH), cf);
                    if (hint != null)
                        g.DrawString(hint, hintFont, hb, new RectangleF(40 * k, area.Y + nameH, Width - 80 * k, area.Height * 0.2f), cf);
                }

                // footer: the spinner and the title, centred together
                RectangleF sr = SpinnerRect();
                using (Pen track = new Pen(Theme.Wash(50), 2.5f * k))
                using (Pen arc = new Pen(Theme.Accent, 2.5f * k))
                {
                    arc.StartCap = LineCap.Round;
                    arc.EndCap = LineCap.Round;
                    g.DrawEllipse(track, sr);
                    g.DrawArc(arc, sr, ((Environment.TickCount & 0x7FFFFFFF) % 900) * 0.4f, 110f);
                }
                g.DrawString(title, titleFont, mb, new RectangleF(sr.Right + 12 * k, padV + rowH, titleW + 24 * k, headerH), lf);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                anim.Dispose();
                itemFont.Dispose(); titleFont.Dispose(); iconFont.Dispose(); hintFont.Dispose();
                if (logo != null) { logo.Dispose(); logo = null; }
                if (logoGlow != null) { logoGlow.Dispose(); logoGlow = null; }
            }
            base.Dispose(disposing);
        }
    }

    interface IPadDialog { void PadPress(PadBtn b); }

    // Segmented selector (pill with 2-4 options).
    class SegControl : Control, IPadControl
    {
        public string[] Options = new string[0];
        public int Sel;
        public event EventHandler Changed;
        int hot = -1;

        public SegControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        void SetSel(int i)
        {
            if (i < 0 || i >= Options.Length || i == Sel) return;
            Sel = i;
            Invalidate();
            if (Changed != null) Changed(this, EventArgs.Empty);
        }

        public void PadKey(Keys k) { OnKeyDown(new KeyEventArgs(k)); }

        protected override bool IsInputKey(Keys k)
        {
            switch (k & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Enter:
                case Keys.Space:
                    return true;
            }
            return base.IsInputKey(k);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (Options.Length == 0) return;
            if (e.KeyCode == Keys.Left) { SetSel(Sel - 1); e.Handled = true; }
            else if (e.KeyCode == Keys.Right) { SetSel(Sel + 1); e.Handled = true; }
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { SetSel(Sel + 1 >= Options.Length ? 0 : Sel + 1); e.Handled = true; }
        }

        int Seg(Point p)
        {
            if (Options.Length == 0) return -1;
            int i = p.X * Options.Length / Math.Max(1, Width);
            return (i >= 0 && i < Options.Length) ? i : -1;
        }

        protected override void OnMouseMove(MouseEventArgs e) { int h = Seg(e.Location); if (h != hot) { hot = h; Invalidate(); } base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { hot = -1; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { Focus(); int i = Seg(e.Location); if (i >= 0) SetSel(i); base.OnMouseDown(e); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Theme.Round(r, Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(Theme.Bg)) g.FillPath(b, p);
                using (Pen pen = new Pen(Focused ? Theme.Accent : Theme.Wash(40), Focused ? 2.4f : 1f)) g.DrawPath(pen, p);
            }
            int n = Options.Length;
            if (n == 0) return;
            float sw = (Width - 4f) / n;
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                for (int i = 0; i < n; i++)
                {
                    RectangleF sr = new RectangleF(2 + i * sw, 2, sw, Height - 4);
                    if (i == Sel || i == hot)
                        using (GraphicsPath sp = Theme.Round(sr, sr.Height / 2f))
                        using (SolidBrush fb = new SolidBrush(i == Sel ? Theme.Accent : Theme.Surface2)) g.FillPath(fb, sp);
                    using (SolidBrush tb = new SolidBrush(i == Sel ? Theme.OnAccent : (i == hot ? Theme.Text : Theme.Muted)))
                        g.DrawString(Options[i], Font, tb, sr, sf);
                }
            }
        }
    }

    // Row of accent colour swatches; the first one follows the Windows accent colour.
    class SwatchControl : Control, IPadControl
    {
        public static readonly string[] Values = { "Wallpaper", "1877F2", "22D3EE", "3B82F6", "A78BFA", "F472B6", "F87171", "F97316", "34D399" };
        public int Sel = -1;
        public Color WallColor = Color.Empty;
        public event EventHandler Changed;
        int hot = -1;

        public SwatchControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        public Color Current { get { return Sel < 0 ? Theme.Accent : ColorAt(Sel); } }

        Color ColorAt(int i) { return i == 0 ? (WallColor.IsEmpty ? Color.FromArgb(24, 119, 242) : WallColor) : Theme.ParseColor(Values[i], Theme.Accent); }

        void SetSel(int i)
        {
            if (i < 0 || i >= Values.Length || i == Sel) return;
            Sel = i;
            Invalidate();
            if (Changed != null) Changed(this, EventArgs.Empty);
        }

        public void PadKey(Keys k) { OnKeyDown(new KeyEventArgs(k)); }

        protected override bool IsInputKey(Keys k)
        {
            switch (k & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Enter:
                case Keys.Space:
                    return true;
            }
            return base.IsInputKey(k);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left) { SetSel(Sel < 0 ? 0 : Sel - 1); e.Handled = true; }
            else if (e.KeyCode == Keys.Right) { SetSel(Sel < 0 ? 0 : Sel + 1); e.Handled = true; }
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { SetSel(Sel + 1 >= Values.Length ? 0 : Sel + 1); e.Handled = true; }
        }

        RectangleF Slot(int i)
        {
            int n = Values.Length;
            const float m = 6f;                         // room for the selection ring (it sticks out ~5 px)
            float d = Math.Max(8f, Height - 2f * m);
            float gap = Math.Max(0f, (Width - 2f * m - n * d) / (n - 1));
            return new RectangleF(m + i * (d + gap), m, d, d);
        }

        int Hit(Point p)
        {
            for (int i = 0; i < Values.Length; i++)
            {
                RectangleF r = Slot(i);
                r.Inflate(4f, 4f);
                if (r.Contains(p.X, p.Y)) return i;
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e) { int h = Hit(e.Location); if (h != hot) { hot = h; Invalidate(); } base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { hot = -1; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { Focus(); int i = Hit(e.Location); if (i >= 0) SetSel(i); base.OnMouseDown(e); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < Values.Length; i++)
            {
                RectangleF r = Slot(i);
                using (SolidBrush b = new SolidBrush(ColorAt(i))) g.FillEllipse(b, r);
                if (i == 0)
                {
                    // small "picture" icon: this swatch follows the background picture
                    float pw = r.Width * 0.52f, ph = r.Height * 0.40f, px = r.X + (r.Width - pw) / 2f, py = r.Y + (r.Height - ph) / 2f;
                    using (Pen wp = new Pen(Color.FromArgb(235, 255, 255, 255), 1.4f))
                    using (SolidBrush wb = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
                    {
                        g.DrawRectangle(wp, px, py, pw, ph);
                        g.FillEllipse(wb, px + pw * 0.15f, py + ph * 0.15f, ph * 0.28f, ph * 0.28f);
                        g.DrawLines(wp, new PointF[] { new PointF(px, py + ph), new PointF(px + pw * 0.42f, py + ph * 0.5f), new PointF(px + pw * 0.62f, py + ph * 0.75f), new PointF(px + pw * 0.8f, py + ph * 0.58f), new PointF(px + pw, py + ph) });
                    }
                }
                if (i == Sel)
                    using (Pen pen = new Pen(Theme.Text, Focused ? 3f : 2f)) g.DrawEllipse(pen, r.X - 3.5f, r.Y - 3.5f, r.Width + 7f, r.Height + 7f);
                else if (i == hot)
                    using (Pen pen = new Pen(Theme.Wash(130), 1.5f)) g.DrawEllipse(pen, r.X - 3f, r.Y - 3f, r.Width + 6f, r.Height + 6f);
            }
        }
    }

    class ToggleControl : Control, IPadControl
    {
        public bool On;
        public event EventHandler Changed;

        public ToggleControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        void Set(bool v)
        {
            if (v == On) return;
            On = v;
            Invalidate();
            if (Changed != null) Changed(this, EventArgs.Empty);
        }

        public void PadKey(Keys k) { OnKeyDown(new KeyEventArgs(k)); }

        protected override bool IsInputKey(Keys k)
        {
            switch (k & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Enter:
                case Keys.Space:
                    return true;
            }
            return base.IsInputKey(k);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left) { Set(false); e.Handled = true; }
            else if (e.KeyCode == Keys.Right) { Set(true); e.Handled = true; }
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { Set(!On); e.Handled = true; }
        }

        protected override void OnMouseDown(MouseEventArgs e) { Focus(); Set(!On); base.OnMouseDown(e); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // v2.40.1: clearer switch. Focus ring inset so it is not cut off, text colour on an ON (accent) track so it shows, raised grey track when OFF.
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (Focused) r.Inflate(-1.5f, -1.5f);
            using (GraphicsPath p = Theme.Round(r, r.Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(On ? Theme.Accent : Theme.Surface2)) g.FillPath(b, p);
                Color edge = Focused ? (On ? Theme.Text : Theme.Accent) : (On ? Theme.Accent : Theme.Wash(70));
                using (Pen pen = new Pen(edge, Focused ? 2.6f : 1f)) g.DrawPath(pen, p);
            }
            float d = Math.Max(6f, Height - 10f);
            float x = On ? Width - d - 5f : 5f;
            using (SolidBrush kb = new SolidBrush(On ? Theme.OnAccent : Theme.Muted)) g.FillEllipse(kb, x, (Height - d) / 2f, d, d);
        }
    }

    class SBtn : Control, IPadControl
    {
        public bool Primary;
        bool hot;
        bool down;

        public SBtn()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        public void PadKey(Keys k) { if (k == Keys.Enter) OnClick(EventArgs.Empty); }

        protected override bool IsInputKey(Keys k) { return (k & Keys.KeyCode) == Keys.Enter || (k & Keys.KeyCode) == Keys.Space || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { OnClick(EventArgs.Empty); e.Handled = true; } }
        protected override void OnMouseEnter(EventArgs e) { hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hot = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { Focus(); down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (Focused) r.Inflate(-1f, -1f);
            Color fill = Primary ? (hot || down || Focused ? Theme.Lighten(Theme.Accent, 0.3f) : Theme.Accent) : (down || hot || Focused ? Theme.Surface2 : Theme.Bg);
            using (GraphicsPath p = Theme.Round(r, Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                using (Pen pen = new Pen(Focused ? (Primary ? Theme.Text : Theme.Accent) : (Primary ? fill : Theme.Wash(40)), Focused ? 2.8f : 1f)) g.DrawPath(pen, p);
            }
            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Primary ? Theme.OnAccent : Theme.Text))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(Text, Font, tb, new RectangleF(0, 0, Width, Height), sf);
            }
        }
    }

    class InputPill : Control
    {
        public readonly TextBox Box = new TextBox();

        public InputPill()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Box.BorderStyle = BorderStyle.None;
            Box.BackColor = Theme.Bg;
            Box.ForeColor = Theme.Text;
            Controls.Add(Box);
            Box.GotFocus += delegate { Invalidate(); };
            Box.LostFocus += delegate { Invalidate(); };
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            int pad = Height / 2;
            Box.Left = pad;
            Box.Width = Math.Max(20, Width - pad * 2);
            Box.Top = Math.Max(0, (Height - Box.Height) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Theme.Round(r, Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(Theme.Bg)) g.FillPath(b, p);
                using (Pen pen = new Pen(Box.Focused ? Theme.Accent : Theme.Wash(40), Box.Focused ? 1.6f : 1f)) g.DrawPath(pen, p);
            }
        }
    }

    // Content area of the Settings window: paints its own labels, and is scrolled by moving its Top inside a clipping panel.
    class ScrollPane : Panel
    {
        public Action<Graphics> PaintContent;

        public ScrollPane()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Surface);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            if (PaintContent != null) PaintContent(e.Graphics);
        }
    }

    class SettingsForm : RevealForm, IPadDialog
    {
        class Lbl { public int Y; public int H; public string Text; public string Hint; public bool Header; public bool Grp; public int MaxW; }

        const int W = 640;
        readonly Settings cfg;
        readonly List<Lbl> lbls = new List<Lbl>();
        int cy = 16;
        int footY;
        Panel host;            // clips the scrolling content
        ScrollPane content;    // all rows live here
        int scrollY;
        SegControl segDisplay, segText, segDim, segAfter, segLayout, segGlyph, segMode;
        Lbl lblPadHint, lblIntroHint, lblExitHint;     // row texts that name controller buttons (follow the chosen glyph set)
        SwatchControl swAccent;
        ToggleControl tglPad, tglSound, tglDebug, tglTest, tglIntro, tglExit, tglHideLaunch, tglSteamGuard, tglScrim, tglFade, tglAuto, tglAutoUpd;
        InputPill key;
        SBtn btnShow, btnTest, btnPick, btnClear, btnSave, btnCancel, btnExit, btnSetup;
        SBtn btnUpdate, btnRollback;      // v2.29.0: Settings > UPDATES
        SBtn btnCoffee;                   // v2.31.0: Settings > ABOUT > Buy me a coffee
        Lbl updLbl, rbLbl;
        bool updBusy, updRetry;
        bool updCardArmed = true;        // v2.37.0: the update card is offered once per time Settings is opened (after the first successful check)
        bool updCardPending;             // a card is waiting for this window to be the active one
        Updater.Rel updCardRel;
        public bool ExitRequested;
        public bool RunSetupRequested;
        Label lblStatus;
        Bitmap thumb;
        string bgPick;
        Rectangle thumbRect;
        public bool BgChanged;

        // Hidden option (Intro video): shown only after the secret key / pad combo.
        readonly List<Control> grpCtrls = new List<Control>();
        int grpTop, grpH, contentDesign;
        bool grpShown;
        SBtn btnVid, btnVidClear;
        Lbl vidLbl;
        string vidPick;                       // null = unchanged, "" = cleared, otherwise the chosen file
        string typedKeys = "";
        int comboPos;
        int comboTick, typedTick;
        static readonly PadBtn[] PadCombo = new PadBtn[] { PadBtn.X, PadBtn.Y, PadBtn.B, PadBtn.A, PadBtn.X, PadBtn.Y, PadBtn.B, PadBtn.A };
        static readonly string[] VidExt = new string[] { ".mp4", ".m4v", ".mov", ".wmv", ".avi", ".mkv" };

        int S(int v) { return (int)Math.Round(v * Native.Dpi(this) / 96f); }

        void Head(string t)
        {
            if (lbls.Count > 0) cy += 10;   // breathing room above every section but the first
            lbls.Add(new Lbl { Y = cy, Text = t, Header = true });
            cy += 26;
        }

        void Row(string label, string hint, Control c, int cw, int ch, int rh)
        {
            if (hint != null && rh == 40) rh = 44;   // two text lines need a little more air than 40
            lbls.Add(new Lbl { Y = cy, H = rh, Text = label, Hint = hint, MaxW = W - 28 - cw - 12 - 28 });
            c.SetBounds(S(W - 28 - cw), S(cy + (rh - ch) / 2), S(cw), S(ch));
            content.Controls.Add(c);
            cy += rh;
        }

        static SegControl MakeSeg(string[] opts, int sel)
        {
            SegControl sg = new SegControl();
            sg.Options = opts;
            sg.Sel = Math.Max(0, Math.Min(opts.Length - 1, sel));
            return sg;
        }

        static SBtn MakeBtn(string text, bool primary)
        {
            SBtn b = new SBtn();
            b.Text = text;
            b.Primary = primary;
            return b;
        }

        public SettingsForm(Settings c)
        {
            cfg = c;
            Sfx.Warm();
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            Text = "";   // v2.28.1: no title text; the version is in the ABOUT section at the bottom of this window
            FormBorderStyle = FormBorderStyle.None; CardChrome = true;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;
            KeyPreview = true;

            host = new Panel();
            host.BackColor = Theme.Surface;
            content = new ScrollPane();
            content.PaintContent = PaintContent;
            host.Controls.Add(content);
            Controls.Add(host);

            int gSel = Glyphs.FromName(cfg.GlyphSet);
            Head("APPEARANCE");
            swAccent = new SwatchControl();
            swAccent.Sel = Array.FindIndex(SwatchControl.Values, v => string.Equals(v, cfg.Accent, StringComparison.OrdinalIgnoreCase));
            Row("Accent color", "The first swatch matches your background", swAccent, 300, 30, 40);
            segText = MakeSeg(new string[] { "Small", "Medium", "Large" }, cfg.TextSize == "Small" ? 0 : (cfg.TextSize == "Large" ? 2 : 1));
            Row("Text size", "Game names, header and menus", segText, 250, 30, 40);
            segMode = MakeSeg(new string[] { "Dark", "Light", "System" }, cfg.ColorMode == "Light" ? 1 : (cfg.ColorMode == "System" ? 2 : 0));
            Row("Color mode", "Dark, Light, or match Windows", segMode, 250, 30, 40);
            segLayout = MakeSeg(new string[] { "Immersive", "Compact" }, cfg.Layout == "Compact" ? 1 : 0);
            Row("Layout", "Compact shows more games at once", segLayout, 230, 30, 40);

            btnPick = MakeBtn("Choose\u2026", false);
            btnClear = MakeBtn("Clear", false);
            int rh = 60;
            lbls.Add(new Lbl { Y = cy, H = rh, Text = "Background", Hint = "A picture behind your games", MaxW = (W - 28 - 72 - 8 - 100) - 14 - 92 - 12 - 28 });
            int clearX = W - 28 - 72;
            int pickX = clearX - 8 - 100;
            thumbRect = new Rectangle(pickX - 14 - 92, cy + 4, 92, 52);
            btnPick.SetBounds(S(pickX), S(cy + (rh - 30) / 2), S(100), S(30));
            btnClear.SetBounds(S(clearX), S(cy + (rh - 30) / 2), S(72), S(30));
            content.Controls.Add(btnPick);
            content.Controls.Add(btnClear);
            cy += rh;
            segDim = MakeSeg(new string[] { "Light", "Medium", "Strong" }, cfg.BgDim);
            Row("Background dimming", "Keeps covers easy to see", segDim, 250, 30, 40);
            tglScrim = new ToggleControl();
            tglScrim.On = cfg.DimDialogs;
            Row("Dim behind menus", "Darkens the screen behind open menus", tglScrim, 48, 26, 40);
            tglFade = new ToggleControl();
            tglFade.On = cfg.FadeMenus;
            Row("Fade menus", "Menus and windows fade in and out", tglFade, 48, 26, 40);

            Head("SOUND AND INTRO");
            tglSound = new ToggleControl();
            tglSound.On = cfg.Sounds;
            Row("Interface sounds", "A soft tick as you move around", tglSound, 48, 26, 40);
            tglIntro = new ToggleControl();
            tglIntro.On = cfg.IntroEnabled;
            Row("Play intro video", IntroHint(gSel), tglIntro, 48, 26, 40);
            lblIntroHint = lbls[lbls.Count - 1];
            // Intro video row (always visible now; the old secret combo is no longer needed)
            grpTop = cy;
            btnVid = MakeBtn("Choose\u2026", false);
            btnVidClear = MakeBtn("Reset", false);
            vidLbl = new Lbl { Y = cy, H = 44, Text = "Intro video", Hint = VideoHint(cfg.IntroVideo), Grp = true, MaxW = pickX - 12 - 28 };
            lbls.Add(vidLbl);
            btnVid.SetBounds(S(pickX), S(cy + 7), S(100), S(30));
            btnVidClear.SetBounds(S(clearX), S(cy + 7), S(72), S(30));
            content.Controls.Add(btnVid);
            content.Controls.Add(btnVidClear);
            grpCtrls.Add(btnVid);
            grpCtrls.Add(btnVidClear);
            cy += 44;
            grpH = cy - grpTop;

            Head("CONTROLLER");
            tglPad = new ToggleControl();
            tglPad.On = cfg.Gamepad;
            Row("Game controller", PadHint(gSel), tglPad, 48, 26, 40);
            lblPadHint = lbls[lbls.Count - 1];
            segGlyph = MakeSeg((string[])Glyphs.Names.Clone(), gSel);
            Row("Button glyphs", "How controller buttons are shown", segGlyph, 330, 30, 40);

            Head("BEHAVIOR");
            segDisplay = MakeSeg(new string[] { "Windowed", "Fullscreen" }, cfg.DisplayMode == "Fullscreen" ? 1 : 0);
            Row("Display mode", "Fullscreen or windowed. F11 also switches", segDisplay, 230, 30, 40);
            segAfter = MakeSeg(new string[] { "Keep open", "Minimize", "Close" }, cfg.AfterLaunch == "Minimize" ? 1 : (cfg.AfterLaunch == "Close" ? 2 : 0));
            Row("After launching a game", "Minimize returns you here when the game closes", segAfter, 280, 30, 40);
            tglExit = new ToggleControl();
            tglExit.On = cfg.ExitCombo;
            Row("Exit game shortcut", Glyphs.ExitHint(gSel), tglExit, 48, 26, 40);
            lblExitHint = lbls[lbls.Count - 1];
            tglAuto = new ToggleControl();
            tglAuto.On = cfg.StartWithWindows;
            Row("Start with Windows", "Opens as soon as your desktop is ready", tglAuto, 48, 26, 40);

            Head("GAMES AND LAUNCHERS");
            tglHideLaunch = new ToggleControl();
            tglHideLaunch.On = cfg.HideLaunchers;
            Row("Hide launcher windows", "Keeps Steam, Epic and other launcher windows out of the way", tglHideLaunch, 48, 26, 40);
            tglSteamGuard = new ToggleControl();
            tglSteamGuard.On = cfg.BlockSteamInput;
            Row("Block Steam Input double presses", "Stops one button press from counting twice", tglSteamGuard, 48, 26, 40);

            Head("ARTWORK");
            key = new InputPill();
            key.Box.Text = cfg.ApiKey;
            key.Box.UseSystemPasswordChar = true;
            key.Box.Font = new Font("Segoe UI", 10f);
            btnShow = MakeBtn("Show", false);
            btnTest = MakeBtn("Test", false);
            lbls.Add(new Lbl { Y = cy, H = 44, Text = "SteamGridDB API key", Hint = "Needed to download cover art", MaxW = 190 });
            int tx = W - 28 - 64;
            int sx = tx - 8 - 60;
            int px = sx - 8 - 220;
            key.SetBounds(S(px), S(cy + 7), S(220), S(30));
            btnShow.SetBounds(S(sx), S(cy + 7), S(60), S(30));
            btnTest.SetBounds(S(tx), S(cy + 7), S(64), S(30));
            content.Controls.Add(key);
            key.Box.GotFocus += delegate
            {
                if (OskForm.TouchLast && Environment.TickCount - OskForm.LastClosed > 600) BeginInvoke(new MethodInvoker(EditKey));
            };
            content.Controls.Add(btnShow);
            content.Controls.Add(btnTest);
            cy += 44;

            LinkLabel link = new LinkLabel();
            link.Text = "Where do I get a key?";
            link.LinkColor = Theme.Accent;
            link.ActiveLinkColor = Theme.Text;
            link.VisitedLinkColor = Theme.Accent;
            link.AutoSize = true;
            link.Location = new Point(S(28), S(cy));
            link.LinkClicked += delegate
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("https://www.steamgriddb.com/profile/preferences/api");
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }
                catch { }
            };
            content.Controls.Add(link);
            lblStatus = new Label();
            lblStatus.ForeColor = Theme.Muted;
            lblStatus.AutoSize = false;
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            lblStatus.SetBounds(S(300), S(cy - 2), S(W - 28 - 300), S(24));
            content.Controls.Add(lblStatus);
            cy += 26;

            Head("SETUP");
            btnSetup = MakeBtn("Run\u2026", false);
            Row("Setup wizard", "Walk through the welcome setup again", btnSetup, 100, 30, 40);

            Head("TROUBLESHOOTING");
            tglTest = new ToggleControl();
            tglTest.On = cfg.TestLog;
            Row("Startup self-check", "Checks everything at start and writes a report to log.txt", tglTest, 48, 26, 40);
            tglDebug = new ToggleControl();
            tglDebug.On = cfg.Debug || cfg.Perf;
            Row("Detailed log", "Records every button and event in log.txt. Turn off when done", tglDebug, 48, 26, 40);

            Head("UPDATES");
            tglAutoUpd = new ToggleControl();   // v2.41.0
            tglAutoUpd.On = cfg.AutoUpdateCheck;
            Row("Check automatically", "Once a day at start-up via GitHub; a dot shows on Settings. Off: only when you open Settings", tglAutoUpd, 48, 26, 40);
            btnUpdate = MakeBtn("Update\u2026", true);
            Row("Updates", "Checking GitHub\u2026", btnUpdate, 100, 30, 44);
            updLbl = lbls[lbls.Count - 1];
            btnUpdate.Visible = false;   // only shown when there is a new release (or the check failed and can be retried)
            btnRollback = MakeBtn("Roll back\u2026", false);
            Row("Rollback", "Checking GitHub\u2026", btnRollback, 100, 30, 44);
            rbLbl = lbls[lbls.Count - 1];
            btnRollback.Visible = false;

            Head("ABOUT");
            btnCoffee = MakeBtn("Buy me a coffee", false);
            Row("GameLauncher", AppInfo.Full, btnCoffee, 150, 30, 44);

            grpShown = true;
            contentDesign = cy + 4;
            int footH = 60;
            Rectangle wa = Application.OpenForms.Count > 0 ? Screen.FromControl(Application.OpenForms[0]).WorkingArea : Screen.PrimaryScreen.WorkingArea;
            float scl = Native.Dpi(this) / 96f;
            int chrome = SystemInformation.CaptionHeight + 2 * SystemInformation.FixedFrameBorderSize.Height + 24;
            int availDesign = (int)((wa.Height - chrome) / scl);
            int viewDesign = Math.Min(contentDesign, Math.Max(200, availDesign - footH));   // shorter than the content = it scrolls
            host.SetBounds(1, 1, S(W) - 2, S(viewDesign) - 1);
            content.SetBounds(0, 0, S(W) - 2, S(contentDesign));
            footY = viewDesign + 13;
            Log.Debug("Settings: content " + contentDesign + " view " + viewDesign + " (dpi scale " + scl.ToString("0.00", CultureInfo.InvariantCulture) + ")");
            btnSave = MakeBtn("Save", true);
            btnCancel = MakeBtn("Discard", false);
            btnExit = MakeBtn("Exit launcher", false);
            btnExit.SetBounds(S(28), S(footY), S(132), S(34));
            btnSave.SetBounds(S(W - 28 - 96), S(footY), S(96), S(34));
            btnCancel.SetBounds(S(W - 28 - 96 - 8 - 88), S(footY), S(88), S(34));
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(btnExit);
            btnExit.Click += delegate { ExitRequested = true; DialogResult = DialogResult.Cancel; };
            ClientSize = new Size(S(W), S(viewDesign + footH));

            btnShow.Click += delegate
            {
                bool hidden = key.Box.UseSystemPasswordChar;
                key.Box.UseSystemPasswordChar = !hidden;
                btnShow.Text = hidden ? "Hide" : "Show";
            };
            btnTest.Click += delegate { TestKey(); };
            btnSetup.Click += delegate { RunSetupRequested = true; Sfx.Select(); Commit(); };
            btnUpdate.Click += delegate { OnUpdateClick(); };
            btnCoffee.Click += delegate { Sfx.Select(); OpenSupportPage(); };
            btnRollback.Click += delegate { Sfx.Select(); InstallRelease(Updater.Last != null ? Updater.Last.Previous : null, true); };
            Shown += delegate { BeginUpdateCheck(false); };
            btnPick.Click += delegate { PickBackground(); };
            btnVid.Click += delegate { PickVideo(); };
            btnVidClear.Click += delegate
            {
                vidPick = "";
                vidLbl.Hint = VideoHint("");
                content.Invalidate();
            };
            btnClear.Click += delegate
            {
                bgPick = "";
                BgChanged = true;
                LoadThumb(null);
                swAccent.WallColor = Color.Empty;
                swAccent.Invalidate();
                content.Invalidate();
            };
            btnSave.Click += delegate { Sfx.Select(); Commit(); };
            btnCancel.Click += delegate { Sfx.Back(); DialogResult = DialogResult.Cancel; };

            LoadThumb(string.IsNullOrEmpty(cfg.Background) ? null : Path.Combine(Paths.AppDir, cfg.Background));
            swAccent.WallColor = Backdrop.Dominant;
            ActiveControl = swAccent;
            Control[] focusables = { segDisplay, segMode, segText, segLayout, segDim, segAfter, swAccent, tglPad, segGlyph, tglSound, tglExit, tglAuto, tglHideLaunch, tglSteamGuard, tglIntro, tglScrim, tglFade, btnPick, btnClear, btnVid, btnVidClear, btnShow, btnTest, key.Box, btnSetup, tglAutoUpd, btnUpdate, btnRollback, tglTest, tglDebug, btnCoffee, btnSave, btnCancel, btnExit };
            foreach (Control fc in focusables) fc.GotFocus += delegate(object so, EventArgs ea) { Sfx.Tick(); EnsureVisible(so == key.Box ? key : so as Control); };
            foreach (SegControl sg in new SegControl[] { segDisplay, segText, segMode, segLayout, segDim, segAfter }) sg.Changed += delegate { Sfx.Tick(); };
            segGlyph.Changed += delegate { Sfx.Tick(); GlyphTexts(); };
            tglPad.Changed += delegate { Sfx.Tick(); };
            tglExit.Changed += delegate { Sfx.Tick(); };
            tglHideLaunch.Changed += delegate { Sfx.Tick(); };
            tglSteamGuard.Changed += delegate { Sfx.Tick(); };
            tglScrim.Changed += delegate { Sfx.Tick(); };
            tglFade.Changed += delegate { Sfx.Tick(); };
            tglAuto.Changed += delegate { Sfx.Tick(); };
            tglAutoUpd.Changed += delegate { Sfx.Tick(); };
            tglIntro.Changed += delegate { Sfx.Tick(); };
            tglDebug.Changed += delegate { Sfx.Tick(); };
            tglTest.Changed += delegate { Sfx.Tick(); };
            tglSound.Changed += delegate { Sfx.Enabled = tglSound.On; Sfx.Tick(); };   // hear it straight away; cancelling restores the saved value
            swAccent.Changed += delegate { Sfx.Tick(); content.Invalidate(); };
            segDim.Changed += delegate { content.Invalidate(); };
        }

        static string VideoHint(string file)
        {
            return string.IsNullOrEmpty(file) ? "Using the default intro. Choose your own, or Reset to come back" : "Your video: " + file + " (Reset = default intro)";
        }

        static string IntroHint(int st)
        {
            return "A short video when the launcher starts. Any key, click or " + Glyphs.Text("A", st) + " / " + Glyphs.Text("B", st) + " / " + Glyphs.Text("Start", st) + " skips it";
        }

        static string PadHint(int st)
        {
            return Glyphs.Text("A", st) + " launch, " + Glyphs.Text("X", st) + " favorite, " + Glyphs.Text("Start", st) + " menu, " + Glyphs.Text("Y", st) + " sort, " + Glyphs.Text("Back", st) + " settings";
        }

        // The glyph choice changed: the texts that name buttons and the hint line at the bottom follow it at once (nothing is saved until Save).
        void GlyphTexts()
        {
            int st = segGlyph.Sel;
            if (lblPadHint != null) lblPadHint.Hint = PadHint(st);
            if (lblIntroHint != null) lblIntroHint.Hint = IntroHint(st);
            if (lblExitHint != null) lblExitHint.Hint = Glyphs.ExitHint(st);
            content.Invalidate();
            Invalidate();
        }

        // Re-measures the window after the row was shown (same maths as the constructor).
        void ApplyHeights()
        {
            int footH = 60;
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            float scl = Native.Dpi(this) / 96f;
            int chrome = SystemInformation.CaptionHeight + 2 * SystemInformation.FixedFrameBorderSize.Height + 24;
            int availDesign = (int)((wa.Height - chrome) / scl);
            int viewDesign = Math.Min(contentDesign, Math.Max(200, availDesign - footH));
            host.SetBounds(1, 1, S(W) - 2, S(viewDesign) - 1);
            content.SetBounds(0, -scrollY, S(W) - 2, S(contentDesign));
            footY = viewDesign + 13;
            btnExit.SetBounds(S(28), S(footY), S(132), S(34));
            btnSave.SetBounds(S(W - 28 - 96), S(footY), S(96), S(34));
            btnCancel.SetBounds(S(W - 28 - 96 - 8 - 88), S(footY), S(88), S(34));
            ClientSize = new Size(S(W), S(viewDesign + footH));
        }

        // ---------------- updates (v2.29.0)

        void PostUi(MethodInvoker m)
        {
            try { BeginInvoke(m); }
            catch (Exception) { }   // the window is already gone
        }

        static string ShortErr(string s)
        {
            if (string.IsNullOrEmpty(s)) return "unknown error";
            s = s.Replace("\r", " ").Replace("\n", " ").Trim();
            return s.Length > 70 ? s.Substring(0, 67) + "..." : s;
        }

        // Reads the GitHub releases (cached for 10 minutes while the program runs), off the UI thread.
        void BeginUpdateCheck(bool force)
        {
            Updater.Result cached = Updater.Last;
            if (!force && cached != null && unchecked(Environment.TickCount - cached.Tick) < 600000) { ShowUpdateState(cached); return; }
            updRetry = false;
            updLbl.Text = "Updates";
            updLbl.Hint = "Checking GitHub\u2026";
            rbLbl.Hint = "Checking GitHub\u2026";
            btnUpdate.Visible = false;
            btnRollback.Visible = false;
            content.Invalidate();
            Thread t = new Thread(delegate()
            {
                Updater.Result r = Updater.Check();
                PostUi(delegate { ShowUpdateState(r); });
            });
            t.IsBackground = true;
            t.Name = "Update check";
            t.Start();
        }

        void ShowUpdateState(Updater.Result r)
        {
            if (IsDisposed || updBusy) return;
            if (r.Error != null)
            {
                updRetry = true;
                updLbl.Text = "Updates";
                updLbl.Hint = "Couldn't reach GitHub. Check your connection and try again";
                btnUpdate.Text = "Retry";
                btnUpdate.Primary = false;
                btnUpdate.Visible = true;
                rbLbl.Hint = "Needs a connection to GitHub";
                btnRollback.Visible = false;
            }
            else
            {
                updRetry = false;
                if (r.Latest != null)
                {
                    updLbl.Text = "New Update";
                    updLbl.Hint = r.Latest.Tag + " is available (you have v" + AppInfo.Version + ")";
                    btnUpdate.Text = "Update\u2026";
                    btnUpdate.Primary = true;
                    btnUpdate.Visible = true;
                }
                else
                {
                    updLbl.Text = "Updates";
                    updLbl.Hint = "You're up to date (v" + AppInfo.Version + ")";
                    btnUpdate.Visible = false;
                }
                if (r.Previous != null)
                {
                    rbLbl.Hint = "Go back to " + r.Previous.Tag;
                    btnRollback.Visible = true;
                }
                else
                {
                    rbLbl.Hint = "No earlier release to go back to";
                    btnRollback.Visible = false;
                }
            }
            btnUpdate.Invalidate();
            content.Invalidate();
            // v2.37.0: a newer release: tell the person once, unless they asked not to be reminded about exactly this version
            if (r.Error == null && updCardArmed)
            {
                updCardArmed = false;
                if (r.Latest != null && !string.Equals(r.Latest.Tag, cfg.SkipUpdate, StringComparison.OrdinalIgnoreCase))
                {
                    updCardRel = r.Latest;
                    updCardPending = true;
                    ScheduleUpdateCard(450);   // after Settings has finished fading in
                }
                else if (r.Latest != null) Log.Write("Update card: " + r.Latest.Tag + " is available (reminders for it are off)");
            }
        }

        void ScheduleUpdateCard(int ms)
        {
            WinTimer t = new WinTimer();
            t.Interval = ms;
            t.Tick += delegate
            {
                t.Stop();
                t.Dispose();
                TryShowUpdateCard();
            };
            t.Start();
        }

        // Settings must be the active window (not busy with another dialog, a file picker or the on-screen keyboard); otherwise the card waits and is
        // offered when Settings is active again (OnActivated).
        void TryShowUpdateCard()
        {
            if (!updCardPending || IsDisposed || !IsHandleCreated || updBusy) return;
            if (!Visible || Form.ActiveForm != this) return;
            Updater.Rel rel = updCardRel;
            updCardPending = false;
            updCardRel = null;
            if (rel == null) return;
            bool update, stopReminders;
            Log.Write("Update card: " + rel.Tag + " is available (you have v" + AppInfo.Version + ")");
            UpdateCardForm.Ask(this, rel.Tag, "v" + AppInfo.Version, out update, out stopReminders);
            if (IsDisposed) return;
            if (update)
            {
                Log.Write("Update card: Update chosen");
                try { btnUpdate.Focus(); }   // brings the UPDATES row into view so the download progress can be seen
                catch (Exception) { }
                InstallRelease(rel, false, true);
            }
            else
            {
                Log.Write("Update card: Not Now" + (stopReminders ? ", no more reminders for " + rel.Tag : ""));
                if (stopReminders)
                {
                    cfg.SkipUpdate = rel.Tag;
                    cfg.Save();   // at once, so it holds even if Settings is discarded
                }
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (updCardPending && !IsDisposed) ScheduleUpdateCard(300);
        }

        void OnUpdateClick()
        {
            if (updBusy) return;
            Sfx.Select();
            Updater.Result r = Updater.Last;
            if (updRetry || r == null || r.Latest == null) { BeginUpdateCheck(true); return; }
            InstallRelease(r.Latest, false);
        }

        // Yes / No first. Then: download (with a percentage in the row), swap the exe, restart. Nothing but the exe is touched.
        void InstallRelease(Updater.Rel rel, bool rollback) { InstallRelease(rel, rollback, false); }

        // confirmed = the person already said Update on the update card: no second Yes / No.
        void InstallRelease(Updater.Rel rel, bool rollback, bool confirmed)
        {
            if (updBusy || rel == null) return;
            string head = rollback ? "Roll back to " + rel.Tag + "?" : "Update to " + rel.Tag + "?";
            string body = (rollback ? "This replaces your current v" + AppInfo.Version + " with the older " + rel.Tag + ". " : "This replaces v" + AppInfo.Version + " with " + rel.Tag + ". ")
                + "GameLauncher restarts afterwards. Your games, settings and artwork stay as they are.";
            if (!confirmed && !ConfirmForm.Ask(this, rollback ? "Roll back" : "Update", head, body, "Yes", "No")) return;
            Lbl target = rollback ? rbLbl : updLbl;
            updBusy = true;
            btnUpdate.Enabled = false;
            btnRollback.Enabled = false;
            target.Hint = "Downloading\u2026 0%";
            content.Invalidate();
            Log.Write((rollback ? "Rollback" : "Update") + " to " + rel.Tag + " confirmed, downloading");
            Thread t = new Thread(delegate()
            {
                string err;
                string file = Updater.Download(rel, delegate { return IsDisposed; },
                    delegate(int pct) { PostUi(delegate { if (!IsDisposed) { target.Hint = "Downloading\u2026 " + pct + "%"; content.Invalidate(); } }); }, out err);
                PostUi(delegate { FinishInstall(file, err, rel, rollback, target); });
            });
            t.IsBackground = true;
            t.Name = "Update download";
            t.Start();
        }

        void FinishInstall(string file, string err, Updater.Rel rel, bool rollback, Lbl target)
        {
            if (IsDisposed) return;
            string what = rollback ? "Rollback" : "Update";
            if (file != null && !Updater.Install(file, out err))
            {
                try { File.Delete(file); } catch (Exception) { }
                file = null;
            }
            if (file == null)
            {
                Log.Write(what + " to " + rel.Tag + " failed: " + err);
                updBusy = false;
                btnUpdate.Enabled = true;
                btnRollback.Enabled = true;
                target.Hint = what + " failed: " + ShortErr(err);
                content.Invalidate();
                return;
            }
            Log.Write(what + " installed: v" + AppInfo.Version + " -> " + rel.Tag + ", restarting");
            Updater.RestartSoon();
            ExitRequested = true;   // the launcher closes now; the new copy starts a few seconds later
            DialogResult = DialogResult.Cancel;
        }

        // Collapses / expands the hidden row by sliding everything below it.
        void SetGroup(bool show)
        {
            if (show == grpShown) return;
            grpShown = show;
            int d = show ? grpH : -grpH;
            foreach (Control c in content.Controls)
            {
                if (grpCtrls.Contains(c)) { c.Visible = show; continue; }
                if (show ? c.Top >= S(grpTop) : c.Top >= S(grpTop + grpH)) c.Top += S(d);
            }
            foreach (Lbl l in lbls)
            {
                if (l.Grp) continue;
                if (show ? l.Y >= grpTop : l.Y >= grpTop + grpH) l.Y += d;
            }
            cy += d;
        }

        void RevealGroup()
        {
            if (grpShown) return;
            SetGroup(true);
            contentDesign = cy + 4;
            ApplyHeights();
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            Left = Math.Max(wa.Left, Math.Min(Left, wa.Right - Width));
            Top = Math.Max(wa.Top, Math.Min(Top, wa.Bottom - Height));
            Log.Write("Settings: hidden option unlocked (intro video)");
            Sfx.Select();
            EnsureVisible(btnVid);
            content.Invalidate();
            Invalidate();
        }

        // Pad combo X Y B A X Y B A. While it is in progress the buttons are swallowed (B must not close, A must not toggle);
        // any other button resets it and works normally.
        bool ComboStep(PadBtn b)
        {
            int nowT = Environment.TickCount;
            if (comboPos > 0 && unchecked(nowT - comboTick) > 2500) comboPos = 0;   // a stale half-entered combo must not swallow Y / B / A later
            comboTick = nowT;
            if (b == PadCombo[comboPos])
            {
                comboPos++;
                if (comboPos >= PadCombo.Length) { comboPos = 0; RevealGroup(); }
                return true;
            }
            comboPos = (b == PadCombo[0]) ? 1 : 0;
            return b == PadCombo[0];
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (grpShown || key.Box.Focused) return;
            if (e.Control || e.Alt) return;                 // Ctrl+S, Alt+D ... are not part of the combo
            int nowK = Environment.TickCount;
            if (typedKeys.Length > 0 && unchecked(nowK - typedTick) > 2500) typedKeys = "";
            typedTick = nowK;
            char ch = '\0';
            if (e.KeyCode == Keys.A) ch = 'A';
            else if (e.KeyCode == Keys.W) ch = 'W';
            else if (e.KeyCode == Keys.D) ch = 'D';
            else if (e.KeyCode == Keys.S) ch = 'S';
            if (ch == '\0')
            {
                if (e.KeyCode != Keys.ShiftKey && e.KeyCode != Keys.ControlKey && e.KeyCode != Keys.Menu) typedKeys = "";
                return;
            }
            typedKeys += ch;
            if (typedKeys.Length > 8) typedKeys = typedKeys.Substring(typedKeys.Length - 8);
            if (typedKeys == "AWDSAWDS") { typedKeys = ""; RevealGroup(); }
        }

        void PickVideo()
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Choose an intro video";
                d.Filter = "Videos|*.mp4;*.m4v;*.mov;*.wmv;*.avi;*.mkv|All files|*.*";
                if (d.ShowDialog(this) != DialogResult.OK) return;
                vidPick = d.FileName;
                tglIntro.On = true;
                vidLbl.Hint = VideoHint(Path.GetFileName(d.FileName));
                content.Invalidate();
            }
        }

        void LoadThumb(string path)
        {
            if (thumb != null) { thumb.Dispose(); thumb = null; }
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                using (Image i = Image.FromFile(path))
                {
                    Bitmap t = new Bitmap(184, 104);
                    using (Graphics g = Graphics.FromImage(t))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.Clear(Theme.Bg);
                        float da = 184f / 104f, sa = i.Width / (float)i.Height;
                        RectangleF r;
                        if (sa > da) { float w = i.Height * da; r = new RectangleF((i.Width - w) / 2f, 0, w, i.Height); }
                        else { float h = i.Width / da; r = new RectangleF(0, (i.Height - h) / 2f, i.Width, h); }
                        g.DrawImage(i, new RectangleF(0, 0, 184, 104), r, GraphicsUnit.Pixel);
                    }
                    thumb = t;
                }
            }
            catch (Exception ex) { Log.Write("Thumbnail failed: " + ex.Message); }
        }

        void PickBackground()
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Choose a background image";
                d.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files|*.*";
                if (d.ShowDialog(this) != DialogResult.OK) return;
                bgPick = d.FileName;
                BgChanged = true;
                LoadThumb(bgPick);
                swAccent.WallColor = Backdrop.DominantOfFile(bgPick);
                swAccent.Invalidate();
                content.Invalidate();
            }
        }

        void Commit()
        {
            cfg.DisplayMode = segDisplay.Sel == 1 ? "Fullscreen" : "Windowed";
            cfg.TextSize = segText.Sel == 0 ? "Small" : (segText.Sel == 2 ? "Large" : "Medium");
            cfg.ColorMode = segMode.Sel == 1 ? "Light" : (segMode.Sel == 2 ? "System" : "Dark");
            cfg.Layout = segLayout.Sel == 1 ? "Compact" : "Immersive";
            cfg.BgDim = segDim.Sel;
            if (swAccent.Sel >= 0) cfg.Accent = SwatchControl.Values[swAccent.Sel];
            cfg.AfterLaunch = segAfter.Sel == 1 ? "Minimize" : (segAfter.Sel == 2 ? "Close" : "Stay");
            cfg.Gamepad = tglPad.On;
            cfg.GlyphSet = Glyphs.NameOf(segGlyph.Sel);
            cfg.Sounds = tglSound.On;
            cfg.ExitCombo = tglExit.On;
            cfg.HideLaunchers = tglHideLaunch.On;
            cfg.BlockSteamInput = tglSteamGuard.On;
            cfg.DimDialogs = tglScrim.On;
            cfg.FadeMenus = tglFade.On;
            cfg.StartWithWindows = tglAuto.On;
            cfg.AutoUpdateCheck = tglAutoUpd.On;
            RevealForm.FadeEnabled = cfg.FadeMenus;   // so this window itself already closes the way you chose
            cfg.IntroEnabled = tglIntro.On;
            cfg.Perf = tglDebug.On;
            cfg.Debug = tglDebug.On;
            cfg.TestLog = tglTest.On;
            cfg.ApiKey = key.Box.Text.Trim();
            if (bgPick != null)
            {
                try
                {
                    if (bgPick.Length == 0) cfg.Background = "";
                    else
                    {
                        string dest = Path.Combine(Paths.AppDir, "background" + Path.GetExtension(bgPick).ToLowerInvariant());
                        if (!string.Equals(Path.GetFullPath(bgPick), Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
                        {
                            foreach (string old in Directory.GetFiles(Paths.AppDir, "background.*")) File.Delete(old);
                            File.Copy(bgPick, dest, true);
                        }
                        cfg.Background = Path.GetFileName(dest);
                    }
                }
                catch (Exception ex) { Log.Write("Background copy failed: " + ex.Message); }
            }
            if (vidPick != null)
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    if (vidPick.Length == 0)
                    {
                        foreach (string x in VidExt) { string old = Path.Combine(Paths.AppDir, "intro_custom" + x); if (File.Exists(old)) File.Delete(old); }
                        cfg.IntroVideo = "";
                        Log.Write("Intro video reset to the default");
                    }
                    else
                    {
                        string dest = Path.Combine(Paths.AppDir, "intro_custom" + Path.GetExtension(vidPick).ToLowerInvariant());
                        if (!string.Equals(Path.GetFullPath(vidPick), Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
                        {
                            foreach (string x in VidExt) { string old = Path.Combine(Paths.AppDir, "intro_custom" + x); if (File.Exists(old)) File.Delete(old); }
                            File.Copy(vidPick, dest, true);
                        }
                        cfg.IntroVideo = Path.GetFileName(dest);
                        Log.Write("Intro video set: " + cfg.IntroVideo);
                    }
                }
                catch (Exception ex) { Log.Write("Intro video copy failed: " + ex.Message); }
                Cursor = Cursors.Default;
            }
            DialogResult = DialogResult.OK;
        }

        public void PadPress(PadBtn b)
        {
            if (!grpShown && ComboStep(b)) return;
            switch (b)
            {
                case PadBtn.Up: SelectNextControl(ActiveControl, false, true, true, true); break;
                case PadBtn.Down: SelectNextControl(ActiveControl, true, true, true, true); break;
                case PadBtn.Left: PadTo(Keys.Left); break;
                case PadBtn.Right: PadTo(Keys.Right); break;
                case PadBtn.A:
                    if (ActiveControl == key.Box) EditKey();
                    else PadTo(Keys.Enter);
                    break;
                case PadBtn.B: Sfx.Back(); Commit(); break;      // leaving with B saves
                case PadBtn.Start: Commit(); break;
            }
        }

        void EditKey()
        {
            string t = OskForm.Ask(this, "SteamGridDB API key", "Type it, or paste it with the Paste key", key.Box.Text, false);
            if (t != null) key.Box.Text = t.Trim();
        }

        void PadTo(Keys k)
        {
            IPadControl pc = ActiveControl as IPadControl;
            if (pc != null) pc.PadKey(k);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { Sfx.Back(); Commit(); return true; }      // leaving with Esc saves
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.StyleWindow(this);
        }

        void SetScroll(int px)
        {
            int max = Math.Max(0, content.Height - host.Height);
            px = Math.Max(0, Math.Min(max, px));
            if (px == scrollY) return;
            scrollY = px;
            content.Top = -scrollY;
            content.Invalidate();
        }

        // v2.31.0: opens the Ko-fi page in the default browser. The address is never drawn in the window.
        void OpenSupportPage()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(AppInfo.SupportUrl);
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex) { Log.Write("Support page did not open: " + ex.Message); }
        }

        // Keeps the focused control (pad, Tab or mouse) inside the visible part of the window.
        void EnsureVisible(Control c)
        {
            if (c == null || c.Parent != content) return;
            if (c == btnCoffee) { SetScroll(content.Height); return; }      // last stop: show the whole ABOUT section down to the end
            int pad = S(10);
            if (c.Top - pad < scrollY) SetScroll(c.Top - pad - S(26));      // also reveals the section header above it
            else if (c.Bottom + pad > scrollY + host.Height) SetScroll(c.Bottom + pad - host.Height);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            SetScroll(scrollY - (int)(e.Delta / 120f * S(64)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float sc = Native.Dpi(this) / 96f;
            using (Pen line = new Pen(Theme.Wash(34), 1f)) g.DrawLine(line, 1, host.Bottom, ClientSize.Width - 1, host.Bottom);
            using (Font sf = new Font("Segoe UI", 8.5f))
            using (Font gkf = new Font("Segoe UI Semibold", 8f))
                Glyphs.DrawHint(g, "Esc / B  Save and close", sf, gkf, Theme.Hint, 184 * sc, (footY + 17) * sc, sc, segGlyph != null ? segGlyph.Sel : Glyphs.Style);
        }

        // Labels, section headers, the background preview and the scroll indicator (drawn inside the scrolling content).
        void PaintContent(Graphics g)
        {
            float sc = Native.Dpi(this) / 96f;
            using (Font hf = new Font("Segoe UI Semibold", 8f))
            using (Font lf = new Font("Segoe UI", 10f))
            using (Font sf = new Font("Segoe UI", 8.5f))
            using (SolidBrush ab = new SolidBrush(Theme.Accent))
            using (SolidBrush xb = new SolidBrush(Theme.Text))
            using (SolidBrush db = new SolidBrush(Theme.Hint))
            using (Pen line = new Pen(Theme.Wash(34), 1f))
            using (StringFormat hintFmt = new StringFormat())
            {
                hintFmt.FormatFlags = StringFormatFlags.NoWrap;
                hintFmt.Trimming = StringTrimming.EllipsisCharacter;   // a long hint is cut with \u2026 instead of running under the control
                foreach (Lbl l in lbls)
                {
                    if (l.Grp && !grpShown) continue;
                    if (l.Header)
                    {
                        g.DrawString(l.Text, hf, ab, 28 * sc, (l.Y + 4) * sc);
                        g.DrawLine(line, 28 * sc, (l.Y + 22) * sc, (W - 28) * sc, (l.Y + 22) * sc);
                        continue;
                    }
                    float ty = l.Hint == null ? l.Y + (l.H - 20) / 2f : l.Y + (l.H >= 58 ? 10 : (l.H >= 44 ? 5 : 3));
                    g.DrawString(l.Text, lf, xb, 28 * sc, ty * sc);
                    if (l.Hint != null) g.DrawString(l.Hint, sf, db, new RectangleF(28 * sc, (ty + 19) * sc, (l.MaxW > 0 ? l.MaxW : W - 56) * sc, 22 * sc), hintFmt);
                }
            }
            RectangleF tr = new RectangleF(thumbRect.X * sc, thumbRect.Y * sc, thumbRect.Width * sc, thumbRect.Height * sc);
            using (GraphicsPath tp = Theme.Round(tr, 6 * sc))
            {
                if (thumb != null)
                {
                    g.SetClip(tp);
                    g.DrawImage(thumb, tr);
                    g.ResetClip();
                }
                else
                {
                    g.SetClip(tp);
                    Backdrop.DrawAccent(g, Rectangle.Round(tr), swAccent.Current, segDim.Sel);
                    g.ResetClip();
                    using (StringFormat cf = new StringFormat())
                    using (Font nf = new Font("Segoe UI", 8.5f))
                    using (SolidBrush db2 = new SolidBrush(Theme.Text))
                    {
                        cf.Alignment = StringAlignment.Center;
                        cf.LineAlignment = StringAlignment.Center;
                        g.DrawString("Accent color", nf, db2, tr, cf);
                    }
                }
                using (Pen bp = new Pen(Theme.Wash(50), 1f)) g.DrawPath(bp, tp);
            }
            if (content.Height > host.Height)
            {
                float h = content.Height, vh = host.Height, barH = Math.Max(28 * sc, vh * vh / h);
                float barY = scrollY + (vh - barH) * (scrollY / (h - vh));
                using (GraphicsPath bp2 = Theme.Round(new RectangleF(content.Width - 9 * sc, barY + 4 * sc, 4 * sc, barH - 8 * sc), 2 * sc))
                using (SolidBrush sb = new SolidBrush(Theme.Wash(100))) g.FillPath(sb, bp2);
            }
        }

        void TestKey()
        {
            string k = key.Box.Text.Trim();
            if (k.Length == 0) { SetStatus("Enter a key first.", Theme.Muted); return; }
            btnTest.Enabled = false;
            SetStatus("Testing\u2026", Theme.Muted);
            ThreadPool.QueueUserWorkItem(delegate
            {
                HttpStatusCode st;
                string json = Sgdb.GetJson("https://www.steamgriddb.com/api/v2/search/autocomplete/portal", k, out st);
                string msg;
                Color col;
                if (json != null) { msg = "The key works."; col = Theme.Accent; }
                else if ((int)st == 401 || (int)st == 403) { msg = "SteamGridDB rejected this key."; col = Theme.Bad; }
                else { msg = "Couldn't reach SteamGridDB."; col = Theme.Warn; }
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        SetStatus(msg, col);
                        btnTest.Enabled = true;
                    }));
                }
                catch { }
            });
        }

        void SetStatus(string text, Color c)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = c;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && thumb != null) { thumb.Dispose(); thumb = null; }
            base.Dispose(disposing);
        }
    }

    // Copies the picked background picture / intro video next to the exe (same rules as Settings) for the setup wizard.
    static class SetupMedia
    {
        static readonly string[] VidExt = new string[] { ".mp4", ".m4v", ".mov", ".wmv", ".avi", ".mkv" };

        // pick: null = unchanged, "" = none, otherwise the chosen file
        public static void ApplyBackground(Settings cfg, string pick)
        {
            if (pick == null) return;
            try
            {
                if (pick.Length == 0) { cfg.Background = ""; return; }
                string dest = Path.Combine(Paths.AppDir, "background" + Path.GetExtension(pick).ToLowerInvariant());
                if (!string.Equals(Path.GetFullPath(pick), Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
                {
                    foreach (string old in Directory.GetFiles(Paths.AppDir, "background.*")) File.Delete(old);
                    File.Copy(pick, dest, true);
                }
                cfg.Background = Path.GetFileName(dest);
            }
            catch (Exception ex) { Log.Write("Background copy failed: " + ex.Message); }
        }

        // pick: null = unchanged, "" = back to the default intro, otherwise the chosen file
        public static void ApplyVideo(Settings cfg, string pick)
        {
            if (pick == null) return;
            try
            {
                if (pick.Length == 0)
                {
                    foreach (string x in VidExt) { string old = Path.Combine(Paths.AppDir, "intro_custom" + x); if (File.Exists(old)) File.Delete(old); }
                    cfg.IntroVideo = "";
                    Log.Write("Intro video reset to the default");
                    return;
                }
                string dest = Path.Combine(Paths.AppDir, "intro_custom" + Path.GetExtension(pick).ToLowerInvariant());
                if (!string.Equals(Path.GetFullPath(pick), Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
                {
                    foreach (string x in VidExt) { string old = Path.Combine(Paths.AppDir, "intro_custom" + x); if (File.Exists(old)) File.Delete(old); }
                    File.Copy(pick, dest, true);
                }
                cfg.IntroVideo = Path.GetFileName(dest);
                Log.Write("Intro video set: " + cfg.IntroVideo);
            }
            catch (Exception ex) { Log.Write("Intro video copy failed: " + ex.Message); }
        }
    }

    // Small live preview for the setup wizard: the background (your picture, or the accent-colour background when there is none) with a few sample tiles.
    class SetupPreview : Control
    {
        public Color Accent = Theme.Accent;
        public int Dim = 1;
        public int GlyphStyle = -1;      // 0 or more: also show a sample controller hint bar in that glyph set (wizard page 4)
        Bitmap pic;

        public SetupPreview()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void SetPicture(string path)
        {
            if (pic != null) { pic.Dispose(); pic = null; }
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                try
                {
                    using (Image i = Image.FromFile(path))
                    {
                        float k = Math.Min(1f, 800f / i.Width);
                        pic = new Bitmap(i, Math.Max(1, (int)(i.Width * k)), Math.Max(1, (int)(i.Height * k)));
                    }
                }
                catch (Exception ex) { Log.Write("Preview picture failed: " + ex.Message); pic = null; }
            }
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && pic != null) { pic.Dispose(); pic = null; }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Surface);
            if (Width < 8 || Height < 8) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = Native.Dpi(this) / 96f;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Theme.Round(r, 10 * k))
            {
                g.SetClip(p);
                Rectangle ri = new Rectangle(0, 0, Width, Height);
                if (pic != null)
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    float da = Width / (float)Height, sa = pic.Width / (float)pic.Height;
                    RectangleF sr;
                    if (sa > da) { float w = pic.Height * da; sr = new RectangleF((pic.Width - w) / 2f, 0, w, pic.Height); }
                    else { float h = pic.Width / da; sr = new RectangleF(0, (pic.Height - h) / 2f, pic.Width, h); }
                    g.DrawImage(pic, new RectangleF(0, 0, Width, Height), sr, GraphicsUnit.Pixel);
                    int a = Dim <= 0 ? 140 : (Dim == 1 ? 188 : 226);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(a, Theme.Bg))) g.FillRectangle(b, ri);
                }
                else Backdrop.DrawAccent(g, ri, Accent, Dim);

                // a row of sample capsule tiles, the middle one selected
                bool gl = GlyphStyle >= 0;
                int n = 9;
                float th = Height * (gl ? 0.40f : 0.60f), tw = th * 0.72f, gap = 12 * k;
                float total = n * tw + (n - 1) * gap;
                float x0 = (Width - total) / 2f, y0 = gl ? 10 * k : (Height - th) / 2f;
                for (int i = 0; i < n; i++)
                {
                    RectangleF tr = new RectangleF(x0 + i * (tw + gap), y0, tw, th);
                    bool sel = i == n / 2;
                    if (sel) tr.Inflate(tw * 0.12f, th * 0.12f);
                    using (GraphicsPath tp = Theme.Round(tr, 5 * k))
                    {
                        using (SolidBrush tb = new SolidBrush(Color.FromArgb(sel ? 235 : 165, Theme.Surface2))) g.FillPath(tb, tp);
                        if (sel)
                        {
                            using (Pen glow = new Pen(Color.FromArgb(70, Accent), 7f * k)) g.DrawPath(glow, tp);
                            using (Pen bp = new Pen(Accent, 2.4f * k)) g.DrawPath(bp, tp);
                        }
                        else using (Pen bp = new Pen(Theme.Wash(28), 1f)) g.DrawPath(bp, tp);
                    }
                }
                if (gl)
                {
                    // a sample of the controller hint bar, in the glyph set being chosen
                    using (Font lf = new Font("Segoe UI", 8.5f))
                    using (Font kf = new Font("Segoe UI Semibold", 8f))
                    {
                        string hint = "A  Select     B  Back     X  Favorite     Y  Sort     LB / RB  Tabs";
                        float hw = Glyphs.MeasureHint(g, hint, lf, kf, k, GlyphStyle);
                        float bh = 30 * k, bw = hw + 40 * k;
                        RectangleF br = new RectangleF(Math.Max(6 * k, Width - 12 * k - bw), Height - 8 * k - bh, bw, bh);
                        using (GraphicsPath bgp = Theme.Round(br, bh / 2f))
                        using (SolidBrush bgb = new SolidBrush(Color.FromArgb(240, Theme.Surface))) g.FillPath(bgb, bgp);
                        Glyphs.DrawHint(g, hint, lf, kf, Theme.Muted, br.X + 20 * k, br.Y + bh / 2f, k, GlyphStyle);
                    }
                }
                g.ResetClip();
                using (Pen bd = new Pen(Theme.Wash(50), 1f)) g.DrawPath(bd, p);
            }
        }
    }

    // First-run setup (also: Settings > Setup wizard > Run). A few short pages for what most people want to set at the start.
    // Mouse, keyboard and pad all work. Nothing is written to config.ini until Finish; Skip / Esc on the first page changes nothing.
    class SetupForm : RevealForm, IPadDialog
    {
        const int W = 620;
        const int PW = W - 56;      // width of a page
        const int RowH = 54;
        const int PageH = 262;
        readonly Settings cfg;
        readonly bool rerun;
        readonly List<Panel> pages = new List<Panel>();
        readonly List<Control> firstFocus = new List<Control>();
        readonly string[] titles = { "Welcome", "Cover art", "Background and menus", "Sound, intro and controller", "Behavior", "Games, launchers and updates", "All set" };
        readonly string[] subs = {
            "Let's make the launcher yours. It takes a minute.",
            "Game covers come from SteamGridDB.",
            "What sits behind your games, and how menus and windows appear.",
            "Interface sounds, the start-up video, your controller and how its buttons look.",
            "What happens when you start a game.",
            "Keep launcher windows out of the way, avoid doubled button presses and hear about new versions.",
            "Here is what you picked."
        };
        int page = -1;
        int H, pageTop;
        Font fNorm, fSmall, fTitle, fSub, fKey;
        Color origAccent;
        SetupPreview preview;
        SwatchControl swAccent;
        SegControl segText, segLayout, segDim, segDisplay, segAfter, segGlyph;
        ToggleControl tglSound, tglIntro, tglPad, tglExit, tglAdd, tglHide, tglGuard, tglDimW, tglFadeW, tglAutoW, tglUpdW;
        InputPill key;
        SBtn btnShow, btnTest, btnPick, btnClear, btnVid, btnVidClear, btnSkip, btnBack, btnNext;
        Label lblStatus, lblSummary, lblVid, lblExitHint, lblSetNote;
        LinkLabel link;
        string bgPick;      // null = unchanged, "" = none, otherwise the chosen file
        string vidPick;     // null = unchanged, "" = default intro, otherwise the chosen file
        public bool BgChanged;
        public bool AddGamesAfter;

        int S(int v) { return (int)Math.Round(v * Native.Dpi(this) / 96f); }

        static SegControl MakeSeg(string[] opts, int sel)
        {
            SegControl sg = new SegControl();
            sg.Options = opts;
            sg.Sel = Math.Max(0, Math.Min(opts.Length - 1, sel));
            return sg;
        }

        static SBtn MakeBtn(string text, bool primary)
        {
            SBtn b = new SBtn();
            b.Text = text;
            b.Primary = primary;
            return b;
        }

        static string VideoHint(string file)
        {
            return string.IsNullOrEmpty(file) ? "Using the default intro. Choose your own, or Reset to come back" : "Your video: " + file + " (Reset = default intro)";
        }

        Panel NewPage()
        {
            Panel p = new Panel();
            p.BackColor = Theme.Surface;
            p.SetBounds(S(28), S(pageTop), S(PW), S(PageH));
            p.Visible = false;
            Controls.Add(p);
            pages.Add(p);
            return p;
        }

        Label Txt(Panel p, string text, int x, int y, int w, int h, Font f, Color col)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = false;
            l.Font = f;
            l.ForeColor = col;
            l.BackColor = Theme.Surface;
            l.SetBounds(S(x), S(y), S(w), S(h));
            p.Controls.Add(l);
            return l;
        }

        // label + hint on the left, the control on the right (returns the hint label, or null when there is no hint)
        Label Row(Panel p, int y, string label, string hint, Control c, int cw, int ch)
        {
            Txt(p, label, 0, y, PW - cw - 12, 20, fNorm, Theme.Text);
            Label hintLabel = null;
            if (hint != null) hintLabel = Txt(p, hint, 0, y + 20, PW - cw - 12, 34, fSmall, Theme.Dim);
            c.SetBounds(S(PW - cw), S(y + (RowH - ch) / 2), S(cw), S(ch));
            p.Controls.Add(c);
            return hintLabel;
        }

        static string SetNote(int st)
        {
            return "Settings is the bottom-left button, Ctrl+, or the pad " + Glyphs.Text("Back", st) + " button. You can also drop shortcuts into the Shortcuts folder yourself.";
        }

        // label + hint on the left, two buttons on the right
        Label BtnRow(Panel p, int y, string label, string hint, SBtn left, int lw, SBtn right, int rw)
        {
            int rx = PW - rw, lx = rx - 8 - lw;
            Txt(p, label, 0, y, lx - 12, 20, fNorm, Theme.Text);
            Label h = Txt(p, hint, 0, y + 20, lx - 12, 34, fSmall, Theme.Dim);
            left.SetBounds(S(lx), S(y + (RowH - 30) / 2), S(lw), S(30));
            right.SetBounds(S(rx), S(y + (RowH - 30) / 2), S(rw), S(30));
            p.Controls.Add(left);
            p.Controls.Add(right);
            return h;
        }

        public SetupForm(Settings c, bool rerun)
        {
            cfg = c;
            this.rerun = rerun;
            origAccent = Theme.Accent;
            Sfx.Warm();
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            fNorm = new Font("Segoe UI", 10f);
            fSmall = new Font("Segoe UI", 8.5f);
            fTitle = new Font("Segoe UI Semibold", 17f);
            fSub = new Font("Segoe UI", 9.5f);
            fKey = new Font("Segoe UI Semibold", 8f);
            Text = "";   // v2.28.1: no title text (the page itself says Welcome / Setup)
            FormBorderStyle = FormBorderStyle.None; CardChrome = true;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = !rerun;
            StartPosition = rerun ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;
            KeyPreview = true;

            // size: with the live preview if the screen is tall enough, without it on small screens
            Rectangle wa = (rerun && Application.OpenForms.Count > 0) ? Screen.FromControl(Application.OpenForms[0]).WorkingArea : Screen.PrimaryScreen.WorkingArea;
            float scl = Native.Dpi(this) / 96f;
            int chrome = SystemInformation.CaptionHeight + 2 * SystemInformation.FixedFrameBorderSize.Height + 24;
            int availDesign = (int)((wa.Height - chrome) / scl);
            bool showPreview = availDesign >= 540;
            int top = 84, previewH = 92;
            pageTop = showPreview ? top + previewH + 14 : top;
            H = pageTop + PageH + 76;
            ClientSize = new Size(S(W), S(H));

            preview = new SetupPreview();
            preview.SetBounds(S(28), S(top), S(PW), S(previewH));
            preview.Visible = showPreview;
            Controls.Add(preview);
            int gSel0 = Glyphs.FromName(cfg.GlyphSet);

            // ---- page 1: look
            Panel p = NewPage();
            Txt(p, "Pick an accent color. It colors the highlights, and the background too when you do not use a picture. All of this can be changed later in Settings.", 0, 0, PW, 40, fSub, Theme.Muted);
            swAccent = new SwatchControl();
            swAccent.Sel = Array.FindIndex(SwatchControl.Values, v => string.Equals(v, cfg.Accent, StringComparison.OrdinalIgnoreCase));
            Row(p, 46, "Accent color", "The first swatch follows your background picture", swAccent, 300, 30);
            segText = MakeSeg(new string[] { "Small", "Medium", "Large" }, cfg.TextSize == "Small" ? 0 : (cfg.TextSize == "Large" ? 2 : 1));
            Row(p, 46 + RowH, "Text size", "Game names, header and menus", segText, 250, 30);
            segLayout = MakeSeg(new string[] { "Immersive", "Compact" }, cfg.Layout == "Compact" ? 1 : 0);
            Row(p, 46 + 2 * RowH, "Layout", "Compact shows more games at once", segLayout, 230, 30);
            firstFocus.Add(swAccent);

            // ---- page 2: cover art / API key
            p = NewPage();
            Txt(p, "SteamGridDB is free. Paste your API key and the launcher downloads cover art for every game.", 0, 0, PW, 40, fSub, Theme.Muted);
            Txt(p, "SteamGridDB API key", 0, 46, 300, 20, fNorm, Theme.Text);
            key = new InputPill();
            key.Box.Text = cfg.ApiKey;
            key.Box.UseSystemPasswordChar = true;
            key.Box.Font = fNorm;
            key.SetBounds(S(0), S(72), S(PW - 140), S(34));
            btnShow = MakeBtn("Show", false);
            btnShow.SetBounds(S(PW - 132), S(72), S(60), S(34));
            btnTest = MakeBtn("Test", false);
            btnTest.SetBounds(S(PW - 64), S(72), S(64), S(34));
            p.Controls.Add(key);
            p.Controls.Add(btnShow);
            p.Controls.Add(btnTest);
            link = new LinkLabel();
            link.Text = "Where do I get a key?";
            link.LinkColor = Theme.Accent;
            link.ActiveLinkColor = Theme.Text;
            link.VisitedLinkColor = Theme.Accent;
            link.BackColor = Theme.Surface;
            link.AutoSize = true;
            link.Location = new Point(S(0), S(118));
            link.LinkClicked += delegate
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("https://www.steamgriddb.com/profile/preferences/api");
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }
                catch { }
            };
            p.Controls.Add(link);
            lblStatus = Txt(p, string.IsNullOrEmpty(cfg.ApiKey) ? "" : "A key is already set.", PW - 300, 116, 300, 22, fSmall, Theme.Muted);
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            Txt(p, "No key yet? Just press Next. Your games still show up, only without cover art until you add a key in Settings.", 0, 158, PW, 40, fSmall, Theme.Dim);
            firstFocus.Add(key.Box);

            // ---- page 3: background
            p = NewPage();
            Txt(p, "Choose a picture to show behind your games. With no picture, the background is made from your accent color.", 0, 0, PW, 40, fSub, Theme.Muted);
            btnPick = MakeBtn("Choose\u2026", false);
            btnClear = MakeBtn("None", false);
            BtnRow(p, 46, "Background picture", "JPG, PNG, BMP or GIF. None = accent color", btnPick, 100, btnClear, 72);
            segDim = MakeSeg(new string[] { "Light", "Medium", "Strong" }, cfg.BgDim);
            Row(p, 46 + RowH, "Background dimming", "How dark the picture or color is behind the tiles", segDim, 250, 30);
            tglDimW = new ToggleControl();
            tglDimW.On = cfg.DimDialogs;
            Row(p, 46 + 2 * RowH, "Dim behind menus", "Darkens the launcher a little while a menu or window is open", tglDimW, 48, 26);
            tglFadeW = new ToggleControl();
            tglFadeW.On = cfg.FadeMenus;
            Row(p, 46 + 3 * RowH, "Fade menus", "Soft fade for menus, windows, the intro and game launch", tglFadeW, 48, 26);
            firstFocus.Add(btnPick);

            // ---- page 4: sound and intro
            p = NewPage();
            tglSound = new ToggleControl();
            tglSound.On = cfg.Sounds;
            Row(p, 0, "Interface sounds", "A soft tick as you move around", tglSound, 48, 26);
            tglIntro = new ToggleControl();
            tglIntro.On = cfg.IntroEnabled;
            Row(p, RowH, "Play intro video", "A short video when the launcher starts. Any key or click skips it", tglIntro, 48, 26);
            btnVid = MakeBtn("Choose\u2026", false);
            btnVidClear = MakeBtn("Reset", false);
            lblVid = BtnRow(p, 2 * RowH, "Intro video", VideoHint(cfg.IntroVideo), btnVid, 100, btnVidClear, 72);
            tglPad = new ToggleControl();
            tglPad.On = cfg.Gamepad;
            Row(p, 3 * RowH, "Game controller", "Use an Xbox or other XInput pad to move around and launch", tglPad, 48, 26);
            segGlyph = MakeSeg((string[])Glyphs.Names.Clone(), gSel0);
            Row(p, 4 * RowH, "Button glyphs", "How controller buttons are shown", segGlyph, 330, 30);
            firstFocus.Add(tglSound);

            // ---- page 5: behavior
            p = NewPage();
            Txt(p, "How the launcher acts around your games.", 0, 0, PW, 24, fSub, Theme.Muted);
            segDisplay = MakeSeg(new string[] { "Windowed", "Fullscreen" }, cfg.DisplayMode == "Fullscreen" ? 1 : 0);
            Row(p, 34, "Display mode", "Fullscreen or windowed. F11 also switches", segDisplay, 230, 30);
            segAfter = MakeSeg(new string[] { "Keep open", "Minimize", "Close" }, cfg.AfterLaunch == "Minimize" ? 1 : (cfg.AfterLaunch == "Close" ? 2 : 0));
            Row(p, 34 + RowH, "After launching a game", "Minimize returns you here when the game closes", segAfter, 280, 30);
            tglExit = new ToggleControl();
            tglExit.On = cfg.ExitCombo;
            lblExitHint = Row(p, 34 + 2 * RowH, "Exit game shortcut", Glyphs.ExitHint(gSel0), tglExit, 48, 26);
            tglAutoW = new ToggleControl();
            tglAutoW.On = cfg.StartWithWindows;
            Row(p, 34 + 3 * RowH, "Start with Windows", "Opens the launcher as soon as your desktop has loaded after you sign in", tglAutoW, 48, 26);
            firstFocus.Add(segDisplay);

            // ---- page 6: games and launchers
            p = NewPage();
            Txt(p, "Optional helpers for game launchers, plus the update check. Change them anytime in Settings.", 0, 0, PW, 28, fSub, Theme.Muted);
            tglHide = new ToggleControl();
            tglHide.On = cfg.HideLaunchers;
            Label hideHint = Row(p, 34, "Hide launcher windows",
                "Steam, Epic, GOG, Ubisoft, Xbox and EA often pop their own window up over your game. This minimizes it for you right after a game starts, so the start feels seamless. Only launcher windows are touched, never the game. Works with After launching = Keep open or Minimize.",
                tglHide, 48, 26);
            hideHint.Height = S(64);
            tglGuard = new ToggleControl();
            tglGuard.On = cfg.BlockSteamInput;
            Label guardHint = Row(p, 128, "Block Steam Input double presses",
                "Steam Input can also turn controller buttons into keyboard keys, so one press arrives twice (a game launches twice, a menu opens and closes). With this on, those extra keys are ignored while Steam is running and you press a pad button. Steam itself is not changed.",
                tglGuard, 48, 26);
            guardHint.Height = S(50);   // v2.42.0: three lines fit; the update row below is no longer covered by this box
            tglUpdW = new ToggleControl();   // v2.42.0
            tglUpdW.On = cfg.AutoUpdateCheck;
            Row(p, 206, "Check for updates", "Once a day at start-up via GitHub; a dot shows on Settings. Off: only when you open Settings", tglUpdW, 48, 26);
            firstFocus.Add(tglHide);

            // ---- page 7: done
            p = NewPage();
            Txt(p, "Ready to go", 0, 0, PW, 32, fTitle, Theme.Text);
            lblSummary = Txt(p, "", 0, 42, PW, 80, fNorm, Theme.Muted);
            tglAdd = new ToggleControl();
            tglAdd.On = !rerun;
            Row(p, 128, "Add games now", "Opens the Add games menu (Steam, Epic, Xbox, GOG...) when the launcher appears", tglAdd, 48, 26);
            lblSetNote = Txt(p, SetNote(gSel0), 0, 196, PW, 40, fSmall, Theme.Dim);
            firstFocus.Add(tglAdd);

            // ---- footer
            btnSkip = MakeBtn(rerun ? "Cancel" : "Skip setup", false);
            btnBack = MakeBtn("Back", false);
            btnNext = MakeBtn("Next", true);
            int by = H - 52;
            btnSkip.SetBounds(S(28), S(by), S(rerun ? 88 : 116), S(34));
            btnNext.SetBounds(S(W - 28 - 96), S(by), S(96), S(34));
            btnBack.SetBounds(S(W - 28 - 96 - 8 - 88), S(by), S(88), S(34));
            Controls.Add(btnSkip);
            Controls.Add(btnBack);
            Controls.Add(btnNext);

            // ---- events
            btnSkip.Click += delegate { Skip(); };
            btnBack.Click += delegate { Back(); };
            btnNext.Click += delegate { Next(); };
            btnShow.Click += delegate
            {
                bool hidden = key.Box.UseSystemPasswordChar;
                key.Box.UseSystemPasswordChar = !hidden;
                btnShow.Text = hidden ? "Hide" : "Show";
            };
            btnTest.Click += delegate { TestKey(); };
            key.Box.GotFocus += delegate
            {
                if (OskForm.TouchLast && Environment.TickCount - OskForm.LastClosed > 600) BeginInvoke(new MethodInvoker(EditKey));
            };
            btnPick.Click += delegate { PickBackground(); };
            btnClear.Click += delegate { bgPick = ""; BgChanged = true; UpdatePicture(); };
            btnVid.Click += delegate { PickVideo(); };
            btnVidClear.Click += delegate { vidPick = ""; lblVid.Text = VideoHint(""); };
            swAccent.Changed += delegate
            {
                Theme.Accent = swAccent.Current;   // the whole window (and the preview) take the colour at once; Skip puts the old one back
                link.LinkColor = Theme.Accent;
                link.VisitedLinkColor = Theme.Accent;
                UpdatePreview();
                Invalidate(true);
            };
            segDim.Changed += delegate { UpdatePreview(); };
            tglSound.Changed += delegate { Sfx.Enabled = tglSound.On; Sfx.Tick(); };   // hear it straight away; Skip restores the saved value
            Control[] ticking = { swAccent, segText, segLayout, key.Box, btnShow, btnTest, btnPick, btnClear, segDim, tglDimW, tglFadeW, tglSound, tglIntro, btnVid, btnVidClear, tglPad, segGlyph, segDisplay, segAfter, tglExit, tglAutoW, tglHide, tglGuard, tglUpdW, tglAdd, btnSkip, btnBack, btnNext };
            foreach (Control fc in ticking) fc.GotFocus += delegate { Sfx.Tick(); };
            foreach (SegControl sg in new SegControl[] { segText, segLayout, segDim, segDisplay, segAfter, segGlyph }) sg.Changed += delegate { Sfx.Tick(); };
            segGlyph.Changed += delegate
            {
                // the texts that name buttons, the sample in the preview and the hint line at the bottom follow the choice at once; nothing is saved until Finish
                int st = segGlyph.Sel;
                if (lblExitHint != null) lblExitHint.Text = Glyphs.ExitHint(st);
                if (lblSetNote != null) lblSetNote.Text = SetNote(st);
                UpdatePreview();
                Invalidate();
            };
            tglIntro.Changed += delegate { Sfx.Tick(); };
            tglPad.Changed += delegate { Sfx.Tick(); };
            tglExit.Changed += delegate { Sfx.Tick(); };
            tglAutoW.Changed += delegate { Sfx.Tick(); };
            tglUpdW.Changed += delegate { Sfx.Tick(); };
            tglAdd.Changed += delegate { Sfx.Tick(); };
            tglHide.Changed += delegate { Sfx.Tick(); };
            tglGuard.Changed += delegate { Sfx.Tick(); };
            tglDimW.Changed += delegate { Sfx.Tick(); };
            tglFadeW.Changed += delegate { Sfx.Tick(); };

            UpdatePicture();
            GoTo(0);
        }

        // ---- navigation

        void GoTo(int i)
        {
            if (i < 0 || i >= pages.Count) return;
            page = i;
            for (int k = 0; k < pages.Count; k++) pages[k].Visible = (k == i);
            btnBack.Visible = i > 0;
            btnNext.Text = i == pages.Count - 1 ? "Finish" : "Next";
            if (i == pages.Count - 1) UpdateSummary();
            ActiveControl = firstFocus[i];
            UpdatePreview();
            Invalidate();
        }

        void Next()
        {
            if (page < pages.Count - 1) { Sfx.Select(); GoTo(page + 1); return; }
            Sfx.Select();
            Apply();
            DialogResult = DialogResult.OK;
        }

        void Back()
        {
            if (page > 0) { Sfx.Back(); GoTo(page - 1); }
            else Skip();
        }

        void Skip()
        {
            Sfx.Back();
            DialogResult = DialogResult.Cancel;
        }

        // ---- actions

        void UpdatePreview()
        {
            preview.Accent = swAccent.Current;
            preview.Dim = segDim.Sel;
            preview.GlyphStyle = (page == 3 && segGlyph != null) ? segGlyph.Sel : -1;   // page 4 shows a sample of the hint bar
            preview.Invalidate();
        }

        string CurrentBg()
        {
            if (bgPick != null) return bgPick;
            return string.IsNullOrEmpty(cfg.Background) ? "" : Path.Combine(Paths.AppDir, cfg.Background);
        }

        void UpdatePicture()
        {
            string path = CurrentBg();
            bool has = path.Length > 0 && File.Exists(path);
            preview.SetPicture(has ? path : null);
            swAccent.WallColor = has ? Backdrop.DominantOfFile(path) : Color.Empty;
            swAccent.Invalidate();
            if (swAccent.Sel == 0) { Theme.Accent = swAccent.Current; Invalidate(true); }
            UpdatePreview();
        }

        void PickBackground()
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Choose a background image";
                d.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files|*.*";
                if (d.ShowDialog(this) != DialogResult.OK) return;
                bgPick = d.FileName;
                BgChanged = true;
                UpdatePicture();
            }
        }

        void PickVideo()
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Choose an intro video";
                d.Filter = "Videos|*.mp4;*.m4v;*.mov;*.wmv;*.avi;*.mkv|All files|*.*";
                if (d.ShowDialog(this) != DialogResult.OK) return;
                vidPick = d.FileName;
                tglIntro.On = true;
                tglIntro.Invalidate();
                lblVid.Text = VideoHint(Path.GetFileName(d.FileName));
            }
        }

        void EditKey()
        {
            string t = OskForm.Ask(this, "SteamGridDB API key", "Type it, or paste it with the Paste key", key.Box.Text, false);
            if (t != null) key.Box.Text = t.Trim();
        }

        void SetStatus(string text, Color c)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = c;
        }

        void TestKey()
        {
            string k = key.Box.Text.Trim();
            if (k.Length == 0) { SetStatus("Enter a key first.", Theme.Muted); return; }
            btnTest.Enabled = false;
            SetStatus("Testing\u2026", Theme.Muted);
            ThreadPool.QueueUserWorkItem(delegate
            {
                HttpStatusCode st;
                string json = Sgdb.GetJson("https://www.steamgriddb.com/api/v2/search/autocomplete/portal", k, out st);
                string msg;
                Color col;
                if (json != null) { msg = "The key works."; col = Theme.Accent; }
                else if ((int)st == 401 || (int)st == 403) { msg = "SteamGridDB rejected this key."; col = Theme.Bad; }
                else { msg = "Couldn't reach SteamGridDB."; col = Theme.Warn; }
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        SetStatus(msg, col);
                        btnTest.Enabled = true;
                    }));
                }
                catch { }
            });
        }

        void UpdateSummary()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Cover art: " + (key.Box.Text.Trim().Length > 0 ? "API key entered" : "no API key yet (add it later in Settings)") + "  \u00B7  Start with Windows " + (tglAutoW.On ? "on" : "off"));
            sb.AppendLine("Background: " + (CurrentBg().Length > 0 ? "your picture" : "accent color") + "  \u00B7  Dim " + (tglDimW.On ? "on" : "off") + "  \u00B7  Fade " + (tglFadeW.On ? "on" : "off"));
            sb.AppendLine("Sounds " + (tglSound.On ? "on" : "off") + "  \u00B7  Intro video " + (tglIntro.On ? "on" : "off") + "  \u00B7  Controller " + (tglPad.On ? "on (" + Glyphs.Names[segGlyph.Sel] + " buttons)" : "off"));
            sb.AppendLine("Launcher windows " + (tglHide.On ? "minimized after a game starts" : "left alone") + "; Steam Input double presses " + (tglGuard.On ? "blocked" : "not blocked") + "  \u00B7  Update check " + (tglUpdW.On ? "on" : "off"));
            lblSummary.Text = sb.ToString().TrimEnd();
        }

        void Apply()
        {
            if (swAccent.Sel >= 0) cfg.Accent = SwatchControl.Values[swAccent.Sel];
            cfg.TextSize = segText.Sel == 0 ? "Small" : (segText.Sel == 2 ? "Large" : "Medium");
            cfg.Layout = segLayout.Sel == 1 ? "Compact" : "Immersive";
            cfg.BgDim = segDim.Sel;
            cfg.DimDialogs = tglDimW.On;
            cfg.FadeMenus = tglFadeW.On;
            cfg.DisplayMode = segDisplay.Sel == 1 ? "Fullscreen" : "Windowed";
            cfg.AfterLaunch = segAfter.Sel == 1 ? "Minimize" : (segAfter.Sel == 2 ? "Close" : "Stay");
            cfg.Gamepad = tglPad.On;
            cfg.GlyphSet = Glyphs.NameOf(segGlyph.Sel);
            cfg.Sounds = tglSound.On;
            cfg.ExitCombo = tglExit.On;
            cfg.StartWithWindows = tglAutoW.On;
            cfg.HideLaunchers = tglHide.On;
            cfg.BlockSteamInput = tglGuard.On;
            cfg.AutoUpdateCheck = tglUpdW.On;
            cfg.IntroEnabled = tglIntro.On;
            cfg.ApiKey = key.Box.Text.Trim();
            AddGamesAfter = tglAdd.On;
            Cursor = Cursors.WaitCursor;
            SetupMedia.ApplyBackground(cfg, bgPick);
            SetupMedia.ApplyVideo(cfg, vidPick);
            Cursor = Cursors.Default;
        }

        // ---- pad / keyboard

        public void PadPress(PadBtn b)
        {
            switch (b)
            {
                case PadBtn.Up: SelectNextControl(ActiveControl, false, true, true, true); break;
                case PadBtn.Down: SelectNextControl(ActiveControl, true, true, true, true); break;
                case PadBtn.Left:
                case PadBtn.Right:
                    if (ActiveControl is SBtn) SelectNextControl(ActiveControl, b == PadBtn.Right, true, true, true);
                    else PadTo(b == PadBtn.Left ? Keys.Left : Keys.Right);
                    break;
                case PadBtn.A:
                    if (ActiveControl == key.Box) EditKey();
                    else PadTo(Keys.Enter);
                    break;
                case PadBtn.B: Back(); break;
                case PadBtn.Start: Next(); break;
            }
        }

        void PadTo(Keys k)
        {
            IPadControl pc = ActiveControl as IPadControl;
            if (pc != null) pc.PadKey(k);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { Back(); return true; }
            if (keyData == (Keys.Control | Keys.Enter)) { Next(); return true; }
            if (keyData == Keys.Enter && ActiveControl == key.Box) { Next(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.StyleWindow(this);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!rerun) { Native.ForceForeground(Handle); Activate(); }
            if (page >= 0 && page < firstFocus.Count) ActiveControl = firstFocus[page];
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (DialogResult != DialogResult.OK) Theme.Accent = origAccent;   // Skip / close: the colour the launcher had before
            base.OnFormClosed(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float sc = Native.Dpi(this) / 96f;
            if (page >= 0)
            {
                using (SolidBrush tb = new SolidBrush(Theme.Text)) g.DrawString(titles[page], fTitle, tb, 28 * sc, 16 * sc);
                using (SolidBrush mb = new SolidBrush(Theme.Muted)) g.DrawString(subs[page], fSub, mb, 30 * sc, 50 * sc);
                using (SolidBrush db = new SolidBrush(Theme.Dim))
                using (StringFormat rf = new StringFormat())
                {
                    rf.Alignment = StringAlignment.Far;
                    g.DrawString("Step " + (page + 1) + " of " + pages.Count, fSmall, db, new RectangleF(0, 22 * sc, (W - 28) * sc, 20 * sc), rf);
                }
            }
            using (Pen line = new Pen(Theme.Wash(34), 1f)) g.DrawLine(line, 0, (H - 64) * sc, ClientSize.Width, (H - 64) * sc);
            // step dots + key hint, centered between Skip and Back
            float cx = 271 * sc, step = 14 * sc;
            int n = pages.Count;
            for (int i = 0; i < n; i++)
            {
                float rr = (i == page ? 4.5f : 3f) * sc;
                float x = cx - (n - 1) * step / 2f + i * step;
                using (SolidBrush ob = new SolidBrush(i == page ? Theme.Accent : Theme.Wash(70)))
                    g.FillEllipse(ob, x - rr, (H - 40) * sc - rr, rr * 2, rr * 2);
            }
            using (SolidBrush hb = new SolidBrush(Theme.Dim))
            using (StringFormat cf = new StringFormat())
            {
                cf.Alignment = StringAlignment.Center;
                // pad hint, drawn with the glyph set currently chosen on page 4 (or the saved one before that page is built)
                int gs = segGlyph != null ? segGlyph.Sel : Glyphs.Style;
                string wh = "A  Select     B  Back     Start  Next";
                float whw = Glyphs.MeasureHint(g, wh, fSmall, fKey, sc, gs);
                Glyphs.DrawHint(g, wh, fSmall, fKey, Theme.Dim, 271 * sc - whw / 2f, (H - 21) * sc, sc, gs);
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                if (fNorm != null) fNorm.Dispose();
                if (fSmall != null) fSmall.Dispose();
                if (fTitle != null) fTitle.Dispose();
                if (fSub != null) fSub.Dispose();
                if (fKey != null) fKey.Dispose();
            }
        }
    }

    // Thumbnail picker for a game's artwork: mouse, arrow keys or controller.
    class ArtPickerForm : RevealForm, IPadDialog
    {
        const int W = 860, H = 600, Gap = 16, GridTop = 64, FootH = 56, Max = 30;
        readonly int CellW, CellH, Cols;   // capsules: 5 tall cells; logos: 3 wide cells
        readonly bool logos;
        string Noun { get { return logos ? "logo" : "artwork"; } }
        readonly Game game;
        readonly ArtService svc;
        readonly int current;
        List<ArtCandidate> cands;
        Bitmap[] thumbs;
        string status;
        int sel;
        float scroll;
        public int Result = -1;
        SBtn btnCancel;
        DateTime opened = DateTime.UtcNow;

        // Ignore A / Enter for a moment after opening (the press that opened the picker, or a duplicate key event, must not pick art).
        bool Settled() { return (DateTime.UtcNow - opened).TotalMilliseconds > 450; }

        int S(int v) { return (int)Math.Round(v * Native.Dpi(this) / 96f); }
        float Cs { get { return Native.Dpi(this) / 96f; } }
        int Count { get { return cands == null ? 0 : Math.Min(Max, cands.Count); } }

        public ArtPickerForm(Game g, ArtService s, int cur, bool logos)
        {
            game = g;
            svc = s;
            current = cur;
            this.logos = logos;
            CellW = logos ? 250 : 150;
            CellH = logos ? 120 : 225;
            Cols = logos ? 3 : 5;
            status = "Loading " + Noun + "\u2026";
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            Text = "";   // v2.34.0: no title text, like every other window (v2.28.1)
            FormBorderStyle = FormBorderStyle.None; CardChrome = true;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;
            ClientSize = new Size(S(W), S(H));
            btnCancel = new SBtn();
            btnCancel.Text = "Cancel";
            btnCancel.TabStop = false;
            btnCancel.SetBounds(S(W - 28 - 96), S(H - FootH + 12), S(96), S(32));
            btnCancel.Click += delegate { Sfx.Back(); DialogResult = DialogResult.Cancel; };
            Controls.Add(btnCancel);
            sel = Math.Max(0, cur);
        }

        RectangleF Cell(int i, float cs)
        {
            int r = i / Cols, c = i % Cols;
            float x = (W - (Cols * CellW + (Cols - 1) * Gap)) / 2f + c * (CellW + Gap);
            float y = GridTop + 8 + r * (CellH + Gap);
            return new RectangleF(x * cs, y * cs - scroll, CellW * cs, CellH * cs);
        }

        RectangleF View(float cs) { return new RectangleF(0, GridTop * cs, W * cs, (H - GridTop - FootH) * cs); }

        float MaxScroll(float cs)
        {
            int rows = (Count + Cols - 1) / Cols;
            float bottom = (GridTop + 8 + rows * (CellH + Gap)) * cs;
            return Math.Max(0f, bottom - View(cs).Bottom);
        }

        void EnsureVisible()
        {
            float cs = Cs;
            RectangleF v = View(cs);
            float yc = (GridTop + 8 + (sel / Cols) * (CellH + Gap)) * cs;
            if (yc - scroll < v.Top + 4 * cs) scroll = yc - v.Top - 4 * cs;
            else if (yc + CellH * cs - scroll > v.Bottom - 4 * cs) scroll = yc + CellH * cs - v.Bottom + 4 * cs;
            scroll = Math.Max(0f, Math.Min(MaxScroll(cs), scroll));
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            opened = DateTime.UtcNow;
            List<ArtCandidate> known = logos ? game.LogoCandidates : game.Candidates;
            if (known != null) SetCands(known);
            else
                ThreadPool.QueueUserWorkItem(delegate
                {
                    List<ArtCandidate> c = null;
                    try { c = svc.LoadCandidates(game, logos); }
                    catch (Exception ex) { Log.Write("Artwork list failed: " + ex.Message); }
                    try { BeginInvoke(new MethodInvoker(delegate { SetCands(c); })); }
                    catch { }
                });
        }

        void SetCands(List<ArtCandidate> c)
        {
            if (IsDisposed) return;
            if (c == null || c.Count == 0)
            {
                status = c == null ? "Couldn't load " + Noun + ". Check your API key and connection." : "No " + Noun + " found for this game.";
                Invalidate();
                return;
            }
            cands = c;
            thumbs = new Bitmap[Count];
            if (sel >= Count) sel = 0;
            EnsureVisible();
            for (int i = 0; i < Count; i++)
            {
                int k = i;
                ThreadPool.QueueUserWorkItem(delegate { LoadThumb(k); });
            }
            Invalidate();
        }

        static Bitmap MakeThumb(byte[] data, bool logos)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(data))
                using (Image im = Image.FromStream(ms))
                {
                    if (logos) return MakeLogoThumb(im);
                    Bitmap t = new Bitmap(300, 450);
                    using (Graphics g = Graphics.FromImage(t))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.Clear(Theme.Bg);
                        float da = 300f / 450f, sa = im.Width / (float)im.Height;
                        RectangleF r;
                        if (sa > da) { float w = im.Height * da; r = new RectangleF((im.Width - w) / 2f, 0, w, im.Height); }
                        else { float h = im.Width / da; r = new RectangleF(0, (im.Height - h) / 2f, im.Width, h); }
                        g.DrawImage(im, new RectangleF(0, 0, 300, 450), r, GraphicsUnit.Pixel);
                    }
                    return t;
                }
            }
            catch { return null; }
        }

        // A logo is shown whole (never cropped) on a mid-grey plate, so light and dark logos are both visible.
        static Bitmap MakeLogoThumb(Image im)
        {
            Bitmap t = new Bitmap(500, 240);
            using (Graphics g = Graphics.FromImage(t))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.Clear(Color.FromArgb(74, 82, 96));
                float sc = Math.Min(440f / im.Width, 180f / im.Height);
                float w = im.Width * sc, h = im.Height * sc;
                g.DrawImage(im, new RectangleF((500 - w) / 2f, (240 - h) / 2f, w, h));
            }
            return t;
        }

        volatile bool closed;

        void LoadThumb(int i)
        {
            if (closed) return;
            ArtCandidate c = cands[i];
            Bitmap t = null;
            if (!string.IsNullOrEmpty(c.Thumb))
            {
                byte[] d = Sgdb.Bytes(c.Thumb);
                if (d != null) t = MakeThumb(d, logos);
            }
            if (t == null)
            {
                byte[] d2 = Sgdb.Bytes(c.Url);
                if (d2 != null) t = MakeThumb(d2, logos);
            }
            if (t == null) return;
            Bitmap res = t;
            try
            {
                BeginInvoke(new MethodInvoker(delegate
                {
                    if (IsDisposed || thumbs == null || i >= thumbs.Length) { res.Dispose(); return; }
                    thumbs[i] = res;
                    Invalidate();
                }));
            }
            catch { res.Dispose(); }
        }

        void MoveSel(int d)
        {
            if (Count == 0) return;
            int n = sel + d;
            if (n >= Count && d > 0 && sel / Cols < (Count - 1) / Cols) n = Count - 1;
            n = Math.Max(0, Math.Min(Count - 1, n));
            if (n == sel) return;
            sel = n;
            Sfx.Tick();
            EnsureVisible();
            Invalidate();
        }

        void Choose(int i)
        {
            if (i < 0 || i >= Count) return;
            Result = i;
            DialogResult = DialogResult.OK;
        }

        public void PadPress(PadBtn b)
        {
            switch (b)
            {
                case PadBtn.Up: MoveSel(-Cols); break;
                case PadBtn.Down: MoveSel(Cols); break;
                case PadBtn.Left: MoveSel(-1); break;
                case PadBtn.Right: MoveSel(1); break;
                case PadBtn.LB: MoveSel(-2 * Cols); break;
                case PadBtn.RB: MoveSel(2 * Cols); break;
                case PadBtn.A: if (Settled()) Choose(sel); break;
                case PadBtn.B: Sfx.Back(); DialogResult = DialogResult.Cancel; break;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { Sfx.Back(); DialogResult = DialogResult.Cancel; return true; }
            switch (keyData)
            {
                case Keys.Left: MoveSel(-1); return true;
                case Keys.Right: MoveSel(1); return true;
                case Keys.Up: MoveSel(-Cols); return true;
                case Keys.Down: MoveSel(Cols); return true;
                case Keys.PageUp: MoveSel(-2 * Cols); return true;
                case Keys.PageDown: MoveSel(2 * Cols); return true;
                case Keys.Home: MoveSel(-sel); return true;
                case Keys.End: MoveSel(Count); return true;
                case Keys.Enter: if (Settled()) Choose(sel); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        int Hit(Point p)
        {
            float cs = Cs;
            if (!View(cs).Contains(p.X, p.Y)) return -1;
            for (int i = 0; i < Count; i++)
                if (Cell(i, cs).Contains(p.X, p.Y)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = Hit(e.Location);
            if (h >= 0 && h != sel) { sel = h; Invalidate(); }
            Cursor = h >= 0 ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int h = Hit(e.Location);
            if (h >= 0) Choose(h);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            scroll = Math.Max(0f, Math.Min(MaxScroll(Cs), scroll - e.Delta / 120f * 70f * Cs));
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.StyleWindow(this);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float cs = Cs;
            RectangleF v = View(cs);
            using (Font tf = new Font("Segoe UI Semibold", 16f))
            using (Font sf = new Font("Segoe UI", 9.5f))
            using (Font bf = new Font("Segoe UI Semibold", 8f))
            using (SolidBrush xb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush db = new SolidBrush(Theme.Dim))
            {
                g.DrawString("Choose " + Noun, tf, xb, 28 * cs, 10 * cs);
                g.DrawString(game.Name, sf, mb, 30 * cs, 38 * cs);
                g.SetClip(v);
                if (Count == 0)
                {
                    using (StringFormat cf = new StringFormat())
                    {
                        cf.Alignment = StringAlignment.Center;
                        cf.LineAlignment = StringAlignment.Center;
                        g.DrawString(status, sf, mb, v, cf);
                    }
                }
                else
                {
                    for (int i = 0; i < Count; i++)
                    {
                        RectangleF r = Cell(i, cs);
                        if (r.Bottom < v.Top || r.Top > v.Bottom) continue;
                        bool on = i == sel;
                        using (GraphicsPath p = Theme.Round(r, 10 * cs))
                        {
                            using (SolidBrush fb = new SolidBrush(Theme.Bg)) g.FillPath(fb, p);
                            if (thumbs != null && i < thumbs.Length && thumbs[i] != null)
                            {
                                g.SetClip(v);
                                g.SetClip(p, CombineMode.Intersect);
                                g.DrawImage(thumbs[i], r);
                                g.SetClip(v);
                            }
                            else
                            {
                                using (StringFormat cf = new StringFormat())
                                {
                                    cf.Alignment = StringAlignment.Center;
                                    cf.LineAlignment = StringAlignment.Center;
                                    g.DrawString("\u2026", sf, db, r, cf);
                                }
                            }
                            using (Pen pen = new Pen(on ? Theme.Accent : Theme.Wash(28), on ? 3.2f : 1f)) g.DrawPath(pen, p);
                        }
                        if (i == current)
                        {
                            RectangleF br = new RectangleF(r.X + 8 * cs, r.Y + 8 * cs, 58 * cs, 20 * cs);
                            using (GraphicsPath bp = Theme.Round(br, br.Height / 2f))
                            using (SolidBrush ab = new SolidBrush(Theme.Accent)) g.FillPath(ab, bp);
                            using (StringFormat cf = new StringFormat())
                            using (SolidBrush bb = new SolidBrush(Theme.Bg))
                            {
                                cf.Alignment = StringAlignment.Center;
                                cf.LineAlignment = StringAlignment.Center;
                                g.DrawString("Current", bf, bb, br, cf);
                            }
                        }
                    }
                }
                g.ResetClip();
                using (Font gkf = new Font("Segoe UI Semibold", 8f))   // v2.39.0: button pictures, like the other cards
                    Glyphs.DrawHint(g, "A / Enter  Select     B / Esc  Cancel     Wheel  Scroll", sf, gkf, Theme.Dim, 28 * cs, (H - FootH + 20) * cs + sf.GetHeight(g) / 2f, cs, Glyphs.Style);
            }
        }

        protected override void Dispose(bool disposing)
        {
            closed = true;
            if (disposing && thumbs != null)
            {
                foreach (Bitmap b in thumbs) if (b != null) b.Dispose();
                thumbs = null;
            }
            base.Dispose(disposing);
        }
    }

    // On-screen keyboard for typing without a physical keyboard: controller, touch or mouse.
    class OskForm : RevealForm, IPadDialog
    {
        // Which kind of input was used last (set by the controller code and by InputModeFilter).
        public static bool PadLast;
        public static bool TouchLast;
        public static int PadStamp;
        public static int LastClosed;
        public static bool PreferOsk { get { return PadLast || TouchLast; } }

        class Key { public string Label; public string Val; public int Kind; public float Span; public float X; }
        // Kind: 0 character, 1 shift, 2 symbols/letters page, 3 delete, 4 space, 5 paste, 6 clear, 7 OK

        const int W = 860, KeysTop = 128, Gap = 8;
        readonly bool numeric;
        readonly string title, hint;
        readonly StringBuilder text = new StringBuilder();
        readonly List<List<Key>> rows = new List<List<Key>>();
        readonly DateTime opened = DateTime.UtcNow;
        readonly Font keyFont = new Font("Segoe UI Semibold", 13f);
        readonly Font smallKeyFont = new Font("Segoe UI Semibold", 10f);
        readonly Font textFont = new Font("Segoe UI", 14f);
        int caret, selRow, selCol, keyH, formH;
        bool shift, symbols;
        public string Result;

        int S(int v) { return (int)Math.Round(v * Native.Dpi(this) / 96f); }
        float Cs { get { return Native.Dpi(this) / 96f; } }

        static List<Key> Chars(string chars)
        {
            List<Key> r = new List<Key>();
            foreach (char c in chars)
            {
                Key k = new Key();
                k.Label = c.ToString();
                k.Val = k.Label;
                k.Span = 1f;
                r.Add(k);
            }
            return r;
        }

        static Key Special(string label, int kind, float span)
        {
            Key k = new Key();
            k.Label = label;
            k.Kind = kind;
            k.Span = span;
            return k;
        }

        void BuildRows()
        {
            rows.Clear();
            rows.Add(Chars("1234567890"));
            if (numeric)
            {
                List<Key> r = new List<Key>();
                r.Add(Special("Del", 3, 3f));
                r.Add(Special("Paste", 5, 3f));
                r.Add(Special("OK", 7, 4f));
                rows.Add(r);
            }
            else
            {
                if (!symbols)
                {
                    rows.Add(Chars("qwertyuiop"));
                    rows.Add(Chars("asdfghjkl'"));
                    List<Key> r4 = new List<Key>();
                    r4.Add(Special("Shift", 1, 1.5f));
                    r4.AddRange(Chars("zxcvbnm"));
                    r4.Add(Special("Del", 3, 1.5f));
                    rows.Add(r4);
                }
                else
                {
                    rows.Add(Chars("-_:;()&@\"/"));
                    rows.Add(Chars("!?#%+=*~.,"));
                    List<Key> r4 = Chars("[]{}<>$,");
                    r4.Add(Special("Del", 3, 2f));
                    rows.Add(r4);
                }
                List<Key> b = new List<Key>();
                b.Add(Special(symbols ? "ABC" : "?123", 2, 1.5f));
                b.Add(Special("Paste", 5, 1.5f));
                b.Add(Special("Space", 4, 4f));
                b.Add(Special("Clear", 6, 1.5f));
                b.Add(Special("OK", 7, 1.5f));
                rows.Add(b);
            }
            foreach (List<Key> row in rows)
            {
                float pos = 0;
                foreach (Key k in row) { k.X = pos; pos += k.Span; }
            }
            selRow = Math.Max(0, Math.Min(rows.Count - 1, selRow));
            selCol = Math.Max(0, Math.Min(rows[selRow].Count - 1, selCol));
        }

        OskForm(string title, string hint, string initial, bool numeric)
        {
            this.title = title;
            this.hint = hint;
            this.numeric = numeric;
            string init = initial ?? "";
            text.Append(init);
            caret = text.Length;
            keyH = numeric ? 64 : 52;
            selRow = numeric ? 1 : 2;
            selCol = numeric ? 2 : 0;
            BuildRows();
            formH = KeysTop + rows.Count * (keyH + Gap) - Gap + 62;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            Text = "";   // v2.36.0: no title text anywhere
            FormBorderStyle = FormBorderStyle.None; CardChrome = true;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            DoubleBuffered = true;
            KeyPreview = true;
            ClientSize = new Size(S(W), S(formH));
        }

        public static string Ask(IWin32Window owner, string title, string hint, string initial, bool numeric)
        {
            try
            {
                using (OskForm f = new OskForm(title, hint, initial, numeric))
                {
                    DialogResult dr;
                    using (Scrim.Over(owner)) { dr = f.ShowDialog(owner); }
                    return dr == DialogResult.OK ? f.Result : null;
                }
            }
            finally { LastClosed = Environment.TickCount; }
        }

        RectangleF KeyRect(int r, Key k, float cs)
        {
            float cell = (W - 56) / 10f;
            float x = 28 + k.X * cell + Gap / 2f;
            float y = KeysTop + r * (keyH + Gap);
            return new RectangleF(x * cs, y * cs, (k.Span * cell - Gap) * cs, keyH * cs);
        }

        // ---- editing
        void Insert(string t)
        {
            if (string.IsNullOrEmpty(t) || text.Length + t.Length > 256) return;
            text.Insert(caret, t);
            caret += t.Length;
            Invalidate();
        }

        void Backspace()
        {
            if (caret > 0) { text.Remove(caret - 1, 1); caret--; Invalidate(); }
        }

        void Paste()
        {
            try
            {
                if (!Clipboard.ContainsText()) return;
                string t = Clipboard.GetText().Replace("\r", "").Replace("\n", " ").Trim();
                if (numeric) t = new string(t.Where(char.IsDigit).ToArray());
                Insert(t);
            }
            catch { }
        }

        void Accept()
        {
            Result = text.ToString().Trim();
            DialogResult = DialogResult.OK;
        }

        void Press(Key k)
        {
            switch (k.Kind)
            {
                case 0:
                    Insert(shift && !symbols ? k.Val.ToUpperInvariant() : k.Val);
                    if (shift) shift = false;
                    break;
                case 1: shift = !shift; break;
                case 2:
                    symbols = !symbols;
                    BuildRows();
                    break;
                case 3: Backspace(); break;
                case 4: Insert(" "); break;
                case 5: Paste(); break;
                case 6: text.Length = 0; caret = 0; break;
                case 7: Accept(); return;
            }
            Invalidate();
        }

        // ---- navigation
        int Nearest(int r, float cx)
        {
            int best = 0;
            float bd = float.MaxValue;
            for (int i = 0; i < rows[r].Count; i++)
            {
                float d = Math.Abs(rows[r][i].X + rows[r][i].Span / 2f - cx);
                if (d < bd) { bd = d; best = i; }
            }
            return best;
        }

        void Nav(int dr, int dc)
        {
            if (dc != 0) selCol = Math.Max(0, Math.Min(rows[selRow].Count - 1, selCol + dc));
            else if (dr != 0)
            {
                Key cur = rows[selRow][selCol];
                float cx = cur.X + cur.Span / 2f;
                int nr = Math.Max(0, Math.Min(rows.Count - 1, selRow + dr));
                if (nr != selRow) { selRow = nr; selCol = Nearest(nr, cx); }
            }
            Sfx.Tick();
            Invalidate();
        }

        public void PadPress(PadBtn b)
        {
            switch (b)
            {
                case PadBtn.Up: Nav(-1, 0); break;
                case PadBtn.Down: Nav(1, 0); break;
                case PadBtn.Left: Nav(0, -1); break;
                case PadBtn.Right: Nav(0, 1); break;
                case PadBtn.A: if ((DateTime.UtcNow - opened).TotalMilliseconds > 450) Press(rows[selRow][selCol]); break;
                case PadBtn.X: Backspace(); break;
                case PadBtn.Y: Insert(" "); break;
                case PadBtn.LB: caret = Math.Max(0, caret - 1); Invalidate(); break;
                case PadBtn.RB: caret = Math.Min(text.Length, caret + 1); Invalidate(); break;
                case PadBtn.Back: if (!numeric) { shift = !shift; Invalidate(); } break;
                case PadBtn.Start: Accept(); break;
                case PadBtn.B: Sfx.Back(); DialogResult = DialogResult.Cancel; break;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape: DialogResult = DialogResult.Cancel; return true;
                case Keys.Enter: Accept(); return true;
                case Keys.Up: Nav(-1, 0); return true;
                case Keys.Down: Nav(1, 0); return true;
                case Keys.Left: Nav(0, -1); return true;
                case Keys.Right: Nav(0, 1); return true;
                case Keys.Control | Keys.V: Paste(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            char c = e.KeyChar;
            if (c == '\b') { Backspace(); e.Handled = true; return; }
            if (char.IsControl(c)) return;
            if (numeric && !char.IsDigit(c)) return;
            Insert(c.ToString());
            e.Handled = true;
        }

        bool HitKey(Point p, out int row, out int col)
        {
            float cs = Cs;
            for (int r = 0; r < rows.Count; r++)
                for (int c = 0; c < rows[r].Count; c++)
                    if (KeyRect(r, rows[r][c], cs).Contains(p.X, p.Y)) { row = r; col = c; return true; }
            row = -1;
            col = -1;
            return false;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int r, c;
            bool hit = HitKey(e.Location, out r, out c);
            if (hit && (r != selRow || c != selCol)) { selRow = r; selCol = c; Invalidate(); }
            Cursor = hit ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int r, c;
            if (HitKey(e.Location, out r, out c)) { selRow = r; selCol = c; Press(rows[r][c]); }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.StyleWindow(this);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float cs = Cs;
            using (Font tf = new Font("Segoe UI Semibold", 16f))
            using (Font sf = new Font("Segoe UI", 9.5f))
            using (SolidBrush xb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush db = new SolidBrush(Theme.Dim))
            {
                g.DrawString(title, tf, xb, 28 * cs, 10 * cs);
                if (!string.IsNullOrEmpty(hint)) g.DrawString(hint, sf, mb, 30 * cs, 38 * cs);

                // text field
                RectangleF pr = new RectangleF(28 * cs, 64 * cs, (W - 56) * cs, 46 * cs);
                using (GraphicsPath pp = Theme.Round(pr, pr.Height / 2f))
                {
                    using (SolidBrush fb = new SolidBrush(Theme.Bg)) g.FillPath(fb, pp);
                    using (Pen pen = new Pen(Theme.Accent, 2f)) g.DrawPath(pen, pp);
                }
                string str = text.ToString();
                float padX = pr.Height / 2f;
                float avail = pr.Width - padX * 2f;
                using (StringFormat gf = new StringFormat(StringFormat.GenericTypographic))
                {
                    gf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap;
                    float cx = caret == 0 ? 0f : g.MeasureString(str.Substring(0, caret), textFont, 100000, gf).Width;
                    float off = Math.Max(0f, cx - (avail - 6f * cs));
                    float x0 = pr.X + padX - off;
                    g.SetClip(new RectangleF(pr.X + padX, pr.Y, avail, pr.Height));
                    g.DrawString(str, textFont, xb, new PointF(x0, pr.Y + (pr.Height - textFont.GetHeight(g)) / 2f), gf);
                    using (Pen cp = new Pen(Theme.Accent, 2f)) g.DrawLine(cp, x0 + cx, pr.Y + pr.Height * 0.22f, x0 + cx, pr.Y + pr.Height * 0.78f);
                    g.ResetClip();
                }

                // keys
                using (StringFormat cf = new StringFormat())
                {
                    cf.Alignment = StringAlignment.Center;
                    cf.LineAlignment = StringAlignment.Center;
                    for (int r = 0; r < rows.Count; r++)
                        for (int c = 0; c < rows[r].Count; c++)
                        {
                            Key k = rows[r][c];
                            RectangleF kr = KeyRect(r, k, cs);
                            bool on = r == selRow && c == selCol;
                            bool shiftOn = k.Kind == 1 && shift;
                            Color fill = on ? Theme.Accent : (shiftOn ? Theme.Surface2 : Theme.Bg);
                            using (GraphicsPath kp = Theme.Round(kr, 10 * cs))
                            {
                                using (SolidBrush fb = new SolidBrush(fill)) g.FillPath(fb, kp);
                                using (Pen pen = new Pen(on ? Theme.Accent : Theme.Wash(40), 1f)) g.DrawPath(pen, kp);
                            }
                            string label = (k.Kind == 0 && shift && !symbols) ? k.Label.ToUpperInvariant() : k.Label;
                            Color tc = on ? Theme.OnAccent : (shiftOn || k.Kind == 7 ? Theme.Accent : Theme.Text);
                            using (SolidBrush tb = new SolidBrush(tc)) g.DrawString(label, k.Kind == 0 ? keyFont : smallKeyFont, tb, kr, cf);
                        }
                }

                string tip = numeric
                    ? "A  Type     X  Delete     Start  OK     B  Cancel"
                    : "A  Type     X  Delete     Y  Space     LB / RB  Cursor     Back  Shift     Start  OK     B  Cancel";
                using (Font gkf = new Font("Segoe UI Semibold", 8.5f))
                    Glyphs.DrawHint(g, tip, sf, gkf, Theme.Dim, 28 * cs, (formH - 36) * cs + sf.GetHeight(g) / 2f, cs, Glyphs.Style);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { keyFont.Dispose(); smallKeyFont.Dispose(); textFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // Tracks whether the last input came from touch (so tapping a text box can open the on-screen keyboard)
    // or from a real mouse / keyboard (so normal typing is left alone).
    class InputModeFilter : IMessageFilter
    {
        [DllImport("user32.dll")]
        static extern IntPtr GetMessageExtraInfo();

        Point last = Cursor.Position;

        static bool FromTouch() { return (GetMessageExtraInfo().ToInt64() & 0xFFFFFF00L) == 0xFF515700L; }

        public bool PreFilterMessage(ref Message m)
        {
            switch (m.Msg)
            {
                case 0x100:   // key down
                case 0x104:
                    // a controller can also send key presses (Steam Input / Armoury Crate): ignore those right after a pad press
                    if (Environment.TickCount - OskForm.PadStamp > 400) { OskForm.PadLast = false; OskForm.TouchLast = false; }
                    break;
                case 0x201:   // left / right button down (a touch tap arrives as a click with a marker)
                case 0x204:
                    bool touch = FromTouch();
                    OskForm.TouchLast = touch;
                    OskForm.PadLast = false;
                    break;
                case 0x200:   // mouse move (only a real movement counts)
                    Point p = Cursor.Position;
                    if (Math.Abs(p.X - last.X) + Math.Abs(p.Y - last.Y) > 4)
                    {
                        last = p;
                        if (!FromTouch()) { OskForm.PadLast = false; OskForm.TouchLast = false; }
                    }
                    break;
            }
            return false;
        }
    }

    // Hides the mouse pointer while the launcher is used with the pad or the keyboard, and shows it again at the first real mouse movement,
    // click or wheel turn. It counts exactly one ShowCursor(false) per hide and one ShowCursor(true) per show (never a loop: with no mouse
    // installed Windows keeps the count at -1). It also shows the pointer when the window loses focus and on exit. HideCursor=0 turns it off.
    sealed class PadCursor : IMessageFilter
    {
        [DllImport("user32.dll")] static extern int ShowCursor(bool show);
        public bool Enabled = true;
        bool hidden, installed;
        Point at;

        public void Install()
        {
            if (installed) return;
            try { Application.AddMessageFilter(this); installed = true; }
            catch (Exception ex) { Log.Write("Cursor hiding unavailable: " + ex.Message); }
        }

        public void Uninstall()
        {
            Show();
            if (!installed) return;
            installed = false;
            try { Application.RemoveMessageFilter(this); } catch { }
        }

        public void Hide()
        {
            if (!Enabled || hidden || !installed) return;
            try { at = Cursor.Position; ShowCursor(false); hidden = true; }
            catch { }
        }

        public void Show()
        {
            if (!hidden) return;
            hidden = false;
            try { ShowCursor(true); }
            catch { }
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (!hidden) return false;
            int msg = m.Msg;
            if (msg == 0x0200 || msg == 0x00A0) { if (Cursor.Position != at) Show(); }                         // mouse move (client / non-client), only if it really moved
            else if (msg == 0x0201 || msg == 0x0204 || msg == 0x0207 || msg == 0x020A) Show();                 // left / right / middle button down, wheel
            return false;   // never swallow a message
        }
    }

    // ------------------------------------------------------------------ main window

    class MainForm : Form
    {
        readonly Settings cfg;
        readonly LibraryData lib;
        readonly ArtService art;
        List<Game> all = new List<Game>();
        readonly TileGrid grid = new TileGrid();
        readonly SearchBox search = new SearchBox();
        readonly CategoryTabs tabs = new CategoryTabs();
        bool padOn;                // a controller is connected (drives the hint bar and the LB / RB badges on the tabs)
        readonly Dictionary<string, string> tabSel = new Dictionary<string, string>();   // per tab: the shortcut file name that was selected when you left it (this session only)
        readonly PadCursor padCursor = new PadCursor();   // hides the mouse pointer while you use the pad / keys
        SteamEchoGuard echoGuard;                         // drops the keys / clicks Steam Input adds to a pad press (BlockSteamInput)
        readonly WinTimer hideTimer = new WinTimer();     // minimizes launcher windows (Steam, Epic ...) for a while after a launcher game starts
        readonly Dictionary<IntPtr, int> hideDone = new Dictionary<IntPtr, int>();
        readonly Dictionary<uint, string> hidePids = new Dictionary<uint, string>();
        DateTime hideUntil;
        bool hideFollowsWatch;
        int hideTotal;
        string category = "All";   // the active header tab (the saved choice is cfg.Category; falls back to All when that launcher has no games)
        readonly FlatButton btnSort = new FlatButton();
        readonly FlatButton btnRefresh = new FlatButton();
        readonly FlatButton btnAdd = new FlatButton();
        readonly FlatButton btnSettings = new FlatButton();
        readonly ToolTip tips = new ToolTip();
        readonly WinTimer rescanTimer = new WinTimer();
        readonly WinTimer saveTimer = new WinTimer();
        Font titleFont = new Font("Segoe UI Semibold", 17f);
        Font countFont = new Font("Segoe UI", 11f);
        FileSystemWatcher watcher;
        string filter = "";
        bool fullscreen;
        FormWindowState prevState;
        FormBorderStyle prevBorder;
        Rectangle restoreBounds;
        readonly PadInput pad = new PadInput();
        readonly WinTimer clockTimer = new WinTimer();
        int lastClockMinute = -1;
        int battPct = -2;             // v2.32.0: battery level 0-100; -1 = this PC has no battery (nothing is drawn); -2 = not read yet
        bool battPlugged;             // charger connected
        Font clockFont = new Font("Segoe UI", 11f);
        readonly WinTimer watchTimer = new WinTimer();
        readonly HashSet<int> watchBase = new HashSet<int>();
        readonly HashSet<int> watchTracked = new HashSet<int>();
        DateTime watchStart;
        DateTime watchFirst;
        int watchEmpty;
        bool watchSeen;
        bool restoreMax;
        OpacityFade stepAsideFade;     // fades this window out when a game has started (Fade menus on; After launching = Minimize / Close)
        string watchName;            // the game being watched (shown on the exit card)
        bool watchQuiet;             // "Keep open": follow the game without minimizing or bringing the launcher forward
        bool watchExitAsked;         // the exit card was answered Yes: bring the launcher forward when the game is gone
        bool exitOpen;
        ExitGameForm exitCard;   // the exit card while it is open (the pad is routed to it even if Windows kept the focus in the game)
        int exitKeyHold;
        bool exitKeyFired;
        readonly WinTimer exitKeyTimer = new WinTimer();
        readonly WinTimer launchTimer = new WinTimer();
        readonly WinTimer frontTimer = new WinTimer();
        int frontTries;
        Game pendingLaunch;
        bool launching;
        bool minimizing;                // v2.28.3: the window is fading out for Minimize (no clicks meanwhile)
        bool wasMinimized;              // v2.28.3: the last WM_SIZE said "minimized" (the next restore fades in)
        bool restoreFadePending;        // the window was set transparent for a restore (taskbar click) and its fade-in has not started yet
        ClickBlocker clickBlock;
        const int MinimizeFadeMs = 220;
        const int RestoreFadeMs = 380;
        // v2.28.4: the launcher's resting opacity. With Fade menus on it is 99 % (not visible) so the window stays layered and a fade never has to switch the
        // window's mode (that switch repaints the whole window, which stuttered the fade on slow PCs); with the switch off it is a normal 100 % window.
        static double RestOpacity { get { return RevealForm.FadeEnabled ? 0.99 : 1.0; } }
        LaunchCardForm launchCard;
        Game launchCardGame;           // the game the Launching card is for (its logo may arrive while the card is up)     // the "Launching" card while a launch is pending
        IDisposable launchDim;         // the dim layer behind it
        public bool NeedsSetup;        // first start (or no key yet): Program.Main runs the setup wizard before the intro
        bool addAfterSetup;            // the wizard's "Add games now" switch, acted on when the window first appears
        int zone;          // 0 = tiles / footer, 1 = header buttons
        int hIdx;          // -1 launcher tabs, 0 search, 1 sort, 2 rescan, 3 add game
        Point hdrMouse;
        DateTime watchRearm = DateTime.MinValue;
        DateTime lastLaunchUtc = DateTime.MinValue;
        // Programs whose windows "Hide launcher windows" minimizes after a launcher game starts (never the game itself).
        static readonly HashSet<string> LauncherProcs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "steam", "steamwebhelper", "epicgameslauncher", "epicwebhelper", "galaxyclient", "upc", "ubisoftconnect",
            "eadesktop", "ealauncher", "origin", "battle.net", "xboxpcapp"
        };
        // Installers, redistributables and Windows service hosts that a launcher runs BEFORE the game (Steam's "Running install script").
        // They can own a window for a few seconds but are never the game, so tracking must not latch onto them.
        static readonly string[] SetupPrefixes =
        {
            "vc_redist", "vcredist", "ndp", "dotnet", "windowsdesktop-runtime", "aspnetcore-runtime", "dxsetup", "dxwebsetup", "directx",
            "oalinst", "xnafx", "physx", "netfx", "msiexec", "unins"
        };
        static readonly HashSet<string> SetupNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "setup", "install", "installer", "svchost", "vssvc", "trustedinstaller", "tiworker", "wusa", "dismhost", "srtasks"
        };

        static bool IsSetupHelper(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            if (SetupNames.Contains(name)) return true;
            foreach (string pre in SetupPrefixes)
                if (name.StartsWith(pre, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        static readonly HashSet<string> WatchIgnore = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "steam", "steamwebhelper", "steamservice", "steamerrorreporter", "epicgameslauncher", "epicwebhelper", "eosoverlayrenderer-win64-shipping",
            "galaxyclient", "galaxyclient helper", "upc", "ubisoftconnect", "uplay", "origin", "eadesktop", "eabackgroundservice", "ealauncher",
            "battle.net", "explorer", "applicationframehost", "textinputhost", "shellexperiencehost", "startmenuexperiencehost", "searchhost",
            "conhost", "cmd", "powershell", "windowsterminal", "dllhost", "rundll32", "taskmgr", "msedge", "chrome", "firefox", "msedgewebview2",
            "discord", "gamelauncher", "es-de", "ally-ds4-motion", "egpu-status", "igpu-egpu-autoswitch", "gamebar", "gamebarftserver", "nvcontainer", "armourycrate.usersessionhelper",
            "pickerhost", "systemsettings", "widgets", "widgetservice", "runtimebroker", "backgroundtaskhost", "lockapp", "searchapp", "sihost", "ctfmon",
            "credentialuibroker", "consent", "werfault", "notepad", "notepad++", "wordpad", "calc", "calculatorapp", "mspaint", "snippingtool",
            "screenclippinghost", "regedit", "mmc", "code", "devenv", "xboxpcapp"
        };

        public MainForm()
        {
            EnsureFolders();
            bool hadConfig = File.Exists(Paths.Config);
            cfg = Settings.Load();
            Log.TestOn = cfg.TestLog;
            Glyphs.Style = Glyphs.FromName(cfg.GlyphSet);
            if (!hadConfig) cfg.Save();
            Theme.ApplyMode(cfg.ColorMode);   // before the accent: a bright accent is fitted to the Light theme
            Theme.ApplyAccent(cfg.Accent);
            AutoStart.Heal(cfg);   // Start with Windows: keeps the stored path right if this folder was moved
            lib = new LibraryData();
            lib.Load();
            ImportKeyTxt();
            // First-run setup: a brand new folder always gets it. An older setup that already has a key is simply marked done;
            // one without a key gets the wizard once (it asks for the key).
            if (!cfg.SetupDone)
            {
                if (hadConfig && !string.IsNullOrEmpty(cfg.ApiKey)) { cfg.SetupDone = true; cfg.Save(); }
                else NeedsSetup = true;
            }

            Text = "";   // v2.28.1: no title text (the version is in Settings > ABOUT, log.txt and the exe properties)
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            DoubleBuffered = true;
            Opacity = 0;   // stay invisible until the window is in its final place and painted (no white flash at start-up); see Shown
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = false;
            MinimumSize = new Size(720, 480);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // window placement
            Size = new Size(Math.Max(720, cfg.WinW), Math.Max(480, cfg.WinH));
            StartPosition = FormStartPosition.CenterScreen;
            if (cfg.WinX != int.MinValue && cfg.WinY != int.MinValue)
            {
                Rectangle want = new Rectangle(cfg.WinX, cfg.WinY, cfg.WinW, cfg.WinH);
                bool onScreen = false;
                foreach (Screen s in Screen.AllScreens)
                    if (s.WorkingArea.IntersectsWith(want)) onScreen = true;
                if (onScreen)
                {
                    StartPosition = FormStartPosition.Manual;
                    Location = new Point(cfg.WinX, cfg.WinY);
                }
            }

            // controls
            grid.TileWidthDp = cfg.TileWidth;
            padCursor.Enabled = cfg.HideCursor;
            padCursor.Install();
            category = CategoryTabs.Valid(cfg.Category) ? cfg.Category : "All";
            btnSort.Glyph = "\uE8CB";
            btnRefresh.Glyph = "\uE72C";
            btnAdd.Glyph = "\uE710";
            btnSettings.Glyph = "\uE713";
            Controls.Add(grid);
            Controls.Add(search);
            Controls.Add(tabs);
            tabs.Visible = false;   // shown by RefreshCategories once there are games from two or more launchers
            Controls.Add(btnSort);
            Controls.Add(btnRefresh);
            Controls.Add(btnAdd);
            UpdateSortTip();
            tips.SetToolTip(btnRefresh, "Rescan shortcuts and retry missing art (F5)");
            tips.SetToolTip(btnAdd, "Add a game: Steam, .exe or link (Ctrl+O)");

            grid.LaunchRequested += LaunchGame;
            grid.ContextRequested += ShowMenu;
            grid.BannerClicked += OpenSettings;
            grid.TypedChar += OnTyped;
            grid.UpEdge += EnterHeader;
            grid.FooterActivated += OnFooter;
            grid.MouseDown += delegate { if (zone == 1) LeaveHeader(); };
            grid.MouseMove += delegate(object so, MouseEventArgs me) { if (me.Location != hdrMouse) { hdrMouse = me.Location; if (zone == 1) LeaveHeader(); } };
            search.Box.GotFocus += delegate { if (zone == 1) LeaveHeader(); };
            search.Box.GotFocus += delegate
            {
                // tapping the search box with a finger opens the on-screen keyboard
                if (OskForm.TouchLast && Environment.TickCount - OskForm.LastClosed > 600) BeginInvoke(new MethodInvoker(EditSearch));
            };
            pad.Enabled = cfg.Gamepad;
            pad.Gate = delegate { Form af = Form.ActiveForm; return (af == this && WindowState != FormWindowState.Minimized) || af is IPadDialog || exitCard != null || powerCard != null; };
            pad.Pressed += OnPad;
            pad.ExitHold += OfferExitGame;
            exitKeyTimer.Interval = 150;
            exitKeyTimer.Tick += ExitKeyTick;
            exitKeyTimer.Start();
            pad.ConnectionChanged += OnPadConnection;
            echoGuard = new SteamEchoGuard(pad);
            echoGuard.Enabled = cfg.BlockSteamInput;
            Application.AddMessageFilter(echoGuard);
            clickBlock = new ClickBlocker(this, delegate { return launching || minimizing || InputShield.Active; });   // v2.28.3
            Application.AddMessageFilter(clickBlock);
            hideTimer.Interval = 750;
            hideTimer.Tick += delegate { HideLauncherTick(); };
            pad.Start();
            clockTimer.Interval = 15000;
            clockTimer.Tick += delegate
            {
                bool battChanged = RefreshBattery();
                if (battChanged && WindowState != FormWindowState.Minimized && Visible) { LayoutControls(); Invalidate(HeaderRect()); }
                int minute = DateTime.Now.Minute;
                if (minute == lastClockMinute) return;
                lastClockMinute = minute;
                if (WindowState != FormWindowState.Minimized && Visible) Invalidate(HeaderRect());
            };
            clockTimer.Start();
            watchTimer.Interval = 2000;
            watchTimer.Tick += delegate { WatchTick(); };
            launchTimer.Interval = 1500;
            launchTimer.Tick += delegate { launchTimer.Stop(); FinishLaunch(); };
            frontTimer.Tick += delegate
            {
                frontTries++;
                bool front = IsDisposed || Native.ForceForeground(Handle);
                if (front || frontTries >= 4)
                {
                    frontTimer.Stop();
                    if (!IsDisposed && !Native.IsForeground(Handle)) Log.Write("The launcher could not take the foreground at start-up (another window kept it)");
                }
            };
            search.Box.TextChanged += delegate { filter = search.Box.Text.Trim(); ApplyFilterSort(); };
            search.Box.KeyDown += OnSearchKey;
            btnSort.Click += delegate { ToggleSort(); };
            tabs.Picked += SetCategory;
            grid.FocusMoved += delegate { Invalidate(new Rectangle(0, 0, (int)(190 * (Native.Dpi(this) / 96f)), (int)(Backdrop.HeaderPx * (Native.Dpi(this) / 96f)))); };   // the position count at the top left
            btnRefresh.Click += delegate { DoRefresh(); };
            btnAdd.Click += delegate { AddGameMenu(); };

            art = new ArtService(lib, delegate { return cfg.ApiKey; });
            art.OnChanged = delegate(Game g) { Post(delegate { OnArtChanged(g); }); };

            rescanTimer.Interval = 500;
            rescanTimer.Tick += delegate { rescanTimer.Stop(); Rescan(); };
            saveTimer.Interval = 1500;
            saveTimer.Tick += delegate { saveTimer.Stop(); SaveAll(); };

            SetupWatcher();
            DpiChanged += delegate { LayoutControls(); Invalidate(true); };
            Shown += delegate
            {
                // Maximise / fullscreen, lay out and paint while the window is still fully transparent, then reveal it.
                try
                {
                    if (cfg.Maximized) WindowState = FormWindowState.Maximized;
                    if (cfg.DisplayMode == "Fullscreen") SetFullscreen(true);
                    LayoutControls();
                    Rescan();                 // fill the list now, so the first thing you see is the finished launcher (no empty-state flash)
                    RestoreLastGame();
                    grid.ReflowView();
                    grid.WaitForArt(600);     // let the visible covers finish decoding
                    Refresh();
                }
                catch (Exception exStart) { Log.Write("Start-up layout failed: " + exStart.Message); }
                finally { RevealMain(); }   // always, even after an error: the window must never stay invisible (the cover is faded away further down, once the start-up work is done)
                Log.Debug("Window revealed (" + Width + "x" + Height + ")");
                if (Program.IntroEndTick != 0) Log.Write("Launcher visible " + unchecked(Environment.TickCount - Program.IntroEndTick) + " ms after the intro step ended (no intro = start-up)");
                Log.Write("Ready: display=" + cfg.DisplayMode + ", gamepad=" + (cfg.Gamepad ? "on" : "off") + ", dpi=" + Native.Dpi(this).ToString(CultureInfo.InvariantCulture) + (Native.Dpi(this) != DeviceDpi ? " (WinForms reported " + DeviceDpi.ToString(CultureInfo.InvariantCulture) + ")" : "")
                    + ", glyphs=" + cfg.GlyphSet + ", text=" + cfg.TextSize + ", layout=" + cfg.Layout + ", accent=" + cfg.Accent + ", after=" + cfg.AfterLaunch + ", sort=" + cfg.Sort + ", bg=" + (string.IsNullOrEmpty(cfg.Background) ? "none" : cfg.Background)
                    + ", key=" + (string.IsNullOrEmpty(cfg.ApiKey) ? "missing" : "set") + ", start with Windows=" + (cfg.StartWithWindows ? "on" : "off") + ", detailed log=" + (cfg.Debug || cfg.Perf ? "on" : "off") + ", self-check=" + (cfg.TestLog ? "on" : "off"));
                if (cfg.TestLog) FunctionCheck();
                grid.Focus();
                EnsureFront();
                bool writable = TestWritable();   // a disk write: done before the fade starts, so it cannot land in the middle of it
                Program.CoverDone = delegate { OnCoverDone(); };
                Program.FadeOutCover(this);       // v2.29.0: the black cover waits until the launcher is painted and the UI thread is quiet, then fades away
                if (!writable)
                    MessageBox.Show(this, "This folder is read-only, so the launcher can't save settings or artwork here.\r\nMove the GameLauncher folder somewhere writable (for example D:\\Games\\GameLauncher).", "GameLauncher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (addAfterSetup) { addAfterSetup = false; AfterCover(AddGameMenu); }
                RefreshUpdateDot();                      // v2.41.0: from what the last automatic check found (no network)
                if (cfg.AutoUpdateCheck) AfterCover(AutoUpdateCheck);
            };
            ApplyAppearance(true);
            LayoutControls();
        }

        // ---------------- setup helpers

        static void EnsureFolders()
        {
            try
            {
                Directory.CreateDirectory(Paths.Shortcuts);
                Directory.CreateDirectory(Paths.Covers);
            }
            catch (Exception ex) { Log.Write("EnsureFolders: " + ex.Message); }
        }

        static bool TestWritable()
        {
            try
            {
                string p = Path.Combine(Paths.AppDir, ".write_test");
                File.WriteAllText(p, "x");
                File.Delete(p);
                return true;
            }
            catch { return false; }
        }

        void ImportKeyTxt()
        {
            if (!string.IsNullOrEmpty(cfg.ApiKey)) return;
            try
            {
                if (!File.Exists(Paths.KeyTxt)) return;
                foreach (string line in File.ReadAllLines(Paths.KeyTxt))
                {
                    string t = line.Trim();
                    if (t.Length > 0)
                    {
                        cfg.ApiKey = t;
                        cfg.Save();
                        Log.Write("Imported API key from SteamGridDB-API.txt");
                        break;
                    }
                }
            }
            catch { }
        }

        void SetupWatcher()
        {
            try
            {
                watcher = new FileSystemWatcher(Paths.Shortcuts);
                watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
                watcher.Changed += OnFsEvent;
                watcher.Error += delegate { Log.Write("Shortcuts watcher error (buffer overflow?): rescanning"); Post(ScheduleRescan); };
                watcher.Created += OnFsEvent;
                watcher.Deleted += OnFsEvent;
                watcher.Renamed += OnFsRenamed;
                watcher.EnableRaisingEvents = true;
            }
            catch (Exception ex) { Log.Write("Watcher failed: " + ex.Message); }
        }

        void OnFsEvent(object sender, FileSystemEventArgs e) { Post(ScheduleRescan); }
        void OnFsRenamed(object sender, RenamedEventArgs e) { Post(ScheduleRescan); }

        void ScheduleRescan()
        {
            rescanTimer.Stop();
            rescanTimer.Start();
        }

        void Post(MethodInvoker m)
        {
            try
            {
                if (IsHandleCreated && !IsDisposed) BeginInvoke(m);
            }
            catch { }
        }

        void RequestSave()
        {
            saveTimer.Stop();
            saveTimer.Start();
        }

        void SaveAll()
        {
            cfg.Save();
            lib.Save();
        }

        // ---------------- library

        // Which launcher a game comes from: by its link (.url) or by the folder its .lnk points into. Anything else is General.
        static string SourceOf(string url, string target)
        {
            string u = (url ?? "").Trim().ToLowerInvariant();
            if (u.StartsWith("steam://")) return "Steam";
            if (u.StartsWith("com.epicgames.launcher://")) return "Epic";
            if (u.StartsWith("uplay://") || u.StartsWith("ubisoftconnect://")) return "Ubisoft";
            if (u.StartsWith("shell:appsfolder")) return "Xbox";
            if (u.StartsWith("goggalaxy://")) return "GOG";
            if (u.StartsWith("origin://") || u.StartsWith("origin2://") || u.StartsWith("link2ea://")) return "EA";
            string t = (target ?? "").Replace('/', '\\').ToLowerInvariant();
            if (t.Length > 0)
            {
                if (t.Contains("\\steamapps\\")) return "Steam";
                if (t.Contains("\\epic games\\")) return "Epic";
                if (t.Contains("\\gog games\\") || t.Contains("\\gog galaxy\\games\\")) return "GOG";
                if (t.Contains("\\ubisoft game launcher\\games\\")) return "Ubisoft";
                if (t.Contains("\\xboxgames\\")) return "Xbox";
                if (t.Contains("\\ea games\\") || t.Contains("\\origin games\\") || t.Contains("\\electronic arts\\")) return "EA";
            }
            return "General";
        }

        static DateTime StampOf(string file)
        {
            try { return File.GetLastWriteTimeUtc(file); }
            catch (Exception) { return DateTime.MinValue; }
        }

        // A .url that was changed after it was first read (for example it was still being written): read its link again.
        static void ReloadLink(Game g)
        {
            DateTime st = StampOf(g.FullPath);
            if (st == g.Stamp) return;
            g.Stamp = st;
            if (!g.FullPath.EndsWith(".url", StringComparison.OrdinalIgnoreCase)) return;
            string url = ShortcutKinds.UrlOf(g.FullPath);
            g.Source = SourceOf(url, null);
            g.SteamLink = url != null && url.StartsWith("steam://", StringComparison.OrdinalIgnoreCase);
            g.SteamAppId = ShortcutKinds.SteamId(url);
            Log.Test("Shortcut changed, read again: " + g.FileName + " -> " + (url ?? "(no URL= line found)"));
        }

        static Game NewGame(string file, LibraryData lib)
        {
            Game g = new Game();
            g.FullPath = file;
            g.FileName = Path.GetFileName(file);
            g.Name = NameUtil.Display(Path.GetFileNameWithoutExtension(file));
            g.CachePath = Path.Combine(Paths.Covers, NameUtil.SafeFile(g.FileName) + ".jpg");
            g.LogoPath = Path.Combine(Paths.Logos, NameUtil.SafeFile(g.FileName) + ".png");
            g.LastPlayed = lib.GetLong(g.FileName, "last", 0);
            g.Favorite = lib.GetLong(g.FileName, "fav", 0) == 1;
            g.State = File.Exists(g.CachePath) ? ArtState.Ready : ArtState.Pending;
            g.LogoState = File.Exists(g.LogoPath) ? ArtState.Ready : ArtState.Pending;
            g.NameKey = NameUtil.Norm(g.Name);
            // SteamGridDB had nothing for this game recently: not asked again at every start (F5 asks again)
            if (g.State == ArtState.Pending && NegCache.Fresh(lib, g.FileName, "nf")) g.State = ArtState.NotFound;
            if (g.LogoState == ArtState.Pending && NegCache.Fresh(lib, g.FileName, "nologo")) { g.NoLogo = true; g.LogoState = ArtState.NotFound; }
            g.Stamp = StampOf(file);
            string kind = Path.GetExtension(file).ToLowerInvariant();
            if (kind == ".url")
            {
                string url = ShortcutKinds.UrlOf(file);
                g.Source = SourceOf(url, null);
                g.SteamLink = url != null && url.StartsWith("steam://", StringComparison.OrdinalIgnoreCase);
                g.SteamAppId = ShortcutKinds.SteamId(url);
                Log.Test("Shortcut: " + g.FileName + " -> " + (url ?? "(no URL= line found)") + (g.SteamAppId > 0 ? "  [Steam app " + g.SteamAppId.ToString(CultureInfo.InvariantCulture) + "]" : ""));
            }
            else
            {
                string tg = ShortcutTarget(file);
                g.Source = SourceOf(null, kind == ".lnk" ? tg : null);   // a real .exe / .bat in the Shortcuts folder is always General
                if (Log.TestOn)
                    Log.Test("Shortcut: " + g.FileName + " -> " + (tg ?? "(target could not be read)") + (tg != null && !File.Exists(tg) && !Directory.Exists(tg) ? "  [TARGET MISSING]" : ""));
            }
            return g;
        }

        void Rescan()
        {
            EnsureFolders();
            List<string> files = new List<string>();
            try
            {
                foreach (string f in Directory.GetFiles(Paths.Shortcuts))
                {
                    string ext = Path.GetExtension(f).ToLowerInvariant();
                    if (!ShortcutKinds.IsLaunchable(ext)) { Log.Test("Scan: ignored " + Path.GetFileName(f) + " (" + (ext.Length == 0 ? "no file extension" : ext + " is not a launchable type") + ")"); continue; }
                    if (lib.GetLong(Path.GetFileName(f), "hidden", 0) == 1) { Log.Test("Scan: hidden " + Path.GetFileName(f) + " (removed from the list earlier)"); continue; }
                    files.Add(f);
                }
            }
            catch (Exception ex) { Log.Write("Scan failed: " + ex.Message); }
            if (Log.TestOn)
                Log.Test("Scan: " + files.Count.ToString(CultureInfo.InvariantCulture) + " launchable file(s) in the Shortcuts folder ("
                    + string.Join(", ", files.GroupBy(x => Path.GetExtension(x).ToLowerInvariant()).Select(x => x.Key + " x" + x.Count().ToString(CultureInfo.InvariantCulture)).ToArray()) + ")");

            Dictionary<string, Game> old = new Dictionary<string, Game>(StringComparer.OrdinalIgnoreCase);
            foreach (Game g in all) old[g.FullPath] = g;

            List<Game> next = new List<Game>();
            List<Game> fresh = new List<Game>();
            foreach (string f in files)
            {
                Game g;
                if (old.TryGetValue(f, out g)) { old.Remove(f); ReloadLink(g); }
                else
                {
                    g = NewGame(f, lib);
                    fresh.Add(g);
                }
                next.Add(g);
            }
            foreach (Game gone in old.Values)
            {
                gone.Removed = true;
                gone.DropBmp();
            }
            if (next.Count != all.Count || fresh.Count > 0) Log.Write("Library: " + next.Count.ToString(CultureInfo.InvariantCulture) + " shortcut(s), " + fresh.Count.ToString(CultureInfo.InvariantCulture) + " new, " + old.Count.ToString(CultureInfo.InvariantCulture) + " removed");
            all = next;
            RefreshCategories();
            ApplyFilterSort();
            foreach (Game g in fresh) SetNameHint(g);
            foreach (Game g in fresh)
                if (g.State == ArtState.Pending) QueueCover(g);   // phase 1: the capsules
            logoPhaseDone = false;
            TryStartLogoPhase();                                                  // phase 2: the logos, as soon as no capsule is left
            UpdateBanner();
            Invalidate();
        }

        // Fetches the logo in the background so it is already cached when the game is launched. (A game with no portrait capsule can still have a logo.)
        void QueueMissingLogo(Game g)
        {
            if ((g.State != ArtState.Ready && g.State != ArtState.NotFound) || g.NoLogo || string.IsNullOrEmpty(cfg.ApiKey) || Sgdb.KeyRejected) return;
            if (File.Exists(g.LogoPath)) return;
            g.LogoState = ArtState.Fetching;
            art.EnqueueLogoLater(g);
        }

        bool logoPhaseDone;   // the logo phase has been queued and no new capsule work has appeared since

        // Every background capsule request goes through here: the game counts as "capsule to come" at once (so the logo phase waits for it)
        // and the logo phase is re-armed.
        void QueueCover(Game g)
        {
            if (g.State != ArtState.Ready) g.State = ArtState.Pending;
            logoPhaseDone = false;
            art.Enqueue(g, false, false);
        }

        // Phase 2 of the background download: the logos start once no capsule is waiting or downloading, all queued at the same moment so the
        // status line shows one total ("Fetching logos for N games") that only counts down. While capsules are still coming it just re-arms itself.
        void TryStartLogoPhase()
        {
            foreach (Game g in all)
                if (g.State == ArtState.Pending || g.State == ArtState.Fetching) { logoPhaseDone = false; return; }
            if (logoPhaseDone) return;
            logoPhaseDone = true;
            foreach (Game g in all) QueueMissingLogo(g);
        }

        // A shortcut called just "Game" tells nothing about the title: use the exe's product name, or its folder name.
        void SetNameHint(Game g)
        {
            try
            {
                if (!NameUtil.IsGeneric(NameUtil.SearchTerm(g.Name))) return;
                string target = ShortcutTarget(g.FullPath);
                if (string.IsNullOrEmpty(target) || !File.Exists(target)) return;
                string hint = GuessGameName(target);
                if (NameUtil.IsGeneric(hint)) hint = Path.GetFileName(Path.GetDirectoryName(target));
                if (NameUtil.IsGeneric(hint)) return;
                g.NameHint = hint;
                Log.Write("Generic shortcut name '" + g.Name + "': using '" + hint + "' for the artwork search");
            }
            catch (Exception ex) { Log.Write("Name hint failed: " + ex.Message); }
        }

        // Rebuilds the header tabs from the games there are: All plus one tab per launcher that has games (hidden when everything comes from one place).
        void RefreshCategories()
        {
            HashSet<string> present = new HashSet<string>();
            foreach (Game g in all) present.Add(g.Source);
            List<string> keys = new List<string>();
            if (present.Count >= 2)
            {
                keys.Add("All");
                foreach (string k in CategoryTabs.Order)
                    if (present.Contains(k)) keys.Add(k);
            }
            category = (keys.Count > 0 && keys.Contains(cfg.Category)) ? cfg.Category : "All";
            bool hadTabs = tabs.Visible;
            tabs.SetItems(keys, category);
            tabs.Visible = keys.Count > 0;
            if (hadTabs != tabs.Visible) UpdateHints();
            if (keys.Count == 0 && hIdx == -1) { hIdx = 0; HeaderMark(); }
        }

        void SetCategory(string key)
        {
            if (!CategoryTabs.Valid(key) || key == category) return;
            Game leaving = grid.FocusedGame;
            if (leaving != null) tabSel[category] = leaving.FileName;   // remember where you were in the tab you are leaving
            category = key;
            cfg.Category = key;
            Sfx.Tick();
            if (grid.FocusIndex > 0) grid.FocusIndex = 0;   // a tab you have not visited starts on its first game (SetItems scrolls there)
            ApplyFilterSort();
            string wantName;
            if (tabSel.TryGetValue(key, out wantName))      // a tab you have visited comes back to the game you left on
            {
                foreach (Game cand in grid.Items)
                    if (string.Equals(cand.FileName, wantName, StringComparison.OrdinalIgnoreCase)) { grid.FocusGame(cand); break; }
            }
            RequestSave();
        }

        // At start-up: select the game that was selected when the launcher was last used (when it is still in the list).
        void RestoreLastGame()
        {
            try
            {
                if (string.IsNullOrEmpty(cfg.LastGame)) return;
                foreach (Game g in grid.Items)
                    if (string.Equals(g.FileName, cfg.LastGame, StringComparison.OrdinalIgnoreCase)) { grid.FocusGame(g); break; }
            }
            catch (Exception ex) { Log.Write("Restore last game failed: " + ex.Message); }
        }

        void ApplyFilterSort()
        {
            IEnumerable<Game> q = all;
            if (category != "All")
                q = q.Where(x => x.Source == category);
            if (filter.Length > 0)
            {
                string fkey = NameUtil.Norm(filter);   // "counter strike" also finds "Counter-Strike 2"
                q = q.Where(x => x.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 || (fkey.Length > 0 && x.NameKey != null && x.NameKey.Contains(fkey)));
            }
            if (cfg.Sort == "Favorites")
                q = q.Where(x => x.Favorite).OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
            else if (cfg.Sort == "Recent")
                q = q.OrderByDescending(x => x.LastPlayed).ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
            else
                q = q.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
            List<Game> list = q.ToList();

            HashSet<Game> vis = new HashSet<Game>(list);
            if (all.Count > 400)   // only a huge library needs hidden covers freed; otherwise a tab / sort change would decode them all again
                foreach (Game g in all)
                    if (!vis.Contains(g)) g.DropBmp();

            grid.EmptyIsFilter = filter.Length > 0 && all.Count > 0;
            grid.EmptyIsFavorites = cfg.Sort == "Favorites" && filter.Length == 0 && all.Count > 0;
            grid.SetItems(list);
            Invalidate(new Rectangle(0, 0, ClientSize.Width, (int)(Backdrop.HeaderPx * (Native.Dpi(this) / 96f))));
        }

        void OnArtChanged(Game g)
        {
            grid.EnsureImages();
            if (Program.CoverBusy) coverRepaintHeld = true;   // v2.29.0: not in the middle of the intro fade; OnCoverDone repaints once
            else grid.Invalidate();
            TryStartLogoPhase();
            UpdateBanner();
            RequestSave();
            LaunchCardForm f = launchCard;
            if (f != null && !f.IsDisposed && launchCardGame == g && !f.HasLogo)
            {
                Bitmap logo = null;
                if (g.LogoState == ArtState.Ready && File.Exists(g.LogoPath)) logo = ImageUtil.LoadLogo(g.LogoPath);   // the logo arrived while the Launching card is up
                if (logo != null) f.SetLogo(logo);
                else f.SetLogoStatus(g.LogoState);   // still fetching, or why there is none
            }
        }

        static string GamesText(int n)
        {
            return n.ToString(CultureInfo.InvariantCulture) + (n == 1 ? " game" : " games");
        }

        void UpdateBanner()
        {
            string text = null;
            bool click = false;
            if (Sgdb.KeyRejected)
            {
                text = "SteamGridDB rejected the API key. Click here to check it in Settings.";
                click = true;
            }
            else if (string.IsNullOrEmpty(cfg.ApiKey) && all.Any(x => x.State == ArtState.NoKey))
            {
                text = "Add your SteamGridDB API key to download artwork. Click here to open Settings.";
                click = true;
            }
            // Two phases, one total each: first "Fetching artwork for N games" (every game whose capsule is still to come, counted from the start, so N
            // only counts down), then "Fetching logos for N games" (all queued together once the capsules are done).
            int capsules = all.Count(x => x.State == ArtState.Pending || x.State == ArtState.Fetching);
            string status = null;
            if (!click)
            {
                if (capsules > 0) status = "Fetching artwork for " + GamesText(capsules) + "\u2026";
                else
                {
                    int logos = all.Count(x => x.LogoState == ArtState.Fetching);
                    if (logos > 0) status = "Fetching logos for " + GamesText(logos) + "\u2026";
                }
            }
            grid.StatusText = status;
            bool changed = grid.Banner != text;
            grid.Banner = text;
            grid.BannerClickable = click;
            if (changed) grid.EnsureImages();
            grid.Invalidate();
        }

        void DoRefresh()
        {
            Sgdb.KeyRejected = false;
            Rescan();
            foreach (Game g in all)
            {
                if (g.NoLogo || lib.GetLong(g.FileName, "nologo", 0) > 0)   // the remembered "no logo" answers are asked again on F5
                {
                    g.NoLogo = false;
                    lib.Set(g.FileName, "nologo", null);
                    if (g.LogoState == ArtState.NotFound) g.LogoState = ArtState.Pending;
                }
            }
            foreach (Game g in all)
            {
                if (g.State == ArtState.Error || g.State == ArtState.NoKey || g.State == ArtState.NotFound || g.State == ArtState.Pending)
                    QueueCover(g);
            }
            logoPhaseDone = false;
            TryStartLogoPhase();
            UpdateBanner();
            grid.ShowToast("Rescanned " + all.Count.ToString(CultureInfo.InvariantCulture) + (all.Count == 1 ? " shortcut" : " shortcuts"));
        }

        // ---------------- actions

        void UpdateSortTip()
        {
            tips.SetToolTip(btnSort, cfg.Sort == "Favorites" ? "Showing favorites only (click for A\u2013Z)" : (cfg.Sort == "Recent" ? "Sorted by recently played (click for favorites)" : "Sorted A\u2013Z (click for recently played)"));
            btnSort.Glyph = cfg.Sort == "Favorites" ? "\uE735" : "\uE8CB";
            btnSort.Invalidate();
        }

        void OnTyped(char c)
        {
            if (c == ' ' && search.Box.Text.Length == 0) return;   // a space alone is not a search
            if (zone == 1) LeaveHeader();
            search.Box.Focus();
            search.Box.Text = search.Box.Text + c;
            search.Box.SelectionStart = search.Box.Text.Length;
        }

        void OnSearchKey(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                search.Box.Clear();
                grid.Focus();
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (grid.Items.Count > 0 && !InputShield.Active) LaunchGame(grid.Items[0]);
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (grid.Items.Count > 0)
                {
                    grid.FocusIndex = 0;
                    grid.Focus();
                    grid.Invalidate();
                }
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        // Target of a .lnk (null for other files or when it can't be read).
        static string ShortcutTarget(string lnk)
        {
            object sh = null, sc = null;
            try
            {
                string kind = Path.GetExtension(lnk).ToLowerInvariant();
                if (kind == ".exe" || kind == ".bat" || kind == ".cmd") return lnk;   // not a shortcut: the file itself is what runs
                if (kind != ".lnk") return null;
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null) return null;
                sh = Activator.CreateInstance(t);
                sc = t.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, sh, new object[] { lnk });
                string target = sc.GetType().InvokeMember("TargetPath", System.Reflection.BindingFlags.GetProperty, null, sc, null) as string;
                return string.IsNullOrEmpty(target) ? null : target;
            }
            catch { return null; }
            finally
            {
                try { if (sc != null) Marshal.ReleaseComObject(sc); } catch { }
                try { if (sh != null) Marshal.ReleaseComObject(sh); } catch { }
            }
        }

        // Shows a centred "Launching" message for 1.5 s, then starts the game (Esc / B cancels).
        void LaunchGame(Game g)
        {
            if (launching) return;
            // One press can arrive twice (the pad's A through XInput plus an Enter key sent by Steam Input or similar).
            if ((DateTime.UtcNow - lastLaunchUtc).TotalMilliseconds < 2500)
            {
                Log.Write("Ignored a repeated launch request: " + g.FileName);
                return;
            }
            launching = true;
            Sfx.Select();
            pendingLaunch = g;
            ShowLaunchCard(g);
            launchTimer.Start();
            Log.Debug("Launch requested: " + g.FileName);
        }

        // The "Launching" card: a window of the same kind as the game menu, over the same dim layer (see LaunchCardForm). If it cannot be shown the launch
        // simply goes ahead without it.
        void ShowLaunchCard(Game g)
        {
            HideLaunchCard();   // never two at once
            try
            {
                launchDim = Scrim.Over(this);
                Bitmap logo = null;
                if (File.Exists(g.LogoPath))
                {
                    logo = ImageUtil.LoadLogo(g.LogoPath);
                    if (logo == null) { try { File.Delete(g.LogoPath); } catch { } g.LogoState = ArtState.Pending; }   // damaged file: fetch it again below
                }
                ArtState ls = ArtState.Ready;
                if (logo == null)
                {
                    if (string.IsNullOrEmpty(cfg.ApiKey) || Sgdb.KeyRejected) ls = ArtState.NoKey;
                    else if (g.NoLogo) ls = ArtState.NotFound;
                    else
                    {
                        ls = ArtState.Fetching;
                        g.LogoState = ArtState.Fetching;
                        art.EnqueueLogo(g);   // front of the queue; the card picks the logo up if it arrives in time
                    }
                }
                LaunchCardForm f = new LaunchCardForm("Launching", g.Name, logo, Native.Dpi(this) / 96f, Screen.FromControl(this).Bounds);
                f.SetLogoStatus(ls);
                f.Show(this);
                launchCard = f;
                launchCardGame = g;
            }
            catch (Exception ex) { Log.Write("Launching card failed: " + ex.Message); }
        }

        void HideLaunchCard()
        {
            LaunchCardForm f = launchCard;
            launchCard = null;
            launchCardGame = null;
            if (f != null && !f.IsDisposed)
            {
                try { f.Close(); }   // fades out first when Fade menus is on
                catch (Exception) { }
            }
            IDisposable d = launchDim;
            launchDim = null;
            if (d != null)
            {
                try { d.Dispose(); }
                catch (Exception) { }
            }
        }

        void CancelLaunch()
        {
            if (!launching) return;
            launchTimer.Stop();
            launching = false;
            pendingLaunch = null;
            HideLaunchCard();
            Sfx.Back();
            grid.ShowToast("Launch cancelled");
            Log.Write("Launch cancelled");
        }

        void FinishLaunch()
        {
            Game g = pendingLaunch;
            launching = false;
            pendingLaunch = null;
            if (g == null) { HideLaunchCard(); return; }
            // v2.37.0: the Launching card (and its dim layer) now stays up until the launcher itself starts to fade (Minimize / Close), so the three fade out
            // together with the same length and curve; with Keep open, or if the launch fails, it goes away right here as before.
            lastLaunchUtc = DateTime.UtcNow;
            try
            {
                if (cfg.AfterLaunch == "Minimize" || (cfg.AfterLaunch == "Stay" && cfg.ExitCombo)) SnapshotProcs();
                ProcessStartInfo psi = new ProcessStartInfo(g.FullPath);
                psi.UseShellExecute = true;
                if (ShortcutKinds.IsRealFile(g.FullPath)) psi.WorkingDirectory = Path.GetDirectoryName(g.FullPath);   // a bare .exe / .bat starts in its own folder, like a shortcut would
                Log.Test("Launch: " + g.FileName + " (" + Path.GetExtension(g.FullPath).ToLowerInvariant() + (g.SteamAppId > 0 ? ", Steam app " + g.SteamAppId.ToString(CultureInfo.InvariantCulture) : (g.SteamLink ? ", steam link" : ""))
                    + "), after-launch=" + cfg.AfterLaunch + (psi.WorkingDirectory.Length > 0 ? ", working folder " + psi.WorkingDirectory : ""));
                Process started = Process.Start(psi);
                if (Log.TestOn) Log.Test("Launch: handed to Windows" + DescribeStarted(started));
                Log.Check("PASS", "Launch", g.Name + " was handed to Windows");
            }
            catch (Exception ex)
            {
                lastLaunchUtc = DateTime.MinValue;
                HideLaunchCard();
                System.ComponentModel.Win32Exception w32 = ex as System.ComponentModel.Win32Exception;
                Log.Test("Launch error: " + ex.GetType().Name + (w32 != null ? " (Windows error " + w32.NativeErrorCode.ToString(CultureInfo.InvariantCulture) + ")" : "") + ": " + ex.Message);
                string target = ShortcutTarget(g.FullPath);
                bool missing = !string.IsNullOrEmpty(target) && !File.Exists(target) && !Directory.Exists(target);
                Log.Write("Launch failed: " + g.FullPath + " - " + ex.Message + (missing ? " (shortcut target not found: " + target + ")" : ""));
                Log.Check("FAIL", "Launch", g.Name + ": " + ex.Message + (missing ? " (the shortcut's target is missing)" : ""));
                grid.ShowToast(missing ? "Can't launch " + g.Name + ": the shortcut's target is missing" : "Couldn't launch " + g.Name);
                return;
            }
            try
            {
                g.LastPlayed = DateTime.UtcNow.Ticks;
                lib.Set(g.FileName, "last", g.LastPlayed);
                cfg.LastGame = g.FileName;
                RequestSave();
                Log.Write("Launched: " + g.FileName);
                BeginHideLaunchers(g);
            }
            catch (Exception ex) { Log.Write("After launch: " + ex.Message); }   // v2.37.0: never leave the Launching card up because of a bookkeeping error
            if (cfg.AfterLaunch == "Minimize")
            {
                BeginWatch(g.Name, (g.SteamAppId > 0 || g.SteamLink) ? 300 : 120);
                restoreMax = WindowState == FormWindowState.Maximized;
                HideLaunchCard();   // its fade-out starts now, together with the launcher's
                StepAside(delegate
                {
                    if (IsDisposed) return;
                    WindowState = FormWindowState.Minimized;
                    try { Opacity = RestOpacity; } catch (Exception) { }   // back to full while minimized (invisible), so the restored window is normal
                });
            }
            else if (cfg.AfterLaunch == "Stay" && cfg.ExitCombo)
            {
                BeginWatch(g.Name, (g.SteamAppId > 0 || g.SteamLink) ? 300 : 120);
                watchQuiet = true;   // only so the exit card knows which processes are the game
                HideLaunchCard();
            }
            else if (cfg.AfterLaunch == "Close")
            {
                HideLaunchCard();   // its fade-out starts now, together with the launcher's
                StepAside(delegate { if (!IsDisposed) Close(); });
            }
            else HideLaunchCard();
        }

        // v2.29.0: work that must not run in the middle of the intro-to-launcher fade waits until the cover is gone.
        bool coverRepaintHeld;
        readonly List<MethodInvoker> afterCover = new List<MethodInvoker>();

        void AfterCover(MethodInvoker m)
        {
            if (Program.CoverBusy) afterCover.Add(m);
            else Post(m);
        }

        void OnCoverDone()
        {
            try
            {
                if (IsDisposed) return;
                grid.ReleaseHeldPaint();
                if (coverRepaintHeld) { coverRepaintHeld = false; grid.Invalidate(); }
                List<MethodInvoker> queued = new List<MethodInvoker>(afterCover);
                afterCover.Clear();
                foreach (MethodInvoker m in queued) Post(m);
            }
            catch (Exception ex) { Log.Write("After the intro fade: " + ex.Message); }
        }

        // Start-up reveal. Normally the window is simply shown. With Fade menus on and no intro cover to fade away, the window fades in itself.
        void RevealMain()
        {
            try
            {
                if (cfg.FadeMenus && Program.Cover == null && !IsDisposed)
                {
                    if (stepAsideFade == null) stepAsideFade = new OpacityFade(this);
                    // v2.29.0: started from the message loop, after the rest of the Shown handler (focus, bring to front, disk check) has finished,
                    // so none of that work lands inside the fade
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (!IsDisposed && stepAsideFade != null) stepAsideFade.Run(0.99, 500, delegate { if (!IsDisposed) Opacity = RestOpacity; });
                    }));
                    return;
                }
            }
            catch (Exception ex) { Log.Write("Fade in failed: " + ex.Message); }
            try { Opacity = RestOpacity; } catch (Exception) { }
        }

        // With Fade menus on, this window fades out (a short ease-out) and then runs done (minimize / close). Without the fade, or if it cannot run,
        // done runs at once, exactly as before. The opacity stays between 0 and 0.99 during the fade so the window does not switch mode.
        void StepAside(MethodInvoker done) { StepAside(done, RevealForm.FadeOutMs); }

        void StepAside(MethodInvoker done, int fadeMs)
        {
            try
            {
                if (RevealForm.FadeEnabled && Visible && !IsDisposed && WindowState != FormWindowState.Minimized)
                {
                    if (stepAsideFade == null) stepAsideFade = new OpacityFade(this);
                    Opacity = 0.99;
                    stepAsideFade.Run(0, fadeMs, done);
                    return;
                }
            }
            catch (Exception ex) { Log.Write("Fade out failed: " + ex.Message); }
            done();
        }

        // ---------------- hide launcher windows: after a game from Steam, Epic, GOG ... starts, minimize that launcher's own window
        void BeginHideLaunchers(Game g)
        {
            if (!cfg.HideLaunchers || g == null || g.Source == "General") return;
            if (cfg.AfterLaunch == "Close") return;   // this launcher is about to close, so nothing is left to do the minimizing
            hideDone.Clear();
            hidePids.Clear();
            hideTotal = 0;
            bool slow = g.SteamAppId > 0 || g.SteamLink;   // Steam may have to start or update first
            int secs = slow ? 120 : 75;
            hideUntil = DateTime.UtcNow.AddSeconds(secs);
            hideFollowsWatch = cfg.AfterLaunch == "Minimize" || (cfg.AfterLaunch == "Stay" && cfg.ExitCombo);
            hideTimer.Stop();
            hideTimer.Start();
            Log.Write("Hide launcher windows: watching for " + g.Source + " launcher windows for up to " + Num(secs) + " s");
        }

        void HideLauncherTick()
        {
            try
            {
                DateTime now = DateTime.UtcNow;
                if (now > hideUntil || (hideFollowsWatch && watchSeen && (now - watchFirst).TotalSeconds > 8))
                {
                    hideTimer.Stop();
                    hideDone.Clear();
                    hidePids.Clear();
                    Log.Debug("Hide launcher windows: finished (minimized " + Num(hideTotal) + " time(s))");
                    return;
                }
                if (launching || exitOpen) return;
                string hit = Native.MinimizeWindowsOf(LauncherProcs, hideDone, hidePids, SelfPidOf());
                if (hit == null) return;
                hideTotal++;
                Log.Write("Hide launcher windows: minimized " + hit);
                Log.Check("PASS", "Hide launcher windows", "minimized " + hit);
            }
            catch (Exception ex) { hideTimer.Stop(); Log.Write("Hide launcher windows failed: " + ex.Message); }
        }

        // ---------------- add a game: the + button (Ctrl+O) asks where the game comes from
        void AddGameMenu()
        {
            if (launching) return;
            Log.Write("Add game: chooser opened");
            List<MenuEntry> list = new List<MenuEntry>();
            string[] kinds = { "Steam", "Epic", "Xbox", "GOG", "Ubisoft", "EA" };
            string[] labels = { "Steam", "Epic Games", "Xbox / Game Pass", "GOG Galaxy", "Ubisoft Connect", "EA app" };
            string[] badges = { "S", "E", "X", "G", "U", "EA" };   // v2.39.0: one soft tile per launcher (no real logos)
            Color[] tints = { Color.FromArgb(90, 150, 210), Color.FromArgb(160, 165, 180), Color.FromArgb(90, 185, 110), Color.FromArgb(170, 120, 215), Color.FromArgb(70, 185, 200), Color.FromArgb(235, 120, 100) };
            MenuEntry allEntry = new MenuEntry();
            allEntry.Glyph = "\uE710";
            allEntry.Text = "All launchers";
            allEntry.Hint = "Scan all";
            allEntry.Action = delegate { AddFromAllLaunchers(); };
            list.Add(allEntry);
            list.Add(null);
            // v2.34.0: launchers that are on this PC come first; the ones that were not detected sit below their own divider, greyed.
            List<MenuEntry> missing = new List<MenuEntry>();
            for (int i = 0; i < kinds.Length; i++)
            {
                string kind = kinds[i];
                bool here = true;
                try { here = LauncherScan.IsInstalled(kind); } catch (Exception) { }   // a failed check must never hide the entry
                MenuEntry en = new MenuEntry();
                en.Glyph = "\uE7FC";
                en.Badge = badges[i];
                en.BadgeColor = tints[i];
                en.Text = labels[i];
                en.Hint = here ? null : "Not detected";
                en.Dim = !here;   // still clickable: the launcher may live somewhere unusual
                en.Action = delegate { AddFromLauncher(kind); };
                if (here) list.Add(en); else missing.Add(en);
            }
            if (missing.Count > 0)
            {
                if (missing.Count < kinds.Length) list.Add(null);
                list.AddRange(missing);
            }
            list.Add(null);
            MenuEntry exeEntry = new MenuEntry();   // v2.39.0: last group, just above "More ways to add"
            exeEntry.Glyph = "\uE8E5";
            exeEntry.Text = "A program (.exe)\u2026";
            exeEntry.Hint = "Pick a file";
            exeEntry.Action = delegate { AddGameFromExe(); };
            list.Add(exeEntry);
            AddEntry(list, "\uE712", "More ways to add\u2026", delegate { AddOtherMenu(); });
            MethodInvoker chosen = null;
            using (GameMenuForm f = new GameMenuForm("Add games from", false, list, Native.Dpi(this) / 96f, Screen.FromControl(this).Bounds))
            {
                using (Scrim.Over(this)) { f.ShowDialog(this); }
                chosen = f.Chosen;
            }
            if (chosen != null) chosen();
            else Log.Write("Add game: chooser closed without a choice");
        }

        // The less common ways to add a game: a folder of games (Battle.net, itch, ...), one program, or a link / game ID.
        void AddOtherMenu()
        {
            Log.Write("Add game: other chooser opened");
            List<MenuEntry> list = new List<MenuEntry>();
            AddEntry(list, "\uE8B7", "A folder of games\u2026", delegate { AddGamesFromFolder(); });
            AddEntry(list, "\uE71B", "A link or game ID\u2026", delegate { AddGameFromLink(); });
            MethodInvoker chosen = null;
            using (GameMenuForm f = new GameMenuForm("More ways to add", false, list, Native.Dpi(this) / 96f, Screen.FromControl(this).Bounds))
            {
                using (Scrim.Over(this)) { f.ShowDialog(this); }
                chosen = f.Chosen;
            }
            if (chosen != null) chosen();
            else Log.Write("Add game: other chooser closed without a choice");
        }

        static string UpperFirst(string s) { return string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1); }
        static string Num(int v) { return v.ToString(CultureInfo.InvariantCulture); }

        static string FolderHint(string kind)
        {
            switch (kind)
            {
                case "Steam": return "your Steam library folder (the one that contains steamapps)";
                case "Epic": return "the folder the Epic Games Store installs games into (for example Epic Games)";
                case "Xbox": return "the folder the Xbox app installs games into (usually XboxGames)";
                case "Ubisoft": return "the folder Ubisoft Connect installs games into (the one called games)";
                case "EA": return "the folder the EA app installs games into (usually EA Games)";
                default: return "the folder GOG Galaxy installs games into (for example GOG Games)";
            }
        }

        // One launcher: find its games by itself. Three outcomes, each with its own plain message:
        //   games found                  -> the tick list
        //   launcher found, no games     -> "No Xbox games yet" (nothing is wrong, so no folder window is forced on the person)
        //   launcher not found           -> "The Xbox app wasn't found"
        // In the last two the folder window is only offered (Choose folder...), for games kept somewhere unusual.
        void AddFromLauncher(string kind)
        {
            string app = LauncherScan.AppName(kind), shortName = LauncherScan.ShortName(kind);
            Log.Write("Add from " + kind + ": started");
            List<SteamGame> games;
            try { games = LauncherScan.Detect(kind); }
            catch (Exception ex) { Log.Write("Add from " + kind + ": detection failed: " + ex.Message); games = new List<SteamGame>(); }
            string noun = "installed";
            if (games.Count == 0)
            {
                bool installed = false;
                try { installed = LauncherScan.IsInstalled(kind); } catch (Exception) { }
                Log.Write("Add from " + kind + ": no games found by itself (launcher " + (installed ? "detected" : "not detected") + ")");
                Log.Check(installed ? "INFO" : "WARN", "Add games from " + shortName, installed ? "the launcher is installed but no installed games were found" : "the launcher was not detected on this PC");
                string head, body, noText;
                if (installed)
                {
                    head = "No " + shortName + " games yet";
                    body = UpperFirst(app) + " is installed, but it has no installed games. Install a game there and try again, or choose a folder if your games are somewhere else.";
                    noText = "OK";
                }
                else
                {
                    head = UpperFirst(app) + " wasn't found";
                    body = "It doesn't look like " + app + " is installed on this PC. If your games are in a folder anyway, you can choose it yourself.";
                    noText = "Cancel";
                }
                if (!ConfirmForm.Ask(this, "Add games", head, body, "Choose folder\u2026", noText)) { Log.Write("Add from " + kind + ": closed without choosing a folder"); return; }
                string root = AskFolder("Choose " + FolderHint(kind) + ".", LauncherScan.LikelyFolder(kind));
                if (root == null) { Log.Write("Add from " + kind + ": no folder chosen"); return; }
                Log.Write("Add from " + kind + ": folder " + root);
                try { games = LauncherScan.ScanKind(root, kind); }
                catch (Exception ex)
                {
                    Log.Write("Add from " + kind + ": scan failed: " + ex.Message);
                    Log.Check("FAIL", "Add games from " + shortName, "couldn't read the chosen folder: " + ex.Message);
                    grid.ShowToast("Couldn't read that folder");
                    return;
                }
                noun = "found";
                if (games.Count == 0) { grid.ShowToast("No games found in that folder"); return; }
            }
            Log.Write("Add from " + kind + ": " + games.Count.ToString(CultureInfo.InvariantCulture) + " game(s) listed");
            Log.Check("PASS", "Add games from " + shortName, Num(games.Count) + " game(s) listed");
            PickAndAdd(games, "Add " + kind + " games", noun, kind);
        }

        // Every launcher at once: ONE tick list with the installed games of Steam, Epic, Xbox, GOG, Ubisoft and EA (the list has the search, Hide added,
        // LT / RT letter jumps and X = tick all shown), so a big library is one pass instead of six.
        void AddFromAllLaunchers()
        {
            Log.Write("Add from all launchers: started");
            List<SteamGame> found = new List<SteamGame>();
            string[] kinds = { "Steam", "Epic", "Xbox", "GOG", "Ubisoft", "EA" };
            foreach (string kind in kinds)
            {
                try
                {
                    List<SteamGame> part = LauncherScan.Detect(kind);
                    Log.Write("Add from all launchers: " + kind + " " + Num(part.Count) + " game(s)");
                    found.AddRange(part);
                }
                catch (Exception ex) { Log.Write("Add from all launchers: " + kind + " failed: " + ex.Message); }
            }
            if (found.Count == 0)
            {
                Log.Check("WARN", "Add games from all launchers", "no installed games found in any launcher");
                grid.ShowToast("No installed games found in any launcher");
                return;
            }
            found.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            Log.Check("PASS", "Add games from all launchers", Num(found.Count) + " game(s) listed");
            PickAndAdd(found, "Add games from all launchers", "installed", "all launchers");
        }

        // The standard Windows folder window. Returns the chosen folder, or null.
        string AskFolder(string description, string startAt)
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                d.Description = description;
                d.ShowNewFolderButton = false;
                if (!string.IsNullOrEmpty(startAt) && Directory.Exists(startAt)) d.SelectedPath = startAt;
                else d.RootFolder = Environment.SpecialFolder.MyComputer;   // no likely folder: start at This PC, not at the Desktop
                return d.ShowDialog(this) == DialogResult.OK ? d.SelectedPath : null;
            }
        }

        // From another folder: EA, Ubisoft, itch ... anything that keeps one folder per game.
        void AddGamesFromFolder()
        {
            Log.Write("Add from folder: started");
            string root = AskFolder("Choose a folder that holds your games (one folder per game, for example Epic Games, GOG Games, XboxGames or EA Games).", LauncherScan.GuessFolder());
            if (root == null) { Log.Write("Add from folder: no folder chosen"); return; }
            Log.Write("Add from folder: " + root);
            List<SteamGame> games;
            try { games = LauncherScan.Scan(root); }
            catch (Exception ex)
            {
                Log.Write("Add from folder: scan failed: " + ex.Message);
                grid.ShowToast("Couldn't read that folder");
                return;
            }
            if (games.Count == 0) { grid.ShowToast("No games found in that folder"); return; }
            PickAndAdd(games, "Add games from folder", "found", "folder");
        }

        // The tick window, then a clean shortcut in the Shortcuts folder for each ticked game.
        void PickAndAdd(List<SteamGame> games, string title, string noun, string tag)
        {
            List<SteamGame> picked;
            using (SteamPickForm f = new SteamPickForm(games, Native.Dpi(this) / 96f, Screen.FromControl(this).Bounds, title, noun))
            {
                DialogResult pr;
                using (Scrim.Over(this)) { pr = f.ShowDialog(this); }
                if (pr != DialogResult.OK) { Log.Write("Add from " + tag + ": cancelled"); return; }
                picked = f.Picked;
            }
            EnsureFolders();
            int added = 0, skipped = 0;
            foreach (SteamGame sg in picked)
            {
                try
                {
                    string file = WriteFoundShortcut(sg);
                    if (file == null) { skipped++; Log.Write("Add from " + tag + ": " + sg.Name + " already has a shortcut"); }
                    else { added++; Log.Write("Added from " + tag + " (" + sg.Source + "): " + sg.Name + " -> " + file); }
                }
                catch (Exception ex)
                {
                    skipped++;
                    Log.Write("Add from " + tag + " failed for " + sg.Name + ": " + ex.Message);
                }
            }
            Log.Check(added > 0 ? "PASS" : "WARN", "Add games", Num(added) + " added, " + Num(skipped) + " skipped (" + tag + ")");
            grid.ShowToast(added == 1 ? "Added 1 game" : (added > 0 ? "Added " + added.ToString(CultureInfo.InvariantCulture) + " games" : "Nothing was added"));
            Rescan();
        }

        // Steam games get their steam:// shortcut, Epic / Xbox a .url, everything with a program a .lnk. Returns the file name, or null when it already exists.
        static string WriteFoundShortcut(SteamGame sg)
        {
            if (sg.AppId > 0) return SteamLib.MakeShortcut(sg);
            string name = LauncherScan.SafeName(sg.Name);
            if (name.Length == 0) name = "Game";
            string ext = sg.Url != null ? ".url" : ".lnk";
            string path = Path.Combine(Paths.Shortcuts, name + ext);
            if (File.Exists(path) || File.Exists(Path.Combine(Paths.Shortcuts, name + ".url")) || File.Exists(Path.Combine(Paths.Shortcuts, name + ".lnk")))
            {
                path = Path.Combine(Paths.Shortcuts, name + " (" + sg.Source + ")" + ext);   // same title from another launcher: keep both
                if (File.Exists(path)) return null;
            }
            if (sg.Url != null) File.WriteAllText(path, "[InternetShortcut]\r\nURL=" + sg.Url + "\r\n", new UTF8Encoding(false));
            else if (sg.Exe != null) MakeShortcut(path, sg.Exe);
            else return null;
            return Path.GetFileName(path);
        }

        // A web link or launcher link (steam://, Epic, Xbox shell:AppsFolder, https://...) becomes a .url shortcut. A bare number is taken as a Steam game ID.
        void AddGameFromLink()
        {
            string link = PromptForm.Ask(this, "Add game", "Link to start the game (or a Steam game ID):", "");
            if (string.IsNullOrEmpty(link)) { Log.Write("Add link: cancelled at the link prompt"); return; }
            link = link.Trim();
            int sid;
            if (int.TryParse(link, NumberStyles.None, CultureInfo.InvariantCulture, out sid) && sid > 0) link = "steam://rungameid/" + sid.ToString(CultureInfo.InvariantCulture);
            if (File.Exists(link)) { Log.Write("Add link: that is a file, not a link: " + link); grid.ShowToast("That is a program: use \"From a program\" instead"); return; }
            if (link.IndexOf(':') < 2 || link.IndexOf('\r') >= 0 || link.IndexOf('\n') >= 0) { Log.Write("Add link: not a link: " + link); grid.ShowToast("That doesn't look like a link"); return; }
            Log.Write("Add link: " + link);

            string name = PromptForm.Ask(this, "Add game", "What is the name of the game?", "");
            if (string.IsNullOrEmpty(name)) { Log.Write("Add link: cancelled at the name prompt"); return; }
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c.ToString(), "");
            name = name.Trim().TrimEnd('.');
            if (name.Length == 0) { Log.Write("Add link: the name had no usable characters"); grid.ShowToast("That name can't be used"); return; }

            EnsureFolders();
            string url = Path.Combine(Paths.Shortcuts, name + ".url");
            if (File.Exists(url) || File.Exists(Path.Combine(Paths.Shortcuts, name + ".lnk")))
            {
                if (MessageBox.Show(this, "\"" + name + "\" is already in your library. Replace its shortcut?", "GameLauncher",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) { Log.Write("Add link: replace declined for " + name); return; }
            }
            try
            {
                File.WriteAllText(url, "[InternetShortcut]\r\nURL=" + link + "\r\n", new UTF8Encoding(false));
                Log.Write("Added game: " + name + " -> " + link);
                grid.ShowToast("Added " + name);
                Rescan();
            }
            catch (Exception ex)
            {
                Log.Write("Add link failed: " + ex.Message);
                MessageBox.Show(this, "Couldn't create the shortcut:\r\n" + ex.Message, "GameLauncher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Test log only: what Windows gave back for a launch. Never throws (a process that already exited can't be asked for its name).
        static string DescribeStarted(Process p)
        {
            if (p == null) return " (no process handle: the shell or a launcher took over)";
            try { return ", process " + p.Id.ToString(CultureInfo.InvariantCulture) + " (" + p.ProcessName + ")"; }
            catch (Exception) { return ", process (already finished)"; }
        }

        // Function test log: a checklist of what works, written when the log starts or is switched on.
        //   PASS = works   WARN = works, but have a look   FAIL = broken   INFO = for your information
        // Later events (launching, artwork lookups, game tracking, adding games) write their own [check] line as they happen.
        // The detailed [test] lines are still written next to it.
        void FunctionCheck()
        {
            if (!Log.TestOn) return;
            Log.CheckReset();
            System.Diagnostics.Stopwatch checkWatch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                Log.Write("[check] ---- Startup self-check (PASS = works, WARN = works but look at it, FAIL = broken, INFO = for your information) ----");
                Log.Test("Setup: " + AppInfo.Full + ", Windows " + Environment.OSVersion.Version + (Environment.Is64BitOperatingSystem ? " (64-bit)" : " (32-bit)")
                    + ", launcher running as " + (Environment.Is64BitProcess ? "64" : "32") + "-bit, .NET " + Environment.Version);
                Log.Test("Setup: folder " + Paths.AppDir + ", after-launch=" + cfg.AfterLaunch);

                // files and folders
                if (TestWritable()) Log.Check("PASS", "Folder is writable", Paths.AppDir);
                else Log.Check("FAIL", "Folder is writable", "the launcher can't write next to the exe; move the folder out of Program Files");
                if (Directory.Exists(Paths.Shortcuts)) Log.Check("PASS", "Shortcuts folder", "found");
                else Log.Check("FAIL", "Shortcuts folder", "missing (it is created when you add a game)");
                if (File.Exists(Paths.Library + ".bad")) Log.Check("WARN", "Game data (library.json)", "an unreadable copy was kept as library.json.bad, so earlier choices may have been reset");
                else Log.Check("PASS", "Game data (library.json)", "no problems recorded");

                // artwork
                if (string.IsNullOrEmpty(cfg.ApiKey)) Log.Check("WARN", "Artwork key", "no SteamGridDB key set, so tiles get no artwork (Settings > Artwork)");
                else if (Sgdb.KeyRejected) Log.Check("FAIL", "Artwork key", "SteamGridDB rejected the key");
                else Log.Check("PASS", "Artwork key", "set");

                // the game list
                int total = all.Count, ready = all.Count(x => x.State == ArtState.Ready), failed = all.Count(x => x.State == ArtState.Error);
                if (total == 0) Log.Check("INFO", "Game list", "empty: no shortcuts in the Shortcuts folder yet");
                else Log.Check("PASS", "Game list", Num(total) + " game(s), " + Num(all.Count(x => x.SteamAppId > 0)) + " with a Steam app id");
                if (total > 0)
                    Log.Check(failed > 0 ? "WARN" : "INFO", "Artwork so far", Num(ready) + " of " + Num(total) + " tiles have artwork" + (failed > 0 ? ", " + Num(failed) + " failed to download" : "")
                        + " (the rest load in the background and each lookup gets its own line)");

                int programs = 0, okTargets = 0, links = 0;
                foreach (Game g in all)
                {
                    if (g.FullPath.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                    {
                        programs++;
                        string t = null;
                        try { t = ShortcutTarget(g.FullPath); } catch (Exception) { }
                        if (string.IsNullOrEmpty(t)) Log.Check("WARN", "Shortcut '" + g.Name + "'", "its target couldn't be read");
                        else if (File.Exists(t) || Directory.Exists(t)) okTargets++;
                        else Log.Check("FAIL", "Shortcut '" + g.Name + "'", "the target is missing: " + t);
                    }
                    else if (g.FullPath.EndsWith(".url", StringComparison.OrdinalIgnoreCase)) links++;
                }
                if (programs > 0 && okTargets == programs) Log.Check("PASS", "Shortcut targets", "all " + Num(programs) + " program shortcut(s) point at something that exists");
                if (links > 0) Log.Check("INFO", "Link shortcuts", Num(links) + " (Steam / launcher links are checked when you launch them)");

                int shown = 0;
                foreach (string f in Directory.GetFiles(Paths.Shortcuts))
                {
                    if (++shown > 150) { Log.Test("Shortcuts: (more files not listed)"); break; }
                    string ext = Path.GetExtension(f).ToLowerInvariant();
                    Log.Test("Shortcuts: " + Path.GetFileName(f) + "  [" + (ShortcutKinds.IsLaunchable(ext) ? "accepted" : "ignored: not a launchable type") + "]");
                }

                // every launcher: installed? games readable?
                foreach (string kind in new string[] { "Steam", "Epic", "Xbox", "GOG", "Ubisoft", "EA" })
                {
                    string name = "Launcher: " + UpperFirst(LauncherScan.AppName(kind));
                    try
                    {
                        bool here = LauncherScan.IsInstalled(kind);
                        List<SteamGame> found = LauncherScan.Detect(kind);
                        if (found.Count > 0)
                            Log.Check("PASS", name, (here ? "found" : "games found (the launcher itself wasn't detected)") + ", " + Num(found.Count) + " game(s) readable, " + Num(found.Count(x => x.Added)) + " already added");
                        else if (here) Log.Check("INFO", name, "found, but no installed games");
                        else Log.Check("INFO", name, "not installed on this PC (nothing to check)");
                    }
                    catch (Exception ex) { Log.Check("FAIL", name, "the check crashed: " + ex.Message); }
                }

                Log.Check("INFO", "Settings", "game controller " + (cfg.Gamepad ? "on" : "off") + ", exit-game shortcut " + (cfg.ExitCombo ? "on" : "off") + ", after launching = " + cfg.AfterLaunch
                    + ", hide launcher windows " + (cfg.HideLaunchers ? "on" : "off") + ", block Steam Input double presses " + (cfg.BlockSteamInput ? "on" : "off"));
                SelfCheckExtras();
                checkWatch.Stop();
                Log.Check(checkWatch.ElapsedMilliseconds > 1500 ? "WARN" : "INFO", "Self-check time", Num((int)checkWatch.ElapsedMilliseconds) + " ms"
                    + (checkWatch.ElapsedMilliseconds > 1500 ? " (slow: a launcher scan or the disk is taking long; this only happens while the self-check is on)" : ""));
                Log.CheckSummary();
            }
            catch (Exception ex) { Log.Check("FAIL", "Startup self-check", "stopped early: " + ex.Message); }
        }

        // Conflict and health checks added in v2.16.0. Each block is separate so one failing check never hides the others.
        void SelfCheckExtras()
        {
            // a second copy running
            try
            {
                string me;
                using (Process cur = Process.GetCurrentProcess()) me = cur.ProcessName;
                Process[] same = Process.GetProcessesByName(me);
                int copies = same.Length;
                foreach (Process p in same) p.Dispose();
                if (copies > 1) Log.Check("WARN", "Single copy", Num(copies) + " copies of " + me + " are running; two copies fight over the controller and config.ini");
                else Log.Check("PASS", "Single copy", "only one launcher is running");
            }
            catch (Exception ex) { Log.Check("WARN", "Single copy", "couldn't check: " + ex.Message); }

            // config.ini and disk space
            try
            {
                if (File.Exists(Paths.Config)) { File.ReadAllText(Paths.Config); Log.Check("PASS", "config.ini", "found and readable"); }
                else Log.Check("INFO", "config.ini", "not written yet (it is created when you save settings)");
            }
            catch (Exception ex) { Log.Check("FAIL", "config.ini", "can't be read: " + ex.Message); }
            try
            {
                DriveInfo di = new DriveInfo(Path.GetPathRoot(Paths.AppDir));
                long mb = di.AvailableFreeSpace / (1024 * 1024);
                Log.Check(mb < 100 ? "WARN" : "PASS", "Free disk space", Num((int)Math.Min(mb, 99999999L)) + " MB free on " + di.Name + (mb < 100 ? " (artwork and settings may fail to save)" : ""));
            }
            catch (Exception) { Log.Check("INFO", "Free disk space", "can't be read for this drive (network share?)"); }

            // optional files named in settings
            if (!string.IsNullOrEmpty(cfg.Background))
            {
                if (File.Exists(Path.Combine(Paths.AppDir, cfg.Background))) Log.Check("PASS", "Background picture", cfg.Background);
                else Log.Check("WARN", "Background picture", cfg.Background + " is set but the file is missing");
            }
            if (!string.IsNullOrEmpty(cfg.IntroVideo))
            {
                if (File.Exists(Path.Combine(Paths.AppDir, cfg.IntroVideo))) Log.Check("PASS", "Intro video", cfg.IntroVideo);
                else Log.Check("WARN", "Intro video", cfg.IntroVideo + " is set but the file is missing, so the default intro plays");
            }

            // two games with the same name
            try
            {
                HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                List<string> dups = new List<string>();
                foreach (Game g in all) if (!names.Add(g.Name)) dups.Add(g.Name);
                if (dups.Count > 0) Log.Check("WARN", "Duplicate games", Num(dups.Count) + " game name(s) appear twice: " + string.Join(", ", dups.Take(5).ToArray()));
                else if (all.Count > 0) Log.Check("PASS", "Duplicate games", "every game name is unique");
            }
            catch (Exception ex) { Log.Check("WARN", "Duplicate games", "couldn't check: " + ex.Message); }

            // controller and Steam Input
            try
            {
                XInput.State st;
                uint r = XInput.Get(0, out st);
                if (!cfg.Gamepad) Log.Check("INFO", "Controller", "turned off in Settings");
                else if (pad.Connected) Log.Check("PASS", "Controller", "connected and being read");
                else if (r == 0 || r == 1167) Log.Check("INFO", "Controller", "XInput works, no controller connected right now");
                else Log.Check("WARN", "Controller", "XInput returned error " + Num((int)r) + "; controller support may not work");

                bool steamOn = false;
                Process[] sp = Process.GetProcessesByName("steam");
                steamOn = sp.Length > 0;
                foreach (Process p in sp) p.Dispose();
                if (cfg.Gamepad && steamOn && !cfg.BlockSteamInput) Log.Check("WARN", "Steam Input", "Steam is running and the double-press guard is off, so a pad press can arrive twice");
                else if (cfg.Gamepad && steamOn) Log.Check("PASS", "Steam Input", "Steam is running and the double-press guard is on");
                else Log.Check("INFO", "Steam Input", steamOn ? "Steam is running, controller is off here" : "Steam is not running, nothing to guard against");
            }
            catch (Exception ex) { Log.Check("WARN", "Controller", "couldn't check: " + ex.Message); }

            // settings that cancel each other
            if (cfg.HideLaunchers && cfg.AfterLaunch == "Close") Log.Check("WARN", "Hide launcher windows", "has no effect while After launching = Close (the launcher exits first)");
            else Log.Check("PASS", "Settings conflicts", "no switches cancel each other");

            // screen, DPI, own resource use
            try
            {
                Rectangle wa = Screen.FromControl(this).WorkingArea;
                Log.Check("INFO", "Screen", Num(wa.Width) + "x" + Num(wa.Height) + " at " + Num(Native.Dpi(this)) + " dpi, window " + Num(Width) + "x" + Num(Height));
                using (Process me = Process.GetCurrentProcess())
                {
                    int ws = (int)(me.WorkingSet64 / (1024 * 1024)), priv = (int)(me.PrivateMemorySize64 / (1024 * 1024));
                    Log.Check(ws > 600 ? "WARN" : "PASS", "Launcher memory", Num(ws) + " MB in use (" + Num(priv) + " MB private), " + Num(me.HandleCount) + " handles, " + Num(me.Threads.Count) + " threads"
                        + (ws > 600 ? " (high for a launcher)" : ""));
                    if (me.HandleCount > 2000) Log.Check("WARN", "Handles", Num(me.HandleCount) + " open handles at start-up is unusually many");
                }
            }
            catch (Exception ex) { Log.Check("WARN", "Resource use", "couldn't check: " + ex.Message); }
        }

        // ---------------- add a game from an .exe
        void AddGameFromExe()
        {
            string exe;
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Choose the game's .exe";
                d.Filter = "Programs (*.exe)|*.exe|All files|*.*";
                d.CheckFileExists = true;
                d.DereferenceLinks = true;
                if (d.ShowDialog(this) != DialogResult.OK) { Log.Write("Add game: no file chosen"); return; }
                exe = d.FileName;
            }
            Log.Write("Add game: picked " + exe);

            string name = PromptForm.Ask(this, "Add game", "What is the name of the game?", GuessGameName(exe));
            if (string.IsNullOrEmpty(name)) { Log.Write("Add game: cancelled at the name prompt"); return; }   // cancelled or left empty

            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c.ToString(), "");
            name = name.Trim().TrimEnd('.');
            if (name.Length == 0) { Log.Write("Add game: the name had no usable characters"); grid.ShowToast("That name can't be used"); return; }

            EnsureFolders();
            string lnk = Path.Combine(Paths.Shortcuts, name + ".lnk");
            if (File.Exists(lnk) || File.Exists(Path.Combine(Paths.Shortcuts, name + ".url")))
            {
                if (MessageBox.Show(this, "\"" + name + "\" is already in your library. Replace its shortcut?", "GameLauncher",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) { Log.Write("Add game: replace declined for " + name); return; }
            }

            try
            {
                MakeShortcut(lnk, exe);
                Log.Write("Added game: " + name + " -> " + exe);
                grid.ShowToast("Added " + name);
                Rescan();
            }
            catch (Exception ex)
            {
                Log.Write("Add game failed: " + ex.Message);
                MessageBox.Show(this, "Couldn't create the shortcut:\r\n" + ex.Message, "GameLauncher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        static string GuessGameName(string exe)
        {
            try
            {
                string pn = FileVersionInfo.GetVersionInfo(exe).ProductName;
                if (!string.IsNullOrWhiteSpace(pn) && pn.Trim().Length > 1) return pn.Trim();
            }
            catch { }
            return Path.GetFileNameWithoutExtension(exe);
        }

        // Creates a .lnk through the Windows Script Host (late-bound, so no extra references are needed).
        static void MakeShortcut(string lnkPath, string target)
        {
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            if (t == null) throw new InvalidOperationException("Windows Script Host is not available.");
            object sh = Activator.CreateInstance(t);
            object sc = null;
            try
            {
                System.Reflection.BindingFlags inv = System.Reflection.BindingFlags.InvokeMethod;
                System.Reflection.BindingFlags set = System.Reflection.BindingFlags.SetProperty;
                sc = t.InvokeMember("CreateShortcut", inv, null, sh, new object[] { lnkPath });
                Type st = sc.GetType();
                st.InvokeMember("TargetPath", set, null, sc, new object[] { target });
                st.InvokeMember("WorkingDirectory", set, null, sc, new object[] { Path.GetDirectoryName(target) });
                st.InvokeMember("IconLocation", set, null, sc, new object[] { target + ",0" });
                st.InvokeMember("Save", inv, null, sc, null);
            }
            finally
            {
                if (sc != null) Marshal.ReleaseComObject(sc);
                Marshal.ReleaseComObject(sh);
            }
        }

        // Called by Program.Main on start-up, before the intro video. Does nothing unless this is a first start.
        public void RunFirstSetup()
        {
            if (!NeedsSetup) return;
            NeedsSetup = false;
            try { RunSetup(false); }
            catch (Exception ex) { Log.Write("Setup wizard failed: " + ex); }
        }

        // live = opened from Settings while the launcher is on screen; otherwise it is the first-run wizard (window not shown yet).
        void RunSetup(bool live)
        {
            string keyBefore = cfg.ApiKey;
            bool autoBefore = cfg.StartWithWindows;
            bool updBefore = cfg.AutoUpdateCheck;
            Log.Write("Setup wizard " + (live ? "opened from Settings" : "started (first run)") + (string.IsNullOrEmpty(cfg.ApiKey) ? ", no API key yet" : ""));
            using (SetupForm f = new SetupForm(cfg, live))
            {
                DialogResult dr = live ? f.ShowDialog(this) : f.ShowDialog();
                Sfx.Enabled = cfg.Sounds;
                cfg.SetupDone = true;
                if (dr == DialogResult.OK)
                {
                    cfg.Save();
                    if (cfg.StartWithWindows != autoBefore) AutoStart.Apply(cfg);
                    pad.Enabled = cfg.Gamepad;
                    ApplyAppearance(f.BgChanged);   // also applies Dim behind menus and Fade menus
                    if (cfg.ApiKey != keyBefore) Sgdb.KeyRejected = false;
                    Log.Write("Setup wizard finished: accent=" + cfg.Accent + ", bg=" + (string.IsNullOrEmpty(cfg.Background) ? "none (accent colour)" : cfg.Background)
                        + ", key=" + (string.IsNullOrEmpty(cfg.ApiKey) ? "missing" : "set") + ", sounds=" + (cfg.Sounds ? "on" : "off") + ", intro=" + (cfg.IntroEnabled ? "on" : "off")
                        + ", pad=" + (cfg.Gamepad ? "on" : "off") + ", glyphs=" + cfg.GlyphSet + ", display=" + cfg.DisplayMode + ", after=" + cfg.AfterLaunch + ", dim=" + (cfg.DimDialogs ? "on" : "off") + ", fade=" + (cfg.FadeMenus ? "on" : "off"));
                    if (live)
                    {
                        SetFullscreen(cfg.DisplayMode == "Fullscreen");
                        foreach (Game g in all)
                        {
                            if (g.State == ArtState.NoKey || g.State == ArtState.Pending || (cfg.ApiKey != keyBefore && g.State == ArtState.Error))
                                QueueCover(g);
                        }
                        UpdateBanner();
                        RefreshUpdateDot();   // v2.42.0: the wizard now also holds the update-check switch
                        if (cfg.AutoUpdateCheck && !updBefore) AutoUpdateCheck();
                        if (f.AddGamesAfter) BeginInvoke(new MethodInvoker(AddGameMenu));
                    }
                    else addAfterSetup = f.AddGamesAfter;
                }
                else
                {
                    Theme.ApplyAccent(cfg.Accent);
                    if (!live) cfg.Save();   // remember that it was skipped, so it does not come back every start
                    Log.Write("Setup wizard " + (live ? "cancelled" : "skipped") + " (nothing changed)");
                }
            }
        }

        // ---------------- v2.41.0: automatic update check (off by default; Settings > UPDATES > Check automatically)
        // The dot on the footer Settings button: only while the switch is on, a newer release is known and it is not the one the person asked not to hear about.
        void RefreshUpdateDot()
        {
            try
            {
                bool show = cfg.AutoUpdateCheck && Updater.IsNewer(cfg.UpdateSeen) && !string.Equals(cfg.UpdateSeen, cfg.SkipUpdate, StringComparison.OrdinalIgnoreCase);
                if (grid.UpdateDot == show) return;
                grid.UpdateDot = show;
                grid.Invalidate();
            }
            catch (Exception ex) { Log.Write("Update dot: " + ex.Message); }
        }

        // At most once a day, in a low-priority background thread. A failed check changes nothing and is tried again at the next start.
        void AutoUpdateCheck()
        {
            try
            {
                if (!cfg.AutoUpdateCheck || IsDisposed || updAutoBusy) return;
                long now = DateTime.UtcNow.Ticks;
                if (cfg.LastUpdateCheck > 0 && cfg.LastUpdateCheck <= now && now - cfg.LastUpdateCheck < TimeSpan.TicksPerDay)
                {
                    Log.Debug("Auto update check: skipped, the last one was less than a day ago");
                    return;
                }
                Updater.Result cached = Updater.Last;   // v2.41.1: Settings read the list a moment ago: no second request
                if (cached != null && cached.Error == null && unchecked(Environment.TickCount - cached.Tick) < 600000) { AutoUpdateDone(cached); return; }
                updAutoBusy = true;
                Thread t = new Thread(delegate()
                {
                    Updater.Result r = null;
                    try { r = Updater.Check(); }
                    catch (Exception) { }
                    Post(delegate { AutoUpdateDone(r); });
                });
                t.IsBackground = true;
                t.Priority = ThreadPriority.BelowNormal;
                t.Name = "Auto update check";
                t.Start();
            }
            catch (Exception ex) { updAutoBusy = false; Log.Write("Auto update check failed to start: " + ex.Message); }
        }

        bool updAutoBusy;

        void AutoUpdateDone(Updater.Result r)
        {
            updAutoBusy = false;
            try
            {
                if (IsDisposed || r == null || r.Error != null) return;   // no connection etc.: silent, not counted, tried again at the next start
                cfg.LastUpdateCheck = DateTime.UtcNow.Ticks;
                cfg.UpdateSeen = r.Latest != null ? r.Latest.Tag : "";
                RequestSave();
                RefreshUpdateDot();
                Log.Write("Auto update check: " + (r.Latest != null ? r.Latest.Tag + " is available" : "up to date"));
            }
            catch (Exception ex) { Log.Write("Auto update check: " + ex.Message); }
        }

        void OpenSettings()
        {
            if (launching) return;
            string before = cfg.ApiKey;
            bool testBefore = cfg.TestLog;
            string iniBefore = cfg.Fingerprint();   // to see whether anything changed (opening Settings and closing it again must not redraw everything)
            bool autoBefore = cfg.StartWithWindows;
            bool autoUpdBefore = cfg.AutoUpdateCheck;
            bool setupAgain = false;
            using (SettingsForm f = new SettingsForm(cfg))
            {
                DialogResult dr;
                using (Scrim.Over(this)) { dr = f.ShowDialog(this); }
                Sfx.Enabled = cfg.Sounds;
                if (f.ExitRequested) { Log.Write("Exit requested from Settings"); Close(); return; }
                if (dr == DialogResult.OK)
                {
                    cfg.Save();
                    if (cfg.StartWithWindows != autoBefore) AutoStart.Apply(cfg);
                    if (cfg.TestLog != testBefore)
                    {
                        Log.TestOn = cfg.TestLog;
                        Log.Write("Startup self-check " + (cfg.TestLog ? "on" : "off"));
                        if (cfg.TestLog) FunctionCheck();
                    }
                    TileGrid.UseVsyncLoop = cfg.SmoothScroll;   // Debug switches in Settings take effect at once
                    if (Log.Verbose != (cfg.Debug || cfg.Perf)) { Log.Verbose = cfg.Debug || cfg.Perf; Log.Write("Detailed log " + (Log.Verbose ? "on" : "off")); }
                    SetFullscreen(cfg.DisplayMode == "Fullscreen");
                    pad.Enabled = cfg.Gamepad;
                    if (f.BgChanged || cfg.Fingerprint() != iniBefore) ApplyAppearance(f.BgChanged);
                    else Log.Debug("Settings closed without changes: the launcher was not redrawn");
                    if (cfg.ApiKey != before) Sgdb.KeyRejected = false;
                    foreach (Game g in all)
                    {
                        if (g.State == ArtState.NoKey || g.State == ArtState.Pending || (cfg.ApiKey != before && g.State == ArtState.Error))
                            QueueCover(g);
                    }
                    UpdateBanner();
                    RefreshUpdateDot();   // v2.41.0: switch turned off, version skipped or already installed
                    if (cfg.AutoUpdateCheck && !autoUpdBefore) AutoUpdateCheck();   // just turned on: look now (still at most once a day)
                    setupAgain = f.RunSetupRequested;
                }
            }
            if (setupAgain) RunSetup(true);
        }

        void ShowMenu(Game g) { ShowMenuAt(g, Cursor.Position); }

        static void AddEntry(List<MenuEntry> list, string glyph, string text, MethodInvoker action)
        {
            MenuEntry en = new MenuEntry();
            en.Glyph = glyph;
            en.Text = text;
            en.Action = action;
            list.Add(en);
        }

        // Shows the game options window in the middle of the screen. The chosen action runs after the window has closed.
        // v2.34.0: six entries instead of eleven. What most people use stays here; the artwork repair tools moved to "More artwork options".
        void ShowMenuAt(Game g, Point at)
        {
            if (launching) return;
            List<MenuEntry> list = new List<MenuEntry>();
            AddEntry(list, "\uE768", "Launch", delegate { LaunchGame(g); });
            AddEntry(list, g.Favorite ? "\uE735" : "\uE734", g.Favorite ? "Remove from favorites" : "Add to favorites", delegate { ToggleFavorite(g); });
            list.Add(null);
            AddEntry(list, "\uE91B", "Change artwork\u2026", delegate { ChooseArt(g, false); });
            AddEntry(list, "\uE712", "More artwork options\u2026", delegate { ShowArtworkMenu(g); });
            list.Add(null);
            AddEntry(list, "\uE838", "Show in folder", delegate
            {
                try { Process.Start("explorer.exe", "/select,\"" + g.FullPath + "\""); }
                catch { }
            });
            list.Add(null);
            AddEntry(list, "\uE74D", ShortcutKinds.IsRealFile(g.FullPath) ? "Remove from list\u2026" : "Delete from list\u2026", delegate { DeleteGame(g); });
            MethodInvoker chosen = null;
            using (GameMenuForm f = new GameMenuForm(g.Name, g.Favorite, list, Native.Dpi(this) / 96f, Screen.FromControl(this).Bounds))
            {
                using (Scrim.Over(this)) { f.ShowDialog(this); }
                chosen = f.Chosen;
            }
            if (chosen != null) chosen();
        }

        // v2.34.0: the second page of the game menu: everything for fixing a wrong or missing picture. Same actions as before, just out of the way.
        void ShowArtworkMenu(Game g)
        {
            if (launching) return;
            List<MenuEntry> list = new List<MenuEntry>();
            AddEntry(list, "\uE91B", "Change logo\u2026", delegate { ChooseArt(g, true); });
            AddEntry(list, "\uE72A", "Try the next artwork", delegate { RefetchArt(g, false, true); });
            AddEntry(list, "\uE896", "Download artwork again", delegate { RefetchArt(g, true, false); });
            list.Add(null);
            AddEntry(list, "\uE721", "Search by another name\u2026", delegate
            {
                string cur = lib.GetString(g.FileName, "search");
                if (string.IsNullOrEmpty(cur)) cur = NameUtil.SearchTerm(g.Name);
                string s = PromptForm.Ask(this, "Search SteamGridDB", "Search for this name instead:", cur);
                if (s == null) return;
                lib.Set(g.FileName, "search", s.Length == 0 ? null : (object)s);
                lib.Set(g.FileName, "gid", null);
                lib.Set(g.FileName, "art", null);
                g.Candidates = null;
                ForgetLogo(g, false);
                RefetchArt(g, true, false);
            });
            AddEntry(list, "\uE8AC", "Use a SteamGridDB game ID\u2026", delegate
            {
                string cur = g.GameId > 0 ? g.GameId.ToString(CultureInfo.InvariantCulture) : "";
                string s = PromptForm.Ask(this, "SteamGridDB game ID", "Game ID (the number in the steamgriddb.com/game/<id> address):", cur, true);
                if (s == null) return;
                int id;
                if (s.Length == 0) lib.Set(g.FileName, "gid", null);
                else if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out id) && id > 0) lib.Set(g.FileName, "gid", (long)id);
                else { grid.ShowToast("That isn't a valid game ID"); return; }
                lib.Set(g.FileName, "art", null);
                g.Candidates = null;
                ForgetLogo(g, false);
                RefetchArt(g, true, false);
            });
            list.Add(null);
            AddEntry(list, "\uE7A7", "Reset artwork", delegate
            {
                lib.Set(g.FileName, "search", null);
                lib.Set(g.FileName, "gid", null);
                lib.Set(g.FileName, "art", null);
                g.Candidates = null;
                try { if (File.Exists(g.CachePath)) File.Delete(g.CachePath); } catch { }
                ForgetLogo(g, true);
                g.DropBmp();
                g.ArtVersion = g.ArtVersion + 1;
                RefetchArt(g, true, false);
            });
            MethodInvoker chosen = null;
            using (GameMenuForm f = new GameMenuForm("Artwork \u00B7 " + g.Name, false, list, Native.Dpi(this) / 96f, Screen.FromControl(this).Bounds))
            {
                using (Scrim.Over(this)) { f.ShowDialog(this); }
                chosen = f.Chosen;
            }
            if (chosen != null) chosen();
        }

        // Deletes the shortcut from the Shortcuts folder (after a Yes / No question) and forgets the game's saved choices and artwork.
        void DeleteGame(Game g)
        {
            if (ShortcutKinds.IsRealFile(g.FullPath))
            {
                // a .exe / .bat / .cmd / .appref-ms in the Shortcuts folder is the real thing, not a shortcut to it: never delete it, only hide it
                if (!ConfirmForm.Ask(this, "Remove game", "Remove \"" + g.Name + "\" from the list?",
                    "This file is a program, not a shortcut, so it stays in the Shortcuts folder. It is only hidden from the list.", "Yes, remove")) { Log.Write("Remove cancelled: " + g.FileName); return; }
                lib.Set(g.FileName, "hidden", (long)1);
                RequestSave();
                Log.Write("Hidden from the list (file kept): " + g.FileName);
                Rescan();
                grid.ShowToast("Removed " + g.Name);
                return;
            }
            if (!ConfirmForm.Ask(this, "Delete game", "Delete \"" + g.Name + "\" from the list?",
                "This deletes its shortcut from the Shortcuts folder. The game itself is not touched.", "Yes, delete")) { Log.Write("Delete cancelled: " + g.FileName); return; }
            try
            {
                g.Removed = true;   // the artwork service stops working on it
                if (File.Exists(g.FullPath)) File.Delete(g.FullPath);
            }
            catch (Exception ex)
            {
                g.Removed = false;
                Log.Write("Delete failed: " + g.FileName + " - " + ex.Message);
                MessageBox.Show(this, "Couldn't delete the shortcut:\r\n" + ex.Message, "GameLauncher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            lib.Remove(g.FileName);
            RequestSave();
            try { if (File.Exists(g.CachePath)) File.Delete(g.CachePath); } catch { }
            try { if (File.Exists(g.LogoPath)) File.Delete(g.LogoPath); } catch { }
            Log.Write("Deleted: " + g.FileName);
            Rescan();
            grid.ShowToast("Deleted " + g.Name);
        }

        string loggedLayout;   // last layout written to the log

        const int WM_SIZE = 0x0005, WM_SYSCOMMAND = 0x0112, SC_MINIMIZE = 0xF020, SC_RESTORE = 0xF120;

        // v2.28.3: with Fade menus on, minimizing (footer button, title-bar button, a click on the taskbar icon of the active launcher) fades out
        // and restoring (a click on the taskbar icon, Alt+Tab) fades in. Switch off = Windows' own behaviour, nothing intercepted.
        void OnSizeState(int state)
        {
            if (state == 1) { wasMinimized = true; return; }   // SIZE_MINIMIZED
            if (!wasMinimized) return;
            wasMinimized = false;
            if (!RevealForm.FadeEnabled || IsDisposed) { restoreFadePending = false; return; }
            try
            {
                if (stepAsideFade == null) stepAsideFade = new OpacityFade(this);
                if (!restoreFadePending) { stepAsideFade.Stop(); Opacity = 0; }   // restored some other way: start from transparent
                restoreFadePending = false;
                if (!Native.PaintNow(this)) { try { Refresh(); } catch (Exception) { } }   // paint while still transparent: the fade clock starts after it, not during it
                stepAsideFade.Run(0.99, RestoreFadeMs, delegate { if (!IsDisposed) Opacity = RestOpacity; });
            }
            catch (Exception) { restoreFadePending = false; try { Opacity = RestOpacity; } catch (Exception) { } }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SYSCOMMAND && RevealForm.FadeEnabled && !IsDisposed)
            {
                int cmd = (int)(m.WParam.ToInt64() & 0xFFF0);
                if (cmd == SC_MINIMIZE && Visible && WindowState != FormWindowState.Minimized)
                {
                    MinimizeLauncher();   // fades out first, then minimizes (WindowState does not send WM_SYSCOMMAND again)
                    return;
                }
                if (cmd == SC_RESTORE && WindowState == FormWindowState.Minimized)
                {
                    try
                    {
                        if (stepAsideFade == null) stepAsideFade = new OpacityFade(this);
                        stepAsideFade.Stop();
                        Opacity = 0;   // transparent before Windows shows it, so there is no flash; OnSizeState fades it in
                        restoreFadePending = true;
                    }
                    catch (Exception) { restoreFadePending = false; try { Opacity = RestOpacity; } catch (Exception) { } }
                }
            }
            base.WndProc(ref m);
            if (m.Msg == WM_SIZE) OnSizeState((int)(m.WParam.ToInt64() & 0xFFFF));
            if (m.Msg == 0x02E0)   // WM_DPICHANGED: moved to a screen with another scale, or the Windows scale was changed
            {
                Log.Write("DPI changed: now " + Native.Dpi(this));
                LayoutControls();
                grid.ReflowView();
                Invalidate(true);
            }
        }

        void ToggleFavorite(Game g)
        {
            g.Favorite = !g.Favorite;
            lib.Set(g.FileName, "fav", g.Favorite ? (object)1L : null);
            RequestSave();
            Log.Write((g.Favorite ? "Favorite added: " : "Favorite removed: ") + g.FileName);
            if (cfg.Sort == "Favorites") ApplyFilterSort();
            else grid.Invalidate();
            grid.ShowToast(g.Favorite ? "Added to favorites" : "Removed from favorites");
        }

        // Shared by the capsule and the logo pickers: the picker, the index in library.json ("art" / "logo") and the job that applies it.
        void ChooseArt(Game g, bool logos)
        {
            if (string.IsNullOrEmpty(cfg.ApiKey))
            {
                UpdateBanner();
                OpenSettings();
                return;
            }
            Sgdb.KeyRejected = false;
            string pick = logos ? "logo" : "art";
            int cur = (int)lib.GetLong(g.FileName, pick, 0);
            using (ArtPickerForm f = new ArtPickerForm(g, art, cur, logos))
            {
                DialogResult dr;
                using (Scrim.Over(this)) { dr = f.ShowDialog(this); }
                if (dr == DialogResult.OK && f.Result >= 0)
                {
                    lib.Set(g.FileName, pick, f.Result == 0 ? null : (object)(long)f.Result);
                    if (!logos) g.State = ArtState.Pending;
                    else g.LogoState = ArtState.Fetching;
                    art.EnqueuePick(g, logos);
                    UpdateBanner();
                    grid.Invalidate();
                }
            }
        }

        // The logo's own choice is dropped together with the capsule's: after a new search name / game ID / reset, the old candidates belong to another game.
        void ForgetLogo(Game g, bool deleteFile)
        {
            lib.Set(g.FileName, "logo", null);
            lib.Set(g.FileName, "agid", null);   // the remembered id belongs to the old search
            lib.Set(g.FileName, "nologo", null);
            g.LogoCandidates = null;
            g.NoLogo = false;
            g.LogoState = ArtState.Pending;
            if (deleteFile)
                try { if (File.Exists(g.LogoPath)) File.Delete(g.LogoPath); } catch { }
        }

        void RefetchArt(Game g, bool force, bool next)
        {
            if (string.IsNullOrEmpty(cfg.ApiKey))
            {
                UpdateBanner();
                OpenSettings();
                return;
            }
            Sgdb.KeyRejected = false;
            g.State = ArtState.Pending;
            art.Enqueue(g, force, next);
            UpdateBanner();
            grid.Invalidate();
        }

        // ---------------- window plumbing

        // Width of the clock column: the widest time the clock can show, plus a little slack (it is right-aligned in it).
        int ClockWidth(float sc)
        {
            return TextRenderer.MeasureText("00:00 PM", clockFont).Width + (int)(6 * sc);
        }

        // v2.32.0: reads the battery from Windows. Returns true when what is drawn (present / level / charger) changed.
        bool RefreshBattery()
        {
            int pct = -1;
            bool plugged = false;
            try
            {
                PowerStatus ps = SystemInformation.PowerStatus;
                BatteryChargeStatus st = ps.BatteryChargeStatus;
                float f = ps.BatteryLifePercent;
                if ((st & BatteryChargeStatus.NoSystemBattery) == 0 && st != BatteryChargeStatus.Unknown && f >= 0f && f <= 1f)
                {
                    pct = (int)Math.Round(f * 100f);
                    plugged = ps.PowerLineStatus == PowerLineStatus.Online;
                }
            }
            catch (Exception) { pct = -1; plugged = false; }
            bool changed = pct != battPct || plugged != battPlugged;
            battPct = pct;
            battPlugged = plugged;
            return changed;
        }

        // Room the battery takes in the header (nothing on a PC without a battery).
        int BatteryReserve(float sc)
        {
            if (battPct == -2) RefreshBattery();
            return battPct >= 0 ? (int)(54 * sc) : 0;
        }

        // The battery: a rounded outline, a terminal on the right and a fill that follows the level. Amber at 20 % or less, red at 10 % or less,
        // accent colour with a clear bolt while plugged in. "right" is where the terminal ends. (v2.42.0: bigger, brighter outline, larger bolt)
        void DrawBattery(Graphics g, float sc, float hh, float right)
        {
            float bw = 34 * sc, bh = 17 * sc, nub = 3 * sc;
            float x0 = right - nub - 1 * sc - bw;
            float y0 = (hh - bh) / 2f;
            SmoothingMode oldSm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color fillCol = battPlugged ? Theme.Accent : (battPct <= 10 ? Theme.Bad : (battPct <= 20 ? Theme.Warn : Theme.Muted));
            Color lineCol = battPlugged ? Theme.Accent : Theme.Muted;
            using (GraphicsPath body = Theme.Round(new RectangleF(x0 + 1f * sc, y0 + 1f * sc, bw - 2f * sc, bh - 2f * sc), 4.5f * sc))
            using (Pen op = new Pen(lineCol, 2f * sc))
                g.DrawPath(op, body);
            using (GraphicsPath tip = Theme.Round(new RectangleF(x0 + bw + 1 * sc, y0 + bh / 2f - 3.5f * sc, nub, 7 * sc), 1.2f * sc))
            using (SolidBrush nb = new SolidBrush(lineCol))
                g.FillPath(nb, tip);
            float pad = 3.5f * sc;
            float iw = bw - 2 * pad, ih = bh - 2 * pad;
            float fw = battPct <= 0 ? 0f : Math.Max(3f * sc, iw * Math.Min(100, battPct) / 100f);
            if (fw > 0f)
            {
                float rad = Math.Min(2f * sc, Math.Min(fw, ih) / 2f);
                using (GraphicsPath fp = Theme.Round(new RectangleF(x0 + pad, y0 + pad, fw, ih), rad))
                using (SolidBrush fb = new SolidBrush(fillCol))
                    g.FillPath(fb, fp);
            }
            if (battPlugged)
            {
                float cx = x0 + bw / 2f, cy = y0 + bh / 2f, k = sc * 1.35f;
                PointF[] bolt = new PointF[]
                {
                    new PointF(cx + 1.4f * k, cy - 5.2f * k), new PointF(cx - 3.2f * k, cy + 0.8f * k), new PointF(cx - 0.3f * k, cy + 0.8f * k),
                    new PointF(cx - 1.4f * k, cy + 5.2f * k), new PointF(cx + 3.2f * k, cy - 1.0f * k), new PointF(cx + 0.3f * k, cy - 1.0f * k)
                };
                // black or white, whichever reads better on the accent fill, with a thin outline of the other so the bolt shows at any level
                Color ac = Theme.Accent;
                bool darkBolt = (ac.R * 299 + ac.G * 587 + ac.B * 114) / 1000 > 150;
                Color boltCol = darkBolt ? Color.FromArgb(20, 20, 22) : Color.White;
                Color edgeCol = darkBolt ? Color.FromArgb(235, 255, 255, 255) : Color.FromArgb(235, 0, 0, 0);
                using (SolidBrush bb = new SolidBrush(boltCol)) g.FillPolygon(bb, bolt);
                using (Pen bp = new Pen(edgeCol, 0.8f * sc)) { bp.LineJoin = LineJoin.Round; g.DrawPolygon(bp, bolt); }
            }
            g.SmoothingMode = oldSm;
        }

        void LayoutControls()
        {
            if (WindowState == FormWindowState.Minimized) return;   // the client size is empty while minimized
            float sc = Native.Dpi(this) / 96f;
            int hh = (int)(Backdrop.HeaderPx * sc);
            int b = (int)(40 * sc);
            int mr = (int)(28 * sc);
            int gp = (int)(10 * sc);
            int y = (hh - b) / 2;
            int x = ClientSize.Width - mr - ClockWidth(sc) - (int)(24 * sc) - BatteryReserve(sc) - b;
            btnAdd.SetBounds(x, y, b, b);
            x -= b + gp;
            btnRefresh.SetBounds(x, y, b, b);
            x -= b + gp;
            btnSort.SetBounds(x, y, b, b);
            int sw = (int)Math.Min(340 * sc, Math.Max(180 * sc, ClientSize.Width * 0.28f));
            x -= sw + gp * 2;
            search.SetBounds(x, y, sw, b);
            int tx = (int)(190 * sc);
            tabs.SetBounds(tx, 0, Math.Max(0, x - gp * 2 - tx), hh);   // as tall as the bar, so the active tab's underline sits on its bottom edge
            grid.SetBounds(0, hh, ClientSize.Width, Math.Max(0, ClientSize.Height - hh));
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutControls();
            Invalidate(true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Backdrop.PaintBar(g, this);
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float sc = Native.Dpi(this) / 96f;
            float hh = Backdrop.HeaderPx * sc;
            int shown = 0, favCount = 0;
            foreach (Game cg in all)
                if (category == "All" || cg.Source == category) { shown++; if (cg.Favorite) favCount++; }
            string count = cfg.Sort == "Favorites"
                ? favCount.ToString(CultureInfo.InvariantCulture) + (favCount == 1 ? " favorite" : " favorites")
                : shown.ToString(CultureInfo.InvariantCulture) + (shown == 1 ? " game" : " games");
            if (grid.FocusedGame != null)   // while a game is selected the count shows where you are, e.g. "3 / 9"
                count = (grid.FocusIndex + 1).ToString(CultureInfo.InvariantCulture) + " / " + grid.Items.Count.ToString(CultureInfo.InvariantCulture);
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (StringFormat lf = new StringFormat())
            {
                lf.LineAlignment = StringAlignment.Center;
                lf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(count, countFont, mb, new RectangleF(28 * sc, 0, 150 * sc, hh), lf);
            }
            using (StringFormat rf = new StringFormat())
            {
                rf.Alignment = StringAlignment.Far;
                rf.LineAlignment = StringAlignment.Center;
                rf.FormatFlags = StringFormatFlags.NoWrap;
                int cw = ClockWidth(sc);
                RectangleF cr = new RectangleF(ClientSize.Width - 28 * sc - cw, 0, cw, hh);
                using (SolidBrush cb = new SolidBrush(Theme.Muted))
                    g.DrawString(DateTime.Now.ToString("t", CultureInfo.CurrentCulture), clockFont, cb, cr, rf);
                if (battPct == -2) RefreshBattery();
                if (battPct >= 0)   // v2.32.0: just left of the clock text
                {
                    int tw = TextRenderer.MeasureText(DateTime.Now.ToString("t", CultureInfo.CurrentCulture), clockFont).Width;
                    DrawBattery(g, sc, hh, cr.Right - tw - 10 * sc);
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.StyleWindow(this);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            padCursor.Show();   // never leave the pointer hidden when another window (a game) takes over
            base.OnDeactivate(e);
        }

        void ToggleFullscreen()
        {
            SetFullscreen(!fullscreen);
            RequestSave();
        }

        void SetFullscreen(bool on)
        {
            cfg.DisplayMode = on ? "Fullscreen" : "Windowed";
            if (on == fullscreen) return;
            try
            {
                if (on)
                {
                    prevState = WindowState;
                    prevBorder = FormBorderStyle;
                    restoreBounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
                    FormBorderStyle = FormBorderStyle.None;
                    WindowState = FormWindowState.Normal;
                    Bounds = Screen.FromControl(this).Bounds;
                    fullscreen = true;
                }
                else
                {
                    FormBorderStyle = prevBorder;
                    WindowState = FormWindowState.Normal;
                    Bounds = restoreBounds;
                    if (prevState == FormWindowState.Maximized) WindowState = FormWindowState.Maximized;
                    fullscreen = false;
                }
                Log.Write("Display mode: " + cfg.DisplayMode);
            }
            catch (Exception ex) { Log.Write("SetFullscreen failed: " + ex.Message); }
        }

        Rectangle HeaderRect() { return new Rectangle(0, 0, ClientSize.Width, (int)(Backdrop.HeaderPx * (Native.Dpi(this) / 96f))); }

        void SnapshotProcs()
        {
            watchBase.Clear();
            try
            {
                foreach (Process p in Process.GetProcesses()) { watchBase.Add(p.Id); p.Dispose(); }
            }
            catch (Exception ex) { Log.Write("Snapshot failed: " + ex.Message); }
        }

        static readonly int selfPid = SelfPidOf();

        static int SelfPidOf()
        {
            using (Process p = Process.GetCurrentProcess()) return p.Id;
        }

        int watchGrace = 120;                                      // seconds to wait for the game window before giving up
        readonly HashSet<int> watchNoWin = new HashSet<int>();     // test log: processes already reported as "no window yet"

        void BeginWatch(string name, int graceSec)
        {
            watchName = name;
            watchQuiet = false;
            watchExitAsked = false;
            watchGrace = graceSec;
            watchNoWin.Clear();
            watchTracked.Clear();
            watchSeen = false;
            watchEmpty = 0;
            watchRearm = DateTime.MinValue;
            watchStart = DateTime.UtcNow;
            watchTimer.Stop();
            watchTimer.Interval = 2000;
            watchTimer.Start();
            Log.Write("Watching for the game to exit: " + name);
            Log.Test("Watch: " + watchBase.Count.ToString(CultureInfo.InvariantCulture) + " running process(es) ignored as the baseline, waiting up to " + graceSec.ToString(CultureInfo.InvariantCulture) + " s for a game window");
        }

        // Tracks new processes that own a window (the game, or a launcher that starts it). When all are gone for ReturnDelay seconds, bring the launcher back.
        // If that happens after a very short run (a launcher handing off to the real game), keep watching for 30 s and minimize again if the game appears.
        void WatchTick()
        {
            try
            {
                // While the game is running, only check that the tracked processes still exist (cheap),
                // and look at the whole process list only while searching for the game or after it ended.
                if (watchSeen && watchTracked.Count > 0)
                {
                    List<int> dead = new List<int>();
                    foreach (int tid in watchTracked)
                    {
                        try
                        {
                            using (Process pr = Process.GetProcessById(tid))
                            {
                                try { if (pr.HasExited) dead.Add(tid); }
                                catch { }
                            }
                        }
                        catch (ArgumentException) { dead.Add(tid); }
                        catch { }
                    }
                    if (dead.Count < watchTracked.Count)
                    {
                        foreach (int tid in dead) watchTracked.Remove(tid);
                        watchEmpty = 0;
                        if (watchTimer.Interval != 1000) watchTimer.Interval = 1000;
                        return;
                    }
                    // every tracked process looks gone: let the full process list below decide, so a single odd reading
                    // can neither end the game early nor make the same process get "tracked" a second time
                }
                int me = selfPid;
                bool rearm = DateTime.UtcNow < watchRearm;
                HashSet<int> alive = new HashSet<int>();
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        int id = p.Id;
                        alive.Add(id);
                        if (id == me || watchBase.Contains(id) || watchTracked.Contains(id)) continue;
                        string n = p.ProcessName;
                        if (WatchIgnore.Contains(n) || IsSetupHelper(n) || n.IndexOf("overlay", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("helper", StringComparison.OrdinalIgnoreCase) >= 0) { watchBase.Add(id); Log.Test("Watch: ignoring '" + n + "' (" + id.ToString(CultureInfo.InvariantCulture) + ")"); continue; }
                        if (p.MainWindowHandle == IntPtr.Zero)
                        {
                            if (Log.TestOn && watchNoWin.Add(id)) Log.Test("Watch: new process '" + n + "' (" + id.ToString(CultureInfo.InvariantCulture) + ") has no window yet");
                        }
                        else if (watchExitAsked) continue;   // v2.37.0: the game is being closed: a window that appears now is not the game (and must not keep the launcher waiting)
                        else
                        {
                            watchTracked.Add(id);
                            if (!watchSeen) watchFirst = DateTime.UtcNow;
                            watchSeen = true;
                            Log.Write("Tracking process: " + n + " (" + id.ToString(CultureInfo.InvariantCulture) + ")");
                            Log.Check("PASS", "Game tracking", "found the game window of '" + n + "'");
                            if (rearm)
                            {
                                rearm = false;
                                watchRearm = DateTime.MinValue;
                                restoreMax = WindowState == FormWindowState.Maximized;
                                WindowState = FormWindowState.Minimized;
                                watchTimer.Interval = 2000;
                                Log.Write("Game started after an early return, minimizing again");
                            }
                        }
                    }
                    catch { }
                    finally { p.Dispose(); }
                }
                watchTracked.RemoveWhere(id => !alive.Contains(id));
                if (watchSeen)
                {
                    if (watchTracked.Count == 0)
                    {
                        if (watchEmpty == 0) { watchTimer.Interval = 500; Log.Write("Tracked process(es) ended"); Log.Check("PASS", "Game tracking", "the game closed, the launcher comes back shortly"); }
                        watchEmpty++;
                        if (watchEmpty >= cfg.ReturnDelay * 2) RestoreLauncher();   // 500 ms per tick
                    }
                    else
                    {
                        watchEmpty = 0;
                        if (watchTimer.Interval != 2000) watchTimer.Interval = 2000;
                    }
                }
                else if (watchRearm != DateTime.MinValue)
                {
                    if (DateTime.UtcNow >= watchRearm)
                    {
                        watchRearm = DateTime.MinValue;
                        watchTimer.Stop();
                        Log.Write("Early-return watch ended");
                    }
                }
                else if ((DateTime.UtcNow - watchStart).TotalSeconds > watchGrace)
                {
                    watchTimer.Stop();
                    Log.Write("Gave up watching: no game window appeared within " + watchGrace.ToString(CultureInfo.InvariantCulture) + " seconds");
                    Log.Check("WARN", "Game tracking", "no game window appeared within " + watchGrace.ToString(CultureInfo.InvariantCulture) + " s, so the launcher won't return by itself for this launch");
                }
            }
            catch (Exception ex) { Log.Write("Watch failed: " + ex.Message); }
        }

        // ---------------- exit-game card (hold Back + Start, or Ctrl + Alt + Q, for 1.5 s while a game runs)
        void ExitKeyTick(object sender, EventArgs e)
        {
            bool down = cfg.ExitCombo && !exitOpen && watchSeen && watchTracked.Count > 0
                && KeyProbe.Down(0x11) && KeyProbe.Down(0x12) && KeyProbe.Down(0x51);   // Ctrl, Alt, Q
            if (!down) { exitKeyHold = 0; exitKeyFired = false; return; }
            if (exitKeyHold == 0) { exitKeyHold = Environment.TickCount | 1; return; }
            if (!exitKeyFired && Environment.TickCount - exitKeyHold >= AppInfo.ExitHoldMs)
            {
                exitKeyFired = true;
                OfferExitGame();
            }
        }

        void OfferExitGame()
        {
            if (exitOpen || IsDisposed || !cfg.ExitCombo) return;
            if (!watchSeen || watchTracked.Count == 0) { Log.Debug("Exit shortcut ignored: no game is being tracked"); return; }
            exitOpen = true;
            IntPtr back = KeyProbe.Foreground();
            bool yes = false;
            Log.Write("Exit shortcut: asking about " + (watchName ?? "the game"));
            try
            {
                Screen sc = Screen.FromHandle(back != IntPtr.Zero ? back : Handle);
                using (ExitGameForm f = new ExitGameForm(string.IsNullOrEmpty(watchName) ? "Game" : watchName, Native.Dpi(this) / 96f, sc.Bounds))
                {
                    exitCard = f;
                    f.ShowDialog();
                    yes = f.Yes;
                }
            }
            catch (Exception ex) { Log.Write("Exit card failed: " + ex.Message); }
            finally { exitCard = null; exitOpen = false; exitKeyFired = true; }   // stays "fired" until the keys are let go
            if (yes) ExitGameNow();
            else
            {
                Log.Write("Exit shortcut: answered No");
                if (back != IntPtr.Zero && back != Handle) Native.ForceForeground(back);   // hand the focus back to the game
            }
        }

        static bool AnyAlive(List<int> ids)
        {
            foreach (int id in ids)
            {
                try { using (Process p = Process.GetProcessById(id)) { if (!p.HasExited) return true; } }
                catch (ArgumentException) { }
                catch (Exception) { return true; }
            }
            return false;
        }

        // Process names that are never ended as a side effect of closing a game (the platform launchers, Windows helpers, setup programs).
        // The processes the launcher itself tracked for the game are not judged by this: they are the game.
        static bool IsProtectedName(string n)
        {
            if (string.IsNullOrEmpty(n)) return true;
            if (n.Equals("gamelauncher", StringComparison.OrdinalIgnoreCase)) return false;   // a game's own launcher may carry this common name (this program is excluded by its process id)
            return WatchIgnore.Contains(n) || LauncherProcs.Contains(n) || IsSetupHelper(n);
        }

        // v2.37.0: closes the game the way the card promised, and leaves nothing of it behind. Before, only the processes that had been tracked were asked to close
        // (just their "main window") and ended after 5 s, so a game's own launcher or helper that was not tracked, or that the game started again while it
        // closed, stayed running; the launcher then kept waiting for it and never came back by itself.
        // Now: (1) the tracked processes AND everything they started are asked to close (WM_CLOSE to every visible window), (2) after 5 s what is still
        // running is ended, (3) for 4 more seconds anything the closing game starts again (same program, or started by it) is ended too, and (4) the
        // launcher stops waiting for processes that are gone, so it comes back at once. Steam, Epic and the other launchers are never touched.
        void ExitGameNow()
        {
            List<int> roots = new List<int>(watchTracked);
            HashSet<int> baseCopy = new HashSet<int>(watchBase);   // copied here: the watch timer changes the original on this thread
            watchExitAsked = true;
            Log.Write("Exit game: closing " + (watchName ?? "the game") + " (" + roots.Count.ToString(CultureInfo.InvariantCulture) + " tracked process(es))");
            ThreadPool.QueueUserWorkItem(delegate { ExitGameWorker(roots, baseCopy); });
        }

        static bool IsAlive(int id)
        {
            try { using (Process p = Process.GetProcessById(id)) return !p.HasExited; }
            catch (ArgumentException) { return false; }
            catch (Exception) { return true; }
        }

        static void TryKill(int id, List<int> refused)
        {
            try
            {
                using (Process p = Process.GetProcessById(id))
                {
                    if (p.HasExited) return;
                    Log.Write("Exit game: ending " + p.ProcessName + " (" + id.ToString(CultureInfo.InvariantCulture) + ")");
                    p.Kill();
                }
            }
            catch (ArgumentException) { }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception ex)
            {
                Log.Write("Exit game: couldn't end process " + id.ToString(CultureInfo.InvariantCulture) + ": " + ex.Message);
                refused.Add(id);
            }
            catch (Exception ex) { Log.Write("Exit game: couldn't end process " + id.ToString(CultureInfo.InvariantCulture) + ": " + ex.Message); }
        }

        // Worker thread.
        void ExitGameWorker(List<int> roots, HashSet<int> baseCopy)
        {
            List<int> refused = new List<int>();
            HashSet<int> known = new HashSet<int>();
            List<int> all = new List<int>();
            bool tellDenied = false;
            try
            {
                int me = selfPid;
                Dictionary<int, string> names = new Dictionary<int, string>();
                all = ProcTree.Expand(roots, IsProtectedName, me, names);
                foreach (int id in all) known.Add(id);
                HashSet<string> gameNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (int id in roots)
                {
                    string n;
                    if (names.TryGetValue(id, out n) && !IsProtectedName(n)) gameNames.Add(n);
                }
                Log.Write("Exit game: asking " + all.Count.ToString(CultureInfo.InvariantCulture) + " process(es) to close");

                // (1) politely, then wait up to 5 s
                ProcTree.AskToClose(all);
                DateTime end = DateTime.UtcNow.AddSeconds(5);
                while (DateTime.UtcNow < end && AnyAlive(all)) Thread.Sleep(250);

                // (2) whatever is still running, plus anything new the game started meanwhile
                List<int> again = ProcTree.Expand(all, IsProtectedName, me, null);
                foreach (int id in again) known.Add(id);
                foreach (int id in again)
                {
                    if (!IsAlive(id)) continue;
                    Log.Write("Exit game: still running after 5 s");
                    TryKill(id, refused);
                }
                for (int i = 0; i < 12 && AnyAlive(again); i++) Thread.Sleep(250);
                PostExitSettled(false);   // the launcher can stop waiting for the ones that are gone right now

                // (3) a game (or its launcher) that starts itself again while it closes
                for (int i = 0; i < 8; i++)
                {
                    Thread.Sleep(500);
                    Dictionary<int, int> par = new Dictionary<int, int>();
                    Dictionary<int, string> nm = new Dictionary<int, string>();
                    if (!ProcTree.Snapshot(par, nm)) break;
                    foreach (KeyValuePair<int, string> kv in nm)
                    {
                        int id = kv.Key;
                        if (id == me || known.Contains(id) || baseCopy.Contains(id) || IsProtectedName(kv.Value)) continue;
                        int pp;
                        par.TryGetValue(id, out pp);
                        if (!(known.Contains(pp) || gameNames.Contains(kv.Value))) continue;
                        known.Add(id);
                        Log.Write("Exit game: " + kv.Value + " (" + id.ToString(CultureInfo.InvariantCulture) + ") started again while closing");
                        TryKill(id, refused);
                    }
                }
                foreach (int id in refused)
                    if (IsAlive(id)) { tellDenied = true; break; }
            }
            catch (Exception ex) { Log.Write("Exit game failed: " + ex.Message); }
            PostExitSettled(tellDenied);
        }

        // Worker thread -> UI thread: forget processes that are gone (so the watch can see "the game is closed" and bring the launcher back),
        // and say so if something could not be closed.
        void PostExitSettled(bool tellDenied)
        {
            try
            {
                BeginInvoke(new MethodInvoker(delegate
                {
                    if (IsDisposed) return;
                    watchTracked.RemoveWhere(delegate(int id) { return !IsAlive(id); });
                    if (watchTracked.Count == 0 && watchTimer.Enabled && watchTimer.Interval > 500) watchTimer.Interval = 500;
                    if (!tellDenied) return;
                    if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                    Native.ForceForeground(Handle);
                    grid.ShowToast("Couldn't close the game: it may be running as administrator");
                }));
            }
            catch (Exception) { }   // the launcher is already closing
        }

        void RestoreLauncher()
        {
            bool quiet = watchQuiet;
            bool asked = watchExitAsked;
            watchExitAsked = false;
            if (quiet)
            {
                // "Keep open": nothing to bring back, unless the game was closed through the exit card
                watchTracked.Clear();
                watchEmpty = 0;
                watchTimer.Stop();
                Log.Write("Game exited" + (asked ? ", bringing the launcher forward" : ""));
                if (!asked || IsDisposed) return;
            }
            bool shortRun = !quiet && !asked && (DateTime.UtcNow - watchFirst).TotalSeconds < 20;   // an exit you asked for is never a hand-off
            watchTracked.Clear();
            watchEmpty = 0;
            if (shortRun)
            {
                watchSeen = false;
                watchRearm = DateTime.UtcNow.AddSeconds(30);
                watchTimer.Interval = 1000;
            }
            else watchTimer.Stop();
            Log.Write("Game exited, bringing the launcher back" + (shortRun ? " (short run: watching 30 s in case a launcher is handing off)" : ""));
            if (IsDisposed) return;
            if (WindowState != FormWindowState.Minimized && Form.ActiveForm == this) return;
            // Fade menus on: the launcher fades back in, like it fades out when a game starts. Start from fully transparent before it is shown again.
            bool fadeBack = RevealForm.FadeEnabled;
            if (fadeBack)
            {
                try
                {
                    if (stepAsideFade == null) stepAsideFade = new OpacityFade(this);
                    stepAsideFade.Stop();
                    Opacity = 0;
                }
                catch (Exception) { fadeBack = false; try { Opacity = RestOpacity; } catch (Exception) { } }
            }
            if (WindowState == FormWindowState.Minimized)
                WindowState = (restoreMax && !fullscreen) ? FormWindowState.Maximized : FormWindowState.Normal;
            Show();
            TopMost = true;
            TopMost = false;
            Native.ForceForeground(Handle);
            Activate();
            grid.Focus();
            grid.ShowToast("Welcome back");
            if (fadeBack)
            {
                if (!Native.PaintNow(this)) { try { Refresh(); } catch (Exception) { } }
                try { stepAsideFade.Run(0.99, 400, delegate { if (!IsDisposed) Opacity = RestOpacity; }); }
                catch (Exception) { try { Opacity = RestOpacity; } catch (Exception) { } }
            }
        }

        void ApplyAppearance(bool reloadBg)
        {
            Log.Verbose = cfg.Debug || cfg.Perf;
            Log.TestOn = cfg.TestLog;
            TileGrid.UseVsyncLoop = cfg.SmoothScroll;
            Sfx.Enabled = cfg.Sounds;
            Scrim.Enabled = cfg.DimDialogs;
            if (RevealForm.FadeEnabled != cfg.FadeMenus) Log.Write("Fade menus: " + (cfg.FadeMenus ? "on" : "off"));
            RevealForm.FadeEnabled = cfg.FadeMenus;
            try { if (!IsDisposed && IsHandleCreated && !minimizing && WindowState != FormWindowState.Minimized && Opacity > 0.5) Opacity = RestOpacity; } catch (Exception) { }   // v2.28.4: rest layered (Fade menus on) or normal (off)
            if (echoGuard != null) echoGuard.Enabled = cfg.BlockSteamInput;
            int glyphNow = Glyphs.FromName(cfg.GlyphSet);
            if (glyphNow != Glyphs.Style) Log.Write("Button glyphs: " + Glyphs.NameOf(glyphNow));
            Glyphs.Style = glyphNow;   // hint bar, tab badges and dialog hints are redrawn by the Invalidate at the end
            Theme.TextScale = cfg.TextSize == "Small" ? 1.0f : (cfg.TextSize == "Large" ? 1.45f : 1.2f);
            Backdrop.Dim = cfg.BgDim;
            Theme.ApplyMode(cfg.ColorMode);   // Dark / Light / System: the palette is rewritten here, everything else reads it when it paints
            if (reloadBg)
            {
                string f = string.IsNullOrEmpty(cfg.Background) ? null : Path.Combine(Paths.AppDir, cfg.Background);
                Backdrop.Load(f != null && File.Exists(f) ? f : null);
            }
            else Backdrop.Rebuild();
            Theme.ApplyAccent(cfg.Accent);   // after the picture is loaded, so "Wallpaper" can use its colour
            titleFont.Dispose(); countFont.Dispose(); clockFont.Dispose();
            titleFont = new Font("Segoe UI Semibold", 17f * Theme.TextScale);
            countFont = new Font("Segoe UI", 11f * Theme.TextScale);
            clockFont = new Font("Segoe UI", 11f * Theme.TextScale);
            grid.Compact = cfg.Layout == "Compact";
            grid.ApplyTextScale();
            grid.ReflowView();
            string layoutNow = cfg.Layout == "Compact" ? "Compact" : "Immersive";
            if (loggedLayout != null && loggedLayout != layoutNow) Log.Write("Layout changed: " + loggedLayout + " -> " + layoutNow + " (" + grid.LayoutInfo() + ")");
            loggedLayout = layoutNow;
            search.ApplyTextScale();
            search.RefreshColors();
            BackColor = Theme.Bg;
            grid.BackColor = Theme.Bg;
            if (IsHandleCreated) Native.StyleWindow(this);   // title bar follows the mode
            LayoutControls();
            Invalidate(true);
        }

        void ToggleSort()
        {
            cfg.Sort = cfg.Sort == "Name" ? "Recent" : (cfg.Sort == "Recent" ? "Favorites" : "Name");
            UpdateSortTip();
            ApplyFilterSort();
            RequestSave();
            grid.ShowToast(cfg.Sort == "Name" ? "Sorted A\u2013Z" : (cfg.Sort == "Recent" ? "Recently played first" : "Showing favorites"));
        }

        void OnPadConnection(bool connected)
        {
            padOn = connected;
            tabs.PadHints = connected;
            UpdateHints();
            if (connected) grid.ShowToast("Controller connected");
            else if (cfg.Gamepad) grid.ShowToast("Controller disconnected");   // not when the pad was switched off in Settings
        }

        // The bottom hint bar (pad only). LB / RB change the tab while the tab line exists, otherwise they page.
        void UpdateHints()
        {
            grid.HintHeader = padOn ? "D-pad  Move     A  Select" + (tabs.Visible ? "     LB / RB  Tabs" : "") + "     B  Back" : null;
            grid.HintFooter = padOn ? "D-pad  Move     A  Open     B  Back" : null;
            grid.HintShort = padOn ? "A  Select     B  Back     X  Favorite     LT  Exit" : null;
            grid.HintText = padOn ? "A  Select     B  Back     X  Favorite     Start  Menu     Y  Sort     LT  Exit     RT  Search     LB / RB  " + (tabs.Visible ? "Tabs" : "Page") + "     Back  Settings" : null;
            grid.Invalidate();
            Invalidate(HeaderRect());
        }

        void HeaderMark()
        {
            bool on = zone == 1;
            tabs.NavSelected = on && hIdx == -1;
            search.NavSelected = on && hIdx == 0;
            btnSort.NavSelected = on && hIdx == 1;
            btnRefresh.NavSelected = on && hIdx == 2;
            btnAdd.NavSelected = on && hIdx == 3;
            grid.NavAway = on;
            grid.Invalidate();
        }

        void EnterHeader()
        {
            Sfx.Tick();
            hdrMouse = grid.PointToClient(Cursor.Position);
            zone = 1;
            hIdx = 1;   // starts on Sort, as before
            HeaderMark();
        }

        void LeaveHeader()
        {
            zone = 0;
            HeaderMark();
        }

        bool HeaderKey(Keys k)
        {
            switch (k)
            {
                case Keys.Left:
                    if (hIdx == -1) tabs.Step(-1, false);   // on the tabs: Left / Right change the launcher straight away
                    else if (hIdx == 0 && tabs.Visible) { hIdx = -1; Sfx.Tick(); }
                    else { hIdx = Math.Max(0, hIdx - 1); Sfx.Tick(); }
                    break;
                case Keys.Right:
                    if (hIdx == -1) { if (!tabs.Step(1, false)) { hIdx = 0; Sfx.Tick(); } }   // past the last tab: on to Search
                    else { hIdx = Math.Min(3, hIdx + 1); Sfx.Tick(); }
                    break;
                case Keys.Down:
                case Keys.Escape: LeaveHeader(); return true;
                case Keys.Home:
                case Keys.End:
                case Keys.PageUp:
                case Keys.PageDown:
                    LeaveHeader();   // these move through the games: leave the header first, the grid then handles the key
                    return false;
                case Keys.Up: return true;
                case Keys.Enter:
                case Keys.Space:
                    if (hIdx == -1) return true;   // the tabs already change with Left / Right
                    if (hIdx == 0) { LeaveHeader(); EditSearch(); }
                    else if (hIdx == 1) ToggleSort();
                    else if (hIdx == 2) DoRefresh();
                    else AddGameMenu();
                    return true;
                default: return false;
            }
            HeaderMark();
            return true;
        }

        // Search: with a controller or touch use the on-screen keyboard, otherwise just focus the box.
        void EditSearch()
        {
            if (OskForm.PreferOsk)
            {
                string t = OskForm.Ask(this, "Search", "Type part of a game name", search.Box.Text, false);
                grid.Focus();
                if (t != null) search.Box.Text = t;
            }
            else search.Box.Focus();
        }

        void OnFooter(int i)
        {
            if (launching) return;
            if (i == 0) ShowPowerCard();
            else if (i == 1) MinimizeLauncher();
            else OpenSettings();
        }

        // v2.28.2: fades out (with Fade menus on) and minimizes, like the launcher does when a game starts
        void MinimizeLauncher()
        {
            if (IsDisposed || minimizing || WindowState == FormWindowState.Minimized) return;
            restoreMax = WindowState == FormWindowState.Maximized;
            minimizing = true;   // no clicks while it fades (ClickBlocker); the same for the title-bar button and the taskbar icon (WndProc)
            StepAside(delegate
            {
                minimizing = false;
                if (IsDisposed) return;
                WindowState = FormWindowState.Minimized;
                try { Opacity = RestOpacity; } catch (Exception) { }   // back to full while minimized (invisible); bringing it back fades it in again (OnSizeState)
            }, MinimizeFadeMs);
        }

        // ---------------- v2.28.2: the Exit card (Restart / Shut down / Exit; the footer has its own Minimize button)
        bool powerOpen;
        PowerCardForm powerCard;

        void ShowPowerCard()
        {
            if (powerOpen || IsDisposed) return;
            powerOpen = true;
            PowerChoice pick = PowerChoice.None;
            try
            {
                Screen sc = Screen.FromControl(this);
                using (PowerCardForm f = new PowerCardForm("Done for now?", "Exit the launcher, or restart or shut down your PC. Save your progress first.", Native.Dpi(this) / 96f, sc.Bounds))
                {
                    powerCard = f;
                    using (Scrim.Over(this)) { f.ShowDialog(this); }
                    pick = f.Choice;
                }
            }
            catch (Exception ex) { Log.Write("Exit card failed: " + ex.Message); }
            finally { powerCard = null; powerOpen = false; }
            if (IsDisposed) return;
            Log.Write("Exit card: " + pick);
            switch (pick)
            {
                case PowerChoice.Restart: RunPowerCommand("/r /t 0", "restart"); break;
                case PowerChoice.Shutdown: RunPowerCommand("/s /t 0", "shut down"); break;
                case PowerChoice.Exit: Close(); break;
            }
        }

        void RunPowerCommand(string args, string what)
        {
            try
            {
                SaveAll();
                ProcessStartInfo psi = new ProcessStartInfo("shutdown.exe", args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                Log.Write("Exit card: running shutdown.exe " + args);
                using (Process p = Process.Start(psi)) { }
            }
            catch (Exception ex)
            {
                Log.Write("Exit card: could not " + what + ": " + ex.Message);
                grid.ShowToast("Couldn't " + what);
            }
        }

        // Universal "back": closes the options menu, leaves the header or footer, clears the search.
        bool GoBack()
        {
            bool handled = GoBackCore();
            if (handled) Sfx.Back();
            return handled;
        }

        bool GoBackCore()
        {
            if (zone == 1) { LeaveHeader(); return true; }
            if (search.Box.Focused || search.Box.Text.Length > 0) { search.Box.Clear(); grid.Focus(); return true; }
            if (grid.FooterIndex >= 0) { grid.FooterIndex = -1; grid.Invalidate(); return true; }
            return false;
        }

        void ShowFocusedMenu()
        {
            Game fg = grid.FocusedGame;
            if (fg == null) return;
            ShowMenuAt(fg, grid.FocusedScreenPoint());
        }

        void OnPad(PadBtn b)
        {
            OskForm.PadLast = true;
            OskForm.TouchLast = false;
            OskForm.PadStamp = Environment.TickCount;
            Log.Debug("Pad: " + b);
            if (Form.ActiveForm != null) padCursor.Hide();   // using the pad: hide the mouse pointer until the mouse moves
            IPadDialog padDlg = exitCard != null ? (IPadDialog)exitCard : (powerCard != null ? (IPadDialog)powerCard : Form.ActiveForm as IPadDialog);
            if (padDlg != null)
            {
                RevealForm fading = padDlg as RevealForm;
                if (fading != null && fading.Leaving) return;   // the window is fading away: it takes no more input (and nothing leaks to the list behind it)
                padDlg.PadPress(b);
                return;
            }
            if (launching) { if (b == PadBtn.B) CancelLaunch(); return; }
            if (minimizing) return;
            // v2.28.3: just after a menu or card closed, the activation buttons do nothing (the tail of the press that closed it); moving and Back still work
            if (InputShield.Active && b != PadBtn.B && b != PadBtn.Up && b != PadBtn.Down && b != PadBtn.Left && b != PadBtn.Right && b != PadBtn.LB && b != PadBtn.RB) return;
            if (b == PadBtn.B) { GoBack(); return; }
            if (zone == 1)
            {
                Keys hk = b == PadBtn.Up ? Keys.Up : (b == PadBtn.Down ? Keys.Down : (b == PadBtn.Left ? Keys.Left : (b == PadBtn.Right ? Keys.Right : (b == PadBtn.A ? Keys.Enter : Keys.None))));
                if (hk != Keys.None) { HeaderKey(hk); return; }
            }
            if (!grid.Focused) grid.Focus();
            switch (b)
            {
                case PadBtn.Up: grid.PadKey(Keys.Up); break;
                case PadBtn.Down: grid.PadKey(Keys.Down); break;
                case PadBtn.Left: grid.PadKey(Keys.Left); break;
                case PadBtn.Right: grid.PadKey(Keys.Right); break;
                case PadBtn.LB: if (tabs.Visible) { tabs.Flash(-1); tabs.Step(-1, true); } else grid.PadKey(Keys.PageUp); break;   // LB / RB = previous / next launcher tab (page up / down when there are no tabs)
                case PadBtn.RB: if (tabs.Visible) { tabs.Flash(1); tabs.Step(1, true); } else grid.PadKey(Keys.PageDown); break;
                case PadBtn.A: grid.PadKey(Keys.Enter); break;
                case PadBtn.X:
                    // X = add / remove favorite for the selected game, instantly (only while a tile is selected, not the header or footer buttons)
                    if (zone == 0 && grid.FooterIndex < 0)
                    {
                        Game fg = grid.FocusedGame;
                        if (fg != null) { Sfx.Select(); ToggleFavorite(fg); }
                    }
                    else Log.Debug("Pad X ignored: a header or footer button is selected");
                    break;
                case PadBtn.Start:
                    if (zone == 0 && grid.FooterIndex < 0) ShowFocusedMenu();   // not while a header or footer button is selected
                    break;
                case PadBtn.Y: ToggleSort(); break;
                case PadBtn.LT:
                    if (zone == 1) LeaveHeader();
                    grid.ToggleFooter();
                    break;
                case PadBtn.RT:
                    // RT = jump to the search (the on-screen keyboard opens, as with A on the search box)
                    if (zone == 1) LeaveHeader();
                    EditSearch();
                    break;
                case PadBtn.Back: OpenSettings(); break;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Keys navKey = keyData & Keys.KeyCode;
            if ((keyData & (Keys.Control | Keys.Alt)) == 0 && (navKey == Keys.Left || navKey == Keys.Right || navKey == Keys.Up || navKey == Keys.Down
                || navKey == Keys.Home || navKey == Keys.End || navKey == Keys.PageUp || navKey == Keys.PageDown || navKey == Keys.Enter))
                padCursor.Hide();   // navigating with the keyboard: hide the mouse pointer until the mouse moves
            if (launching) { if (keyData == Keys.Escape) CancelLaunch(); return true; }
            if (zone == 1 && !search.Box.Focused && HeaderKey(keyData)) return true;
            if (keyData == Keys.Escape && GoBack()) return true;
            if (keyData == Keys.Apps || keyData == (Keys.Shift | Keys.F10)) { ShowFocusedMenu(); return true; }
            if (keyData == Keys.Tab && !search.Box.Focused) { if (zone == 1) LeaveHeader(); grid.ToggleFooter(); return true; }
            if (keyData == (Keys.Control | Keys.Q)) { Close(); return true; }
            if (keyData == (Keys.Control | Keys.Tab)) { if (tabs.Visible) tabs.Step(1, true); return true; }
            if (keyData == (Keys.Control | Keys.Shift | Keys.Tab)) { if (tabs.Visible) tabs.Step(-1, true); return true; }
            if (keyData == (Keys.Control | Keys.F))
            {
                search.Box.Focus();
                search.Box.SelectAll();
                return true;
            }
            if (keyData == Keys.F5) { DoRefresh(); return true; }
            if (keyData == (Keys.Control | Keys.O)) { AddGameMenu(); return true; }
            if (keyData == Keys.F11) { ToggleFullscreen(); return true; }
            if (keyData == (Keys.Control | Keys.Oemcomma)) { OpenSettings(); return true; }
                        return base.ProcessCmdKey(ref msg, keyData);
        }

        // After the intro (or any start) make sure the launcher is the window you actually see, not hidden behind another app.
        void EnsureFront()
        {
            TopMost = true;
            TopMost = false;
            bool front = Native.ForceForeground(Handle);
            Activate();
            if (front) { Log.Debug("Launcher is in front"); return; }
            frontTries = 0;
            frontTimer.Stop();
            frontTimer.Interval = 350;
            frontTimer.Start();   // try again a few times: the closing intro window can grab focus a moment later
        }

        // Called when a second copy of the program is started: bring this one to the front.
        public void ShowFromOutside()
        {
            if (IsDisposed || !Visible) return;   // not yet revealed (intro still playing): ignore
            if (WindowState == FormWindowState.Minimized) WindowState = (restoreMax && !fullscreen) ? FormWindowState.Maximized : FormWindowState.Normal;
            TopMost = true;
            TopMost = false;
            Native.ForceForeground(Handle);
            Activate();
            Log.Write("Brought to the front by a second start");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                pad.Stop();
                hideTimer.Stop();
                try { Application.RemoveMessageFilter(echoGuard); } catch { }
                try { Application.RemoveMessageFilter(clickBlock); } catch { }
                frontTimer.Stop();
                watchTimer.Stop();
                launchTimer.Stop();
                if (stepAsideFade != null) stepAsideFade.Stop();
                Log.Write("Exit (uptime " + ((int)(DateTime.Now - Process.GetCurrentProcess().StartTime).TotalMinutes).ToString(CultureInfo.InvariantCulture) + " min)");
                cfg.Maximized = fullscreen ? prevState == FormWindowState.Maximized : WindowState == FormWindowState.Maximized;
                Rectangle wb = fullscreen ? restoreBounds : (WindowState == FormWindowState.Normal ? Bounds : RestoreBounds);
                cfg.WinX = wb.X;
                cfg.WinY = wb.Y;
                cfg.WinW = wb.Width;
                cfg.WinH = wb.Height;
                cfg.TileWidth = grid.TileWidthDp;
                Game lastSel = grid.FocusedGame;
                if (lastSel != null) cfg.LastGame = lastSel.FileName;
                padCursor.Uninstall();
                lib.Dirty = true;
                SaveAll();
            }
            catch { }
            base.OnFormClosing(e);
        }
    }

    // The default intro (intro.mp4 next to build.bat) is compiled into the exe as the resource "DefaultIntro.mp4" and written next to the exe
    // when it is missing, so "Reset" in Settings always has something to go back to.
    static class IntroDefault
    {
        public const string FileName = "intro.mp4";

        public static string Ensure()
        {
            string path = Path.Combine(Paths.AppDir, FileName);
            if (File.Exists(path)) return path;
            try
            {
                using (Stream rs = Assembly.GetExecutingAssembly().GetManifestResourceStream("DefaultIntro.mp4"))
                {
                    if (rs == null) return null;   // built without intro.mp4 next to build.bat
                    using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        byte[] buf = new byte[81920];
                        int n;
                        while ((n = rs.Read(buf, 0, buf.Length)) > 0) fs.Write(buf, 0, n);
                    }
                }
                return path;
            }
            catch (Exception ex)
            {
                Log.Write("Default intro could not be written: " + ex.Message);
                try { if (File.Exists(path)) File.Delete(path); } catch { }
                return null;
            }
        }

        // The file to play: the custom one if set and present, otherwise the default. Null = nothing to play.
        public static string Resolve(Settings cfg)
        {
            if (!cfg.IntroEnabled) return null;
            if (!string.IsNullOrEmpty(cfg.IntroVideo))
            {
                string c = Path.Combine(Paths.AppDir, cfg.IntroVideo);
                if (File.Exists(c)) return c;
                Log.Write("Intro video not found: " + cfg.IntroVideo + " (using the default)");
            }
            return Ensure();
        }
    }

#if INTRO
    // Plays the chosen intro video full screen before the launcher appears (WPF MediaElement hosted in a WinForms window).
    // Any key, mouse click, touch or A / B / Start on the pad skips it.
    class IntroForm : Form
    {
        class SkipFilter : IMessageFilter
        {
            readonly IntroForm owner;
            readonly int born = Environment.TickCount;

            public SkipFilter(IntroForm f) { owner = f; }

            public bool PreFilterMessage(ref Message m)
            {
                if (unchecked(Environment.TickCount - born) < 400) return false;
                // key down, sys key down, left / right button down, pointer (touch) down
                if (m.Msg == 0x0100 || m.Msg == 0x0104 || m.Msg == 0x0201 || m.Msg == 0x0204 || m.Msg == 0x0246) owner.Finish("skipped");
                return false;
            }
        }

        readonly string path;
        System.Windows.Controls.MediaElement media;
        System.Windows.Forms.Integration.ElementHost host;
        WinTimer guard;
        PadInput pad;
        SkipFilter filter;
        bool opened, done, cursorHidden;
        bool softEnd;          // Fade menus on: the video fades to black at the end instead of closing at once
        WinTimer endGuard;     // closes the window anyway if the fade never reports back

        IntroForm(string file, Rectangle area)
        {
            path = file;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = area;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Color.Black;

            host = new System.Windows.Forms.Integration.ElementHost();
            host.Dock = DockStyle.Fill;
            host.BackColor = Color.Black;
            System.Windows.Controls.Grid root = new System.Windows.Controls.Grid();
            root.Background = System.Windows.Media.Brushes.Black;
            media = new System.Windows.Controls.MediaElement();
            media.LoadedBehavior = System.Windows.Controls.MediaState.Manual;
            media.UnloadedBehavior = System.Windows.Controls.MediaState.Manual;
            media.Stretch = System.Windows.Media.Stretch.Uniform;
            media.MediaOpened += delegate { opened = true; };
            media.MediaEnded += delegate { Finish("finished"); };
            media.MediaFailed += delegate(object sender, System.Windows.ExceptionRoutedEventArgs ea)
            {
                Log.Write("Intro failed: " + (ea.ErrorException != null ? ea.ErrorException.Message : "unknown error"));
                Finish("failed");
            };
            root.Children.Add(media);
            host.Child = root;
            Controls.Add(host);
        }

        void Finish(string why)
        {
            if (done) return;
            done = true;
            Log.Write("Intro " + why);
            if (softEnd && opened && !why.StartsWith("failed", StringComparison.Ordinal) && BeginSoftEnd()) return;
            CloseNow();
        }

        void CloseNow()
        {
            try { if (!IsDisposed) Close(); }
            catch (Exception) { }
        }

        // Fades the picture and the sound to nothing inside the player (the window behind it is black), then closes. False = could not start the fade.
        bool BeginSoftEnd()
        {
            try
            {
                const int ms = 300;
                System.Windows.Duration d = new System.Windows.Duration(TimeSpan.FromMilliseconds(ms));
                System.Windows.Media.Animation.DoubleAnimation picture = new System.Windows.Media.Animation.DoubleAnimation(0.0, d);
                System.Windows.Media.Animation.DoubleAnimation sound = new System.Windows.Media.Animation.DoubleAnimation(0.0, d);
                picture.Completed += delegate { CloseNow(); };
                endGuard = new WinTimer();
                endGuard.Interval = ms + 500;
                endGuard.Tick += delegate { endGuard.Stop(); CloseNow(); };
                endGuard.Start();
                media.BeginAnimation(System.Windows.UIElement.OpacityProperty, picture);
                media.BeginAnimation(System.Windows.Controls.MediaElement.VolumeProperty, sound);
                return true;
            }
            catch (Exception ex)
            {
                Log.Write("Intro fade failed: " + ex.Message);
                return false;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Cursor.Hide();
            cursorHidden = true;
            Native.SetForegroundWindow(Handle);
            filter = new SkipFilter(this);
            Application.AddMessageFilter(filter);

            pad = new PadInput();
            pad.Gate = delegate { return true; };
            pad.Pressed += delegate(PadBtn b)
            {
                if (b == PadBtn.A || b == PadBtn.B || b == PadBtn.Start || b == PadBtn.Back) Finish("skipped (pad)");
            };
            pad.Start();

            // never leave the user staring at a black screen if the codec is missing or the file is broken
            guard = new WinTimer();
            guard.Interval = 8000;
            guard.Tick += delegate { guard.Stop(); if (!opened) Finish("did not open in time (codec missing?)"); };
            guard.Start();

            try
            {
                media.Source = new Uri(path, UriKind.Absolute);
                media.Play();
                Log.Write("Intro: playing " + Path.GetFileName(path));
            }
            catch (Exception ex)
            {
                Log.Write("Intro failed: " + ex.Message);
                Finish("failed");
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                if (guard != null) { guard.Stop(); guard.Dispose(); }
                if (endGuard != null) { endGuard.Stop(); endGuard.Dispose(); endGuard = null; }
                if (pad != null) pad.Stop();
                if (filter != null) Application.RemoveMessageFilter(filter);
                if (cursorHidden) { Cursor.Show(); cursorHidden = false; }
                media.Stop();
                media.Close();
                host.Child = null;
            }
            catch { }
            base.OnFormClosed(e);
        }

        public static void PlayIfConfigured()
        {
            try
            {
                Settings cfg = Settings.Load();
                string file = IntroDefault.Resolve(cfg);
                if (file == null) return;
                Rectangle area = Screen.PrimaryScreen.Bounds;
                if (cfg.WinX != int.MinValue && cfg.WinY != int.MinValue)
                    area = Screen.FromPoint(new Point(cfg.WinX + 40, cfg.WinY + 40)).Bounds;
                Program.Cover = FadeCover.Create(area);   // stays up behind the video, so the desktop never shows between the intro and the launcher
                if (Program.Cover != null) Program.Cover.Soft = cfg.FadeMenus;   // Fade menus on: a slightly slower reveal of the launcher
                using (IntroForm f = new IntroForm(file, area))
                {
                    f.softEnd = cfg.FadeMenus;   // Fade menus on: the video fades to black at its end
                    f.ShowDialog();
                }
            }
            catch (Exception ex) { Log.Write("Intro skipped: " + ex.Message); }
        }
    }
#else
    // Built without the WPF media player (build.bat could not find it): the intro video is simply skipped.
    static class IntroForm
    {
        public static void PlayIfConfigured()
        {
            try
            {
                Settings cfg = Settings.Load();
                if (cfg.IntroEnabled) Log.Write("Intro video is on but this build has no video player (WPF not found by build.bat)");
            }
            catch { }
        }
    }
#endif

    // A black, click-through-safe cover that is put up behind the intro video and, once the launcher is ready, fades away
    // to reveal it. It never takes focus and always removes itself (a failsafe closes it if anything goes wrong).
    class FadeCover : Form
    {
        public bool Soft;                   // Fade menus on: the reveal takes a little longer
        int FadeMs { get { return Soft ? 600 : 300; } }
        const double StartOpacity = 0.99;   // below 1 from the start, so Windows makes the window layered once (no flicker on the first fade step)
        WinTimer timer;
        WinTimer failsafe;
        Stopwatch clock;
        bool fading;

        // v2.29.0: the fade only starts once the launcher under the cover has settled. The fade runs on a WM_TIMER (the lowest-priority message), so any
        // painting, cover decoding or focus work that is still going on holds ticks back and shows up as a big hitch. If the fade is still not smooth
        // on a slow PC, raise SettleMinMs (the cover just stays black a little longer).
        const int SettleMinMs = 300;     // the cover stays fully black at least this long after the launcher was revealed under it
        const int SettleQuietMs = 250;   // ... and until the UI thread has answered its timer on time for this long in a row
        const int SettleMaxMs = 1500;    // ... but never longer than this, whatever is still going on
        const int LateTickMs = 60;       // a settle tick later than this (20 ms interval) means the UI thread was busy
        WinTimer settle;
        int settleStart, settleQuietSince, settleLast;

        FadeCover(Rectangle area)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = area;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Color.Black;
            Opacity = StartOpacity;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000080;   // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW: never steals focus, not in Alt+Tab
                return cp;
            }
        }

        public static FadeCover Create(Rectangle area)
        {
            try
            {
                FadeCover f = new FadeCover(area);
                f.Show();
                return f;
            }
            catch (Exception ex) { Log.Write("Fade cover failed: " + ex.Message); return null; }
        }

        // If the launcher is never revealed (something failed), close the cover after ms so the screen is never stuck black.
        public void ArmFailsafe(int ms)
        {
            if (IsDisposed || failsafe != null) return;
            failsafe = new WinTimer();
            failsafe.Interval = ms;
            failsafe.Tick += delegate { Log.Write("Fade cover failsafe: closing it"); Finish(); };
            failsafe.Start();
        }

        // Waits for a quiet UI thread (see above), then FadeOut. The owner (the launcher window) is painted once more, so the cover goes away over a finished picture.
        public void FadeOutWhenSettled(Form owner)
        {
            if (fading || IsDisposed || settle != null) return;
            try { if (owner != null && !Native.PaintNow(owner)) owner.Refresh(); } catch (Exception) { }
            settleStart = Environment.TickCount;
            settleQuietSince = settleStart;
            settleLast = settleStart;
            settle = new WinTimer();
            settle.Interval = 20;
            settle.Tick += delegate
            {
                try
                {
                    int now = Environment.TickCount;
                    if (unchecked(now - settleLast) > LateTickMs) settleQuietSince = now;   // this tick came late: something was busy on the UI thread
                    settleLast = now;
                    int held = unchecked(now - settleStart);
                    bool quiet = unchecked(now - settleQuietSince) >= SettleQuietMs;
                    if (IsDisposed || (held >= SettleMinMs && quiet) || held >= SettleMaxMs)
                    {
                        StopSettle();
                        if (IsDisposed) return;
                        Log.Write("Intro cover: the fade starts after " + held + " ms of settling (" + (quiet ? "the UI thread was quiet" : "the UI thread was still busy, waited the maximum") + ")");
                        FadeOut();
                    }
                }
                catch (Exception) { StopSettle(); FadeOut(); }
            };
            settle.Start();
        }

        void StopSettle()
        {
            try { if (settle != null) { settle.Stop(); settle.Dispose(); settle = null; } } catch (Exception) { }
        }

        public void FadeOut()
        {
            if (fading || IsDisposed) return;
            fading = true;
            clock = Stopwatch.StartNew();
            timer = new WinTimer();
            timer.Interval = 15;
            timer.Tick += delegate
            {
                try
                {
                    double x = clock.ElapsedMilliseconds / (double)FadeMs;
                    if (x >= 1.0) { Finish(); return; }
                    double left = 1.0 - x;
                    if (Soft) Opacity = StartOpacity * (1.0 - x * x * (3.0 - 2.0 * x));   // smooth and even, so the fade can be seen all the way through
                    else Opacity = StartOpacity * left * left;   // ease-out: quick at first, gentle at the end
                }
                catch { Finish(); }
            };
            timer.Start();
        }

        void Finish()
        {
            try { if (timer != null) { timer.Stop(); timer.Dispose(); timer = null; } } catch { }
            try { if (failsafe != null) { failsafe.Stop(); failsafe.Dispose(); failsafe = null; } } catch { }
            StopSettle();
            try { Close(); } catch { }
            Program.RaiseCoverDone();   // the launcher may now repaint and open what it held back
        }
    }

    static class Program
    {
        public static int IntroEndTick;   // when the intro (if any) closed; used to log how fast the launcher appears afterwards
        public static FadeCover Cover;   // black cover behind the intro video; faded out when the launcher is revealed
        public static bool CoverBusy;    // v2.29.0: the cover is still up (waiting for a quiet UI thread, or fading): the launcher holds back repaints it does not need
        public static MethodInvoker CoverDone;   // run once when the cover is gone (at once when there never was one)

        public static void FadeOutCover(Form owner)
        {
            FadeCover c = Cover;
            Cover = null;
            if (c == null || c.IsDisposed) { RaiseCoverDone(); return; }
            CoverBusy = true;
            try { c.FadeOutWhenSettled(owner); }
            catch { try { c.Close(); } catch { } RaiseCoverDone(); }
        }

        public static void RaiseCoverDone()
        {
            CoverBusy = false;
            MethodInvoker d = CoverDone;
            CoverDone = null;
            if (d == null) return;
            try { d(); }
            catch (Exception ex) { Log.Write("Cover done: " + ex.Message); }
        }

        static string Fnv(string s)
        {
            uint h = 2166136261;
            foreach (char c in s) { h ^= c; h *= 16777619; }
            return h.ToString("x8");
        }

        [STAThread]
        static void Main()
        {
            try
            {
                ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | (SecurityProtocolType)3072;
                ServicePointManager.DefaultConnectionLimit = 8;
                ServicePointManager.Expect100Continue = false;
            }
            catch { }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e)
            {
                Log.Write("UI exception: " + e.Exception);
            };
            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
            {
                Log.Write("Unhandled exception: " + e.ExceptionObject);
            };
            bool firstCopy = true;
            Mutex single = null;
            EventWaitHandle wake = null;
            try
            {
                string appId = "GameLauncher_" + Fnv(Paths.AppDir.ToLowerInvariant());
                single = new Mutex(true, "Local\\" + appId, out firstCopy);
                wake = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\" + appId + "_wake");
            }
            catch (Exception ex) { Log.Write("Single-instance check failed: " + ex.Message); firstCopy = true; }
            if (!firstCopy)
            {
                Log.Write("A second copy was started: asking the running one to come forward");
                try { wake.Set(); } catch { }
                return;
            }
            Log.Write("---- start ---- GameLauncher " + AppInfo.Full + " | " + Environment.OSVersion + (Environment.Is64BitProcess ? " x64" : " x86") + " .NET " + Environment.Version);
            Updater.Cleanup();   // v2.29.0: the .old exe an update / rollback left behind, and a half-finished download
            Application.AddMessageFilter(new InputModeFilter());
            Native.HighResTimer(true);
            try { System.Runtime.GCSettings.LatencyMode = System.Runtime.GCLatencyMode.SustainedLowLatency; }   // no blocking full collections while scrolling
            catch (Exception) { }
            // Build the launcher window first (it stays hidden), then play the intro, so the launcher can appear the moment the video ends.
            int built = Environment.TickCount;
            MainForm main;
            try { main = new MainForm(); }
            catch (Exception ex)
            {
                Log.Write("Could not start: " + ex);
                MessageBox.Show("The launcher could not start.\n\n" + ex.Message + "\n\nDetails are in log.txt next to the program.", "GameLauncher", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (wake != null)
            {
                Thread wt = new Thread(delegate()
                {
                    while (true)
                    {
                        try
                        {
                            wake.WaitOne();
                            if (main.IsDisposed) break;
                            if (main.IsHandleCreated) main.BeginInvoke(new MethodInvoker(main.ShowFromOutside));
                        }
                        catch { break; }
                    }
                });
                wt.IsBackground = true;
                wt.Start();
            }
            Log.Debug("Launcher window built in " + unchecked(Environment.TickCount - built) + " ms");
            main.RunFirstSetup();   // first start only: asks for the key, colour, background, sound and intro before the intro plays
            IntroForm.PlayIfConfigured();
            IntroEndTick = Environment.TickCount;
            FadeCover cv = Cover;
            if (cv != null) cv.ArmFailsafe(15000);   // the black cover can never stay up forever, whatever goes wrong
            Application.Run(main);
            Native.HighResTimer(false);
            GC.KeepAlive(single);
        }
    }
}
