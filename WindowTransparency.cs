using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;

namespace InputVisualizer
{

//  currently a work in progress. may vary depending on how your image/xnb files are. currently there are bugs in which areas around the images do not go completely transparent. overall end goal is to never have to use chroma key in obs.

    public static class WindowTransparency
    {
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_LAYERED = 0x00080000;

        private const uint LWA_COLORKEY = 0x00000001;

        private const uint GW_OWNER = 4;

        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_FRAMECHANGED = 0x0020;

        private static readonly EnumWindowsProc _enumWindowsProc = EnumWindowCallback;

        private static IntPtr _gameWindow = IntPtr.Zero;
        private static IntPtr _bestHandle = IntPtr.Zero;
        private static long _bestArea;
        private static uint _targetProcessId;

        public static bool IsSupported => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

        public static void Apply(bool enabled, Color colorKey)
        {
            if (!IsSupported)
            {
                return;
            }

            try
            {
                var hwnd = GetGameWindowHandle();
                if (hwnd == IntPtr.Zero)
                {
                    return;
                }

                var exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
                var isLayered = (exStyle & WS_EX_LAYERED) != 0;

                if (enabled)
                {
                    SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_LAYERED);
                    SetLayeredWindowAttributes(hwnd, ToColorRef(colorKey), 0, LWA_COLORKEY);
                    SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0,
                        SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
                }
                else if (isLayered)
                {
                    SetWindowLong(hwnd, GWL_EXSTYLE, exStyle & ~WS_EX_LAYERED);
                    SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0,
                        SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
                }
            }
            catch
            {
            }
        }

        private static uint ToColorRef(Color color)
        {

            return (uint)(color.R | (color.G << 8) | (color.B << 16));
        }

        private static IntPtr GetGameWindowHandle()
        {
            if (_gameWindow != IntPtr.Zero && IsWindow(_gameWindow))
            {
                return _gameWindow;
            }

            _targetProcessId = (uint)Process.GetCurrentProcess().Id;
            _bestHandle = IntPtr.Zero;
            _bestArea = 0;

            EnumWindows(_enumWindowsProc, IntPtr.Zero);

            _gameWindow = _bestHandle;
            return _gameWindow;
        }

        private static bool EnumWindowCallback(IntPtr hwnd, IntPtr lParam)
        {
            GetWindowThreadProcessId(hwnd, out var processId);
            if (processId != _targetProcessId || !IsWindowVisible(hwnd))
            {
                return true;
            }

            // Top-level windows only; SDL's game window has no owner.
            if (GetWindow(hwnd, GW_OWNER) != IntPtr.Zero)
            {
                return true;
            }

            if (!GetWindowRect(hwnd, out var rect))
            {
                return true;
            }

            var area = (long)(rect.Right - rect.Left) * (rect.Bottom - rect.Top);
            if (area > _bestArea)
            {
                _bestArea = area;
                _bestHandle = hwnd;
            }

            return true;
        }

        private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hwnd, uint cmd);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int value);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint colorKey, byte alpha, uint flags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter,
            int x, int y, int width, int height, uint flags);
    }
}
