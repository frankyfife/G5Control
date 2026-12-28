using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace G5Control;

/// <summary>System-wide Ctrl+Alt+B, the way back from the black screen when nothing on the PC can be seen.</summary>
sealed class Hotkey : IDisposable
{
    public const string Text = "Strg+Alt+B";

    const int WmHotkey = 0x0312;
    const uint ModAlt = 0x0001, ModControl = 0x0002, ModNoRepeat = 0x4000;
    const uint KeyB = 0x42;
    const int Id = 1;
    static readonly IntPtr MessageOnly = new(-3);

    // Own message-only window, so the hotkey works no matter whether the main window was ever shown.
    readonly HwndSource _source = new(new HwndSourceParameters("G5Control.Hotkey") { ParentWindow = MessageOnly });

    public Hotkey(Action pressed)
    {
        _source.AddHook((IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) =>
        {
            if (msg == WmHotkey)
            {
                handled = true;
                pressed();
            }
            return IntPtr.Zero;
        });
        IsRegistered = RegisterHotKey(_source.Handle, Id, ModControl | ModAlt | ModNoRepeat, KeyB);
    }

    /// <summary>False when another program already uses the key combination.</summary>
    public bool IsRegistered { get; }

    public void Dispose()
    {
        UnregisterHotKey(_source.Handle, Id);
        _source.Dispose();
    }

    [DllImport("user32.dll")]
    static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint key);

    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
