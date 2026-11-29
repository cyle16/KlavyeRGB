// Klavye RGB Stüdyo - Clevo tabanlı laptoplar (Monster Abra / Tulpar vb.) için klavye ışık efektleri.
// Resmi bir Monster veya Clevo uygulaması değildir.
// Donanıma, laptopla birlikte gelen Clevo sürücüsünün InsydeDCHU.dll kütüphanesi üzerinden erişir.
// Bu DLL programla birlikte dağıtılmaz; kullanıcının sisteminde bulunur.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Reflection;

[assembly: AssemblyTitle("Klavye RGB Stüdyo")]
[assembly: AssemblyProduct("Klavye RGB Stüdyo")]
[assembly: AssemblyCompany("FeLic")]
[assembly: AssemblyCopyright("Copyright (c) 2026 FeLic")]
[assembly: AssemblyDescription("Clevo tabanlı laptoplar için klavye RGB efektleri")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace KlavyeRGB
{
    static class AppInfo
    {
        public const string Name = "Klavye RGB Stüdyo";
        public const string Version = "1.1.0";
        public static string DataDir
        {
            get
            {
                string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KlavyeRGB");
                Directory.CreateDirectory(d); return d;
            }
        }
    }

    // ------------------------------------------------------------------ Dil (Türkçe / İngilizce)
    static class L
    {
        public static bool En;
        public static string Code { get { return En ? "en" : "tr"; } }
        public static string T(string tr, string en) { return En ? en : tr; }
        public static string SystemDefault
        {
            get { return System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "tr" ? "tr" : "en"; }
        }
    }

    // ------------------------------------------------------------------ Donanım erişimi (Clevo DCHU)
    static class Kb
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr LoadLibrary(string path);
        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
        static extern IntPtr GetProcAddress(IntPtr module, string name);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        delegate int SetDchuFn(int command, byte[] buffer, int length);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        delegate int GetIntFn(int command, ref int data);

        static SetDchuFn setFn;
        static GetIntFn getIntFn;
        static readonly object lk = new object();
        static readonly int[] last = { -1, -1, -1 };
        public static string Error = "";
        public static string DllPath = "";
        public static bool Ready { get { return setFn != null; } }

        // 1 = tek bölge (tüm klavye), 3 = sol/orta/sağ bölgeli klavye
        public static volatile int Zones = 1;

        const int CMD_KB = 103;
        static readonly byte[] ZoneSel = { 0xF0, 0xF1, 0xF2 };

        public static bool Init(string exeDir)
        {
            string dll = FindDll(exeDir);
            if (dll == null)
            {
                Error = L.T(
                    "Bu bilgisayarda Clevo klavye kütüphanesi (InsydeDCHU.dll) bulunamadı.\n\n" +
                    "Program, Clevo tabanlı laptoplarda (Monster Abra, bazı Tulpar modelleri vb.) çalışır ve laptopun kendi sürücüsünü kullanır.\n\n" +
                    "• Laptop üreticinizin sitesinden 'Control Center' ve klavye sürücülerini kurun.\n" +
                    "• Kuruluysa ve yine çalışmıyorsa, tanılama raporunu oluşturup geliştiriciye gönderin.",
                    "The Clevo keyboard library (InsydeDCHU.dll) was not found on this computer.\n\n" +
                    "This app works on Clevo-based laptops (Monster Abra, some Tulpar models, etc.) and uses the laptop's own driver.\n\n" +
                    "• Install 'Control Center' and the keyboard drivers from your laptop manufacturer's website.\n" +
                    "• If they are installed and it still doesn't work, create a diagnostic report and send it to the developer.");
                return false;
            }
            IntPtr h = LoadLibrary(dll);
            if (h == IntPtr.Zero)
            {
                Error = L.T("InsydeDCHU.dll yüklenemedi (hata ", "Could not load InsydeDCHU.dll (error ") + Marshal.GetLastWin32Error() + "):\n" + dll;
                return false;
            }
            IntPtr p = GetProcAddress(h, "SetDCHU_Data");
            if (p == IntPtr.Zero) { Error = L.T("SetDCHU_Data fonksiyonu bulunamadı:\n", "SetDCHU_Data function not found:\n") + dll; return false; }
            setFn = (SetDchuFn)Marshal.GetDelegateForFunctionPointer(p, typeof(SetDchuFn));
            IntPtr g = GetProcAddress(h, "GetDCHU_Data_Integer");
            if (g != IntPtr.Zero) getIntFn = (GetIntFn)Marshal.GetDelegateForFunctionPointer(g, typeof(GetIntFn));
            DllPath = dll;
            return true;
        }

        static IEnumerable<string> Candidates(string exeDir)
        {
            // 1) Elle konmuş kopya
            yield return Path.Combine(exeDir, "InsydeDCHU.dll");
            yield return Path.Combine(exeDir, "lib\\InsydeDCHU.dll");
            // 2) Clevo ACPI sürücüsü (Clevo laptoplarda sürücüyle birlikte gelir)
            string store = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32\\DriverStore\\FileRepository");
            string[] dirs = new string[0];
            try { dirs = Directory.GetDirectories(store, "acpibridge*"); } catch { }
            Array.Sort(dirs); Array.Reverse(dirs);
            foreach (string d in dirs) yield return Path.Combine(d, "InsydeDCHU.dll");
            // 3) Klasik Control Center kurulumu
            foreach (Environment.SpecialFolder sf in new[] { Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.ProgramFiles })
                yield return Path.Combine(Environment.GetFolderPath(sf), "ControlCenter\\DCHU\\InsydeDCHU.dll");
            // 4) Daha önce Store paketinden alınmış kopya
            yield return Path.Combine(AppInfo.DataDir, "InsydeDCHU.dll");
        }

        static string FindDll(string exeDir)
        {
            foreach (string f in Candidates(exeDir)) if (File.Exists(f)) return f;

            // 5) Microsoft Store'daki Clevo paketleri (WindowsApps'tan doğrudan yüklenemediği için kopyalanır)
            try
            {
                var psi = new ProcessStartInfo("powershell.exe",
                    "-NoProfile -NonInteractive -Command \"Get-AppxPackage | Where-Object { $_.Name -match 'CLEVO|ControlCenter|Monster' } | ForEach-Object { $_.InstallLocation }\"");
                psi.UseShellExecute = false; psi.RedirectStandardOutput = true; psi.CreateNoWindow = true;
                using (var pr = Process.Start(psi))
                {
                    string output = pr.StandardOutput.ReadToEnd();
                    pr.WaitForExit(20000);
                    foreach (string line in output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string dir = line.Trim();
                        if (!Directory.Exists(dir)) continue;
                        string[] found = Directory.GetFiles(dir, "InsydeDCHU.dll", SearchOption.AllDirectories);
                        if (found.Length == 0) continue;
                        string dest = Path.Combine(AppInfo.DataDir, "InsydeDCHU.dll");
                        File.Copy(found[0], dest, true);
                        return dest;
                    }
                }
            }
            catch { }
            return null;
        }

        public static int GetInt(int cmd)
        {
            if (getIntFn == null) return -1;
            int v = 0; lock (lk) { getIntFn(cmd, ref v); } return v;
        }

        public static void Invalidate() { lock (lk) { last[0] = last[1] = last[2] = -1; } }

        static void SendZone(int z, Color c)
        {
            int v = c.ToArgb() & 0xFFFFFF;
            if (last[z] == v) return;
            last[z] = v;
            setFn(CMD_KB, new byte[] { c.G, c.R, c.B, ZoneSel[z] }, 4); // bayt sırası: G, R, B, bölge
        }

        // colors: bölge başına renk (sol, orta, sağ). Tek bölgede sadece ilki kullanılır.
        public static void SetColors(Color[] colors)
        {
            lock (lk)
            {
                int n = Zones == 3 ? 3 : 1;
                for (int z = 0; z < n; z++) SendZone(z, colors[Math.Min(z, colors.Length - 1)]);
            }
        }

        public static void SetBrightness(int v)
        {
            lock (lk) { setFn(CMD_KB, new byte[] { (byte)Math.Max(0, Math.Min(255, v)), 0, 0, 0xF4 }, 4); }
        }
    }

    // ------------------------------------------------------------------ Sistem bilgisi & tanılama
    static class SysInfo
    {
        static string Bios(string name)
        {
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\BIOS"))
                {
                    object v = k == null ? null : k.GetValue(name);
                    return v == null ? "" : v.ToString().Trim();
                }
            }
            catch { return ""; }
        }
        public static string Manufacturer { get { return Bios("SystemManufacturer"); } }
        public static string Model { get { return Bios("SystemProductName"); } }
        public static string DisplayName
        {
            get
            {
                string m = Manufacturer, p = Model;
                if (m.Length == 0 && p.Length == 0) return L.T("Bilinmeyen laptop", "Unknown laptop");
                if (p.StartsWith(m, StringComparison.OrdinalIgnoreCase)) return p;
                return (m + " " + p).Trim();
            }
        }

        public static string BuildReport()
        {
            var sb = new StringBuilder();
            // Rapor geliştiriciye gider; her dilde aynı (İngilizce) biçimde yazılır.
            sb.AppendLine(AppInfo.Name + " " + AppInfo.Version + " - diagnostic report");
            sb.AppendLine("Date         : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            sb.AppendLine("UI language  : " + L.Code);
            sb.AppendLine();
            sb.AppendLine("Manufacturer : " + Manufacturer);
            sb.AppendLine("Model        : " + Model);
            sb.AppendLine("Baseboard    : " + Bios("BaseBoardManufacturer") + " " + Bios("BaseBoardProduct"));
            sb.AppendLine("BIOS         : " + Bios("BIOSVendor") + " " + Bios("BIOSVersion") + " (" + Bios("BIOSReleaseDate") + ")");
            sb.AppendLine("Windows      : " + Environment.OSVersion.VersionString + (Environment.Is64BitOperatingSystem ? " x64" : " x86"));
            sb.AppendLine();
            sb.AppendLine("InsydeDCHU   : " + (Kb.Ready ? Kb.DllPath : "NOT FOUND"));
            sb.AppendLine("Zones        : " + Kb.Zones);
            if (Kb.Ready)
            {
                foreach (int c in new[] { 70, 82, 96, 122 })
                {
                    try { sb.AppendLine("DCHU " + c.ToString().PadLeft(3) + "     : 0x" + Kb.GetInt(c).ToString("X8")); }
                    catch (Exception ex) { sb.AppendLine("DCHU " + c + " error: " + ex.Message); }
                }
            }
            sb.AppendLine();
            sb.AppendLine("Related devices (keyboard / HID / ACPI):");
            try
            {
                using (var s = new ManagementObjectSearcher("SELECT Name, PNPDeviceID FROM Win32_PnPEntity"))
                    foreach (ManagementObject o in s.Get())
                    {
                        string id = (o["PNPDeviceID"] ?? "").ToString();
                        string name = (o["Name"] ?? "").ToString();
                        string u = id.ToUpperInvariant();
                        bool interesting = (u.StartsWith("HID\\") || u.StartsWith("USB\\VID_048D") || u.StartsWith("ACPI\\"))
                            && (u.Contains("VID_048D") || u.Contains("CLV") || u.Contains("PNP0C14") || u.Contains("MSFT0001")
                                || name.IndexOf("klavye", StringComparison.OrdinalIgnoreCase) >= 0
                                || name.IndexOf("keyboard", StringComparison.OrdinalIgnoreCase) >= 0
                                || u.Contains("FF00") || u.Contains("VEN_CLV"));
                        if (interesting) sb.AppendLine("  " + name + "  |  " + id);
                    }
            }
            catch (Exception ex) { sb.AppendLine("  (could not list devices: " + ex.Message + ")"); }
            sb.AppendLine();
            sb.AppendLine("ITE per-key RGB controller: " + (HasIteController() ? "PRESENT (not supported yet)" : "none"));
            return sb.ToString();
        }

        public static bool HasIteController()
        {
            try
            {
                using (var s = new ManagementObjectSearcher("SELECT PNPDeviceID FROM Win32_PnPEntity WHERE PNPDeviceID LIKE 'USB\\\\VID_048D%'"))
                    foreach (ManagementObject o in s.Get()) return true;
            }
            catch { }
            return false;
        }

        public static void SaveReport(IWin32Window owner)
        {
            try
            {
                string text = BuildReport();
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "KlavyeRGB-tanilama.txt");
                File.WriteAllText(path, text, Encoding.UTF8);
                try { Clipboard.SetText(text); } catch { }
                MessageBox.Show(owner, L.T("Tanılama raporu masaüstüne kaydedildi ve panoya kopyalandı:\n\n", "The diagnostic report was saved to your desktop and copied to the clipboard:\n\n") + path +
                    L.T("\n\nBu raporu geliştiriciye gönderebilirsin. Raporda kişisel bilgi yoktur; sadece laptop modeli ve donanım kimlikleri bulunur.",
                        "\n\nYou can send this report to the developer. It contains no personal information, only the laptop model and hardware IDs."),
                    AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Process.Start("notepad.exe", "\"" + path + "\"");
            }
            catch (Exception ex) { MessageBox.Show(owner, L.T("Rapor oluşturulamadı: ", "Could not create the report: ") + ex.Message, AppInfo.Name); }
        }
    }

    // ------------------------------------------------------------------ Efekt tanımları
    enum Fx
    {
        Sabit, Gokkusagi, SiraliGokkusagi, Nefes, RenkGecisi, YanipSonme, KalpAtisi, Rastgele, Dans, Flas, Tempo,
        Yazarken, TusGokkusagi, TusParla, Cpu, Ekran, Ates, Polis
    }

    static class FxInfo
    {
        static readonly string[] NamesTr = {
            "Sabit Renk", "Gökkuşağı", "Sıralı Gökkuşağı", "Nefes", "Renk Geçişi", "Yanıp Sönme", "Kalp Atışı",
            "Rastgele", "Dans", "Flaş", "Tempo",
            "Yazarken Parla", "Tuş Gökkuşağı", "Tuş Gökkuşağı Parla", "CPU Yükü", "Ekran Rengi", "Ateş", "Polis"
        };
        static readonly string[] NamesEn = {
            "Static", "Rainbow", "Stepped Rainbow", "Breathing", "Color Fade", "Blink", "Heartbeat",
            "Random", "Dance", "Flash", "Tempo",
            "Typing Glow", "Key Rainbow", "Key Rainbow Glow", "CPU Load", "Screen Color", "Fire", "Police"
        };
        public static string[] Names { get { return L.En ? NamesEn : NamesTr; } }
        public static string[] Hints { get { return L.En ? HintsEn : HintsTr; } }
        // Gökkuşağı sırası: kırmızı, turuncu, sarı, yeşil, mavi, lacivert, mor
        public static readonly Color[] Rainbow = {
            Color.FromArgb(255, 0, 0), Color.FromArgb(255, 90, 0), Color.FromArgb(255, 210, 0), Color.FromArgb(0, 255, 0),
            Color.FromArgb(0, 130, 255), Color.FromArgb(20, 0, 255), Color.FromArgb(170, 0, 255)
        };
        public static bool UsesKeys(int m)
        {
            Fx f = (Fx)m; return f == Fx.Yazarken || f == Fx.TusGokkusagi || f == Fx.TusParla;
        }
        static readonly string[] HintsEn = {
            "A steady light in your chosen color.",
            "Smooth transition through all colors.",
            "Red → orange → yellow → green → blue → indigo → violet, step by step.",
            "Your chosen color slowly fades in and out.",
            "Cycles through the colors in your palette.",
            "Your chosen color blinks on and off.",
            "A double-beat heart rhythm in your chosen color.",
            "Smooth transitions between random colors.",
            "Fast, random color changes (disco).",
            "Flashes of random colors that glow and fade.",
            "A light that pulses to a beat; the color shifts on every beat.",
            "Lights up on every key press, then fades.",
            "Every key press switches to the next rainbow color.",
            "Every key press flashes the next rainbow color, then fades.",
            "Green when the CPU is idle, turning red as the load rises.",
            "Mirrors the dominant color on your screen onto the keyboard.",
            "Flickering fire / candle light.",
            "Red and blue emergency lights."
        };
        static readonly string[] HintsTr = {
            "Seçtiğin renkte sabit ışık.",
            "Tüm renkler arasında yumuşak geçiş.",
            "Kırmızı → turuncu → sarı → yeşil → mavi → lacivert → mor, adım adım.",
            "Seçtiğin renk yavaşça yanıp söner.",
            "Paletteki renkler arasında sırayla geçer.",
            "Seçtiğin renkte açık/kapalı yanıp söner.",
            "Seçtiğin renkte çift vuruşlu kalp ritmi.",
            "Rastgele renkler arasında yumuşak geçiş.",
            "Hızlı, rastgele renk değişimleri (disko).",
            "Rastgele renkte parlayıp sönen flaşlar.",
            "Ritimle atan ışık; her vuruşta renk kayar.",
            "Her tuşa bastığında parlar, sonra söner.",
            "Her tuş basışında gökkuşağının sıradaki rengine geçer.",
            "Her tuş basışında sıradaki gökkuşağı rengi parlar ve söner.",
            "İşlemci boştayken yeşil, yük arttıkça kırmızı.",
            "Ekrandaki baskın rengi klavyeye yansıtır.",
            "Titreyen ateş / mum ışığı.",
            "Kırmızı-mavi çakar."
        };
        public static int Count { get { return NamesTr.Length; } }
        public static bool UsesBaseColor(int m)
        {
            Fx f = (Fx)m;
            return f == Fx.Sabit || f == Fx.Nefes || f == Fx.YanipSonme || f == Fx.KalpAtisi || f == Fx.Yazarken || f == Fx.Tempo;
        }
    }

    static class ColorUtil
    {
        public static Color Hsv(double h, double s, double v)
        {
            h = ((h % 360) + 360) % 360;
            double c = v * s, x = c * (1 - Math.Abs((h / 60) % 2 - 1)), m = v - c;
            double r = 0, g = 0, b = 0;
            if (h < 60) { r = c; g = x; } else if (h < 120) { r = x; g = c; } else if (h < 180) { g = c; b = x; }
            else if (h < 240) { g = x; b = c; } else if (h < 300) { r = x; b = c; } else { r = c; b = x; }
            return Color.FromArgb(Cl((r + m) * 255), Cl((g + m) * 255), Cl((b + m) * 255));
        }
        public static void ToHsv(Color c, out double h, out double s, out double v)
        {
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), d = max - min;
            v = max; s = max <= 0 ? 0 : d / max; h = 0;
            if (d > 0)
            {
                if (max == r) h = 60 * (((g - b) / d) % 6);
                else if (max == g) h = 60 * ((b - r) / d + 2);
                else h = 60 * ((r - g) / d + 4);
            }
            if (h < 0) h += 360;
        }
        public static int Cl(double v) { return (int)Math.Max(0, Math.Min(255, Math.Round(v))); }
        public static Color Scale(Color c, double k) { return Color.FromArgb(Cl(c.R * k), Cl(c.G * k), Cl(c.B * k)); }
        public static Color Lerp(Color a, Color b, double f)
        {
            return Color.FromArgb(Cl(a.R + (b.R - a.R) * f), Cl(a.G + (b.G - a.G) * f), Cl(a.B + (b.B - a.B) * f));
        }
        public static string Hex(Color c) { return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"); }
        public static Color FromHex(string s, Color def)
        {
            try { s = s.Trim().TrimStart('#'); int v = Convert.ToInt32(s, 16); return Color.FromArgb((v >> 16) & 255, (v >> 8) & 255, v & 255); }
            catch { return def; }
        }
    }

    // ------------------------------------------------------------------ Ekran rengi & CPU
    static class Sensors
    {
        [StructLayout(LayoutKind.Sequential)]
        struct BITMAPINFOHEADER
        {
            public uint biSize; public int biWidth; public int biHeight; public ushort biPlanes; public ushort biBitCount;
            public uint biCompression; public uint biSizeImage; public int biXPelsPerMeter; public int biYPelsPerMeter;
            public uint biClrUsed; public uint biClrImportant;
        }
        [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
        [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleBitmap(IntPtr dc, int w, int h);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] static extern int SetStretchBltMode(IntPtr dc, int mode);
        [DllImport("gdi32.dll")] static extern bool StretchBlt(IntPtr d, int x, int y, int w, int h, IntPtr s, int sx, int sy, int sw, int sh, int rop);
        [DllImport("gdi32.dll")] static extern int GetDIBits(IntPtr dc, IntPtr bmp, uint start, uint lines, byte[] bits, ref BITMAPINFOHEADER bi, uint usage);
        [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

        const int W = 32, H = 18;
        static readonly byte[] pixels = new byte[W * H * 4];

        public static Color ScreenAverage()
        {
            IntPtr scr = GetDC(IntPtr.Zero);
            IntPtr mem = CreateCompatibleDC(scr);
            IntPtr bmp = CreateCompatibleBitmap(scr, W, H);
            IntPtr old = SelectObject(mem, bmp);
            try
            {
                SetStretchBltMode(mem, 4); // HALFTONE
                StretchBlt(mem, 0, 0, W, H, scr, 0, 0, GetSystemMetrics(0), GetSystemMetrics(1), 0x00CC0020);
                SelectObject(mem, old);
                var bi = new BITMAPINFOHEADER();
                bi.biSize = (uint)Marshal.SizeOf(typeof(BITMAPINFOHEADER));
                bi.biWidth = W; bi.biHeight = -H; bi.biPlanes = 1; bi.biBitCount = 32;
                GetDIBits(mem, bmp, 0, H, pixels, ref bi, 0);
            }
            finally { DeleteObject(bmp); DeleteDC(mem); ReleaseDC(IntPtr.Zero, scr); }

            // Canlı renklere daha fazla ağırlık ver ki gri/siyah alanlar rengi "yıkamasın"
            double sr = 0, sg = 0, sb = 0, sw = 0;
            for (int i = 0; i < pixels.Length; i += 4)
            {
                int b = pixels[i], g = pixels[i + 1], r = pixels[i + 2];
                int max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
                double sat = max == 0 ? 0 : (max - min) / (double)max;
                double w = 0.15 + sat * sat * 3 * (max / 255.0);
                sr += r * w; sg += g * w; sb += b * w; sw += w;
            }
            Color avg = Color.FromArgb(ColorUtil.Cl(sr / sw), ColorUtil.Cl(sg / sw), ColorUtil.Cl(sb / sw));
            double h, s, v; ColorUtil.ToHsv(avg, out h, out s, out v);
            return ColorUtil.Hsv(h, Math.Min(1, s * 1.35), Math.Max(0.06, v));
        }

        static long pIdle, pKernel, pUser;
        public static double CpuUsage()
        {
            long idle, kernel, user;
            if (!GetSystemTimes(out idle, out kernel, out user)) return 0;
            long di = idle - pIdle, dt = (kernel - pKernel) + (user - pUser);
            pIdle = idle; pKernel = kernel; pUser = user;
            if (dt <= 0) return 0;
            return Math.Max(0, Math.Min(1, 1.0 - di / (double)dt));
        }
    }

    // ------------------------------------------------------------------ Efekt motoru (ayrı iş parçacığı)
    class Engine
    {
        public static readonly Stopwatch Clock = Stopwatch.StartNew();
        public volatile int Mode;
        public volatile int Speed = 5;
        public volatile bool Dirty = true;
        public volatile string LastError = "";
        int baseColor = Color.FromArgb(0, 120, 255).ToArgb();
        readonly int[] current = { Color.Black.ToArgb(), Color.Black.ToArgb(), Color.Black.ToArgb() };
        long lastKeyMs = -100000;
        readonly object palLock = new object();
        Color[] palette = { Color.FromArgb(255, 0, 80), Color.FromArgb(255, 140, 0), Color.FromArgb(0, 200, 255), Color.FromArgb(140, 0, 255) };
        volatile bool stop;
        Thread thread;
        readonly Random rnd = new Random();

        public Color BaseColor
        {
            get { return Color.FromArgb(Thread.VolatileRead(ref baseColor)); }
            set { Interlocked.Exchange(ref baseColor, value.ToArgb()); }
        }
        public Color CurrentZone(int z) { return Color.FromArgb(Thread.VolatileRead(ref current[z])); }
        public Color Current { get { return CurrentZone(0); } }
        public Color[] Palette
        {
            get { lock (palLock) return (Color[])palette.Clone(); }
            set { lock (palLock) palette = (Color[])value.Clone(); }
        }
        int keyCount;
        public void KeyPressed() { Interlocked.Exchange(ref lastKeyMs, Clock.ElapsedMilliseconds); Interlocked.Increment(ref keyCount); }
        double SpeedFactor() { return Math.Pow(1.3, Speed - 5); }

        public void Start() { thread = new Thread(Loop); thread.IsBackground = true; thread.Name = "RGB"; thread.Start(); }
        public void Stop() { stop = true; if (thread != null) thread.Join(500); }

        // efekt durumu
        double cpu, cpuSmooth, cpuNext;
        double capNext; double er, eg, eb; Color screenTarget = Color.Black;
        double fireV = 0.7, fireT = 0.7, fireHue = 20, fireHueT = 20, fireNext;
        long randIdx = long.MinValue; Color randA = Color.Red, randB = Color.Blue;
        long danceIdx = long.MinValue, flashIdx = long.MinValue; Color danceC = Color.Red, flashC = Color.White;
        Color RandomHue() { return ColorUtil.Hsv(rnd.NextDouble() * 360, 1, 1); }

        void Loop()
        {
            double last = Clock.Elapsed.TotalSeconds, t = 0;
            while (!stop)
            {
                double now = Clock.Elapsed.TotalSeconds;
                double dt = Math.Min(0.25, now - last); last = now;
                t += dt * SpeedFactor();
                int m = Mode;
                try
                {
                    if (Dirty) { Dirty = false; Kb.Invalidate(); }
                    Fx f = (Fx)m;
                    zoneIndex = 0;
                    Color[] zc = new Color[3];
                    zc[0] = Compute(f, t, now, dt);
                    double shift = ZoneShift(f);
                    for (int z = 1; z < 3; z++)
                    {
                        // Bölgeli klavyede "akan" efektler bölgeler arasında kaydırılır (sol → sağ dalga)
                        zoneIndex = z;
                        zc[z] = (Kb.Zones == 3 && shift != 0) ? Compute(f, t - z * shift, now, 0) : zc[0];
                    }
                    zoneIndex = 0;
                    for (int z = 0; z < 3; z++) Interlocked.Exchange(ref current[z], zc[z].ToArgb());
                    Kb.SetColors(zc);
                    LastError = "";
                }
                catch (Exception ex) { LastError = ex.Message; }
                Thread.Sleep(30);
            }
        }

        int zoneIndex;
        // Bölgeler arası zaman kayması (0 = tüm bölgeler aynı renk)
        static double ZoneShift(Fx f)
        {
            switch (f)
            {
                case Fx.Gokkusagi: return 0.9;
                case Fx.SiraliGokkusagi: return 1.2;
                case Fx.RenkGecisi: return 3.0;
                case Fx.Polis: return 0.5;
                case Fx.TusGokkusagi: case Fx.TusParla: return 1; // renk sırasında bir adım kaydırılır
            }
            return 0;
        }

        static double Frac(double x) { return x - Math.Floor(x); }
        static double Smooth(double x) { return x * x * (3 - 2 * x); }
        static double Pulse(double x, double c, double w) { double d = (x - c) / w; return Math.Exp(-d * d); }

        Color Compute(Fx f, double t, double now, double dt)
        {
            Color b = BaseColor;
            switch (f)
            {
                case Fx.Sabit: return b;
                case Fx.Gokkusagi: return ColorUtil.Hsv(t * 36, 1, 1);
                case Fx.Nefes:
                    {
                        double x = (1 - Math.Cos(2 * Math.PI * t / 4)) / 2;
                        return ColorUtil.Scale(b, 0.03 + 0.97 * Math.Pow(x, 1.8));
                    }
                case Fx.RenkGecisi:
                    {
                        Color[] p = Palette; int n = p.Length;
                        double pos = t / 3; int i = (int)(Math.Floor(pos) % n); double fr = Frac(pos);
                        double k = fr < 0.55 ? 0 : Smooth((fr - 0.55) / 0.45);
                        return ColorUtil.Lerp(p[i], p[(i + 1) % n], k);
                    }
                case Fx.YanipSonme: return Frac(t) < 0.5 ? b : Color.Black;
                case Fx.KalpAtisi:
                    {
                        double x = Frac(t / 1.2);
                        double v = Math.Max(Pulse(x, 0.08, 0.05), 0.65 * Pulse(x, 0.30, 0.06));
                        return ColorUtil.Scale(b, 0.04 + 0.96 * v);
                    }
                case Fx.SiraliGokkusagi:
                    {
                        Color[] rb = FxInfo.Rainbow; double pos = t / 1.2;
                        int i = (int)(Math.Floor(pos) % rb.Length); double fr = Frac(pos);
                        double k = fr < 0.8 ? 0 : Smooth((fr - 0.8) / 0.2);
                        return ColorUtil.Lerp(rb[i], rb[(i + 1) % rb.Length], k);
                    }
                case Fx.TusGokkusagi:
                case Fx.TusParla:
                    {
                        Color[] rb = FxInfo.Rainbow;
                        Color c = rb[((Thread.VolatileRead(ref keyCount) & 0x7FFFFFF) + zoneIndex) % rb.Length];
                        if (f == Fx.TusGokkusagi) return c;
                        double d = (Clock.ElapsedMilliseconds - Interlocked.Read(ref lastKeyMs)) / 1000.0;
                        return ColorUtil.Scale(c, 0.08 + 0.92 * Math.Exp(-d * 2.5 * SpeedFactor()));
                    }
                case Fx.Rastgele:
                    {
                        double pos = t / 1.6; long i = (long)Math.Floor(pos);
                        if (i != randIdx) { randA = randIdx == long.MinValue ? RandomHue() : randB; randB = RandomHue(); randIdx = i; }
                        return ColorUtil.Lerp(randA, randB, Smooth(Frac(pos)));
                    }
                case Fx.Dans:
                    {
                        long i = (long)Math.Floor(t * 4);
                        if (i != danceIdx) { danceIdx = i; danceC = RandomHue(); }
                        return danceC;
                    }
                case Fx.Flas:
                    {
                        double pos = t / 0.9; long i = (long)Math.Floor(pos);
                        if (i != flashIdx) { flashIdx = i; flashC = RandomHue(); }
                        return ColorUtil.Scale(flashC, Math.Exp(-Frac(pos) * 5));
                    }
                case Fx.Tempo:
                    {
                        double pos = t / 0.6; double h, s, v; ColorUtil.ToHsv(b, out h, out s, out v);
                        Color c = ColorUtil.Hsv(h + Math.Floor(pos) * 40, Math.Max(0.6, s), 1);
                        return ColorUtil.Scale(c, 0.12 + 0.88 * Math.Exp(-Frac(pos) * 4));
                    }
                case Fx.Yazarken:
                    {
                        double d = (Clock.ElapsedMilliseconds - Interlocked.Read(ref lastKeyMs)) / 1000.0;
                        double v = Math.Exp(-d * 2.5 * SpeedFactor());
                        return ColorUtil.Scale(b, 0.08 + 0.92 * v);
                    }
                case Fx.Cpu:
                    {
                        if (now >= cpuNext) { cpu = Sensors.CpuUsage(); cpuNext = now + 0.5; }
                        cpuSmooth += (cpu - cpuSmooth) * Math.Min(1, dt * 3);
                        return ColorUtil.Hsv(120 * (1 - cpuSmooth), 1, 1);
                    }
                case Fx.Ekran:
                    {
                        if (now >= capNext) { screenTarget = Sensors.ScreenAverage(); capNext = now + 0.066; }
                        double k = Math.Min(1, dt * 6 * Math.Max(0.5, SpeedFactor()));
                        er += (screenTarget.R - er) * k; eg += (screenTarget.G - eg) * k; eb += (screenTarget.B - eb) * k;
                        return Color.FromArgb(ColorUtil.Cl(er), ColorUtil.Cl(eg), ColorUtil.Cl(eb));
                    }
                case Fx.Ates:
                    {
                        if (now >= fireNext)
                        {
                            fireT = 0.35 + rnd.NextDouble() * 0.65; fireHueT = 4 + rnd.NextDouble() * 30;
                            fireNext = now + (0.05 + rnd.NextDouble() * 0.14) / SpeedFactor();
                        }
                        fireV += (fireT - fireV) * Math.Min(1, dt * 12);
                        fireHue += (fireHueT - fireHue) * Math.Min(1, dt * 8);
                        return ColorUtil.Hsv(fireHue, 1, fireV);
                    }
                case Fx.Polis:
                    {
                        double x = Frac(t); bool red = x < 0.5; double g = (x % 0.5) / 0.5;
                        bool lit = g < 0.2 || (g > 0.34 && g < 0.54);
                        if (!lit) return Color.Black;
                        return red ? Color.FromArgb(255, 0, 0) : Color.FromArgb(0, 40, 255);
                    }
            }
            return b;
        }
    }

    // ------------------------------------------------------------------ Klavye kancası (Yazarken Parla)
    class KeyHook : IDisposable
    {
        delegate IntPtr HookProc(int code, IntPtr w, IntPtr l);
        [DllImport("user32.dll", SetLastError = true)] static extern IntPtr SetWindowsHookEx(int id, HookProc fn, IntPtr mod, uint tid);
        [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr h);
        [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h, int c, IntPtr w, IntPtr l);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetModuleHandle(string n);

        readonly HookProc proc; IntPtr handle; readonly Action onKey;
        public KeyHook(Action onKey)
        {
            this.onKey = onKey; proc = Callback;
            handle = SetWindowsHookEx(13 /*WH_KEYBOARD_LL*/, proc, GetModuleHandle(null), 0);
        }
        IntPtr Callback(int code, IntPtr w, IntPtr l)
        {
            // Sadece "bir tuşa basıldı" bilgisini kullanır; hangi tuş olduğu okunmaz veya kaydedilmez.
            if (code >= 0 && (w.ToInt32() == 0x100 || w.ToInt32() == 0x104)) onKey();
            return CallNextHookEx(handle, code, w, l);
        }
        public void Dispose() { if (handle != IntPtr.Zero) { UnhookWindowsHookEx(handle); handle = IntPtr.Zero; } }
    }

    // ------------------------------------------------------------------ Ayarlar
    class Settings
    {
        public int Mode = 0, Brightness = 200, Speed = 5;
        public Color BaseColor = Color.FromArgb(0, 120, 255);
        public Color[] Palette = { Color.FromArgb(255, 0, 80), Color.FromArgb(255, 140, 0), Color.FromArgb(0, 200, 255), Color.FromArgb(140, 0, 255) };
        public bool LightOn = true, TrayOnClose = true;
        public int Zones = 1;
        public string Lang = L.SystemDefault; // "tr" veya "en"; ilk açılışta Windows diline göre
        string path;

        // Ayarlar %APPDATA%\KlavyeRGB\ayarlar.ini içinde tutulur (program Program Files'a kurulsa da çalışsın diye).
        public static Settings Load(string dir, string legacyDir)
        {
            var s = new Settings(); s.path = Path.Combine(dir, "ayarlar.ini");
            try
            {
                string legacy = Path.Combine(legacyDir, "ayarlar.ini");
                if (!File.Exists(s.path) && File.Exists(legacy)) File.Copy(legacy, s.path);
                if (!File.Exists(s.path)) return s;
                foreach (string line in File.ReadAllLines(s.path, Encoding.UTF8))
                {
                    int i = line.IndexOf('='); if (i < 0) continue;
                    string k = line.Substring(0, i).Trim(), v = line.Substring(i + 1).Trim();
                    int n; int.TryParse(v, out n);
                    switch (k)
                    {
                        case "mod": if (n >= 0 && n < FxInfo.Count) s.Mode = n; break;
                        case "parlaklik": s.Brightness = Math.Max(0, Math.Min(255, n)); break;
                        case "hiz": s.Speed = Math.Max(1, Math.Min(10, n)); break;
                        case "renk": s.BaseColor = ColorUtil.FromHex(v, s.BaseColor); break;
                        case "palet":
                            string[] parts = v.Split(',');
                            for (int j = 0; j < parts.Length && j < s.Palette.Length; j++) s.Palette[j] = ColorUtil.FromHex(parts[j], s.Palette[j]);
                            break;
                        case "acik": s.LightOn = v != "0"; break;
                        case "tepsi": s.TrayOnClose = v != "0"; break;
                        case "bolge": s.Zones = n == 3 ? 3 : 1; break;
                        case "dil": if (v == "tr" || v == "en") s.Lang = v; break;
                    }
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                var pal = new List<string>(); foreach (Color c in Palette) pal.Add(ColorUtil.Hex(c));
                File.WriteAllLines(path, new[] {
                    "mod=" + Mode, "parlaklik=" + Brightness, "hiz=" + Speed, "renk=" + ColorUtil.Hex(BaseColor),
                    "palet=" + string.Join(",", pal.ToArray()), "acik=" + (LightOn ? 1 : 0), "tepsi=" + (TrayOnClose ? 1 : 0),
                    "bolge=" + Zones,
                    "dil=" + Lang
                }, Encoding.UTF8);
            }
            catch { }
        }
    }

    // ------------------------------------------------------------------ Arayüz bileşenleri
    static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(24, 24, 30);
        public static readonly Color Panel = Color.FromArgb(34, 34, 42);
        public static readonly Color PanelHover = Color.FromArgb(46, 46, 58);
        public static readonly Color Border = Color.FromArgb(58, 58, 72);
        public static readonly Color Text = Color.FromArgb(232, 232, 240);
        public static readonly Color Muted = Color.FromArgb(140, 140, 158);
        public static readonly Color Accent = Color.FromArgb(124, 92, 255);

        public static GraphicsPath Round(RectangleF r, float rad)
        {
            var p = new GraphicsPath(); float d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure(); return p;
        }
    }

    class ModeButton : Control
    {
        public int ModeIndex; bool selected, hover;
        public bool Selected { get { return selected; } set { selected = value; Invalidate(); } }
        public ModeButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Cursor = Cursors.Hand; BackColor = Theme.Bg;
        }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Theme.Round(r, 8))
            {
                Color fill = selected ? Theme.Accent : (hover ? Theme.PanelHover : Theme.Panel);
                using (var br = new SolidBrush(fill)) g.FillPath(br, path);
                using (var pen = new Pen(selected ? Color.FromArgb(170, 150, 255) : Theme.Border)) g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, selected ? Color.White : Theme.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    class Swatch : Control
    {
        public bool Big;
        public Swatch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }
        public Color Value = Color.Red;
        public void SetValue(Color c) { Value = c; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Bg);
            var r = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var path = Theme.Round(r, Big ? 10 : 6))
            {
                using (var br = new SolidBrush(Value)) g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(90, 255, 255, 255), 1.2f)) g.DrawPath(pen, path);
            }
        }
    }

    class Preview : Control
    {
        public Color[] Values = { Color.Black, Color.Black, Color.Black }; public int Zones = 1; public string Title = "", Sub = "";
        public Font TitleFont, SubFont;
        public Preview()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Theme.Bg);
            var r = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var path = Theme.Round(r, 14))
            {
                using (var br = new SolidBrush(Theme.Panel)) g.FillPath(br, path);
                g.SetClip(path);
                if (Zones == 3)
                {
                    // sol / orta / sağ bölgeler yatay geçişle
                    using (var lg = new LinearGradientBrush(r, Values[0], Values[2], 0f))
                    {
                        var cb = new ColorBlend();
                        cb.Colors = new[] { Values[0], Values[0], Values[1], Values[1], Values[2], Values[2] };
                        cb.Positions = new[] { 0f, .22f, .44f, .56f, .78f, 1f };
                        lg.InterpolationColors = cb;
                        g.FillRectangle(lg, r);
                    }
                    using (var shade = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2),
                        Color.FromArgb(200, Theme.Panel), Color.FromArgb(0, Theme.Panel), 90f))
                        g.FillRectangle(shade, r);
                }
                else
                {
                    // Klavye üzerinde parlıyormuş gibi: alttan yukarı renk ışıması
                    using (var lg = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2),
                        Color.FromArgb(40, Values[0]), Color.FromArgb(235, Values[0]), 90f))
                        g.FillRectangle(lg, r);
                }
                // stilize tuşlar
                float kw = (r.Width - 40) / 12f, kh = 16; float y0 = r.Bottom - 3 * (kh + 5) - 10;
                using (var key = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                    for (int row = 0; row < 3; row++)
                        for (int i = 0; i < 12 - row; i++)
                        {
                            float x = r.X + 20 + row * kw * 0.5f + i * kw;
                            using (var kp = Theme.Round(new RectangleF(x + 2, y0 + row * (kh + 5), kw - 4, kh), 3)) g.FillPath(key, kp);
                        }
                g.ResetClip();
                using (var pen = new Pen(Theme.Border)) g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Title, TitleFont ?? Font, new Point(18, 14), Color.White);
            TextRenderer.DrawText(g, Sub, SubFont ?? Font, new Point(20, 44), Color.FromArgb(225, 255, 255, 255));
        }
    }

    // ------------------------------------------------------------------ Ana pencere
    class MainForm : Form
    {
        readonly Engine engine = new Engine();
        readonly Settings settings;
        readonly List<ModeButton> modeButtons = new List<ModeButton>();
        Preview preview; Swatch mainSwatch; Swatch[] palSwatches = new Swatch[4];
        Label hexLabel, brightLabel, speedLabel, status, hint;
        TrackBar brightBar, speedBar;
        CheckBox chkOn, chkStartup, chkTray, chkZones;
        NotifyIcon tray; ContextMenuStrip trayMenu; ToolStripMenuItem trayOnItem; readonly List<ToolStripMenuItem> trayModeItems = new List<ToolStripMenuItem>();
        System.Windows.Forms.Timer uiTimer, saveTimer;
        KeyHook hook;
        bool allowShow, exiting, balloonShown;
        Font fTitle, fSub, fSection, fSmall, fPrevTitle;

        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string RunName = "KlavyeRGB";

        public MainForm(Settings loaded, bool startHidden)
        {
            allowShow = !startHidden;
            settings = loaded;
            Kb.Zones = settings.Zones;

            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = AppInfo.Name + " " + AppInfo.Version;
            BackColor = Theme.Bg; ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 9.5f);
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            ClientSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Icon = MakeIcon();

            fTitle = new Font("Segoe UI Semibold", 17f);
            fSub = new Font("Segoe UI", 9.5f);
            fSection = new Font("Segoe UI Semibold", 8.5f);
            fSmall = new Font("Segoe UI", 8.5f);
            fPrevTitle = new Font("Segoe UI Semibold", 15f);

            AddLabel("Klavye RGB Stüdyo", 18, 14, fTitle, Theme.Text);
            AddLabel(SysInfo.DisplayName + L.T(" · Clevo klavye ışığı", " · Clevo keyboard lighting"), 21, 52, fSub, Theme.Muted);

            // Dil düğmesi: diğer dili gösterir, tıklayınca program o dilde yeniden açılır
            var langBtn = new ModeButton(); langBtn.Text = L.T("🌐 English", "🌐 Türkçe"); langBtn.Font = fSmall;
            langBtn.Location = new Point(342, 20); langBtn.Size = new Size(108, 30);
            langBtn.Click += delegate { SwitchLanguage(); };
            Controls.Add(langBtn);

            AddLabel(L.T("EFEKTLER", "EFFECTS"), 20, 92, fSection, Theme.Muted);
            BuildModeButtons(0, FxInfo.Count - 1, 20, 114);

            hint = AddLabel("", 20, 394, fSmall, Theme.Muted);
            hint.AutoSize = false; hint.Size = new Size(430, 40);

            AddLabel(L.T("KLAVYE TİPİ", "KEYBOARD TYPE"), 20, 446, fSection, Theme.Muted);
            chkZones = MakeCheck(L.T("3 bölgeli klavye (sol / orta / sağ)", "3-zone keyboard (left / center / right)"), 20, 466, settings.Zones == 3);
            chkZones.CheckedChanged += delegate
            {
                settings.Zones = chkZones.Checked ? 3 : 1; Kb.Zones = settings.Zones; engine.Dirty = true; QueueSave();
            };
            var zoneNote = AddLabel(L.T("Klavyende ışık bölgelere ayrılıyorsa işaretle; gökkuşağı bölgeler arasında akar.",
                "Check this if your keyboard has lighting zones; rainbows flow across them."), 38, 490, fSmall, Theme.Muted);
            zoneNote.AutoSize = false; zoneNote.Size = new Size(412, 20);

            var diagBtn = new ModeButton(); diagBtn.Text = L.T("Tanılama raporu", "Diagnostic report"); diagBtn.Font = fSmall;
            diagBtn.Location = new Point(20, 522); diagBtn.Size = new Size(138, 34); diagBtn.Click += delegate { SysInfo.SaveReport(this); };
            Controls.Add(diagBtn);
            var aboutBtn = new ModeButton(); aboutBtn.Text = L.T("Hakkında", "About"); aboutBtn.Font = fSmall;
            aboutBtn.Location = new Point(164, 522); aboutBtn.Size = new Size(138, 34); aboutBtn.Click += delegate { ShowAbout(); };
            Controls.Add(aboutBtn);

            // sağ sütun
            preview = new Preview(); preview.Location = new Point(470, 20); preview.Size = new Size(410, 150);
            preview.TitleFont = fPrevTitle; preview.SubFont = fSub; Controls.Add(preview);

            AddLabel(L.T("RENK", "COLOR"), 470, 188, fSection, Theme.Muted);
            mainSwatch = new Swatch(); mainSwatch.Big = true; mainSwatch.Location = new Point(470, 210); mainSwatch.Size = new Size(58, 58);
            mainSwatch.Click += delegate { PickColor(); }; Controls.Add(mainSwatch);
            hexLabel = AddLabel("", 470, 272, fSmall, Theme.Muted);
            Color[] presets = {
                Color.FromArgb(255,0,0), Color.FromArgb(255,90,0), Color.FromArgb(255,200,0), Color.FromArgb(140,255,0),
                Color.FromArgb(0,255,40), Color.FromArgb(0,255,190), Color.FromArgb(0,170,255), Color.FromArgb(0,40,255),
                Color.FromArgb(130,0,255), Color.FromArgb(255,0,200), Color.FromArgb(255,0,80), Color.FromArgb(255,255,255)
            };
            for (int i = 0; i < presets.Length; i++)
            {
                var s = new Swatch(); s.SetValue(presets[i]);
                s.Location = new Point(544 + (i % 6) * 34, 210 + (i / 6) * 32); s.Size = new Size(28, 28);
                Color c = presets[i];
                s.Click += delegate { SetBaseColor(c); };
                Controls.Add(s);
            }
            var customBtn = new ModeButton(); customBtn.Text = L.T("Özel renk…", "Custom color…"); customBtn.Font = fSmall;
            customBtn.Location = new Point(756, 210); customBtn.Size = new Size(124, 60); customBtn.Click += delegate { PickColor(); };
            Controls.Add(customBtn);

            AddLabel(L.T("GEÇİŞ PALETİ  ·  Renk Geçişi efekti için, değiştirmek için tıkla",
                "FADE PALETTE  ·  used by Color Fade, click a color to change it"), 470, 300, fSection, Theme.Muted);
            for (int i = 0; i < 4; i++)
            {
                var s = new Swatch(); s.SetValue(settings.Palette[i]);
                s.Location = new Point(470 + i * 56, 322); s.Size = new Size(48, 30);
                int idx = i; s.Click += delegate { PickPalette(idx); };
                palSwatches[i] = s; Controls.Add(s);
            }

            AddLabel(L.T("PARLAKLIK", "BRIGHTNESS"), 470, 370, fSection, Theme.Muted);
            brightLabel = AddLabel("", 830, 370, fSmall, Theme.Text);
            brightBar = MakeBar(0, 255, settings.Brightness, 464, 388);
            brightBar.TickFrequency = 32;
            brightBar.ValueChanged += delegate { OnBrightness(); };

            AddLabel(L.T("HIZ", "SPEED"), 470, 436, fSection, Theme.Muted);
            speedLabel = AddLabel("", 830, 436, fSmall, Theme.Text);
            speedBar = MakeBar(1, 10, settings.Speed, 464, 454);
            speedBar.ValueChanged += delegate { engine.Speed = speedBar.Value; settings.Speed = speedBar.Value; UpdateLabels(); QueueSave(); };

            chkOn = MakeCheck(L.T("Işık açık", "Light on"), 470, 506, settings.LightOn);
            chkOn.CheckedChanged += delegate { settings.LightOn = chkOn.Checked; ApplyBrightness(); SyncTray(); QueueSave(); };
            chkStartup = MakeCheck(L.T("Windows ile başlat", "Start with Windows"), 600, 506, IsStartupEnabled());
            chkStartup.CheckedChanged += delegate { SetStartup(chkStartup.Checked); };
            chkTray = MakeCheck(L.T("Kapatınca tepside çalış", "Keep running in tray when closed"), 470, 534, settings.TrayOnClose);
            chkTray.CheckedChanged += delegate { settings.TrayOnClose = chkTray.Checked; QueueSave(); };

            status = AddLabel("", 20, 572, fSmall, Theme.Muted);
            status.AutoSize = false; status.Size = new Size(860, 20);

            BuildTray();
            ResumeLayout(false);

            // başlangıç durumu
            engine.BaseColor = settings.BaseColor;
            engine.Palette = settings.Palette;
            engine.Speed = settings.Speed;
            mainSwatch.SetValue(settings.BaseColor);
            SelectMode(settings.Mode, false);
            ApplyBrightness();
            engine.Start();

            uiTimer = new System.Windows.Forms.Timer(); uiTimer.Interval = 40; uiTimer.Tick += delegate { RefreshPreview(); }; uiTimer.Start();
            saveTimer = new System.Windows.Forms.Timer(); saveTimer.Interval = 800; saveTimer.Tick += delegate { saveTimer.Stop(); settings.Save(); };
            SystemEvents.PowerModeChanged += OnPowerMode;
            UpdateLabels();
        }

        // --- yardımcı oluşturucular
        Label AddLabel(string text, int x, int y, Font f, Color c)
        {
            var l = new Label(); l.Text = text; l.Location = new Point(x, y); l.AutoSize = true; l.Font = f; l.ForeColor = c; l.BackColor = Theme.Bg;
            Controls.Add(l); return l;
        }
        TrackBar MakeBar(int min, int max, int val, int x, int y)
        {
            var t = new TrackBar(); t.Minimum = min; t.Maximum = max; t.Value = Math.Max(min, Math.Min(max, val));
            t.Location = new Point(x, y); t.Size = new Size(422, 40); t.TickStyle = TickStyle.None; t.BackColor = Theme.Bg;
            Controls.Add(t); return t;
        }
        CheckBox MakeCheck(string text, int x, int y, bool val)
        {
            var c = new CheckBox(); c.Text = text; c.Location = new Point(x, y); c.AutoSize = true; c.Checked = val;
            c.ForeColor = Theme.Text; c.BackColor = Theme.Bg; c.Cursor = Cursors.Hand; Controls.Add(c); return c;
        }
        void BuildModeButtons(int from, int to, int x, int y)
        {
            int col = 0, row = 0;
            for (int m = from; m <= to; m++)
            {
                var b = new ModeButton(); b.ModeIndex = m; b.Text = FxInfo.Names[m];
                b.Location = new Point(x + col * 144, y + row * 46); b.Size = new Size(138, 40);
                int mm = m; b.Click += delegate { SelectMode(mm, true); };
                modeButtons.Add(b); Controls.Add(b);
                if (++col == 3) { col = 0; row++; }
            }
        }

        // --- mod ve renk
        void SelectMode(int m, bool save)
        {
            engine.Mode = m; engine.Dirty = true; settings.Mode = m;
            foreach (var b in modeButtons) b.Selected = b.ModeIndex == m;
            foreach (var it in trayModeItems) it.Checked = (int)it.Tag == m;
            hint.Text = FxInfo.Hints[m] + (FxInfo.UsesBaseColor(m) ? L.T("  (Seçtiğin rengi kullanır.)", "  (Uses your chosen color.)") : "");
            if (FxInfo.UsesKeys(m)) { if (hook == null) hook = new KeyHook(engine.KeyPressed); }
            else if (hook != null) { hook.Dispose(); hook = null; }
            if (save) QueueSave();
        }

        void SetBaseColor(Color c)
        {
            settings.BaseColor = c; engine.BaseColor = c; mainSwatch.SetValue(c);
            // Renk seçildiğinde, renk kullanmayan bir moddaysak sabit renge geç
            if (!FxInfo.UsesBaseColor(engine.Mode)) SelectMode((int)Fx.Sabit, false);
            UpdateLabels(); QueueSave();
        }

        void PickColor()
        {
            using (var dlg = new ColorDialog())
            {
                dlg.FullOpen = true; dlg.Color = settings.BaseColor;
                if (dlg.ShowDialog(this) == DialogResult.OK) SetBaseColor(dlg.Color);
            }
        }

        void PickPalette(int i)
        {
            using (var dlg = new ColorDialog())
            {
                dlg.FullOpen = true; dlg.Color = settings.Palette[i];
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                settings.Palette[i] = dlg.Color; palSwatches[i].SetValue(dlg.Color); engine.Palette = settings.Palette;
                SelectMode((int)Fx.RenkGecisi, false); QueueSave();
            }
        }

        void OnBrightness() { settings.Brightness = brightBar.Value; ApplyBrightness(); UpdateLabels(); QueueSave(); }

        void ApplyBrightness()
        {
            try { Kb.SetBrightness(settings.LightOn ? settings.Brightness : 0); }
            catch (Exception ex) { status.Text = L.T("Hata: ", "Error: ") + ex.Message; }
        }

        void UpdateLabels()
        {
            brightLabel.Text = (int)Math.Round(settings.Brightness * 100 / 255.0) + "%";
            speedLabel.Text = settings.Speed + " / 10";
            hexLabel.Text = ColorUtil.Hex(settings.BaseColor);
        }

        void RefreshPreview()
        {
            int m = engine.Mode; int zones = Kb.Zones;
            double k = 0.35 + 0.65 * settings.Brightness / 255.0;
            bool changed = preview.Zones != zones || preview.Title != FxInfo.Names[m];
            for (int z = 0; z < 3; z++)
            {
                Color c = settings.LightOn ? ColorUtil.Scale(engine.CurrentZone(zones == 3 ? z : 0), k) : Color.Black;
                if (preview.Values[z] != c) { preview.Values[z] = c; changed = true; }
            }
            if (changed)
            {
                preview.Zones = zones; preview.Title = FxInfo.Names[m];
                preview.Sub = !settings.LightOn ? L.T("Işık kapalı", "Light off") : zones == 3
                    ? ColorUtil.Hex(engine.CurrentZone(0)) + "  " + ColorUtil.Hex(engine.CurrentZone(1)) + "  " + ColorUtil.Hex(engine.CurrentZone(2))
                    : ColorUtil.Hex(engine.Current);
                preview.Invalidate();
            }
            string err = engine.LastError;
            string st = string.IsNullOrEmpty(err)
                ? L.T("● Klavyeye bağlı (Clevo DCHU) · v", "● Connected to keyboard (Clevo DCHU) · v") + AppInfo.Version
                : L.T("Hata: ", "Error: ") + err;
            if (status.Text != st) status.Text = st;
        }

        void ShowAbout()
        {
            MessageBox.Show(this,
                AppInfo.Name + " " + AppInfo.Version + "  ·  © 2026 FeLic\nhttps://github.com/cyle16/KlavyeRGB\n\n" + L.T(
                "Clevo tabanlı laptoplar (Monster Abra, bazı Tulpar modelleri vb.) için klavye ışık efektleri.\n\n" +
                "Bu program resmi bir Monster veya Clevo uygulaması değildir ve onlarla bağlantılı değildir. " +
                "Klavyeye, laptopunda kurulu olan Clevo sürücüsü (InsydeDCHU.dll) üzerinden erişir; bu dosya programla birlikte dağıtılmaz.\n\n" +
                "Yazarken efektleri sadece 'bir tuşa basıldı' bilgisini kullanır; hangi tuşa basıldığını okumaz ve hiçbir şey kaydetmez.\n\n" +
                "Kullanım tamamen kendi sorumluluğundadır.",
                "Keyboard lighting effects for Clevo-based laptops (Monster Abra, some Tulpar models, etc.).\n\n" +
                "This app is not an official Monster or Clevo product and is not affiliated with them. " +
                "It accesses the keyboard through the Clevo driver (InsydeDCHU.dll) installed on your laptop; that file is not distributed with this app.\n\n" +
                "The typing effects only use the fact that 'a key was pressed'; they never read which key and record nothing.\n\n" +
                "Use entirely at your own risk."),
                L.T("Hakkında", "About"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Dili değiştirip programı yeni dilde yeniden başlatır
        void SwitchLanguage()
        {
            settings.Lang = L.En ? "tr" : "en";
            settings.Save();
            try { Process.Start(Application.ExecutablePath, "--restart"); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text); return; }
            exiting = true;
            Close();
        }

        void QueueSave() { if (saveTimer == null) return; saveTimer.Stop(); saveTimer.Start(); }

        void OnPowerMode(object s, PowerModeChangedEventArgs e)
        {
            if (e.Mode != PowerModes.Resume) return;
            // Uykudan sonra ayarları yeniden uygula
            ThreadPool.QueueUserWorkItem(delegate
            {
                Thread.Sleep(2500);
                try { BeginInvoke((Action)delegate { ApplyBrightness(); engine.Dirty = true; }); } catch { }
            });
        }

        // --- başlangıçta çalıştırma
        static bool IsStartupEnabled()
        {
            using (var k = Registry.CurrentUser.OpenSubKey(RunKey)) return k != null && k.GetValue(RunName) != null;
        }
        void SetStartup(bool on)
        {
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (on) k.SetValue(RunName, "\"" + Application.ExecutablePath + "\" --tray");
                    else k.DeleteValue(RunName, false);
                }
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text); }
        }

        // --- sistem tepsisi
        void BuildTray()
        {
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add(L.T("Göster", "Show"), null, delegate { ShowFromTray(); });
            trayOnItem = new ToolStripMenuItem(L.T("Işık açık", "Light on"), null, delegate { chkOn.Checked = !chkOn.Checked; });
            trayMenu.Items.Add(trayOnItem);
            var modes = new ToolStripMenuItem(L.T("Efekt", "Effect"));
            for (int m = 0; m < FxInfo.Count; m++)
            {
                var it = new ToolStripMenuItem(FxInfo.Names[m]);
                it.Tag = m; int mm = m; it.Click += delegate { SelectMode(mm, true); };
                trayModeItems.Add(it); modes.DropDownItems.Add(it);
            }
            trayMenu.Items.Add(modes);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(L.T("Çıkış", "Exit"), null, delegate { exiting = true; Close(); });
            tray = new NotifyIcon(); tray.Icon = Icon; tray.Text = AppInfo.Name; tray.ContextMenuStrip = trayMenu; tray.Visible = true;
            tray.DoubleClick += delegate { ShowFromTray(); };
            SyncTray();
        }
        void SyncTray() { if (trayOnItem != null) trayOnItem.Checked = settings.LightOn; }

        void ShowFromTray() { allowShow = true; Show(); WindowState = FormWindowState.Normal; Activate(); }

        protected override void SetVisibleCore(bool value)
        {
            if (!allowShow) { value = false; if (!IsHandleCreated) CreateHandle(); }
            base.SetVisibleCore(value);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!exiting && settings.TrayOnClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; Hide();
                if (!balloonShown) { balloonShown = true; tray.ShowBalloonTip(2500, AppInfo.Name, L.T(
                    "Arka planda çalışmaya devam ediyor. Kapatmak için tepsi simgesine sağ tıkla → Çıkış.",
                    "Still running in the background. To quit, right-click the tray icon → Exit."), ToolTipIcon.Info); }
                return;
            }
            SystemEvents.PowerModeChanged -= OnPowerMode;
            uiTimer.Stop(); saveTimer.Stop(); settings.Save();
            if (hook != null) hook.Dispose();
            engine.Stop();
            tray.Visible = false; tray.Dispose();
            base.OnFormClosing(e);
        }

        static Icon MakeIcon()
        {
            using (var bmp = new Bitmap(32, 32))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Color.Transparent);
                    var r = new RectangleF(1, 7, 30, 18);
                    using (var lg = new LinearGradientBrush(r, Color.Red, Color.Blue, 0f))
                    {
                        var cb = new ColorBlend();
                        cb.Colors = new[] { Color.FromArgb(255, 50, 50), Color.FromArgb(255, 210, 0), Color.FromArgb(0, 220, 120), Color.FromArgb(0, 140, 255), Color.FromArgb(180, 60, 255) };
                        cb.Positions = new[] { 0f, .25f, .5f, .75f, 1f };
                        lg.InterpolationColors = cb;
                        using (var p = Theme.Round(r, 4)) g.FillPath(lg, p);
                    }
                    using (var k = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                        for (int row = 0; row < 3; row++)
                            for (int i = 0; i < 6; i++)
                                g.FillRectangle(k, 4 + i * 4.3f + (row == 1 ? 1.5f : 0), 10 + row * 5, 3, 3);
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }
    }

    static class Program
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main(string[] args)
        {
            // Dil, herhangi bir mesaj gösterilmeden önce ayarlardan okunur
            Settings settings = Settings.Load(AppInfo.DataDir, AppDomain.CurrentDomain.BaseDirectory);
            L.En = settings.Lang == "en";
            bool restart = Array.IndexOf(args, "--restart") >= 0;

            using (var mtx = new Mutex(false, "KlavyeRGBStudyo_TekKopya"))
            {
                bool owned;
                // Dil değişikliğinde yeniden başlatılırken eski kopyanın kapanmasını bekle
                try { owned = mtx.WaitOne(restart ? 8000 : 0); }
                catch (AbandonedMutexException) { owned = true; }
                if (!owned)
                {
                    MessageBox.Show(AppInfo.Name + L.T(" zaten çalışıyor (sistem tepsisine bakın).", " is already running (check the system tray)."), AppInfo.Name);
                    return;
                }
                try
                {
                    try { SetProcessDPIAware(); } catch { }
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    if (!Kb.Init(AppDomain.CurrentDomain.BaseDirectory))
                    {
                        string msg = Kb.Error;
                        if (SysInfo.HasIteController())
                            msg += L.T("\n\nNot: Bu laptopta tuş başına RGB denetleyicisi (ITE) var. Bu tip klavyeler henüz desteklenmiyor.",
                                       "\n\nNote: This laptop has a per-key RGB controller (ITE). This type of keyboard is not supported yet.");
                        msg += L.T("\n\nTanılama raporu oluşturulsun mu?", "\n\nCreate a diagnostic report?");
                        if (MessageBox.Show(msg, AppInfo.Name, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                            SysInfo.SaveReport(null);
                        return;
                    }
                    bool tray = Array.IndexOf(args, "--tray") >= 0;
                    Application.Run(new MainForm(settings, tray));
                }
                finally { mtx.ReleaseMutex(); }
            }
        }
    }
}
