// GameLauncher - portable shortcut launcher with SteamGridDB capsule art.
// Everything it reads or writes lives next to the exe (config.ini, library.json, Cache\, Shortcuts\, log.txt).
// Compile with build.bat (csc.exe from .NET Framework 4.x). Source is C# 5 compatible on purpose.
//
// ======================================================================================================================
//  >>> AI / ASSISTANT: READ THIS FIRST <<<
//  This file carries its own version number and its own working rules, so you do not need to be told them.
//
//  VERSION 2.3.1 (Stable)               <- the single source of truth is AppInfo.Version / AppInfo.Channel below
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

[assembly: AssemblyTitle("Game Launcher")]
[assembly: AssemblyProduct("Game Launcher")]
[assembly: AssemblyVersion("2.3.1.0")]
[assembly: AssemblyFileVersion("2.3.1.0")]

namespace GameLauncher
{
    // The version of this build. Bump it (and the header comment + CHANGELOG at the top of the file) with every change.
    static class AppInfo
    {
        public const string Version = "2.3.1";
        public const string Channel = "Stable";   // label shown after the version; only the user decides when it changes
        public static string Full { get { return "v" + Version + " (" + Channel + ")"; } }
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
        public static readonly string Config = Path.Combine(AppDir, "config.ini");
        public static readonly string Library = Path.Combine(AppDir, "library.json");
        public static readonly string LogFile = Path.Combine(AppDir, "log.txt");
        public static readonly string KeyTxt = Path.Combine(AppDir, "SteamGridDB-API.txt");
    }

    static class Log
    {
        static readonly object sync = new object();
        static int writes;
        public static bool Verbose;   // Debug=1 in config.ini: also log pad buttons and other chatty events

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
        public static Color Bg = Color.FromArgb(14, 17, 22);
        public static Color Surface = Color.FromArgb(23, 28, 37);
        public static Color Surface2 = Color.FromArgb(33, 40, 52);
        public static Color Text = Color.FromArgb(242, 245, 248);
        public static Color Muted = Color.FromArgb(138, 148, 163);
        public static Color Dim = Color.FromArgb(92, 101, 115);
        public static Color Accent = Color.FromArgb(34, 211, 238);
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
            return Color.FromArgb(34, 211, 238);
        }

        public static void ApplyAccent(string v)
        {
            if (string.Equals(v, "Wallpaper", StringComparison.OrdinalIgnoreCase) || string.Equals(v, "Windows", StringComparison.OrdinalIgnoreCase))
                Accent = Backdrop.Dominant.IsEmpty ? Color.FromArgb(34, 211, 238) : Backdrop.Dominant;
            else Accent = ParseColor(v, Accent);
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

        static void Build(Size sz)
        {
            if (img != null && imgSize == sz) return;
            if (img != null) img.Dispose();
            img = new Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppPArgb);
            imgSize = sz;
            ver++;
            using (Graphics g = Graphics.FromImage(img))
            {
                g.Clear(Theme.Bg);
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
            bool pic = src != null && f.ClientSize.Width >= 1 && f.ClientSize.Height >= 1;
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

        public static void Paint(Graphics g, Control c)
        {
            Form f = c.FindForm();
            if (src == null || f == null || f.ClientSize.Width < 1 || f.ClientSize.Height < 1) { g.Clear(Theme.Bg); return; }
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
        public static bool Enabled = true;
        static System.Media.SoundPlayer nav, ok, back;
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
        public static void Select() { Warm(); Play(ok); }
        public static void Back() { Warm(); Play(back); }
    }

    static class Native
    {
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
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr hWnd);

        public static bool IsForeground(IntPtr h) { return h != IntPtr.Zero && GetForegroundWindow() == h; }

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

        // Dark title bar + matching caption colour on Windows 11 (silently ignored elsewhere).
        public static void StyleWindow(Form f)
        {
            try
            {
                int on = 1;
                DwmSetWindowAttribute(f.Handle, 20, ref on, 4);
                int cap = Theme.ColorRef(f is MainForm ? Theme.Bg : Theme.Surface);
                DwmSetWindowAttribute(f.Handle, 35, ref cap, 4);
                int txt = Theme.ColorRef(Theme.Text);
                DwmSetWindowAttribute(f.Handle, 36, ref txt, 4);
            }
            catch { }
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
        readonly WinTimer timer = new WinTimer();
        readonly int[] nextRepeat = new int[16];
        int slot = -1;
        uint prev;

        public bool Connected { get { return slot >= 0; } }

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
            SetInterval(now ? 33 : 1000);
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
            bool active = Gate == null || Gate();
            SetInterval(active ? 33 : 250);
            if (!active) { prev = m; return; }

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
            if (fired == 0 || Pressed == null) return;
            for (int i = 0; i < 14; i++)
                if ((fired & (1u << i)) != 0) Pressed((PadBtn)i);
        }
    }

    // ------------------------------------------------------------------ settings + library data

    class Settings
    {
        public string ApiKey = "";
        public string AfterLaunch = "Stay";   // Stay | Minimize | Close
        public string Sort = "Name";          // Name | Recent
        public int TileWidth = 200;
        public string Accent = "22D3EE";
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
        public bool Debug = false;                // Debug=1: verbose log
        public bool Perf = false;                 // PerfLog=1: frame-timing lines in log.txt (off by default; Settings > Debug)
        public int ReturnDelay = 2;               // seconds to wait after the game closes before the launcher returns
        public string IntroVideo = "";            // custom video file name next to the exe; empty = the built-in default intro (intro.mp4)
        public bool IntroEnabled = true;          // IntroEnabled=0: no intro video at start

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
                        case "afterlaunch": if (v == "Stay" || v == "Minimize" || v == "Close") s.AfterLaunch = v; break;
                        case "sort": if (v == "Name" || v == "Recent" || v == "Favorites") s.Sort = v; break;
                        case "tilewidth": s.TileWidth = Math.Max(120, Math.Min(360, ToInt(v, 200))); break;
                        case "accent": s.Accent = string.Equals(v, "Windows", StringComparison.OrdinalIgnoreCase) ? "Wallpaper" : v; break;
                        case "displaymode": if (v == "Windowed" || v == "Fullscreen") s.DisplayMode = v; break;
                        case "textsize": if (v == "Small" || v == "Medium" || v == "Large") s.TextSize = v; break;
                        case "layout": if (v == "Immersive" || v == "Compact") s.Layout = v; break;
                        case "background": s.Background = v; break;
                        case "introvideo": s.IntroVideo = v; break;
                        case "introenabled": s.IntroEnabled = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "sounds": s.Sounds = !(v == "0" || v.ToLowerInvariant() == "false"); break;
                        case "debug": s.Debug = (v == "1" || v.ToLowerInvariant() == "true"); break;
                        case "perflog": s.Perf = (v == "1" || v.ToLowerInvariant() == "true"); break;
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

        public void Save()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("[Settings]");
                sb.AppendLine("ApiKey=" + ApiKey);
                sb.AppendLine("AfterLaunch=" + AfterLaunch);
                sb.AppendLine("Sort=" + Sort);
                sb.AppendLine("TileWidth=" + TileWidth.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("Accent=" + Accent);
                sb.AppendLine("DisplayMode=" + DisplayMode);
                sb.AppendLine("Gamepad=" + (Gamepad ? "1" : "0"));
                sb.AppendLine("TextSize=" + TextSize);
                sb.AppendLine("Layout=" + Layout);
                sb.AppendLine("Sounds=" + (Sounds ? "1" : "0"));
                sb.AppendLine("Debug=" + (Debug ? "1" : "0"));
                sb.AppendLine("PerfLog=" + (Perf ? "1" : "0"));
                sb.AppendLine("Background=" + Background);
                sb.AppendLine("IntroVideo=" + IntroVideo);
                sb.AppendLine("IntroEnabled=" + (IntroEnabled ? "1" : "0"));
                sb.AppendLine("BgDim=" + BgDim.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("ReturnDelay=" + ReturnDelay.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine();
                sb.AppendLine("[Window]");
                sb.AppendLine("X=" + WinX.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("Y=" + WinY.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("W=" + WinW.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("H=" + WinH.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("Maximized=" + (Maximized ? "1" : "0"));
                string tmp = Paths.Config + ".tmp";
                File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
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
        public long LastPlayed;
        public string NameHint;   // better title for the artwork search when the shortcut name is generic (from the exe)
        public bool Favorite;
        public volatile ArtState State = ArtState.Pending;
        public bool Queued;
        public volatile bool Removed;
        public int GameId;
        public List<ArtCandidate> Candidates;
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
            for (int attempt = 0; attempt < 3; attempt++)
            {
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
                        r.Close();
                        if ((int)status == 429) { Thread.Sleep(2500 * (attempt + 1)); continue; }
                        return null;
                    }
                    if (attempt == 2) return null;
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

        static List<ArtCandidate> ParseGrids(string json)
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
                if (c.W > 0 && c.H > 0 && c.H <= c.W) continue;   // portrait capsules only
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
        }

        readonly BlockingCollection<Job> queue = new BlockingCollection<Job>();
        readonly LibraryData lib;
        readonly Func<string> getKey;
        public Action<Game> OnChanged;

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

        public void Enqueue(Game g, bool force, bool next)
        {
            lock (g)
            {
                if (g.Queued) return;
                g.Queued = true;
            }
            Job j = new Job();
            j.G = g;
            j.Force = force;
            j.Next = next;
            queue.Add(j);
        }

        // Re-apply the artwork index chosen in the picker without searching again.
        public void EnqueuePick(Game g)
        {
            lock (g)
            {
                if (g.Queued) return;
                g.Queued = true;
            }
            Job j = new Job();
            j.G = g;
            j.Force = true;
            j.Pick = true;
            queue.Add(j);
        }

        int FindGameId(Game g, string key, out HttpStatusCode status)
        {
            status = 0;
            string term = lib.GetString(g.FileName, "search");
            if (string.IsNullOrEmpty(term))
            {
                term = NameUtil.SearchTerm(g.Name);
                if (NameUtil.IsGeneric(term))
                {
                    if (!string.IsNullOrEmpty(g.NameHint)) term = g.NameHint;
                    else
                    {
                        Log.Write("Art: '" + g.Name + "' is too generic to search for; rename the shortcut or use 'Search with a different name'");
                        return 0;
                    }
                }
            }
            List<string> vars = NameUtil.Variants(term);
            int gid = 0;
            for (int i = 0; i < vars.Count; i++)
            {
                gid = Sgdb.Search(vars[i], key, out status, i > 0);
                if (gid != 0)
                {
                    if (gid > 0) Log.Write("Art match: '" + g.Name + "' -> id " + gid.ToString(CultureInfo.InvariantCulture) + " via '" + vars[i] + "'");
                    break;
                }
            }
            if (gid == 0) Log.Write("Art match: nothing found for '" + g.Name + "' (tried " + vars.Count.ToString(CultureInfo.InvariantCulture) + " search terms)");
            return gid;
        }

        // Candidate artwork for the picker (cached on the game after the first fetch).
        public List<ArtCandidate> LoadCandidates(Game g)
        {
            if (g.Candidates != null) return g.Candidates;
            string key = getKey();
            if (string.IsNullOrEmpty(key)) return null;
            HttpStatusCode st;
            int gid = (int)lib.GetLong(g.FileName, "gid", 0);
            if (gid <= 0) gid = FindGameId(g, key, out st);
            if (gid <= 0) return null;
            g.GameId = gid;
            List<ArtCandidate> c = Sgdb.Grids(gid, key, out st);
            if (c != null) g.Candidates = c;
            return c;
        }

        void Notify(Game g)
        {
            Action<Game> cb = OnChanged;
            if (cb != null) cb(g);
        }

        void Run()
        {
            foreach (Job j in queue.GetConsumingEnumerable())
            {
                try { Process(j); }
                catch (Exception ex)
                {
                    Log.Write("Art job failed for " + j.G.Name + ": " + ex.Message);
                    j.G.State = ArtState.Error;
                    Notify(j.G);
                }
                finally
                {
                    lock (j.G) { j.G.Queued = false; }
                }
            }
        }

        static bool Rejected(HttpStatusCode s)
        {
            return (int)s == 401 || (int)s == 403;
        }

        void Process(Job j)
        {
            Game g = j.G;
            if (g.Removed) return;

            if (!j.Force && !j.Next && File.Exists(g.CachePath))
            {
                g.State = ArtState.Ready;
                Notify(g);
                return;
            }

            string key = getKey();
            if (string.IsNullOrEmpty(key) || Sgdb.KeyRejected)
            {
                g.State = ArtState.NoKey;
                Notify(g);
                return;
            }

            g.State = ArtState.Fetching;
            Notify(g);
            HttpStatusCode status = 0;

            List<ArtCandidate> cands = g.Candidates;
            if (cands == null || (j.Force && !j.Next && !j.Pick))
            {
                int gid = (int)lib.GetLong(g.FileName, "gid", 0);
                if (gid <= 0) gid = FindGameId(g, key, out status);
                if (Rejected(status)) { Sgdb.KeyRejected = true; Log.Write("SteamGridDB rejected the API key (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ")"); g.State = ArtState.NoKey; Notify(g); return; }
                if (gid < 0) { Log.Write("Art: search failed for '" + g.Name + "' (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ")"); g.State = ArtState.Error; Notify(g); return; }
                if (gid == 0) { g.State = ArtState.NotFound; Notify(g); return; }
                g.GameId = gid;

                cands = Sgdb.Grids(gid, key, out status);
                if (Rejected(status)) { Sgdb.KeyRejected = true; Log.Write("SteamGridDB rejected the API key (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ")"); g.State = ArtState.NoKey; Notify(g); return; }
                if (cands == null) { Log.Write("Art: couldn't list artwork for '" + g.Name + "' (HTTP " + ((int)status).ToString(CultureInfo.InvariantCulture) + ")"); g.State = ((int)status == 404) ? ArtState.NotFound : ArtState.Error; Notify(g); return; }
                g.Candidates = cands;
            }

            if (cands.Count == 0) { Log.Write("Art: no portrait artwork for '" + g.Name + "'"); g.State = ArtState.NotFound; Notify(g); return; }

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
            }
            else { g.State = ArtState.Error; Log.Write("Art: couldn't download or save artwork for '" + g.Name + "'"); }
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
            Backdrop.Paint(g, this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Theme.Round(r, Height / 4f))
            {
                Color fill = (down || nav) ? Theme.Surface2 : (hover ? Theme.Surface : Theme.Bg);
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                using (Pen pen = new Pen(nav ? Theme.Accent : (hover ? Color.FromArgb(110, Theme.Accent) : Color.FromArgb(0, 0, 0, 0)), nav ? 2f : 1f)) g.DrawPath(pen, p);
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
            Box.BackColor = Theme.Surface;
            Box.ForeColor = Theme.Text;
            Box.Font = new Font("Segoe UI", 11f);
            Controls.Add(Box);
            Box.GotFocus += delegate { Invalidate(); };
            Box.LostFocus += delegate { Invalidate(); };
            Box.TextChanged += delegate { Invalidate(); };
        }

        float Sc { get { return Native.Dpi(this) / 96f; } }

        bool nav;
        public bool NavSelected { get { return nav; } set { if (nav != value) { nav = value; Invalidate(); } } }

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
            Backdrop.Paint(g, this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Theme.Round(r, Height / 4f))
            {
                using (SolidBrush b = new SolidBrush(Theme.Surface)) g.FillPath(b, p);
                bool f = Box.Focused;
                using (Pen pen = new Pen((f || nav) ? Theme.Accent : Color.FromArgb(0, 255, 255, 255), (f || nav) ? 1.8f : 1f)) g.DrawPath(pen, p);
            }
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (StringFormat sf = new StringFormat())
            {
                sf.LineAlignment = StringAlignment.Center;
                using (SolidBrush ib = new SolidBrush(Box.Focused ? Theme.Accent : Theme.Muted))
                    g.DrawString("\uE721", iconFont, ib, new RectangleF(14 * Sc, 0, 26 * Sc, Height), sf);
                if (Box.Text.Length == 0)
                    using (SolidBrush hb = new SolidBrush(Theme.Dim))
                        g.DrawString("Search games", hintFont, hb, new RectangleF(Box.Left + 2, 0, Width - Box.Left, Height), sf);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { iconFont.Dispose(); hintFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // Frame profiler for the game grid. While the list scrolls it times every frame; when the scroll stops it writes a short summary
    // (plus the slowest frame, if it was slow) to log.txt, so "not smooth" can be traced to a cause with numbers instead of guesses.
    // One instance lives for one scroll. Perf=0 in config.ini turns it off. Cost: a few Stopwatch reads per frame.
    sealed class FramePerf
    {
        public static bool Enabled = false;
        static int linesLeft = 300;     // per session, so a long session cannot flood the log
        static bool headerDone;
        static readonly double ToMs = 1000.0 / Stopwatch.Frequency;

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

        public int Decodes;             // cover decodes started during this scroll
        readonly long startTs;
        long lastTickTs;
        readonly float y0;
        readonly double cpu0;
        readonly int gc0, gc1, gc2;
        int ticks, paints, gaps25, gaps40, slow16, slow33, tilesMax, greyMax, coverW, coverH, ensCalls;
        double gapSum, gapMax, workSum, workMax, pSum, pMax, bSum, tSum, fSum, uSum, ensSum, ensMax;
        long tilesSum, cachedSum, greySum;
        public int BlankSum;   // blank-tile copies, added up by the grid
        double wP, wB, wT, wF, wU;      // the slowest frame, split into its parts
        int wTiles;

        public FramePerf(float scrollY)
        {
            startTs = Stopwatch.GetTimestamp();
            y0 = scrollY;
            gc0 = GC.CollectionCount(0); gc1 = GC.CollectionCount(1); gc2 = GC.CollectionCount(2);
            cpu0 = Cpu();
        }

        static double Cpu()
        {
            try { using (Process pr = Process.GetCurrentProcess()) return pr.TotalProcessorTime.TotalMilliseconds; }
            catch { return 0; }
        }

        // Start of an animation tick: the time since the previous tick is the real frame period.
        public void Tick(long ts)
        {
            ticks++;
            if (lastTickTs != 0)
            {
                double gap = (ts - lastTickTs) * ToMs;
                gapSum += gap;
                if (gap > gapMax) gapMax = gap;
                if (gap > 25.0) gaps25++;
                if (gap > 40.0) gaps40++;
            }
            lastTickTs = ts;
        }

        // End of the tick: how long the whole tick took, including the paint it triggered.
        public void TickEnd(long tickStartTs)
        {
            double w = (Stopwatch.GetTimestamp() - tickStartTs) * ToMs;
            workSum += w;
            if (w > workMax) workMax = w;
        }

        public void Ensure(long t0, long t1)
        {
            double ms = (t1 - t0) * ToMs;
            ensCalls++;
            ensSum += ms;
            if (ms > ensMax) ensMax = ms;
        }

        // p0 start, p1 after the background, p2 after the tiles, p3 after the edge fades, p4 end (scrollbar, hints, footer, overlays).
        public void Paint(long p0, long p1, long p2, long p3, long p4, int tiles, int cached, int grey, int cw, int ch)
        {
            double total = (p4 - p0) * ToMs, b = (p1 - p0) * ToMs, t = (p2 - p1) * ToMs, f = (p3 - p2) * ToMs, u = (p4 - p3) * ToMs;
            paints++;
            pSum += total; bSum += b; tSum += t; fSum += f; uSum += u;
            if (total > 16.7) slow16++;
            if (total > 33.4) slow33++;
            if (total > pMax) { pMax = total; wP = total; wB = b; wT = t; wF = f; wU = u; wTiles = tiles; }
            tilesSum += tiles;
            cachedSum += cached;
            if (tiles > tilesMax) tilesMax = tiles;
            if (grey > greyMax) greyMax = grey;
            greySum += grey;
            if (cw > 0) { coverW = cw; coverH = ch; }
        }

        static string N(double v) { return v.ToString("0.0", CultureInfo.InvariantCulture); }

        // The scroll has stopped: write the summary. header() builds the one-time "Perf setup" line.
        public void Finish(float endY, Func<string> header)
        {
            if (ticks < 4 || paints < 1) return;
            double wall = (Stopwatch.GetTimestamp() - startTs) * ToMs;
            double cpu = Cpu() - cpu0;
            if (!headerDone)
            {
                headerDone = true;
                string h;
                try { h = header(); } catch (Exception ex) { h = "(unavailable: " + ex.Message + ")"; }
                Log.Write("Perf setup: " + h);
            }
            if (linesLeft <= 0) return;
            linesLeft -= 2;
            int gaps = Math.Max(1, ticks - 1);
            Log.Write("Perf scroll: " + N(wall) + " ms, " + ticks + " frames (" + N(ticks * 1000.0 / Math.Max(1.0, wall)) + " fps), moved "
                + ((int)Math.Abs(endY - y0)).ToString(CultureInfo.InvariantCulture) + " px"
                + " | frame gap avg " + N(gapSum / gaps) + " max " + N(gapMax) + " ms (over 25 ms: " + gaps25 + ", over 40 ms: " + gaps40 + ")"
                + " | whole tick avg " + N(workSum / ticks) + " max " + N(workMax) + " ms"
                + " | GC " + (GC.CollectionCount(0) - gc0) + "/" + (GC.CollectionCount(1) - gc1) + "/" + (GC.CollectionCount(2) - gc2)
                + " | CPU " + N(cpu) + " ms of " + N(wall) + " ms wall (" + N(cpu * 100.0 / Math.Max(1.0, wall)) + " % of one core)");
            Log.Write("Perf paint:  avg " + N(pSum / paints) + " max " + N(pMax) + " ms (over 16.7 ms: " + slow16 + " of " + paints + ", over 33 ms: " + slow33 + ")"
                + " | avg split: background " + N(bSum / paints) + ", tiles " + N(tSum / paints) + ", edge fades " + N(fSum / paints) + ", scrollbar/hints/footer/overlays " + N(uSum / paints) + " ms"
                + " | tiles drawn avg " + N(tilesSum / (double)paints) + " (copied from cache avg " + N(cachedSum / (double)paints) + ") max " + tilesMax
                + " | art not decoded yet (avg " + N(greySum / (double)paints) + ", max " + greyMax + " tiles, " + Decodes + " decodes started; blank-tile copies avg " + N(BlankSum / (double)paints) + ")"
                + " | EnsureImages avg " + N(ensSum / Math.Max(1, ensCalls)) + " max " + N(ensMax) + " ms"
                + " | cover bitmap " + coverW + "x" + coverH);
            if (wP > 33.4)
            {
                if (linesLeft > 0) linesLeft--;
                Log.Write("Perf slowest frame: " + N(wP) + " ms = background " + N(wB) + " + tiles " + N(wT) + " (" + wTiles + " drawn) + edge fades " + N(wF) + " + overlays " + N(wU));
            }
        }
    }

    class TileGrid : Control
    {
        public List<Game> Items = new List<Game>();
        public int TileWidthDp = 200;
        public bool Compact;                // Compact layout: smaller tiles, tighter gaps, rows scroll normally instead of centring

        float FadeH { get { return (Compact ? 44f : 64f) * Sc; } }    // soft fade at the list edges
        float BandH { get { return 80f * Sc; } }                       // clean band behind the footer pills
        public int FocusIndex = -1;
        public string Banner;
        public bool BannerClickable;
        public string StatusText;
        public string HintText;
        public string HintShort;            // shorter hint used when the full one does not fit next to the footer buttons
        public string LaunchText;           // centred "Launching" message while a launch is pending
        public string LaunchSub;
        public int FooterIndex = -1;        // -1 = tiles are active, 0 = Exit, 1 = Settings
        public bool NavAway;                // true while the header buttons have the selection
        int footHover = -1;
        readonly Font footIcon = new Font(Theme.IconFont, 11f);
        readonly Font starFont = new Font(Theme.IconFont, 10f);
        bool TileActive { get { return FooterIndex < 0 && !NavAway; } }
        Point lastMouse;

        public event Action<Game> LaunchRequested;
        public event Action<Game> ContextRequested;
        public event Action BannerClicked;
        public event Action<char> TypedChar;
        public event Action UpEdge;
        public event Action<int> FooterActivated;

        float scrollY;
        bool fitsView = true;
        float targetY;
        int hoverIndex = -1;
        int cols = 1, tileW = 100, tileH = 150, gap = 16, padX = 30, topOffset = 10, rowH = 166;
        bool dragging;
        Rectangle bannerRect = Rectangle.Empty;
        string toast;
        WinTimer toastTimer;
        readonly WinTimer anim = new WinTimer();
        readonly Stopwatch animClock = Stopwatch.StartNew();   // frame timing: animation speed no longer depends on how evenly the timer ticks
        long lastAnimMs;
        bool fastScroll;                                        // this frame's scroll step is large (see OnAnimTick)
        bool scrollMoving;                                      // true while the scroll animation is running (cheaper image resampling)
        FramePerf perf;                                         // frame profiler for the current scroll (null when idle or Perf=0)
        Font titleFont = new Font("Segoe UI Semibold", 10.5f);
        Font smallFont = new Font("Segoe UI", 9f);
        Font bannerFont = new Font("Segoe UI", 10.5f);
        Font emptyFont = new Font("Segoe UI Semibold", 15f);

        public TileGrid()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            BackColor = Theme.Bg;
            anim.Interval = 15;
            anim.Tick += OnAnimTick;
        }

        float Sc { get { return Native.Dpi(this) / 96f; } }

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
            titleFont.Dispose(); smallFont.Dispose(); bannerFont.Dispose(); emptyFont.Dispose();
            float k = Theme.TextScale;
            titleFont = new Font("Segoe UI Semibold", 10.5f * k * (Compact ? 0.85f : 1f));
            smallFont = new Font("Segoe UI", 9f * k);
            bannerFont = new Font("Segoe UI", 10.5f * k);
            emptyFont = new Font("Segoe UI Semibold", 15f * k);
            Invalidate();
        }

        public void SetItems(List<Game> items)
        {
            Items = items;
            hoverIndex = -1;
            foreach (Game g in Items) g.Hover = 0f;
            if (FocusIndex >= Items.Count) FocusIndex = Items.Count - 1;
            if (FocusIndex < 0 && Items.Count > 0) FocusIndex = 0;
            if (FocusIndex >= 0) ScrollIntoView(FocusIndex);
            StartAnim();
            float m = MaxScroll();
            if (targetY > m) targetY = m;
            if (scrollY > m) scrollY = m;
            EnsureImages();
            Invalidate();
        }

        // ---------------- image loading (only tiles near the viewport keep a bitmap in memory)

        public void EnsureImages()
        {
            if (Items.Count == 0 || Width <= 0 || Height <= 0) return;
            ComputeLayout();
            int rows = (Items.Count + cols - 1) / cols;
            int first = Math.Max(0, (int)Math.Floor((scrollY - topOffset) / rowH) - 2);
            int last = Math.Min(rows - 1, (int)Math.Floor((scrollY + Height - topOffset) / (float)rowH) + 2);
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
            if (perf != null) perf.Decodes++;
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
                    decodeThread.Name = "Art decoder";
                    decodeThread.Start();
                }
                Monitor.Pulse(decodeJobs);
            }
        }

        void DecodeLoop()
        {
            while (true)
            {
                DecodeJob job;
                lock (decodeJobs)
                {
                    while (decodeJobs.Count == 0) Monitor.Wait(decodeJobs);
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
                try { RunDecode(job); }
                catch (Exception ex) { Log.Write("Art decoder: " + ex.Message); }
            }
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
                    if (gm.Removed || job.Ver != gm.ArtVersion)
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
                    if (!anim.Enabled) Invalidate();   // while the scroll animation runs, its next frame shows the new cover anyway
                }));
            }
            catch
            {
                if (b != null) b.Dispose();
                if (t != null) t.Dispose();
                gm.Decoding = false;   // let EnsureImages retry later instead of leaving a grey tile for the whole session
            }
        }

        // ---------------- animation (timer only runs while something is moving)

        void StartAnim()
        {
            if (!anim.Enabled) { lastAnimMs = animClock.ElapsedMilliseconds; anim.Start(); }
        }

        void OnAnimTick(object sender, EventArgs e)
        {
            bool busy = false;
            long tickTs = Stopwatch.GetTimestamp();
            long nowMs = animClock.ElapsedMilliseconds;
            float dt = nowMs - lastAnimMs;
            lastAnimMs = nowMs;
            if (dt < 1f) dt = 1f;
            if (dt > 50f) dt = 50f;
            // same easing as before (0.28 / 0.3 per 16 ms), but scaled by the real time since the last frame
            float kScroll = 1f - (float)Math.Pow(1.0 - 0.28, dt / 16.0);
            float kHover = 1f - (float)Math.Pow(1.0 - 0.3, dt / 16.0);
            float diff = targetY - scrollY;
            if (Math.Abs(diff) > 0.5f)
            {
                scrollY += diff * kScroll;
                fastScroll = Math.Abs(diff * kScroll) > rowH * 0.2f;
                busy = true;
                if (!scrollMoving)
                {
                    scrollMoving = true;
                    if (FramePerf.Enabled) perf = new FramePerf(scrollY - diff * kScroll);
                }
                if (perf != null) perf.Tick(tickTs);
                long e0 = Stopwatch.GetTimestamp();
                EnsureImages();
                if (perf != null) perf.Ensure(e0, Stopwatch.GetTimestamp());
            }
            else
            {
                if (scrollMoving)
                {
                    scrollMoving = false;
                    fastScroll = false;
                    if (perf != null) { FramePerf done = perf; perf = null; done.Finish(scrollY, PerfSetup); }
                }
                if (diff != 0f) scrollY = targetY;
            }
            FramePerf pf = perf;
            for (int i = 0; i < Items.Count; i++)
            {
                Game gm = Items[i];
                float t = (i == FocusIndex && TileActive) ? 1f : 0f;
                if (Math.Abs(gm.Hover - t) > 0.01f) { gm.Hover += (t - gm.Hover) * kHover; busy = true; }
                else if (gm.Hover != t) gm.Hover = t;
            }
            Invalidate();
            Update();   // paint this frame now instead of waiting behind other queued messages
            if (pf != null) pf.TickEnd(tickTs);
            if (!busy) anim.Stop();
        }

        // One-time description of the machine and layout, written with the first scroll summary.
        string PerfSetup()
        {
            Screen scr = Screen.FromControl(this);
            int hz = FramePerf.RefreshRate(scr.DeviceName);
            int rows = (Items.Count + cols - 1) / Math.Max(1, cols);
            string power = "?";
            try { power = SystemInformation.PowerStatus.PowerLineStatus.ToString(); } catch { }
            return "view " + Width + "x" + Height + " on monitor " + scr.Bounds.Width + "x" + scr.Bounds.Height
                + " @ " + (hz > 0 ? hz.ToString(CultureInfo.InvariantCulture) + " Hz" : "? Hz")
                + " (" + scr.DeviceName + (scr.Primary ? ", primary" : ", not primary") + "; " + Screen.AllScreens.Length + " monitor(s))"
                + ", dpi scale " + Sc.ToString("0.00", CultureInfo.InvariantCulture)
                + ", layout " + (Compact ? "Compact" : "Immersive")
                + ", games " + Items.Count + ", columns " + cols + ", rows " + rows
                + ", tile " + tileW + "x" + tileH + " px, row step " + rowH + " px"
                + ", power " + power
                + ", remote session " + (SystemInformation.TerminalServerSession ? "yes" : "no")
                + ", " + Environment.ProcessorCount + " logical CPUs"
                + ", " + (Environment.Is64BitProcess ? "x64" : "x86") + " .NET " + Environment.Version
                + ", drawing = GDI+ (software, CPU)";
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

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            FramePerf pf = perf;
            long p0 = pf != null ? Stopwatch.GetTimestamp() : 0;
            blankThisFrame = 0;
            Backdrop.Paint(g, this);
            long p1 = pf != null ? Stopwatch.GetTimestamp() : 0;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = scrollMoving ? InterpolationMode.Bilinear : InterpolationMode.HighQualityBilinear;   // covers are pre-scaled, so the fast mode looks the same while moving
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            ComputeLayout();
            float sc = Sc;

            bannerRect = Rectangle.Empty;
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
            int pTiles = 0, pGrey = 0, pCw = 0, pCh = 0, pCached = 0;   // profiler tallies (only used while a scroll is being timed)
            long budgetEnd = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 125;   // at most ~8 ms of tile-cache rebuilding per frame
            for (int row = first; row <= last; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    int i = row * cols + col;
                    if (i >= count) break;
                    if (i == FocusIndex) continue;   // drawn last so the enlarged tile sits on top
                    if (pf != null) { Game pg = Items[i]; pTiles++; if (pg.Bmp == null) { if (pg.State == ArtState.Ready) pGrey++; } else { pCw = pg.Bmp.Width; pCh = pg.Bmp.Height; } }
                    if (DrawTileAuto(g, i, sc, budgetEnd)) pCached++;
                }
            }
            if (FocusIndex >= 0 && FocusIndex < count)
            {
                int hr = FocusIndex / cols;
                if (hr >= first && hr <= last)
                {
                    if (pf != null) { Game pg = Items[FocusIndex]; pTiles++; if (pg.Bmp == null && pg.State == ArtState.Ready) pGrey++; }
                    if (DrawTileAuto(g, FocusIndex, sc, budgetEnd)) pCached++;
                }
            }
            long p2 = pf != null ? Stopwatch.GetTimestamp() : 0;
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
            long p3 = pf != null ? Stopwatch.GetTimestamp() : 0;
            DrawScrollbar(g, sc);
            DrawHints(g, sc);
            DrawFooter(g, sc);
            DrawLaunch(g, sc);
            DrawStatus(g, sc);
            if (pf != null) { pf.BlankSum += blankThisFrame; pf.Paint(p0, p1, p2, p3, Stopwatch.GetTimestamp(), pTiles, pCached, pGrey, pCw, pCh); }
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
            if (gm.Bmp == null && fastScroll && gm.Hover <= 0.02f && !(i == FocusIndex && TileActive) && DrawBlankTile(g, i)) return false;
            if (gm.Bmp == null || gm.Hover > 0.02f || (i == FocusIndex && TileActive)) { DrawTile(g, i, sc); return false; }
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
            InterpolationMode prev = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;   // 1:1 copy, no resampling
            g.DrawImage(gm.Tile, new Rectangle(x, y, gm.Tile.Width, gm.Tile.Height), 0, 0, gm.Tile.Width, gm.Tile.Height, GraphicsUnit.Pixel);
            g.InterpolationMode = prev;
            return true;
        }

        // One shared, pre-rendered placeholder (same gradient, corners and outline as a live one, but without the text). UI thread only.
        int blankThisFrame;   // profiler only
        Bitmap blankTile;
        int blankW, blankH, blankC1, blankC2;
        float blankSc;

        bool DrawBlankTile(Graphics g, int i)
        {
            float sc = Sc;
            int c1 = Theme.Surface.ToArgb(), c2 = Theme.Surface2.ToArgb();
            if (blankW != tileW || blankH != tileH || blankSc != sc || blankC1 != c1 || blankC2 != c2)
            {
                if (blankTile != null) { blankTile.Dispose(); blankTile = null; }
                blankW = tileW; blankH = tileH; blankSc = sc; blankC1 = c1; blankC2 = c2;   // remembered even if the build fails, so it is not retried every frame
                try
                {
                    Bitmap t = new Bitmap(tileW + 2 * TileMargin, tileH + 2 * TileMargin, PixelFormat.Format32bppPArgb);
                    using (Graphics bg = Graphics.FromImage(t))
                    {
                        bg.SmoothingMode = SmoothingMode.AntiAlias;
                        RectangleF r = new RectangleF(TileMargin, TileMargin, tileW, tileH);
                        using (GraphicsPath path = Theme.Round(r, 12 * sc))
                        {
                            using (LinearGradientBrush lb = new LinearGradientBrush(r, Theme.Surface2, Theme.Surface, 90f)) bg.FillPath(lb, path);
                            using (Pen pen = new Pen(Color.FromArgb(18, 255, 255, 255), 1f)) bg.DrawPath(pen, path);
                        }
                    }
                    blankTile = t;
                }
                catch { if (blankTile != null) { blankTile.Dispose(); blankTile = null; } }
            }
            if (blankTile == null) return false;
            blankThisFrame++;
            int row = i / cols, col = i % cols;
            int x = padX + col * (tileW + gap) - TileMargin;
            int y = (int)(topOffset + row * rowH - (float)Math.Round(scrollY)) - TileMargin;
            InterpolationMode prev = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.DrawImage(blankTile, new Rectangle(x, y, blankTile.Width, blankTile.Height), 0, 0, blankTile.Width, blankTile.Height, GraphicsUnit.Pixel);
            g.InterpolationMode = prev;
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
            Game gm = Items[i];
            int row = i / cols, col = i % cols;
            float x = padX + col * (tileW + gap);
            float y = topOffset + row * rowH - (float)Math.Round(scrollY);   // whole pixels, same as the cached tiles
            RectangleF r = new RectangleF(x, y, tileW, tileH);
            float h = gm.Hover;
            bool focus = (i == FocusIndex) && TileActive;
            float grow = tileW * (Compact ? 0.035f : 0.07f) * h;
            r.Inflate(grow / 2f, grow * 0.75f);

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
                        using (SolidBrush tb = new SolidBrush(Color.FromArgb((int)(255 * a), Theme.Text)))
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
                Color bc = focus ? Theme.Accent : Color.FromArgb(18, 255, 255, 255);
                using (Pen pen = new Pen(bc, bw)) g.DrawPath(pen, path);
            }
        }

        void DrawBanner(Graphics g, float sc)
        {
            RectangleF r = new RectangleF(padX, 10 * sc - scrollY, Math.Max(10, Width - 2 * padX), 46 * sc);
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
                string line2 = EmptyIsFavorites ? "Select a game and press X, or right-click it and choose Add to favorites." : (EmptyIsFilter ? "" : "Drop .lnk or .url shortcuts into the Shortcuts folder next to this app.");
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

        void DrawLaunch(Graphics g, float sc)
        {
            if (LaunchText == null) return;
            using (Font big = new Font("Segoe UI Semibold", 26f * Theme.TextScale))
            using (Font sub = new Font("Segoe UI", 14f * Theme.TextScale))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                float maxW = Width * 0.7f;
                SizeF s1 = g.MeasureString(LaunchText, big);
                SizeF s2 = g.MeasureString(LaunchSub ?? "", sub, (int)(maxW - 100 * sc));
                float w = Math.Min(maxW, Math.Max(s1.Width, Math.Min(s2.Width, maxW - 100 * sc)) + 120 * sc);
                float h = s1.Height + Math.Min(s2.Height, sub.GetHeight(g) * 2f) + 76 * sc;
                RectangleF card = new RectangleF((Width - w) / 2f, (Height - h) / 2f, w, h);
                using (GraphicsPath p = Theme.Round(card, 22 * sc))
                {
                    using (SolidBrush fb = new SolidBrush(Color.FromArgb(248, Theme.Surface))) g.FillPath(fb, p);
                    using (Pen pen = new Pen(Theme.Accent, 2.5f * sc)) g.DrawPath(pen, p);
                }
                using (SolidBrush tb = new SolidBrush(Theme.Text))
                    g.DrawString(LaunchText, big, tb, new RectangleF(card.X, card.Y + 26 * sc, card.Width, s1.Height), sf);
                using (SolidBrush mb = new SolidBrush(Theme.Muted))
                    g.DrawString(LaunchSub ?? "", sub, mb, new RectangleF(card.X + 40 * sc, card.Y + 26 * sc + s1.Height + 8 * sc, card.Width - 80 * sc, card.Height - s1.Height - 60 * sc), sf);
            }
        }

        RectangleF FooterRect(int i, float sc)
        {
            float h = 40 * sc, y = Height - h - 20 * sc, x = 36 * sc, w0 = FootWidth(0, sc), w1 = FootWidth(1, sc);
            return i == 0 ? new RectangleF(x, y, w0, h) : new RectangleF(x + w0 + 12 * sc, y, w1, h);
        }

        // Footer buttons are as wide as their text needs (so Large text never gets cramped).
        float FootWidth(int i, float sc)
        {
            return 50 * sc + TextRenderer.MeasureText(i == 0 ? "Exit" : "Settings", smallFont).Width + 28 * sc;
        }

        int FooterHit(Point p)
        {
            float sc = Sc;
            for (int i = 0; i < 2; i++)
                if (FooterRect(i, sc).Contains(p.X, p.Y)) return i;
            return -1;
        }

        void DrawFooter(Graphics g, float sc)
        {
            string[] glyph = { "\uE7E8", "\uE713" };
            string[] text = { "Exit", "Settings" };
            for (int i = 0; i < 2; i++)
            {
                RectangleF r = FooterRect(i, sc);
                bool sel = FooterIndex == i, hot = footHover == i;
                using (GraphicsPath p = Theme.Round(r, r.Height / 2f))
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb((sel || hot) ? 240 : 205, (sel || hot) ? Theme.Surface2 : Theme.Bg))) g.FillPath(b, p);
                    using (Pen pen = new Pen(sel ? Theme.Accent : (hot ? Color.FromArgb(110, Theme.Accent) : Color.FromArgb(30, 255, 255, 255)), sel ? 2.2f : 1f)) g.DrawPath(pen, p);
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
            }
        }

        void DrawHints(Graphics g, float sc)
        {
            if (string.IsNullOrEmpty(HintText)) return;
            float h = 40 * sc, y = Height - h - 20 * sc;
            float left = FooterRect(1, sc).Right + 28 * sc;      // keep clear of the Exit / Settings buttons
            float availW = Width - 36 * sc - left;
            string t = HintText;
            SizeF sz = g.MeasureString(t, smallFont);
            if (sz.Width + 52 * sc > availW && !string.IsNullOrEmpty(HintShort)) { t = HintShort; sz = g.MeasureString(t, smallFont); }
            float w = sz.Width + 52 * sc;
            if (w > availW) return;
            RectangleF r = new RectangleF(Width - 36 * sc - w, y, w, h);
            using (GraphicsPath p = Theme.Round(r, h / 2f))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(215, 14, 17, 22))) g.FillPath(b, p);
            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Muted))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(t, smallFont, tb, r, sf);
            }
        }

        void DrawStatus(Graphics g, float sc)
        {
            string text = toast != null ? toast : StatusText;
            if (string.IsNullOrEmpty(text)) return;
            SizeF sz = g.MeasureString(text, smallFont);
            float w = sz.Width + 56 * sc, h = 40 * sc;
            RectangleF r = new RectangleF((Width - w) / 2f, Height - h - 74 * sc, w, h);   // sits just above the footer / hint bar
            using (GraphicsPath p = Theme.Round(r, h / 2f))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(235, 33, 40, 52))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(50, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(text, smallFont, tb, r, sf);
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
            if (scrollY > m) scrollY = m;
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
            if (FooterIndex >= 0)
            {
                switch (e.KeyCode)
                {
                    case Keys.Left: if (FooterIndex > 0) FooterIndex--; break;
                    case Keys.Right: if (FooterIndex < 1) FooterIndex++; break;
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
                EnsureImages();
                Invalidate();
                return;
            }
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

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            int fh = FooterHit(e.Location);
            if (fh >= 0)
            {
                if (e.Button == MouseButtons.Left) { FooterIndex = fh; Invalidate(); if (FooterActivated != null) FooterActivated(fh); }
                return;
            }
            FooterIndex = -1;
            NavAway = false;
            if (e.Button == MouseButtons.Left && e.X >= Width - 18 * Sc && MaxScroll() > 0)
            {
                dragging = true;
                OnMouseMove(e);
                return;
            }
            int idx = HitTest(e.Location);
            if (idx >= 0) { FocusIndex = idx; Invalidate(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (dragging) { dragging = false; Invalidate(); }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left && BannerClickable && bannerRect.Contains(e.Location))
            {
                if (BannerClicked != null) BannerClicked();
                return;
            }
            int idx = HitTest(e.Location);
            if (idx < 0) return;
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
                anim.Dispose();
                if (toastTimer != null) toastTimer.Dispose();
                titleFont.Dispose();
                smallFont.Dispose();
                bannerFont.Dispose();
                emptyFont.Dispose();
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
        public MethodInvoker Action;
    }

    // The game options menu: one self-drawn popup window (no ToolStrip layout involved), centred on the screen.
    // Mouse, arrow keys and the controller all work. Dark rounded panel, game name on top, icon column, soft highlight.
    class GameMenuForm : Form, IPadDialog
    {
        readonly string title;
        readonly bool favorite;
        readonly List<MenuEntry> entries;                         // a null entry draws a divider line
        readonly float k;
        readonly Font itemFont, titleFont, iconFont;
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
                if (en != null) textW = Math.Max(textW, TextRenderer.MeasureText(en.Text, itemFont).Width);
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
            using (Pen bpen = new Pen(Color.FromArgb(60, 255, 255, 255), 1f)) g.DrawPath(bpen, bp);

            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Theme.Text))
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (SolidBrush ab = new SolidBrush(Theme.Accent))
            using (Pen line = new Pen(Color.FromArgb(34, 255, 255, 255), 1f))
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
                        using (SolidBrush hb = new SolidBrush(Color.FromArgb(36, 255, 255, 255))) g.FillPath(hb, hp);
                        RectangleF bar = new RectangleF(hr.X + 3 * k, r.Y + r.Height / 2f - 9 * k, 3.5f * k, 18 * k);
                        using (GraphicsPath bgp = Theme.Round(bar, 2 * k)) g.FillPath(ab, bgp);
                    }
                    // icon column: the glyph is centred in a box of the same height as the row, so it lines up with the text
                    using (StringFormat cf = new StringFormat())
                    {
                        cf.Alignment = StringAlignment.Center;
                        cf.LineAlignment = StringAlignment.Center;
                        using (SolidBrush ib = new SolidBrush(on ? Theme.Accent : Theme.Muted))
                            g.DrawString(entries[i].Glyph, iconFont, ib, new RectangleF(r.X + 10 * k, r.Y, 32 * k, r.Height), cf);
                    }
                    g.DrawString(entries[i].Text, itemFont, tb, new RectangleF(r.X + 52 * k, r.Y, r.Width - 52 * k - 14 * k, r.Height), sf);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { itemFont.Dispose(); titleFont.Dispose(); iconFont.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // Small text prompt (rename search / game ID). Enter or A = OK, Esc or B = cancel.
    class PromptForm : Form, IPadDialog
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
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
            using (SolidBrush db = new SolidBrush(Theme.Dim))
                g.DrawString("Enter / A  OK      Esc / B  Cancel", sf, db, S(28), S(152));
        }

        public static string Ask(IWin32Window owner, string title, string label, string initial, bool numeric = false)
        {
            if (OskForm.PreferOsk) return OskForm.Ask(owner, title, label, initial, numeric);
            using (PromptForm f = new PromptForm(title, label, initial))
            {
                return f.ShowDialog(owner) == DialogResult.OK ? f.input.Box.Text.Trim() : null;
            }
        }
    }

    // Yes / No confirmation in the launcher's style. Pad: Left / Right choose, A selects, B = No. "No" is selected by default.
    class ConfirmForm : Form, IPadDialog
    {
        readonly string head;
        readonly string body;
        readonly SBtn yes = new SBtn();
        readonly SBtn no = new SBtn();
        readonly DateTime opened = DateTime.UtcNow;

        int S(int v) { return (int)Math.Round(v * Native.Dpi(this) / 96f); }

        ConfirmForm(string title, string head, string body, string yesText)
        {
            this.head = head;
            this.body = body;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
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

            no.Text = "No";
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
            using (SolidBrush db = new SolidBrush(Theme.Dim))
                g.DrawString("Esc / B  No      A  Select", sf2, db, S(28), S(171));
        }

        public static bool Ask(IWin32Window owner, string title, string head, string body, string yesText)
        {
            using (ConfirmForm f = new ConfirmForm(title, head, body, yesText))
                return f.ShowDialog(owner) == DialogResult.Yes;
        }
    }

    interface IPadControl { void PadKey(Keys k); }

    // Dialogs that the controller can drive while they are the active window.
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
                using (Pen pen = new Pen(Focused ? Theme.Accent : Color.FromArgb(40, 255, 255, 255), Focused ? 2.4f : 1f)) g.DrawPath(pen, p);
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
                    using (SolidBrush tb = new SolidBrush(i == Sel ? Theme.Bg : (i == hot ? Theme.Text : Theme.Muted)))
                        g.DrawString(Options[i], Font, tb, sr, sf);
                }
            }
        }
    }

    // Row of accent colour swatches; the first one follows the Windows accent colour.
    class SwatchControl : Control, IPadControl
    {
        public static readonly string[] Values = { "Wallpaper", "22D3EE", "3B82F6", "A78BFA", "F472B6", "F87171", "F97316", "34D399" };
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

        Color ColorAt(int i) { return i == 0 ? (WallColor.IsEmpty ? Color.FromArgb(34, 211, 238) : WallColor) : Theme.ParseColor(Values[i], Theme.Accent); }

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
                    using (Pen pen = new Pen(Color.FromArgb(130, 255, 255, 255), 1.5f)) g.DrawEllipse(pen, r.X - 3f, r.Y - 3f, r.Width + 6f, r.Height + 6f);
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
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Theme.Round(r, Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(On ? Theme.Accent : Theme.Bg)) g.FillPath(b, p);
                using (Pen pen = new Pen(Focused ? Theme.Accent : Color.FromArgb(40, 255, 255, 255), Focused ? 2.4f : 1f)) g.DrawPath(pen, p);
            }
            float d = Height - 8f;
            float x = On ? Width - d - 4f : 4f;
            using (SolidBrush kb = new SolidBrush(On ? Theme.Bg : Theme.Muted)) g.FillEllipse(kb, x, 4f, d, d);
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
                using (Pen pen = new Pen(Focused ? (Primary ? Theme.Text : Theme.Accent) : (Primary ? fill : Color.FromArgb(40, 255, 255, 255)), Focused ? 2.8f : 1f)) g.DrawPath(pen, p);
            }
            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(Primary ? Theme.Bg : Theme.Text))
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
                using (Pen pen = new Pen(Box.Focused ? Theme.Accent : Color.FromArgb(40, 255, 255, 255), Box.Focused ? 1.6f : 1f)) g.DrawPath(pen, p);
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

    class SettingsForm : Form, IPadDialog
    {
        class Lbl { public int Y; public int H; public string Text; public string Hint; public bool Header; public bool Grp; }

        const int W = 640;
        readonly Settings cfg;
        readonly List<Lbl> lbls = new List<Lbl>();
        int cy = 8;
        int footY;
        Panel host;            // clips the scrolling content
        ScrollPane content;    // all rows live here
        int scrollY;
        SegControl segDisplay, segText, segDim, segAfter, segLayout;
        SwatchControl swAccent;
        ToggleControl tglPad, tglSound, tglPerf, tglDebug, tglIntro;
        InputPill key;
        SBtn btnShow, btnTest, btnPick, btnClear, btnSave, btnCancel, btnExit;
        public bool ExitRequested;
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

        void Head(string t) { lbls.Add(new Lbl { Y = cy, Text = t, Header = true }); cy += 26; }

        void Row(string label, string hint, Control c, int cw, int ch, int rh)
        {
            lbls.Add(new Lbl { Y = cy, H = rh, Text = label, Hint = hint });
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
            Text = "Settings  \u00B7  Game Launcher " + AppInfo.Full;
            FormBorderStyle = FormBorderStyle.FixedDialog;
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

            Head("THEME");
            swAccent = new SwatchControl();
            swAccent.Sel = Array.FindIndex(SwatchControl.Values, v => string.Equals(v, cfg.Accent, StringComparison.OrdinalIgnoreCase));
            Row("Accent color", "Highlight color (first swatch = your background)", swAccent, 300, 30, 40);
            segText = MakeSeg(new string[] { "Small", "Medium", "Large" }, cfg.TextSize == "Small" ? 0 : (cfg.TextSize == "Large" ? 2 : 1));
            Row("Text size", "Game names, header and menus", segText, 250, 30, 40);
            segLayout = MakeSeg(new string[] { "Immersive", "Compact" }, cfg.Layout == "Compact" ? 1 : 0);
            Row("Layout", "Immersive centers the row; Compact fits more games", segLayout, 230, 30, 40);

            btnPick = MakeBtn("Choose\u2026", false);
            btnClear = MakeBtn("Clear", false);
            int rh = 60;
            lbls.Add(new Lbl { Y = cy, H = rh, Text = "Background", Hint = "Picture shown behind your games" });
            int clearX = W - 28 - 72;
            int pickX = clearX - 8 - 100;
            thumbRect = new Rectangle(pickX - 14 - 92, cy + 4, 92, 52);
            btnPick.SetBounds(S(pickX), S(cy + (rh - 30) / 2), S(100), S(30));
            btnClear.SetBounds(S(clearX), S(cy + (rh - 30) / 2), S(72), S(30));
            content.Controls.Add(btnPick);
            content.Controls.Add(btnClear);
            cy += rh;
            segDim = MakeSeg(new string[] { "Light", "Medium", "Strong" }, cfg.BgDim);
            Row("Background dimming", "How dark the picture is behind the tiles", segDim, 250, 30, 40);

            Head("INTRO");
            tglIntro = new ToggleControl();
            tglIntro.On = cfg.IntroEnabled;
            Row("Play intro video", "A short video when the launcher starts. Any key, click or A / B / Start skips it", tglIntro, 48, 26, 40);
            // Intro video row (always visible now; the old secret combo is no longer needed)
            grpTop = cy;
            btnVid = MakeBtn("Choose\u2026", false);
            btnVidClear = MakeBtn("Reset", false);
            vidLbl = new Lbl { Y = cy, H = 40, Text = "Intro video", Hint = VideoHint(cfg.IntroVideo), Grp = true };
            lbls.Add(vidLbl);
            btnVid.SetBounds(S(pickX), S(cy + 5), S(100), S(30));
            btnVidClear.SetBounds(S(clearX), S(cy + 5), S(72), S(30));
            content.Controls.Add(btnVid);
            content.Controls.Add(btnVidClear);
            grpCtrls.Add(btnVid);
            grpCtrls.Add(btnVidClear);
            cy += 40;
            grpH = cy - grpTop;

            Head("BEHAVIOR");
            segDisplay = MakeSeg(new string[] { "Windowed", "Fullscreen" }, cfg.DisplayMode == "Fullscreen" ? 1 : 0);
            Row("Display mode", "Fullscreen fills the screen (F11 also toggles)", segDisplay, 230, 30, 40);
            segAfter = MakeSeg(new string[] { "Keep open", "Minimize", "Close" }, cfg.AfterLaunch == "Minimize" ? 1 : (cfg.AfterLaunch == "Close" ? 2 : 0));
            Row("After launching a game", "Minimize brings the launcher back when the game exits", segAfter, 280, 30, 40);
            tglPad = new ToggleControl();
            tglPad.On = cfg.Gamepad;
            Row("Game controller", "A launch, X favorite, Start options, Y sort, Back settings", tglPad, 48, 26, 40);
            tglSound = new ToggleControl();
            tglSound.On = cfg.Sounds;
            Row("Interface sounds", "Soft ticks when you move around the launcher", tglSound, 48, 26, 40);

            Head("ARTWORK");
            key = new InputPill();
            key.Box.Text = cfg.ApiKey;
            key.Box.UseSystemPasswordChar = true;
            key.Box.Font = new Font("Segoe UI", 10f);
            btnShow = MakeBtn("Show", false);
            btnTest = MakeBtn("Test", false);
            lbls.Add(new Lbl { Y = cy, H = 40, Text = "SteamGridDB API key", Hint = "Used to download cover art" });
            int tx = W - 28 - 64;
            int sx = tx - 8 - 60;
            int px = sx - 8 - 220;
            key.SetBounds(S(px), S(cy + 5), S(220), S(30));
            btnShow.SetBounds(S(sx), S(cy + 5), S(60), S(30));
            btnTest.SetBounds(S(tx), S(cy + 5), S(64), S(30));
            content.Controls.Add(key);
            key.Box.GotFocus += delegate
            {
                if (OskForm.TouchLast && Environment.TickCount - OskForm.LastClosed > 600) BeginInvoke(new MethodInvoker(EditKey));
            };
            content.Controls.Add(btnShow);
            content.Controls.Add(btnTest);
            cy += 40;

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

            Head("DEBUG");
            tglPerf = new ToggleControl();
            tglPerf.On = cfg.Perf;
            Row("Performance log", "Writes frame timings to log.txt while scrolling. Turn off when you are done testing", tglPerf, 48, 26, 40);
            tglDebug = new ToggleControl();
            tglDebug.On = cfg.Debug;
            Row("Verbose log", "Also logs every pad button and other small events. Off normally", tglDebug, 48, 26, 40);

            grpShown = true;
            contentDesign = cy + 4;
            int footH = 60;
            Rectangle wa = Application.OpenForms.Count > 0 ? Screen.FromControl(Application.OpenForms[0]).WorkingArea : Screen.PrimaryScreen.WorkingArea;
            float scl = Native.Dpi(this) / 96f;
            int chrome = SystemInformation.CaptionHeight + 2 * SystemInformation.FixedFrameBorderSize.Height + 24;
            int availDesign = (int)((wa.Height - chrome) / scl);
            int viewDesign = Math.Min(contentDesign, Math.Max(200, availDesign - footH));   // shorter than the content = it scrolls
            host.SetBounds(0, 0, S(W), S(viewDesign));
            content.SetBounds(0, 0, S(W), S(contentDesign));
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
            Control[] focusables = { segDisplay, segText, segLayout, segDim, segAfter, swAccent, tglPad, tglSound, tglIntro, btnPick, btnClear, btnVid, btnVidClear, btnShow, btnTest, key.Box, tglPerf, tglDebug, btnSave, btnCancel, btnExit };
            foreach (Control fc in focusables) fc.GotFocus += delegate(object so, EventArgs ea) { Sfx.Tick(); EnsureVisible(so == key.Box ? key : so as Control); };
            foreach (SegControl sg in new SegControl[] { segDisplay, segText, segLayout, segDim, segAfter }) sg.Changed += delegate { Sfx.Tick(); };
            tglPad.Changed += delegate { Sfx.Tick(); };
            tglIntro.Changed += delegate { Sfx.Tick(); };
            tglPerf.Changed += delegate { Sfx.Tick(); };
            tglDebug.Changed += delegate { Sfx.Tick(); };
            tglSound.Changed += delegate { Sfx.Enabled = tglSound.On; Sfx.Tick(); };   // hear it straight away; cancelling restores the saved value
            swAccent.Changed += delegate { Sfx.Tick(); };
        }

        static string VideoHint(string file)
        {
            return string.IsNullOrEmpty(file) ? "Using the default intro. Choose your own, or Reset to come back" : "Your video: " + file + " (Reset = default intro)";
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
            host.SetBounds(0, 0, S(W), S(viewDesign));
            content.SetBounds(0, -scrollY, S(W), S(contentDesign));
            footY = viewDesign + 13;
            btnExit.SetBounds(S(28), S(footY), S(132), S(34));
            btnSave.SetBounds(S(W - 28 - 96), S(footY), S(96), S(34));
            btnCancel.SetBounds(S(W - 28 - 96 - 8 - 88), S(footY), S(88), S(34));
            ClientSize = new Size(S(W), S(viewDesign + footH));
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
            cfg.Layout = segLayout.Sel == 1 ? "Compact" : "Immersive";
            cfg.BgDim = segDim.Sel;
            if (swAccent.Sel >= 0) cfg.Accent = SwatchControl.Values[swAccent.Sel];
            cfg.AfterLaunch = segAfter.Sel == 1 ? "Minimize" : (segAfter.Sel == 2 ? "Close" : "Stay");
            cfg.Gamepad = tglPad.On;
            cfg.Sounds = tglSound.On;
            cfg.IntroEnabled = tglIntro.On;
            cfg.Perf = tglPerf.On;
            cfg.Debug = tglDebug.On;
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
                case PadBtn.Start:
                case PadBtn.Y: Commit(); break;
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

        // Keeps the focused control (pad, Tab or mouse) inside the visible part of the window.
        void EnsureVisible(Control c)
        {
            if (c == null || c.Parent != content) return;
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
            using (Pen line = new Pen(Color.FromArgb(34, 255, 255, 255), 1f)) g.DrawLine(line, 0, host.Height, ClientSize.Width, host.Height);
            using (Font sf = new Font("Segoe UI", 8.5f))
            using (SolidBrush db = new SolidBrush(Theme.Dim))
                g.DrawString("Esc / B  Save and close", sf, db, 184 * sc, (footY + 10) * sc);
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
            using (SolidBrush db = new SolidBrush(Theme.Dim))
            using (Pen line = new Pen(Color.FromArgb(34, 255, 255, 255), 1f))
            {
                foreach (Lbl l in lbls)
                {
                    if (l.Grp && !grpShown) continue;
                    if (l.Header)
                    {
                        g.DrawString(l.Text, hf, ab, 28 * sc, (l.Y + 4) * sc);
                        g.DrawLine(line, 28 * sc, (l.Y + 22) * sc, (W - 28) * sc, (l.Y + 22) * sc);
                        continue;
                    }
                    float ty = l.Hint == null ? l.Y + (l.H - 20) / 2f : l.Y + (l.H >= 58 ? 10 : 3);
                    g.DrawString(l.Text, lf, xb, 28 * sc, ty * sc);
                    if (l.Hint != null) g.DrawString(l.Hint, sf, db, 28 * sc, (ty + 19) * sc);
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
                    using (SolidBrush nb = new SolidBrush(Theme.Bg)) g.FillPath(nb, tp);
                    using (StringFormat cf = new StringFormat())
                    using (Font nf = new Font("Segoe UI", 8.5f))
                    using (SolidBrush db2 = new SolidBrush(Theme.Dim))
                    {
                        cf.Alignment = StringAlignment.Center;
                        cf.LineAlignment = StringAlignment.Center;
                        g.DrawString("None", nf, db2, tr, cf);
                    }
                }
                using (Pen bp = new Pen(Color.FromArgb(50, 255, 255, 255), 1f)) g.DrawPath(bp, tp);
            }
            if (content.Height > host.Height)
            {
                float h = content.Height, vh = host.Height, barH = Math.Max(28 * sc, vh * vh / h);
                float barY = scrollY + (vh - barH) * (scrollY / (h - vh));
                using (GraphicsPath bp2 = Theme.Round(new RectangleF(content.Width - 9 * sc, barY + 4 * sc, 4 * sc, barH - 8 * sc), 2 * sc))
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(100, 255, 255, 255))) g.FillPath(sb, bp2);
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
                else if ((int)st == 401 || (int)st == 403) { msg = "SteamGridDB rejected this key."; col = Color.FromArgb(255, 125, 125); }
                else { msg = "Couldn't reach SteamGridDB."; col = Color.FromArgb(255, 190, 110); }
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

    // Thumbnail picker for a game's artwork: mouse, arrow keys or controller.
    class ArtPickerForm : Form, IPadDialog
    {
        const int W = 860, H = 600, CellW = 150, CellH = 225, Gap = 16, Cols = 5, GridTop = 64, FootH = 56, Max = 30;
        readonly Game game;
        readonly ArtService svc;
        readonly int current;
        List<ArtCandidate> cands;
        Bitmap[] thumbs;
        string status = "Loading artwork\u2026";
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

        public ArtPickerForm(Game g, ArtService s, int cur)
        {
            game = g;
            svc = s;
            current = cur;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            Text = "Artwork";
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
            if (game.Candidates != null) SetCands(game.Candidates);
            else
                ThreadPool.QueueUserWorkItem(delegate
                {
                    List<ArtCandidate> c = null;
                    try { c = svc.LoadCandidates(game); }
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
                status = c == null ? "Couldn't load artwork. Check your API key and connection." : "No artwork found for this game.";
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

        static Bitmap MakeThumb(byte[] data)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(data))
                using (Image im = Image.FromStream(ms))
                {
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

        volatile bool closed;

        void LoadThumb(int i)
        {
            if (closed) return;
            ArtCandidate c = cands[i];
            Bitmap t = null;
            if (!string.IsNullOrEmpty(c.Thumb))
            {
                byte[] d = Sgdb.Bytes(c.Thumb);
                if (d != null) t = MakeThumb(d);
            }
            if (t == null)
            {
                byte[] d2 = Sgdb.Bytes(c.Url);
                if (d2 != null) t = MakeThumb(d2);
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
                g.DrawString("Choose artwork", tf, xb, 28 * cs, 10 * cs);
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
                            using (Pen pen = new Pen(on ? Theme.Accent : Color.FromArgb(28, 255, 255, 255), on ? 3.2f : 1f)) g.DrawPath(pen, p);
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
                g.DrawString("A / Enter  Select      B / Esc  Cancel      Wheel  Scroll", sf, db, 28 * cs, (H - FootH + 20) * cs);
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
    class OskForm : Form, IPadDialog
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
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
                    return f.ShowDialog(owner) == DialogResult.OK ? f.Result : null;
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
                                using (Pen pen = new Pen(on ? Theme.Accent : Color.FromArgb(40, 255, 255, 255), 1f)) g.DrawPath(pen, kp);
                            }
                            string label = (k.Kind == 0 && shift && !symbols) ? k.Label.ToUpperInvariant() : k.Label;
                            Color tc = on ? Theme.Bg : (shiftOn || k.Kind == 7 ? Theme.Accent : Theme.Text);
                            using (SolidBrush tb = new SolidBrush(tc)) g.DrawString(label, k.Kind == 0 ? keyFont : smallKeyFont, tb, kr, cf);
                        }
                }

                string tip = numeric
                    ? "A  Type      X  Delete      Start  OK      B  Cancel"
                    : "A  Type      X  Delete      Y  Space      LB / RB  Cursor      Back  Shift      Start  OK      B  Cancel";
                g.DrawString(tip, sf, db, 28 * cs, (formH - 36) * cs);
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

    // ------------------------------------------------------------------ main window

    class MainForm : Form
    {
        readonly Settings cfg;
        readonly LibraryData lib;
        readonly ArtService art;
        List<Game> all = new List<Game>();
        readonly TileGrid grid = new TileGrid();
        readonly SearchBox search = new SearchBox();
        readonly FlatButton btnSort = new FlatButton();
        readonly FlatButton btnRefresh = new FlatButton();
        readonly FlatButton btnAdd = new FlatButton();
        readonly FlatButton btnSettings = new FlatButton();
        readonly ToolTip tips = new ToolTip();
        readonly WinTimer rescanTimer = new WinTimer();
        readonly WinTimer saveTimer = new WinTimer();
        Font titleFont = new Font("Segoe UI Semibold", 17f);
        Font countFont = new Font("Segoe UI", 9.5f);
        FileSystemWatcher watcher;
        string filter = "";
        bool fullscreen;
        FormWindowState prevState;
        FormBorderStyle prevBorder;
        Rectangle restoreBounds;
        readonly PadInput pad = new PadInput();
        readonly WinTimer clockTimer = new WinTimer();
        int lastClockMinute = -1;
        Font clockFont = new Font("Segoe UI", 12f);
        readonly WinTimer watchTimer = new WinTimer();
        readonly HashSet<int> watchBase = new HashSet<int>();
        readonly HashSet<int> watchTracked = new HashSet<int>();
        DateTime watchStart;
        DateTime watchFirst;
        int watchEmpty;
        bool watchSeen;
        bool restoreMax;
        readonly WinTimer launchTimer = new WinTimer();
        readonly WinTimer frontTimer = new WinTimer();
        int frontTries;
        Game pendingLaunch;
        bool launching;
        int zone;          // 0 = tiles / footer, 1 = header buttons
        int hIdx;          // 0 search, 1 sort, 2 rescan, 3 add game
        Point hdrMouse;
        DateTime watchRearm = DateTime.MinValue;
        DateTime lastLaunchUtc = DateTime.MinValue;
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
            cfg = Settings.Load();
            if (!File.Exists(Paths.Config)) cfg.Save();
            Theme.ApplyAccent(cfg.Accent);
            lib = new LibraryData();
            lib.Load();
            ImportKeyTxt();

            Text = "Game Launcher " + AppInfo.Version + " (" + AppInfo.Channel + ")";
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
            btnSort.Glyph = "\uE8CB";
            btnRefresh.Glyph = "\uE72C";
            btnAdd.Glyph = "\uE710";
            btnSettings.Glyph = "\uE713";
            Controls.Add(grid);
            Controls.Add(search);
            Controls.Add(btnSort);
            Controls.Add(btnRefresh);
            Controls.Add(btnAdd);
            UpdateSortTip();
            tips.SetToolTip(btnRefresh, "Rescan shortcuts and retry missing art (F5)");
            tips.SetToolTip(btnAdd, "Add a game from an .exe (Ctrl+O)");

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
            pad.Gate = delegate { Form af = Form.ActiveForm; return (af == this && WindowState != FormWindowState.Minimized) || af is IPadDialog; };
            pad.Pressed += OnPad;
            pad.ConnectionChanged += OnPadConnection;
            pad.Start();
            clockTimer.Interval = 15000;
            clockTimer.Tick += delegate
            {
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
            btnRefresh.Click += delegate { DoRefresh(); };
            btnAdd.Click += delegate { AddGameFromExe(); };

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
                    grid.ReflowView();
                    grid.WaitForArt(600);     // let the visible covers finish decoding
                    Refresh();
                }
                catch (Exception exStart) { Log.Write("Start-up layout failed: " + exStart.Message); }
                finally { Opacity = 1; Program.FadeOutCover(); }   // always, even after an error: the window must never stay invisible
                Log.Debug("Window revealed (" + Width + "x" + Height + ")");
                if (Program.IntroEndTick != 0) Log.Write("Launcher visible " + unchecked(Environment.TickCount - Program.IntroEndTick) + " ms after the intro step ended (no intro = start-up)");
                Log.Write("Ready: display=" + cfg.DisplayMode + ", gamepad=" + (cfg.Gamepad ? "on" : "off") + ", dpi=" + Native.Dpi(this).ToString(CultureInfo.InvariantCulture) + (Native.Dpi(this) != DeviceDpi ? " (WinForms reported " + DeviceDpi.ToString(CultureInfo.InvariantCulture) + ")" : "")
                    + ", text=" + cfg.TextSize + ", layout=" + cfg.Layout + ", accent=" + cfg.Accent + ", after=" + cfg.AfterLaunch + ", sort=" + cfg.Sort + ", bg=" + (string.IsNullOrEmpty(cfg.Background) ? "none" : cfg.Background)
                    + ", key=" + (string.IsNullOrEmpty(cfg.ApiKey) ? "missing" : "set") + ", debug=" + (cfg.Debug ? "on" : "off"));
                grid.Focus();
                EnsureFront();
                if (!TestWritable())
                    MessageBox.Show(this, "This folder is read-only, so the launcher can't save settings or artwork here.\r\nMove the GameLauncher folder somewhere writable (for example D:\\Games\\GameLauncher).", "Game Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                watcher.NotifyFilter = NotifyFilters.FileName;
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

        static Game NewGame(string file, LibraryData lib)
        {
            Game g = new Game();
            g.FullPath = file;
            g.FileName = Path.GetFileName(file);
            g.Name = NameUtil.Display(Path.GetFileNameWithoutExtension(file));
            g.CachePath = Path.Combine(Paths.Covers, NameUtil.SafeFile(g.FileName) + ".jpg");
            g.LastPlayed = lib.GetLong(g.FileName, "last", 0);
            g.Favorite = lib.GetLong(g.FileName, "fav", 0) == 1;
            g.State = File.Exists(g.CachePath) ? ArtState.Ready : ArtState.Pending;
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
                    if (ext == ".lnk" || ext == ".url") files.Add(f);
                }
            }
            catch (Exception ex) { Log.Write("Scan failed: " + ex.Message); }

            Dictionary<string, Game> old = new Dictionary<string, Game>(StringComparer.OrdinalIgnoreCase);
            foreach (Game g in all) old[g.FullPath] = g;

            List<Game> next = new List<Game>();
            List<Game> fresh = new List<Game>();
            foreach (string f in files)
            {
                Game g;
                if (old.TryGetValue(f, out g)) old.Remove(f);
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
            ApplyFilterSort();
            foreach (Game g in fresh) SetNameHint(g);
            foreach (Game g in fresh)
                if (g.State == ArtState.Pending) art.Enqueue(g, false, false);
            UpdateBanner();
            Invalidate();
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

        void ApplyFilterSort()
        {
            IEnumerable<Game> q = all;
            if (filter.Length > 0)
                q = q.Where(x => x.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);
            if (cfg.Sort == "Favorites")
                q = q.Where(x => x.Favorite).OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
            else if (cfg.Sort == "Recent")
                q = q.OrderByDescending(x => x.LastPlayed).ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
            else
                q = q.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
            List<Game> list = q.ToList();

            HashSet<Game> vis = new HashSet<Game>(list);
            foreach (Game g in all)
                if (!vis.Contains(g)) g.DropBmp();

            grid.EmptyIsFilter = filter.Length > 0 && all.Count > 0;
            grid.EmptyIsFavorites = cfg.Sort == "Favorites" && filter.Length == 0 && all.Count > 0;
            grid.SetItems(list);
            Invalidate(new Rectangle(0, 0, ClientSize.Width, (int)(76 * (Native.Dpi(this) / 96f))));
        }

        void OnArtChanged(Game g)
        {
            grid.EnsureImages();
            grid.Invalidate();
            UpdateBanner();
            RequestSave();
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
            int pending = all.Count(x => x.State == ArtState.Pending || x.State == ArtState.Fetching);
            grid.StatusText = (!click && pending > 0) ? ("Fetching artwork for " + pending.ToString(CultureInfo.InvariantCulture) + (pending == 1 ? " game" : " games") + "\u2026") : null;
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
                if (g.State == ArtState.Error || g.State == ArtState.NoKey || g.State == ArtState.NotFound || g.State == ArtState.Pending)
                    art.Enqueue(g, false, false);
            }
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
                if (grid.Items.Count > 0) LaunchGame(grid.Items[0]);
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
                if (!lnk.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)) return null;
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
            grid.LaunchText = "Launching";
            grid.LaunchSub = g.Name;
            grid.Invalidate();
            launchTimer.Start();
            Log.Debug("Launch requested: " + g.FileName);
        }

        void CancelLaunch()
        {
            if (!launching) return;
            launchTimer.Stop();
            launching = false;
            pendingLaunch = null;
            grid.LaunchText = null;
            grid.Invalidate();
            Sfx.Back();
            grid.ShowToast("Launch cancelled");
            Log.Write("Launch cancelled");
        }

        void FinishLaunch()
        {
            Game g = pendingLaunch;
            launching = false;
            pendingLaunch = null;
            grid.LaunchText = null;
            grid.Invalidate();
            if (g == null) return;
            lastLaunchUtc = DateTime.UtcNow;
            try
            {
                if (cfg.AfterLaunch == "Minimize") SnapshotProcs();
                ProcessStartInfo psi = new ProcessStartInfo(g.FullPath);
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                lastLaunchUtc = DateTime.MinValue;
                string target = ShortcutTarget(g.FullPath);
                bool missing = !string.IsNullOrEmpty(target) && !File.Exists(target) && !Directory.Exists(target);
                Log.Write("Launch failed: " + g.FullPath + " - " + ex.Message + (missing ? " (shortcut target not found: " + target + ")" : ""));
                grid.ShowToast(missing ? "Can't launch " + g.Name + ": the shortcut's target is missing" : "Couldn't launch " + g.Name);
                return;
            }
            g.LastPlayed = DateTime.UtcNow.Ticks;
            lib.Set(g.FileName, "last", g.LastPlayed);
            RequestSave();
            Log.Write("Launched: " + g.FileName);
            if (cfg.AfterLaunch == "Minimize")
            {
                BeginWatch(g.Name);
                restoreMax = WindowState == FormWindowState.Maximized;
                WindowState = FormWindowState.Minimized;
            }
            else if (cfg.AfterLaunch == "Close") Close();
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
                if (MessageBox.Show(this, "\"" + name + "\" is already in your library. Replace its shortcut?", "Game Launcher",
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
                MessageBox.Show(this, "Couldn't create the shortcut:\r\n" + ex.Message, "Game Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        void OpenSettings()
        {
            string before = cfg.ApiKey;
            using (SettingsForm f = new SettingsForm(cfg))
            {
                DialogResult dr = f.ShowDialog(this);
                Sfx.Enabled = cfg.Sounds;
                if (f.ExitRequested) { Log.Write("Exit requested from Settings"); Close(); return; }
                if (dr == DialogResult.OK)
                {
                    cfg.Save();
                    FramePerf.Enabled = cfg.Perf;   // Debug switches in Settings take effect at once
                    if (Log.Verbose != cfg.Debug) { Log.Verbose = cfg.Debug; Log.Write("Verbose log " + (cfg.Debug ? "on" : "off")); }
                    SetFullscreen(cfg.DisplayMode == "Fullscreen");
                    pad.Enabled = cfg.Gamepad;
                    ApplyAppearance(f.BgChanged);
                    if (cfg.ApiKey != before) Sgdb.KeyRejected = false;
                    foreach (Game g in all)
                    {
                        if (g.State == ArtState.NoKey || g.State == ArtState.Pending || (cfg.ApiKey != before && g.State == ArtState.Error))
                            art.Enqueue(g, false, false);
                    }
                    UpdateBanner();
                }
            }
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
        void ShowMenuAt(Game g, Point at)
        {
            List<MenuEntry> list = new List<MenuEntry>();
            AddEntry(list, "\uE768", "Launch", delegate { LaunchGame(g); });
            AddEntry(list, g.Favorite ? "\uE735" : "\uE734", g.Favorite ? "Remove from favorites" : "Add to favorites", delegate { ToggleFavorite(g); });
            list.Add(null);
            AddEntry(list, "\uE91B", "Choose artwork\u2026", delegate { ChooseArt(g); });
            AddEntry(list, "\uE72A", "Next artwork", delegate { RefetchArt(g, false, true); });
            AddEntry(list, "\uE896", "Re-download artwork", delegate { RefetchArt(g, true, false); });
            AddEntry(list, "\uE721", "Search with a different name\u2026", delegate
            {
                string cur = lib.GetString(g.FileName, "search");
                if (string.IsNullOrEmpty(cur)) cur = NameUtil.SearchTerm(g.Name);
                string s = PromptForm.Ask(this, "Search SteamGridDB", "Search for this name instead:", cur);
                if (s == null) return;
                lib.Set(g.FileName, "search", s.Length == 0 ? null : (object)s);
                lib.Set(g.FileName, "gid", null);
                lib.Set(g.FileName, "art", null);
                g.Candidates = null;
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
                RefetchArt(g, true, false);
            });
            list.Add(null);
            AddEntry(list, "\uE838", "Open file location", delegate
            {
                try { Process.Start("explorer.exe", "/select,\"" + g.FullPath + "\""); }
                catch { }
            });
            AddEntry(list, "\uE7A7", "Reset artwork choices", delegate
            {
                lib.Set(g.FileName, "search", null);
                lib.Set(g.FileName, "gid", null);
                lib.Set(g.FileName, "art", null);
                g.Candidates = null;
                try { if (File.Exists(g.CachePath)) File.Delete(g.CachePath); } catch { }
                g.DropBmp();
                g.ArtVersion = g.ArtVersion + 1;
                RefetchArt(g, true, false);
            });
            list.Add(null);
            AddEntry(list, "\uE74D", "Delete from list\u2026", delegate { DeleteGame(g); });
            MethodInvoker chosen = null;
            using (GameMenuForm f = new GameMenuForm(g.Name, g.Favorite, list, Native.Dpi(this) / 96f, Screen.FromControl(this).Bounds))
            {
                f.ShowDialog(this);
                chosen = f.Chosen;
            }
            if (chosen != null) chosen();
        }

        // Deletes the shortcut from the Shortcuts folder (after a Yes / No question) and forgets the game's saved choices and artwork.
        void DeleteGame(Game g)
        {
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
                MessageBox.Show(this, "Couldn't delete the shortcut:\r\n" + ex.Message, "Game Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            lib.Remove(g.FileName);
            RequestSave();
            try { if (File.Exists(g.CachePath)) File.Delete(g.CachePath); } catch { }
            Log.Write("Deleted: " + g.FileName);
            Rescan();
            grid.ShowToast("Deleted " + g.Name);
        }

        string loggedLayout;   // last layout written to the log

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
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

        void ChooseArt(Game g)
        {
            if (string.IsNullOrEmpty(cfg.ApiKey))
            {
                UpdateBanner();
                OpenSettings();
                return;
            }
            Sgdb.KeyRejected = false;
            int cur = (int)lib.GetLong(g.FileName, "art", 0);
            using (ArtPickerForm f = new ArtPickerForm(g, art, cur))
            {
                DialogResult dr = f.ShowDialog(this);
                if (dr == DialogResult.OK && f.Result >= 0)
                {
                    lib.Set(g.FileName, "art", f.Result == 0 ? null : (object)(long)f.Result);
                    g.State = ArtState.Pending;
                    art.EnqueuePick(g);
                    UpdateBanner();
                    grid.Invalidate();
                }
            }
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

        void LayoutControls()
        {
            float sc = Native.Dpi(this) / 96f;
            int hh = (int)(76 * sc);
            int b = (int)(40 * sc);
            int mr = (int)(36 * sc);
            int gp = (int)(10 * sc);
            int y = (hh - b) / 2;
            int x = ClientSize.Width - mr - (int)(130 * sc) - b;
            btnAdd.SetBounds(x, y, b, b);
            x -= b + gp;
            btnRefresh.SetBounds(x, y, b, b);
            x -= b + gp;
            btnSort.SetBounds(x, y, b, b);
            int sw = (int)Math.Min(340 * sc, Math.Max(180 * sc, ClientSize.Width * 0.28f));
            x -= sw + gp * 2;
            search.SetBounds(x, y, sw, b);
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
            Backdrop.Paint(g, this);
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float sc = Native.Dpi(this) / 96f;
            int favCount = all.Count(x => x.Favorite);
            string count = cfg.Sort == "Favorites"
                ? favCount.ToString(CultureInfo.InvariantCulture) + (favCount == 1 ? " favorite" : " favorites")
                : all.Count.ToString(CultureInfo.InvariantCulture) + (all.Count == 1 ? " game" : " games");
            using (SolidBrush mb = new SolidBrush(Theme.Muted))
            using (StringFormat lf = new StringFormat())
            {
                lf.LineAlignment = StringAlignment.Center;
                lf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(count, countFont, mb, new RectangleF(36 * sc, 0, 240 * sc, 76 * sc), lf);
            }
            using (StringFormat rf = new StringFormat())
            {
                rf.Alignment = StringAlignment.Far;
                rf.LineAlignment = StringAlignment.Center;
                rf.FormatFlags = StringFormatFlags.NoWrap;
                RectangleF cr = new RectangleF(ClientSize.Width - 36 * sc - 120 * sc, 0, 120 * sc, 76 * sc);
                using (SolidBrush cb = new SolidBrush(Theme.Muted))
                    g.DrawString(DateTime.Now.ToString("t", CultureInfo.CurrentCulture), clockFont, cb, cr, rf);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.StyleWindow(this);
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

        Rectangle HeaderRect() { return new Rectangle(0, 0, ClientSize.Width, (int)(76 * (Native.Dpi(this) / 96f))); }

        void SnapshotProcs()
        {
            watchBase.Clear();
            try
            {
                foreach (Process p in Process.GetProcesses()) { watchBase.Add(p.Id); p.Dispose(); }
            }
            catch (Exception ex) { Log.Write("Snapshot failed: " + ex.Message); }
        }

        void BeginWatch(string name)
        {
            watchTracked.Clear();
            watchSeen = false;
            watchEmpty = 0;
            watchRearm = DateTime.MinValue;
            watchStart = DateTime.UtcNow;
            watchTimer.Stop();
            watchTimer.Interval = 2000;
            watchTimer.Start();
            Log.Write("Watching for the game to exit: " + name);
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
                int me = Process.GetCurrentProcess().Id;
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
                        if (WatchIgnore.Contains(n) || n.IndexOf("overlay", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("helper", StringComparison.OrdinalIgnoreCase) >= 0) { watchBase.Add(id); continue; }
                        if (p.MainWindowHandle != IntPtr.Zero)
                        {
                            watchTracked.Add(id);
                            if (!watchSeen) watchFirst = DateTime.UtcNow;
                            watchSeen = true;
                            Log.Write("Tracking process: " + n + " (" + id.ToString(CultureInfo.InvariantCulture) + ")");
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
                        if (watchEmpty == 0) { watchTimer.Interval = 500; Log.Write("Tracked process(es) ended"); }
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
                else if ((DateTime.UtcNow - watchStart).TotalSeconds > 120)
                {
                    watchTimer.Stop();
                    Log.Write("Gave up watching: no game window appeared within 2 minutes");
                }
            }
            catch (Exception ex) { Log.Write("Watch failed: " + ex.Message); }
        }

        void RestoreLauncher()
        {
            bool shortRun = (DateTime.UtcNow - watchFirst).TotalSeconds < 20;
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
            if (WindowState == FormWindowState.Minimized)
                WindowState = (restoreMax && !fullscreen) ? FormWindowState.Maximized : FormWindowState.Normal;
            Show();
            TopMost = true;
            TopMost = false;
            Native.ForceForeground(Handle);
            Activate();
            grid.Focus();
            grid.ShowToast("Welcome back");
        }

        void ApplyAppearance(bool reloadBg)
        {
            Log.Verbose = cfg.Debug;
            FramePerf.Enabled = cfg.Perf;
            Sfx.Enabled = cfg.Sounds;
            Theme.TextScale = cfg.TextSize == "Small" ? 1.0f : (cfg.TextSize == "Large" ? 1.45f : 1.2f);
            Backdrop.Dim = cfg.BgDim;
            if (reloadBg)
            {
                string f = string.IsNullOrEmpty(cfg.Background) ? null : Path.Combine(Paths.AppDir, cfg.Background);
                Backdrop.Load(f != null && File.Exists(f) ? f : null);
            }
            else Backdrop.Rebuild();
            Theme.ApplyAccent(cfg.Accent);   // after the picture is loaded, so "Wallpaper" can use its colour
            titleFont.Dispose(); countFont.Dispose(); clockFont.Dispose();
            titleFont = new Font("Segoe UI Semibold", 17f * Theme.TextScale);
            countFont = new Font("Segoe UI", 9.5f * Theme.TextScale);
            clockFont = new Font("Segoe UI", 12f * Theme.TextScale);
            grid.Compact = cfg.Layout == "Compact";
            grid.ApplyTextScale();
            grid.ReflowView();
            string layoutNow = cfg.Layout == "Compact" ? "Compact" : "Immersive";
            if (loggedLayout != null && loggedLayout != layoutNow) Log.Write("Layout changed: " + loggedLayout + " -> " + layoutNow + " (" + grid.LayoutInfo() + ")");
            loggedLayout = layoutNow;
            search.ApplyTextScale();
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
            grid.HintShort = connected ? "A  Select     B  Back     X  Favorite     LT  Exit" : null;
            grid.HintText = connected ? "A  Select     B  Back     X  Favorite     Start  Options     Y  Sort     LT  Exit     LB / RB  Page     Back  Settings" : null;
            grid.Invalidate();
            Invalidate(HeaderRect());
        }

        void HeaderMark()
        {
            bool on = zone == 1;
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
                case Keys.Left: hIdx = Math.Max(0, hIdx - 1); Sfx.Tick(); break;
                case Keys.Right: hIdx = Math.Min(3, hIdx + 1); Sfx.Tick(); break;
                case Keys.Down:
                case Keys.Escape: LeaveHeader(); return true;
                case Keys.Up: return true;
                case Keys.Enter:
                case Keys.Space:
                    if (hIdx == 0) { LeaveHeader(); EditSearch(); }
                    else if (hIdx == 1) ToggleSort();
                    else if (hIdx == 2) DoRefresh();
                    else AddGameFromExe();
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
            if (i == 0) Close();
            else OpenSettings();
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
            IPadDialog padDlg = Form.ActiveForm as IPadDialog;
            if (padDlg != null) { padDlg.PadPress(b); return; }
            if (launching) { if (b == PadBtn.B) CancelLaunch(); return; }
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
                case PadBtn.LB: grid.PadKey(Keys.PageUp); break;
                case PadBtn.RB: grid.PadKey(Keys.PageDown); break;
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
                case PadBtn.Start: ShowFocusedMenu(); break;
                case PadBtn.Y: ToggleSort(); break;
                case PadBtn.LT:
                    if (zone == 1) LeaveHeader();
                    grid.ToggleFooter();
                    break;
                case PadBtn.Back: OpenSettings(); break;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (launching) { if (keyData == Keys.Escape) CancelLaunch(); return true; }
            if (zone == 1 && !search.Box.Focused && HeaderKey(keyData)) return true;
            if (keyData == Keys.Escape && GoBack()) return true;
            if (keyData == Keys.Apps || keyData == (Keys.Shift | Keys.F10)) { ShowFocusedMenu(); return true; }
            if (keyData == Keys.Tab && !search.Box.Focused) { if (zone == 1) LeaveHeader(); grid.ToggleFooter(); return true; }
            if (keyData == (Keys.Control | Keys.Q)) { Close(); return true; }
            if (keyData == (Keys.Control | Keys.F))
            {
                search.Box.Focus();
                search.Box.SelectAll();
                return true;
            }
            if (keyData == Keys.F5) { DoRefresh(); return true; }
            if (keyData == (Keys.Control | Keys.O)) { AddGameFromExe(); return true; }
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
                frontTimer.Stop();
                watchTimer.Stop();
                launchTimer.Stop();
                Log.Write("Exit (uptime " + ((int)(DateTime.Now - Process.GetCurrentProcess().StartTime).TotalMinutes).ToString(CultureInfo.InvariantCulture) + " min)");
                cfg.Maximized = fullscreen ? prevState == FormWindowState.Maximized : WindowState == FormWindowState.Maximized;
                Rectangle wb = fullscreen ? restoreBounds : (WindowState == FormWindowState.Normal ? Bounds : RestoreBounds);
                cfg.WinX = wb.X;
                cfg.WinY = wb.Y;
                cfg.WinW = wb.Width;
                cfg.WinH = wb.Height;
                cfg.TileWidth = grid.TileWidthDp;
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
            Close();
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
                using (IntroForm f = new IntroForm(file, area)) f.ShowDialog();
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
        const int FadeMs = 300;
        const double StartOpacity = 0.99;   // below 1 from the start, so Windows makes the window layered once (no flicker on the first fade step)
        WinTimer timer;
        WinTimer failsafe;
        Stopwatch clock;
        bool fading;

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
                    Opacity = StartOpacity * left * left;   // ease-out: quick at first, gentle at the end
                }
                catch { Finish(); }
            };
            timer.Start();
        }

        void Finish()
        {
            try { if (timer != null) { timer.Stop(); timer.Dispose(); timer = null; } } catch { }
            try { if (failsafe != null) { failsafe.Stop(); failsafe.Dispose(); failsafe = null; } } catch { }
            try { Close(); } catch { }
        }
    }

    static class Program
    {
        public static int IntroEndTick;
        public static FadeCover Cover;   // black cover behind the intro video; faded out when the launcher is revealed

        public static void FadeOutCover()
        {
            FadeCover c = Cover;
            Cover = null;
            if (c == null || c.IsDisposed) return;
            try { c.FadeOut(); }
            catch { try { c.Close(); } catch { } }
        }   // when the intro (if any) closed; used to log how fast the launcher appears afterwards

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
            Log.Write("---- start ---- Game Launcher " + AppInfo.Full + " | " + Environment.OSVersion + (Environment.Is64BitProcess ? " x64" : " x86") + " .NET " + Environment.Version);
            Application.AddMessageFilter(new InputModeFilter());
            // Build the launcher window first (it stays hidden), then play the intro, so the launcher can appear the moment the video ends.
            int built = Environment.TickCount;
            MainForm main;
            try { main = new MainForm(); }
            catch (Exception ex)
            {
                Log.Write("Could not start: " + ex);
                MessageBox.Show("The launcher could not start.\n\n" + ex.Message + "\n\nDetails are in log.txt next to the program.", "Game Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            IntroForm.PlayIfConfigured();
            IntroEndTick = Environment.TickCount;
            FadeCover cv = Cover;
            if (cv != null) cv.ArmFailsafe(15000);   // the black cover can never stay up forever, whatever goes wrong
            Application.Run(main);
            GC.KeepAlive(single);
        }
    }
}
