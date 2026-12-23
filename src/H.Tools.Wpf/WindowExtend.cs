using H.Tools.Config;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Animation;

namespace H.Tools.Wpf;

public static class WindowExtend
{
    public static T StoreWindowState<T>(this T window, Configuration? configuration = null) where T : Window
    {
        _ = new WindowStateHandler(window, configuration);
        return window;
    }

    public static Window[] ToArray(this WindowCollection collection)
    {
        var windows = new Window[collection.Count];
        collection.CopyTo(windows, 0);
        return windows;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    public static void FixActiveWindow(this Window window)
    {
        window.Owner ??= GetTopWindow();

        window.Closing += (s, e) =>
        {
            window.Owner?.Activate();
        };
        window.Closed += (s, e) =>
        {
            window.Owner?.Focus();
        };
    }

    private static Window? GetTopWindow()
    {
        var hwnd = GetActiveWindow();
        if (hwnd == IntPtr.Zero)
        {
            return Application.Current?.MainWindow;
        }

        var fromHwnd = HwndSource.FromHwnd(hwnd);
        if (fromHwnd == null)
        {
            return Application.Current?.MainWindow;
        }

        return fromHwnd.RootVisual as Window;
    }

    public static void Shake(this Window window)
    {
        var doubleAnimation = new DoubleAnimation
        {
            From = window.Left,
            To = window.Left + 15,
            Duration = TimeSpan.FromMilliseconds(50),
            AutoReverse = true,
            RepeatBehavior = new RepeatBehavior(3),
            FillBehavior = FillBehavior.Stop
        };
        window.BeginAnimation(Window.LeftProperty, doubleAnimation);
    }
}
