using System;
using System.ComponentModel;
using System.Drawing;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;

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
        throw new InvalidOperationException("此工具仅适用于已验证的 dynabook GZ/HWL。");
    }

    private static int Command(int? target)
    {
        if (target.HasValue && target != 0 && target != 1) throw new ArgumentOutOfRangeException("target");
        int[] words = { target.HasValue ? 0xff00 : 0xfe00, 0x7f, target.GetValueOrDefault(), 0, 0, 0 };
        using (var device = CreateFile(@"\\.\DVALZ", 0x80000000, 3, IntPtr.Zero, 3, 0, IntPtr.Zero))
        {
            if (device.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error(), "无法打开 Dynabook 原厂驱动 DVALZ。");
            var pin = GCHandle.Alloc(words, GCHandleType.Pinned);
            try
            {
                int returned;
                IntPtr addr = pin.AddrOfPinnedObject();
                if (!DeviceIoControl(device, 0x222880, addr, 24, addr, 24, out returned, IntPtr.Zero))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                if (returned != 24 || words[0] != 0 || words[1] != 0x7f)
                    throw new InvalidOperationException(String.Format("原厂接口返回异常（状态 0x{0:X}，长度 {1}）。", words[0], returned));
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

    internal ModeWindow()
    {
        Text = "Dynabook 散热档位";
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Microsoft YaHei UI", 10);
        ClientSize = new Size(456, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        current.SetBounds(20, 16, 416, 48);
        current.Font = new Font(Font.FontFamily, 19, FontStyle.Bold);
        current.Text = "正在读取档位…";
        Configure(mode0, "切到 0 档", 20);
        Configure(mode1, "切到 1 档", 164);
        Configure(refresh, "刷新", 308);
        status.SetBounds(20, 132, 416, 78);
        Controls.AddRange(new Control[] { current, mode0, mode1, refresh, status });
        mode0.Click += async (s,e) => await UpdateMode(0);
        mode1.Click += async (s,e) => await UpdateMode(1);
        refresh.Click += async (s,e) => await UpdateMode(null);
        Shown += async (s,e) => await UpdateMode(null);
        FormClosing += (s,e) => { if (busy) e.Cancel = true; };
    }

    private static void Configure(Button button, string caption, int left)
    {
        button.Text = caption;
        button.SetBounds(left, 76, 128, 40);
        button.Enabled = false;
    }

    private async Task UpdateMode(int? target)
    {
        if (busy) return;
        busy = true;
        mode0.Enabled = mode1.Enabled = refresh.Enabled = false;
        status.Text = target.HasValue ? "正在切换并读回档位…" : "正在查询原厂接口…";
        int? actual = null;
        try
        {
            if (!supported) { await Task.Run((Action)CoolingMode.CheckModel); supported = true; }
            actual = await Task.Run(() => target.HasValue ? CoolingMode.SwitchAndRead(target.Value) : CoolingMode.Read());
            current.Text = "当前档位   " + actual + " 档";
            string message = !target.HasValue ? "已读回当前档位" : actual == target ? "已确认切换到 " + target + " 档" : "切换未确认，实际读回 " + actual + " 档";
            status.Text = message + "   ·   " + DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception error)
        {
            current.Text = "当前档位未知";
            status.Text = (target.HasValue ? "切换结果待确认。 " : "") + error.Message + " 请点击刷新重读。";
        }
        finally
        {
            busy = false;
            refresh.Enabled = true;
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
            if (!acquired) { MessageBox.Show("散热档位窗口已打开。"); return; }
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
