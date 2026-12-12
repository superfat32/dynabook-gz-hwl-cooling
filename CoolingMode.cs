using System;
using System.ComponentModel;
using System.Drawing;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;

internal static class Ui
{
    private static readonly string systemLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
    internal static int Language = systemLanguage == "ja" ? 0 : systemLanguage == "zh" ? 1 : 2;
    internal static string Text(string ja, string zh, string en)
    {
        return Language == 0 ? ja : Language == 1 ? zh : en;
    }
}

internal static class CoolingMode
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeviceIoControl(SafeFileHandle file, uint code, IntPtr input, int inputSize, IntPtr output, int outputSize, out int returned, IntPtr overlapped);

    internal static void CheckModel()
    {
        using (var search = new ManagementObjectSearcher("SELECT Manufacturer, Model FROM Win32_ComputerSystem"))
        using (var systems = search.Get())
        foreach (ManagementObject system in systems)
        using (system)
        {
            if (String.Equals(Convert.ToString(system["Manufacturer"]).Trim(), "Dynabook Inc.", StringComparison.OrdinalIgnoreCase)
                && String.Equals(Convert.ToString(system["Model"]).Trim(), "dynabook GZ/HWL", StringComparison.OrdinalIgnoreCase)) return;
        }
        throw new InvalidOperationException(Ui.Text("このツールの対応機種は dynabook GZ/HWL です。", "此工具仅适用于已验证的 dynabook GZ/HWL。", "This tool supports the dynabook GZ/HWL only."));
    }

    private static int Command(int? target)
    {
        if (target.HasValue && target != 0 && target != 1) throw new ArgumentOutOfRangeException("target");
        int[] words = { target.HasValue ? 0xff00 : 0xfe00, 0x7f, target.GetValueOrDefault(), 0, 0, 0 };
        using (var device = CreateFile(@"\\.\DVALZ", 0x80000000, 3, IntPtr.Zero, 3, 0, IntPtr.Zero))
        {
            if (device.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error(), Ui.Text("Dynabook の DVALZ ドライバーに接続できません。", "无法打开 Dynabook 原厂驱动 DVALZ。", "Could not open the Dynabook DVALZ driver."));
            var pin = GCHandle.Alloc(words, GCHandleType.Pinned);
            try
            {
                int returned;
                IntPtr addr = pin.AddrOfPinnedObject();
                if (!DeviceIoControl(device, 0x222880, addr, 24, addr, 24, out returned, IntPtr.Zero))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                if (returned != 24 || words[0] != 0 || words[1] != 0x7f)
                    throw new InvalidOperationException(String.Format(Ui.Text("ドライバーの応答が無効です（状態 0x{0:X}、長さ {1}）。", "原厂接口返回异常（状态 0x{0:X}，长度 {1}）。", "Unexpected driver response (status 0x{0:X}, length {1})."), words[0], returned));
                return words[2];
            }
            finally { pin.Free(); }
        }
    }

    internal static int Read() { return Command(null); }

    internal static int SwitchAndRead(int target)
    {
        if (Read() != target) Command(target);
        int actual = Read();
        for (int retry = 0; actual != target && retry < 3; retry++)
        {
            Thread.Sleep(150);
            actual = Read();
        }
        return actual;
    }
}

internal sealed class ModeWindow : Form
{
    private readonly Label current = new Label();
    private readonly Label status = new Label();
    private readonly Button mode0 = new Button(), mode1 = new Button(), refresh = new Button();
    private bool busy, supported;
    private readonly ComboBox languages = new ComboBox();

    internal ModeWindow()
    {

        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 10);
        ClientSize = new Size(500, 250);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        current.SetBounds(20, 57, 460, 46);
        current.Font = new Font(Font.FontFamily, 19, FontStyle.Bold);
        current.Text = Ui.Text("冷却モードを読み取り中…", "正在读取档位…", "Reading cooling mode…");
        Configure(mode0, 20);
        Configure(mode1, 176);
        Configure(refresh, 332);
        status.SetBounds(20, 169, 460, 70);
        languages.DropDownStyle = ComboBoxStyle.DropDownList;
        languages.AccessibleName = "Language / 言語 / 语言";
        languages.Items.AddRange(new object[] { "日本語", "简体中文", "English" });
        languages.SetBounds(332, 15, 148, 32);
        languages.SelectedIndex = Ui.Language;
        ApplyLanguage();
        languages.SelectedIndexChanged += async (sender, args) =>
        {
            Ui.Language = languages.SelectedIndex;
            ApplyLanguage();
            await UpdateMode(null);
        };
        Controls.AddRange(new Control[] { current, mode0, mode1, refresh, status, languages });
        mode0.Click += async (s,e) => await UpdateMode(0);
        mode1.Click += async (s,e) => await UpdateMode(1);
        refresh.Click += async (s,e) => await UpdateMode(null);
        Shown += async (s,e) => await UpdateMode(null);
        FormClosing += (s,e) => { if (busy) e.Cancel = true; };
    }

    private void ApplyLanguage()
    {
        Text = Ui.Text("Dynabook GZ/HWL パフォーマンス向上ツール", "Dynabook GZ/HWL 性能突破工具", "Dynabook GZ/HWL Performance Boost");
        mode0.Text = Ui.Text("モード 0 に切替", "切到 0 档", "Switch to mode 0");
        mode1.Text = Ui.Text("モード 1 に切替", "切到 1 档", "Switch to mode 1");
        refresh.Text = Ui.Text("更新", "刷新", "Refresh");
    }

    private static void Configure(Button button, int left)
    {

        button.SetBounds(left, 112, 148, 40);
        button.Enabled = false;
    }

    private async Task UpdateMode(int? target)
    {
        if (busy) return;
        busy = true;
        mode0.Enabled = mode1.Enabled = refresh.Enabled = languages.Enabled = false;
        status.Text = target.HasValue ? Ui.Text("切り替えて設定を確認中…", "正在切换并读回档位…", "Switching and verifying…") : Ui.Text("ドライバーに問い合わせ中…", "正在查询原厂接口…", "Querying the driver…");
        int? actual = null;
        try
        {
            if (!supported) { await Task.Run((Action)CoolingMode.CheckModel); supported = true; }
            actual = await Task.Run(() => target.HasValue ? CoolingMode.SwitchAndRead(target.Value) : CoolingMode.Read());
            current.Text = String.Format(Ui.Text("現在のモード　{0}", "当前档位   {0} 档", "Current mode   {0}"), actual);
            string message = !target.HasValue ? Ui.Text("現在の設定を確認しました", "已读回当前档位", "Current mode verified") : actual == target ? String.Format(Ui.Text("モード {0} への切り替えを確認しました", "已确认切换到 {0} 档", "Switch to mode {0} verified"), target) : String.Format(Ui.Text("切り替えを確認できません。現在のモードは {0} です。", "切换未确认，实际读回 {0} 档", "Switch unconfirmed. Driver reports mode {0}."), actual);
            status.Text = message + "   ·   " + DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception error)
        {
            current.Text = Ui.Text("現在のモードは不明です", "当前档位未知", "Current mode unknown");
            status.Text = (target.HasValue ? Ui.Text("切り替え結果を確認できませんでした。 ", "切换结果待确认。 ", "Switch could not be verified. ") : "") + error.Message + Ui.Text(" ［更新］で再確認してください。", " 请点击刷新重读。", " Click Refresh to try again.");
        }
        finally
        {
            busy = false;
            refresh.Enabled = languages.Enabled = true;
            mode0.Enabled = actual.HasValue && actual != 0;
            mode1.Enabled = actual.HasValue && actual != 1;
        }
    }

    [STAThread]
    private static void Main()
    {
        using (var mutex = new Mutex(false, "Local\\DynabookGZHWLCoolingModeWindow"))
        {
            bool acquired;
            try { acquired = mutex.WaitOne(0); } catch (AbandonedMutexException) { acquired = true; }
            if (!acquired) { MessageBox.Show(Ui.Text("冷却モードのウィンドウは既に開いています。", "散热档位窗口已打开。", "The cooling mode window is already open.")); return; }
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new ModeWindow());
            }
            finally { mutex.ReleaseMutex(); }
        }
    }
}
