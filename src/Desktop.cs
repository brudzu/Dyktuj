using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Interop;

namespace Dyktuj;

internal sealed class Hotkey : IDisposable
{
    readonly HwndSource window = new(new HwndSourceParameters("Dyktuj") { ParentWindow = -3, WindowStyle = 0 });
    int active;
    public nint Handle => window.Handle;
    public event Action? CloseRequested;
    public Hotkey(Action toggle)
    {
        window.AddHook((nint h, int msg, nint id, nint data, ref bool handled) =>
        {
            if (msg == 0x10) { handled = true; CloseRequested?.Invoke(); }
            if (msg == 0x312 && id == active && active != 0) { handled = true; toggle(); }
            return 0;
        });
    }

    public void Register(Settings s)
    {
        int id = active == 1 ? 2 : 1;
        if (!RegisterHotKey(Handle, id, (uint)s.Modifiers | 0x4000, (uint)KeyInterop.VirtualKeyFromKey(s.Key)))
            throw new InvalidOperationException("Skrót jest zajęty lub niedostępny. Wybierz inny w ustawieniach.");
        if (active != 0) UnregisterHotKey(Handle, active);
        active = id;
    }

    public void Clear()
    {
        if (active != 0) UnregisterHotKey(Handle, active);
        active = 0;
    }
    public bool Registered => active != 0;
    public void Dispose() { Clear(); window.Dispose(); }
    [DllImport("user32")] static extern bool RegisterHotKey(nint h, int id, uint modifiers, uint key);
    [DllImport("user32")] static extern bool UnregisterHotKey(nint h, int id);
}

// Utrata aktywności jest nieodwracalna dla bieżącego zadania, także po powrocie do okna.
internal sealed class PasteTarget : IDisposable
{
    readonly nint window;
    readonly nint focus;
    readonly WinEvent callback;
    nint hook;
    bool changed;

    public PasteTarget()
    {
        window = GetForegroundWindow();
        callback = (_, _, h, _, _, _, _) => { if (h != window) changed = true; };
        hook = SetWinEventHook(3, 3, 0, callback, 0, 0, 0);
        focus = CurrentFocus();
        if (window == 0 || window != GetForegroundWindow() || focus == 0 || hook == 0) changed = true;
        GetWindowThreadProcessId(window, out uint pid);
        if (pid == Environment.ProcessId || pid == 0) changed = true;
        var name = new StringBuilder(128);
        GetClassName(window, name, 128);
        if (name.ToString() is "Shell_TrayWnd" or "Shell_SecondaryTrayWnd" or "Progman" or "WorkerW") changed = true;
    }

    static nint CurrentFocus()
    {
        var info = new GuiInfo { Size = (uint)Marshal.SizeOf<GuiInfo>() };
        return GetGUIThreadInfo(0, ref info) ? info.Focus : 0;
    }

    public bool TryPaste(uint clipboardVersion)
    {
        if (changed || hook == 0 || clipboardVersion == 0 || LocalClipboard.Version() != clipboardVersion) return false;
        if (new[] { 0x10, 0x11, 0x12, 0x5B, 0x5C, 0x56 }.Any(k => GetAsyncKeyState(k) < 0)) return false;
        var keys = new[] { Press(0x11), Press(0x56), Press(0x56, true), Press(0x11, true) };
        if (focus != CurrentFocus() || window != GetForegroundWindow() || changed) return false;
        return SendInput(4, keys, Marshal.SizeOf<Input>()) == 4;
    }

    static Input Press(ushort vk, bool up = false) => new() { Type = 1, Key = vk, Flags = up ? 2u : 0 };
    public void Dispose() { if (hook != 0) UnhookWinEvent(hook); hook = 0; }

    [StructLayout(LayoutKind.Explicit, Size = 40)]
    struct Input { [FieldOffset(0)] public uint Type; [FieldOffset(8)] public ushort Key; [FieldOffset(12)] public uint Flags; }
    [StructLayout(LayoutKind.Explicit, Size = 72)]
    struct GuiInfo { [FieldOffset(0)] public uint Size; [FieldOffset(16)] public nint Focus; }
    delegate void WinEvent(nint hook, uint type, nint h, int obj, int child, uint thread, uint time);
    [DllImport("user32")] static extern nint SetWinEventHook(uint first, uint last, nint module, WinEvent callback, uint process, uint thread, uint flags);
    [DllImport("user32")] static extern bool UnhookWinEvent(nint hook);
    [DllImport("user32")] static extern nint GetForegroundWindow();
    [DllImport("user32")] static extern uint GetWindowThreadProcessId(nint h, out uint pid);
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern int GetClassName(nint h, StringBuilder name, int size);
    [DllImport("user32")] static extern bool GetGUIThreadInfo(uint id, ref GuiInfo info);
    [DllImport("user32")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32")] static extern uint SendInput(uint count, Input[] input, int size);
}

internal static class LocalClipboard
{
    // Prywatne formaty Windows wykluczają tekst z historii i synchronizacji schowka.
    public static async Task<uint> Copy(nint owner, string text, Func<bool> valid)
    {
        for (int i = 0; i < 12 && valid(); i++)
        {
            if (OpenClipboard(owner))
            {
                try
                {
                    if (!EmptyClipboard()) throw new Win32Exception();
                    foreach (var name in new[] { "ExcludeClipboardContentFromMonitorProcessing", "CanIncludeInClipboardHistory", "CanUploadToCloudClipboard" })
                        Put(RegisterClipboardFormat(name), new byte[4]);
                    Put(13, Encoding.Unicode.GetBytes(text + '\0'));
                    return Version();
                }
                finally { CloseClipboard(); }
            }
            await Task.Delay(35);
        }
        throw new InvalidOperationException("Schowek jest zajęty. Wybierz „Kopiuj ostatnią transkrypcję”.");
    }

    static void Put(uint format, byte[] bytes)
    {
        nint mem = GlobalAlloc(0x42, (nuint)bytes.Length);
        if (mem == 0) throw new OutOfMemoryException();
        try
        {
            nint ptr = GlobalLock(mem);
            if (ptr == 0 || format == 0) throw new Win32Exception();
            Marshal.Copy(bytes, 0, ptr, bytes.Length);
            GlobalUnlock(mem);
            if (SetClipboardData(format, mem) == 0) throw new Win32Exception();
            mem = 0;
        }
        finally { if (mem != 0) GlobalFree(mem); }
    }

    [DllImport("user32", EntryPoint="GetClipboardSequenceNumber")] internal static extern uint Version();
    [DllImport("user32")] static extern bool OpenClipboard(nint owner);
    [DllImport("user32")] static extern bool CloseClipboard();
    [DllImport("user32")] static extern bool EmptyClipboard();
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern uint RegisterClipboardFormat(string name);
    [DllImport("user32")] static extern nint SetClipboardData(uint format, nint data);
    [DllImport("kernel32")] static extern nint GlobalAlloc(uint flags, nuint bytes);
    [DllImport("kernel32")] static extern nint GlobalLock(nint handle);
    [DllImport("kernel32")] static extern bool GlobalUnlock(nint handle);
    [DllImport("kernel32")] static extern nint GlobalFree(nint handle);
}