// HandyPaste: external paste helper for Handy (cjpais/Handy, paste_method = "external_script").
//
// Handy calls:  HandyPaste.exe "<transcribed text>"
//
// - If the focused window is Moonlight (or Artemis), the text is put on the local clipboard and
//   Ctrl+Alt+Shift+V is sent. That is Moonlight's built-in "type clipboard text on the host" combo,
//   so the text is typed on the remote PC instead of pasting the host's own clipboard.
// - Otherwise it behaves like Handy's normal Ctrl+V paste.
// Either way the previous clipboard text is restored afterwards.
//
// Build (no SDK needed):
//   C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /out:HandyPaste.exe HandyPaste.cs
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

static class HandyPaste
{
    static readonly string[] StreamClients = { "moonlight", "artemis" };

    [STAThread]
    static int Main(string[] args)
    {
        if (args.Length == 0 || string.IsNullOrEmpty(args[0])) return 0;
        string text = args[0];

        string previous = null;
        try { if (Clipboard.ContainsText()) previous = Clipboard.GetText(); } catch { }

        if (!SetClipboard(text)) return 2;
        Thread.Sleep(40);

        bool streaming = ForegroundIsStreamClient();
        if (streaming)
            SendChord(new ushort[] { VK_LCONTROL, VK_LMENU, VK_LSHIFT }, VK_V);
        else
            SendChord(new ushort[] { VK_LCONTROL }, VK_V);

        // Moonlight reads the clipboard and types it out; give it time before restoring.
        Thread.Sleep(streaming ? 600 : 250);
        if (previous != null) SetClipboard(previous);
        else { try { Clipboard.Clear(); } catch { } }
        return 0;
    }

    static bool SetClipboard(string s)
    {
        for (int i = 0; i < 10; i++)
        {
            try { Clipboard.SetDataObject(s, true, 5, 50); return true; }
            catch { Thread.Sleep(50); }
        }
        return false;
    }

    static bool ForegroundIsStreamClient()
    {
        try
        {
            IntPtr hwnd = GetForegroundWindow();
            uint pid;
            GetWindowThreadProcessId(hwnd, out pid);
            string name = Process.GetProcessById((int)pid).ProcessName.ToLowerInvariant();
            foreach (var c in StreamClients) if (name.Contains(c)) return true;
        }
        catch { }
        return false;
    }

    static void SendChord(ushort[] modifiers, ushort key)
    {
        foreach (var m in modifiers) { Key(m, false); Thread.Sleep(15); }
        Key(key, false); Thread.Sleep(30);
        Key(key, true); Thread.Sleep(15);
        for (int i = modifiers.Length - 1; i >= 0; i--) { Key(modifiers[i], true); Thread.Sleep(10); }
    }

    static void Key(ushort vk, bool up)
    {
        var input = new INPUT { type = 1 };
        input.ki.wVk = vk;
        input.ki.wScan = (ushort)MapVirtualKey(vk, 0);
        input.ki.dwFlags = up ? KEYEVENTF_KEYUP : 0;
        SendInput(1, new[] { input }, Marshal.SizeOf(typeof(INPUT)));
    }

    const ushort VK_V = 0x56, VK_LSHIFT = 0xA0, VK_LCONTROL = 0xA2, VK_LMENU = 0xA4;
    const uint KEYEVENTF_KEYUP = 0x0002;

    [StructLayout(LayoutKind.Sequential)]
    struct KEYBDINPUT { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT { public int dx; public int dy; public uint mouseData; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Explicit)]
    struct INPUT
    {
        [FieldOffset(0)] public uint type;
        [FieldOffset(8)] public KEYBDINPUT ki;   // 64-bit layout
        [FieldOffset(8)] public MOUSEINPUT mi;   // forces the union to full size
    }

    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
    [DllImport("user32.dll")] static extern uint MapVirtualKey(uint code, uint mapType);
    [DllImport("user32.dll", SetLastError = true)] static extern uint SendInput(uint n, INPUT[] inputs, int size);
}
