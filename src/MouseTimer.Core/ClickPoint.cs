namespace MouseTimer.Core;

/// <summary>
/// Точка на экране в пикселях (абсолютные координаты рабочего стола Windows).
/// Используется как место будущего программного клика.
/// </summary>
/// <param name="X">Горизонтальная координата, пиксели.</param>
/// <param name="Y">Вертикальная координата, пиксели.</param>
public readonly record struct ClickPoint(int X, int Y);
