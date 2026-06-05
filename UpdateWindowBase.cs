using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using SlackOff.Helpers;

namespace SlackOff;

public abstract class UpdateWindowBase : Window
{
    private const int HOTKEY_ID = 9000;
    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_SHIFT = 0x0004;
    private const int WM_HOTKEY = 0x0312;

    protected UpdateEngine _engine = null!;
    protected DispatcherTimer _timer = null!;
    protected InputBlocker? _inputBlocker;
    private HwndSource? _hwndSource;
    private bool _closed;

    protected UpdateWindowBase(double totalMinutes, bool lockInput, int timerIntervalMs)
    {
        _engine = new UpdateEngine(totalMinutes);

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(timerIntervalMs)
        };
        _timer.Tick += TimerTick;

        SourceInitialized += OnSourceInitialized;
        Loaded += OnLoaded;
        PreviewKeyDown += OnPreviewKeyDown;

        _inputBlocker = new InputBlocker(lockInput);
        _inputBlocker.ExitHotKeyPressed += OnExitHotKey;
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        var handle = new WindowInteropHelper(this).Handle;
        NativeMethods.RegisterHotKey(handle, HOTKEY_ID, MOD_CONTROL | MOD_SHIFT, NativeMethods.VK_F12);
        _hwndSource = HwndSource.FromHwnd(handle);
        _hwndSource?.AddHook(HwndHook);
    }

    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
        {
            SafeClose();
            handled = true;
        }
        return IntPtr.Zero;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _engine.Start();
        _timer.Start();
        OnVisualsStarted();
        _inputBlocker?.Start();
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        _engine.Tick();
        UpdateUi();
    }

    private void OnExitHotKey()
    {
        Dispatcher.Invoke(SafeClose);
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F12 &&
            (Keyboard.Modifiers & ModifierKeys.Control) != 0 &&
            (Keyboard.Modifiers & ModifierKeys.Shift) != 0)
        {
            SafeClose();
            e.Handled = true;
        }
    }

    protected abstract void UpdateUi();
    protected abstract void OnVisualsStarted();

    protected void SafeClose()
    {
        if (_closed) return;
        _closed = true;

        _timer.Stop();
        _inputBlocker?.Stop();
        _inputBlocker?.Dispose();
        _inputBlocker = null;

        if (_hwndSource != null)
        {
            var handle = new WindowInteropHelper(this).Handle;
            NativeMethods.UnregisterHotKey(handle, HOTKEY_ID);
            _hwndSource.RemoveHook(HwndHook);
            _hwndSource = null;
        }

        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        SafeClose();
        base.OnClosed(e);
    }
}
