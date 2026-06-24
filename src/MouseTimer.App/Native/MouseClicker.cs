using System.Runtime.InteropServices;
using MouseTimer.Core;

namespace MouseTimer.App.Native;

/// <summary>
/// Программная инжекция клика мышью через Win32 <c>SendInput</c>.
///
/// Как работает: курсор переводится в нужную точку (<c>SetCursorPos</c>), затем
/// отправляется пара событий «кнопка нажата» + «кнопка отпущена» одним вызовом
/// <c>SendInput</c> (атомарно — так это видит большинство приложений как обычный клик).
///
/// Координаты — физические пиксели экрана. Приложение собрано Per-Monitor V2 DPI-aware,
/// поэтому координаты, пойманные при выборе точки, совпадают с тем, что ждёт SetCursorPos.
///
/// Это самый стабильный и долгоживущий способ: SendInput существует с Windows 2000
/// и является рекомендуемым API для синтетического ввода.
/// </summary>
internal static class MouseClicker
{
    // --- Win32 P/Invoke -----------------------------------------------------

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetCursorPos(int x, int y);

    private const uint INPUT_MOUSE = 0;

    // Флаги событий мыши (winuser.h).
    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;
    private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
    private const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
    private const uint MOUSEEVENTF_MIDDLEUP = 0x0040;

    // INPUT-структура. Объединение (union) сведено к MOUSEINPUT — это самый большой
    // из трёх вариантов (mouse/keyboard/hardware) на x64, поэтому размер структуры
    // совпадает с тем, что ожидает SendInput через cbSize.
    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public MOUSEINPUT mi;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    // --- Публичный API ------------------------------------------------------

    /// <summary>
    /// Выполнить одиночный клик заданной кнопкой в указанной точке экрана.
    /// </summary>
    /// <returns>true, если система приняла оба события (нажатие и отпускание).</returns>
    public static bool Click(ClickPoint point, ClickButton button)
    {
        // 1) Переводим курсор в целевую точку.
        SetCursorPos(point.X, point.Y);

        // 2) Готовим пару событий (down + up) для выбранной кнопки.
        (uint down, uint up) = button switch
        {
            ClickButton.Right => (MOUSEEVENTF_RIGHTDOWN, MOUSEEVENTF_RIGHTUP),
            ClickButton.Middle => (MOUSEEVENTF_MIDDLEDOWN, MOUSEEVENTF_MIDDLEUP),
            _ => (MOUSEEVENTF_LEFTDOWN, MOUSEEVENTF_LEFTUP),
        };

        var inputs = new[]
        {
            NewMouseEvent(down),
            NewMouseEvent(up),
        };

        uint sent = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
        return sent == (uint)inputs.Length;
    }

    private static INPUT NewMouseEvent(uint flags) => new()
    {
        type = INPUT_MOUSE,
        mi = new MOUSEINPUT { dwFlags = flags },
    };
}
