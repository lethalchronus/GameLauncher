# Contributing to SimpleLauncher

Thank you for being interested! SimpleLauncher started as a small personal app,
and it only gets better when other people try it and help out. You are free to
use it, and your ideas and fixes are welcome.

## Please ask first

Before you start on a new feature or a big change, please **ask first**, so we
can agree that it fits and does not break something that already works.

- Open a [GitHub issue](https://github.com/lethalchronus/SimpleLauncher/issues), or
- Message me on Discord: https://discord.gg/ufbWKYmd5P

Small fixes (typos, wording, an obvious bug) can go straight to a pull request.

## Reporting a bug

A good report helps a lot. Please include:

- your SimpleLauncher version (Settings > More > About, or the first line of `log.txt`);
- your Windows version, screen resolution and scaling (for example 1920x1080 / 150 %);
- what you did, what you expected and what happened;
- the relevant lines of `log.txt`. Turning on Settings > More > Troubleshooting >
  Startup self-check or Detailed log gives more to look at. For a Lossless
  Scaling problem, include the `[switch]` lines and say which game it was.

Please remove personal information (user name, paths) from logs before posting.

## Code guidelines

- **Keep it C# 5 compatible** (no `?.`, no `$""`, no `nameof`, no
  expression-bodied members, no `out var`). `build.bat` uses the `csc.exe` that
  ships with Windows.
- **Keep it portable.** Everything the app reads or writes must stay next to
  the exe. No installer and no third-party dependencies. The only things that
  may leave the folder are the optional features you turn on yourself (Start
  with Windows, Xbox Mode, Lossless Scaling). If a feature starts writing
  anywhere else, add it to the Disclaimer page (`DisclaimerForm` in
  `SimpleLauncher.cs`), to the `README.txt` section about files outside the
  folder and to `README.md`.
- **Everything UI-sized goes through `Theme.Scale`**, never `DeviceDpi` directly.
- **Do not break existing behaviour**: config keys, `library.json`, scrolling,
  keyboard / pad / mouse input and the Shortcuts folder must keep working.
- **Never delete a game's files.** Delete actions may only remove a `.lnk` /
  `.url` directly in `Shortcuts` and the launcher's own saved artwork.
- **Version and changelog:** if your change is accepted, the version is bumped
  in the header of `SimpleLauncher.cs`, `AppInfo`, the assembly attributes and
  `README.txt`, with one line added to the changelog (it starts with a short
  label in square brackets). I can do this for you.
- Please build with `build.bat` and try your change before opening a pull
  request, and say what you tested and what you could not. A change that was
  not compiled or not run on Windows should say so.

## AI-assisted contributions

This project was built with AI assistance, so AI-assisted pull requests are
fine. Please say so in the description, and make sure you have read, built and
tested the change yourself.

## License of contributions

By submitting a contribution you agree that it is released under the project's
[MIT License](LICENSE) and that you have the right to submit it. Do not include
code, artwork or other material that you do not have the right to share.

## Be kind

This is a hobby project. Please keep feedback friendly and patient, and I will
do the same.
