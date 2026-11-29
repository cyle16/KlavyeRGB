// Klavye RGB Stüdyo - kurulum / kaldırma programı.
// Program (KlavyeRGB.exe) bu dosyanın içine gömülüdür. Yönetici izni gerekmez: kullanıcı klasörüne kurar.
//   KlavyeRGB-Kurulum.exe              -> kurulum penceresi
//   KlavyeRGB-Kurulum.exe /silent      -> sessiz kurulum (varsayılan seçeneklerle)
//   Kaldir.exe /uninstall [/silent]    -> kaldırma (Windows "Uygulamalar" listesi bunu çağırır)
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Klavye RGB Stüdyo Kurulum")]
[assembly: AssemblyProduct("Klavye RGB Stüdyo")]
[assembly: AssemblyCompany("FeLic")]
[assembly: AssemblyCopyright("Copyright (c) 2026 FeLic")]
[assembly: AssemblyDescription("Klavye RGB Stüdyo kurulum programı")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace KlavyeRGBSetup
{
    static class Info
    {
        public const string AppName = "Klavye RGB Stüdyo";
        public const string Version = "1.0.0";
        public const string ExeName = "KlavyeRGB.exe";
        public const string ProcName = "KlavyeRGB";
        public const string UninstallExe = "Kaldir.exe";
        public const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\KlavyeRGB";
        public const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        public const string RunName = "KlavyeRGB";
        public const string ShortcutName = AppName + ".lnk";

        public static string DefaultDir
        {
            get
            {
                string prev = PreviousDir;
                if (!string.IsNullOrEmpty(prev)) return prev;
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs\\Klavye RGB Studyo");
            }
        }
        public static string PreviousDir
        {
            get
            {
                using (var k = Registry.CurrentUser.OpenSubKey(UninstallKey))
                    return k == null ? null : k.GetValue("InstallLocation") as string;
            }
        }
        public static string DesktopShortcut { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), ShortcutName); } }
        public static string StartMenuShortcut { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), ShortcutName); } }
        public static string SettingsDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KlavyeRGB"); } }

        // Bu laptopta Clevo klavye sürücüsü var mı? (Sadece uyarı için; kurulumu engellemez.)
        public static bool ClevoDriverFound()
        {
            try
            {
                string store = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32\\DriverStore\\FileRepository");
                foreach (string d in Directory.GetDirectories(store, "acpibridge*"))
                    if (File.Exists(Path.Combine(d, "InsydeDCHU.dll"))) return true;
            }
            catch { }
            foreach (Environment.SpecialFolder sf in new[] { Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.ProgramFiles })
                if (File.Exists(Path.Combine(Environment.GetFolderPath(sf), "ControlCenter\\DCHU\\InsydeDCHU.dll"))) return true;
            return false;
        }
    }

    static class Ops
    {
        public static bool AppRunning() { return Process.GetProcessesByName(Info.ProcName).Length > 0; }

        public static void StopApp()
        {
            foreach (var p in Process.GetProcessesByName(Info.ProcName))
            {
                try { p.Kill(); p.WaitForExit(5000); } catch { }
            }
            Thread.Sleep(300);
        }

        static void Extract(string resource, string dest)
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
            {
                if (s == null) throw new Exception("Kurulum dosyası bozuk: '" + resource + "' bulunamadı.");
                using (var f = File.Create(dest)) s.CopyTo(f);
            }
        }

        public static void CreateShortcut(string lnk, string target, string args, string description)
        {
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            object shell = Activator.CreateInstance(t);
            try
            {
                object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                Type st = sc.GetType();
                st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { target });
                st.InvokeMember("Arguments", BindingFlags.SetProperty, null, sc, new object[] { args ?? "" });
                st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { Path.GetDirectoryName(target) });
                st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { target + ",0" });
                st.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { description });
                st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(sc);
            }
            finally { System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell); }
        }

        public static void Install(string dir, bool desktop, bool startMenu, bool autostart)
        {
            StopApp();
            Directory.CreateDirectory(dir);
            string exe = Path.Combine(dir, Info.ExeName);
            Extract("KlavyeRGB.exe", exe);
            Extract("README.md", Path.Combine(dir, "README.md"));
            Extract("LICENSE", Path.Combine(dir, "LICENSE.txt"));

            // Kaldırıcı: kurulum programının kendisi
            string self = Application.ExecutablePath;
            string uninst = Path.Combine(dir, Info.UninstallExe);
            if (!string.Equals(Path.GetFullPath(self), Path.GetFullPath(uninst), StringComparison.OrdinalIgnoreCase))
                File.Copy(self, uninst, true);

            if (desktop) CreateShortcut(Info.DesktopShortcut, exe, "", "Klavye RGB efektleri");
            else TryDelete(Info.DesktopShortcut);
            if (startMenu) CreateShortcut(Info.StartMenuShortcut, exe, "", "Klavye RGB efektleri");
            else TryDelete(Info.StartMenuShortcut);

            using (var k = Registry.CurrentUser.CreateSubKey(Info.RunKey))
            {
                if (autostart) k.SetValue(Info.RunName, "\"" + exe + "\" --tray");
                else k.DeleteValue(Info.RunName, false);
            }

            using (var k = Registry.CurrentUser.CreateSubKey(Info.UninstallKey))
            {
                k.SetValue("DisplayName", Info.AppName);
                k.SetValue("DisplayVersion", Info.Version);
                k.SetValue("Publisher", "FeLic");
                k.SetValue("DisplayIcon", exe + ",0");
                k.SetValue("InstallLocation", dir);
                k.SetValue("UninstallString", "\"" + uninst + "\" /uninstall");
                k.SetValue("QuietUninstallString", "\"" + uninst + "\" /uninstall /silent");
                k.SetValue("InstallDate", DateTime.Now.ToString("yyyyMMdd"));
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                long size = 0; foreach (string f in Directory.GetFiles(dir)) size += new FileInfo(f).Length;
                k.SetValue("EstimatedSize", (int)(size / 1024), RegistryValueKind.DWord);
            }
        }

        static void TryDelete(string f) { try { if (File.Exists(f)) File.Delete(f); } catch { } }

        public static int Uninstall(bool silent)
        {
            string dir = Info.PreviousDir;
            if (string.IsNullOrEmpty(dir)) dir = Path.GetDirectoryName(Application.ExecutablePath);

            if (!silent && MessageBox.Show(Info.AppName + " bilgisayardan kaldırılsın mı?", Info.AppName + " - Kaldır",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return 1;

            StopApp();
            TryDelete(Info.DesktopShortcut);
            TryDelete(Info.StartMenuShortcut);
            try { using (var k = Registry.CurrentUser.OpenSubKey(Info.RunKey, true)) if (k != null) k.DeleteValue(Info.RunName, false); } catch { }
            try { Registry.CurrentUser.DeleteSubKeyTree(Info.UninstallKey, false); } catch { }

            bool removeSettings = !silent && Directory.Exists(Info.SettingsDir) &&
                MessageBox.Show("Kayıtlı ayarların (renkler, efekt seçimi) da silinsin mi?", Info.AppName + " - Kaldır",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            if (removeSettings) { try { Directory.Delete(Info.SettingsDir, true); } catch { } }

            foreach (string f in new[] { Info.ExeName, "README.md", "LICENSE.txt" }) TryDelete(Path.Combine(dir, f));

            // Çalışan Kaldir.exe kendini silemez: kapandıktan sonra klasörü sildir.
            try
            {
                var psi = new ProcessStartInfo("cmd.exe", "/c ping 127.0.0.1 -n 3 > nul & rmdir /s /q \"" + dir + "\"");
                psi.CreateNoWindow = true; psi.WindowStyle = ProcessWindowStyle.Hidden; psi.UseShellExecute = false;
                Process.Start(psi);
            }
            catch { }

            if (!silent) MessageBox.Show(Info.AppName + " kaldırıldı.", Info.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        }
    }

    // ------------------------------------------------------------------ Kurulum penceresi
    class SetupForm : Form
    {
        static readonly Color Bg = Color.FromArgb(24, 24, 30), Panel = Color.FromArgb(34, 34, 42), Text1 = Color.FromArgb(232, 232, 240),
            Muted = Color.FromArgb(140, 140, 158), Accent = Color.FromArgb(124, 92, 255), Warn = Color.FromArgb(255, 180, 70), Ok = Color.FromArgb(90, 220, 140);

        TextBox dirBox; Button browseBtn, installBtn, cancelBtn;
        CheckBox chkDesktop, chkStart, chkAuto, chkLaunch;
        Label statusLabel;
        bool done;

        public SetupForm()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
            Text = Info.AppName + " " + Info.Version + " - Kurulum";
            Font = new Font("Segoe UI", 9.5f); BackColor = Bg; ForeColor = Text1;
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen; ClientSize = new Size(560, 430);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            var header = new HeaderPanel(); header.Location = new Point(0, 0); header.Size = new Size(560, 96); Controls.Add(header);

            Add(new Label { Text = "Clevo tabanlı laptoplar (Monster Abra, Tulpar vb.) için klavye RGB efektleri.\nYönetici izni gerekmez; sadece senin kullanıcı hesabına kurulur.",
                Location = new Point(24, 112), Size = new Size(512, 40), ForeColor = Muted });

            Add(new Label { Text = "KURULUM KLASÖRÜ", Location = new Point(24, 164), AutoSize = true, ForeColor = Muted, Font = new Font("Segoe UI Semibold", 8.5f) });
            dirBox = new TextBox { Text = Info.DefaultDir, Location = new Point(24, 186), Size = new Size(410, 26), BackColor = Panel, ForeColor = Text1, BorderStyle = BorderStyle.FixedSingle };
            Add(dirBox);
            browseBtn = MakeButton("Değiştir…", new Point(442, 184), new Size(94, 28), false);
            browseBtn.Click += delegate
            {
                using (var d = new FolderBrowserDialog { Description = "Kurulum klasörünü seç", SelectedPath = dirBox.Text })
                    if (d.ShowDialog(this) == DialogResult.OK) dirBox.Text = Path.Combine(d.SelectedPath, "Klavye RGB Studyo");
            };

            chkDesktop = MakeCheck("Masaüstüne kısayol oluştur", 24, 230, true);
            chkStart = MakeCheck("Başlat menüsüne ekle", 24, 258, true);
            chkAuto = MakeCheck("Windows açılınca otomatik başlat (sistem tepsisinde)", 24, 286, false);
            chkLaunch = MakeCheck("Kurulumdan sonra programı aç", 24, 314, true);

            bool supported = Info.ClevoDriverFound();
            statusLabel = Add(new Label
            {
                Location = new Point(24, 346), Size = new Size(512, 36),
                ForeColor = supported ? Muted : Warn,
                Text = supported ? "✓ Bu laptopta Clevo klavye sürücüsü bulundu."
                                 : "⚠ Bu laptopta Clevo klavye sürücüsü bulunamadı. Program bu bilgisayarda çalışmayabilir.\n   (Laptop üreticinin Control Center / klavye sürücülerini kurmayı dene.)"
            });

            installBtn = MakeButton("Kur", new Point(330, 386), new Size(110, 34), true);
            cancelBtn = MakeButton("İptal", new Point(448, 386), new Size(88, 34), false);
            installBtn.Click += delegate { if (done) Finish(); else DoInstall(); };
            cancelBtn.Click += delegate { Close(); };
            AcceptButton = installBtn;

            ResumeLayout(false);
        }

        T Add<T>(T c) where T : Control { Controls.Add(c); return c; }

        Button MakeButton(string text, Point loc, Size size, bool primary)
        {
            var b = new Button { Text = text, Location = loc, Size = size, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                BackColor = primary ? Accent : Panel, ForeColor = Color.White };
            b.FlatAppearance.BorderColor = primary ? Color.FromArgb(170, 150, 255) : Color.FromArgb(58, 58, 72);
            b.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(140, 112, 255) : Color.FromArgb(46, 46, 58);
            Controls.Add(b); return b;
        }

        CheckBox MakeCheck(string text, int x, int y, bool val)
        {
            var c = new CheckBox { Text = text, Location = new Point(x, y), AutoSize = true, Checked = val, ForeColor = Text1, BackColor = Bg, Cursor = Cursors.Hand };
            Controls.Add(c); return c;
        }

        void DoInstall()
        {
            string dir = dirBox.Text.Trim();
            if (dir.Length == 0) return;
            if (Ops.AppRunning() && MessageBox.Show(this, Info.AppName + " şu an açık. Kurulum için kapatılacak. Devam edilsin mi?", Text,
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK) return;

            installBtn.Enabled = cancelBtn.Enabled = browseBtn.Enabled = false;
            statusLabel.ForeColor = Muted; statusLabel.Text = "Kuruluyor…"; Refresh();
            try
            {
                Cursor = Cursors.WaitCursor;
                Ops.Install(dir, chkDesktop.Checked, chkStart.Checked, chkAuto.Checked);
                done = true;
                statusLabel.ForeColor = Ok;
                statusLabel.Text = "✓ Kurulum tamamlandı." + (chkDesktop.Checked ? " Masaüstündeki \"" + Info.AppName + "\" kısayoluyla açabilirsin." : "");
                installBtn.Text = "Bitir"; installBtn.Enabled = true; cancelBtn.Visible = false;
                foreach (var c in new[] { chkDesktop, chkStart, chkAuto }) c.Enabled = false;
                dirBox.ReadOnly = true;
            }
            catch (Exception ex)
            {
                statusLabel.ForeColor = Warn; statusLabel.Text = "Kurulum başarısız: " + ex.Message;
                installBtn.Enabled = cancelBtn.Enabled = browseBtn.Enabled = true;
            }
            finally { Cursor = Cursors.Default; }
        }

        void Finish()
        {
            if (chkLaunch.Checked)
            {
                try { Process.Start(new ProcessStartInfo(Path.Combine(dirBox.Text.Trim(), Info.ExeName)) { UseShellExecute = true }); } catch { }
            }
            Close();
        }

        class HeaderPanel : Control
        {
            public HeaderPanel() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = ClientRectangle;
                using (var lg = new LinearGradientBrush(r, Color.Red, Color.Blue, 0f))
                {
                    var cb = new ColorBlend();
                    cb.Colors = new[] { Color.FromArgb(255, 50, 50), Color.FromArgb(255, 200, 0), Color.FromArgb(0, 210, 120), Color.FromArgb(0, 140, 255), Color.FromArgb(170, 60, 255) };
                    cb.Positions = new[] { 0f, .25f, .5f, .75f, 1f };
                    lg.InterpolationColors = cb;
                    g.FillRectangle(lg, r);
                }
                using (var dim = new LinearGradientBrush(r, Color.FromArgb(150, 10, 10, 16), Color.FromArgb(60, 10, 10, 16), 0f)) g.FillRectangle(dim, r);
                using (var f1 = new Font("Segoe UI Semibold", 18f)) TextRenderer.DrawText(g, Info.AppName, f1, new Point(22, 18), Color.White);
                using (var f2 = new Font("Segoe UI", 9.5f)) TextRenderer.DrawText(g, "Sürüm " + Info.Version + "  ·  Kurulum", f2, new Point(25, 58), Color.FromArgb(230, 255, 255, 255));
            }
        }
    }

    static class Program
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static int Main(string[] args)
        {
            bool uninstall = false, silent = false;
            foreach (string a in args)
            {
                string s = a.ToLowerInvariant();
                if (s == "/uninstall" || s == "-uninstall") uninstall = true;
                if (s == "/silent" || s == "-silent" || s == "/s") silent = true;
            }
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (uninstall) return Ops.Uninstall(silent);

            if (!Environment.Is64BitOperatingSystem)
            {
                MessageBox.Show(Info.AppName + " 64 bit Windows gerektirir.", Info.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 2;
            }
            if (silent)
            {
                try { Ops.Install(Info.DefaultDir, true, true, false); return 0; }
                catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 3; }
            }
            Application.Run(new SetupForm());
            return 0;
        }
    }
}
