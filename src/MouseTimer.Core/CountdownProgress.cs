namespace MouseTimer.Core;

/// <summary>
/// Снимок состояния обратного отсчёта в конкретный момент — ЧИСТАЯ функция от
/// «всего времени» и «прошедшего времени». Никакого реального таймера здесь нет:
/// окно само тикает (таймером WinForms) и спрашивает у этого типа, что показывать.
/// Благодаря такому разделению логику отсчёта легко покрыть юнит-тестами без
/// реального ожидания.
/// </summary>
public readonly struct CountdownProgress
{
    /// <summary>Сколько секунд осталось (всегда >= 0).</summary>
    public double RemainingSeconds { get; }

    /// <summary>
    /// Число для показа на экране: 3, 2, 1 … и 0, когда пора кликать.
    /// Это «потолок» (ceil) остатка: «3» горит всю первую секунду, «2» — вторую и т.д.
    /// </summary>
    public int DisplayNumber { get; }

    /// <summary>Время вышло — пора выполнять клик.</summary>
    public bool IsElapsed { get; }

    /// <summary>Доля пройденного времени 0..1 (для плавных визуальных эффектов).</summary>
    public double Fraction { get; }

    private CountdownProgress(double remaining, int display, bool elapsed, double fraction)
    {
        RemainingSeconds = remaining;
        DisplayNumber = display;
        IsElapsed = elapsed;
        Fraction = fraction;
    }

    // Небольшой допуск, чтобы накопленная погрешность double не «прыгала» на границах секунд.
    private const double Epsilon = 1e-9;

    /// <summary>Вычислить состояние отсчёта для заданных длительности и прошедшего времени.</summary>
    public static CountdownProgress At(double totalSeconds, double elapsedSeconds)
    {
        // Защита от мусорных входов (NaN/отрицательные) — отсчёт должен оставаться корректным.
        if (double.IsNaN(totalSeconds) || totalSeconds < 0) totalSeconds = 0;
        if (double.IsNaN(elapsedSeconds) || elapsedSeconds < 0) elapsedSeconds = 0;

        double remaining = totalSeconds - elapsedSeconds;
        if (remaining <= Epsilon)
            return new CountdownProgress(0.0, 0, elapsed: true, fraction: 1.0);

        int display = (int)Math.Ceiling(remaining - Epsilon);
        if (display < 1) display = 1;

        double fraction = totalSeconds <= 0 ? 1.0 : Math.Clamp(elapsedSeconds / totalSeconds, 0.0, 1.0);
        return new CountdownProgress(remaining, display, elapsed: false, fraction);
    }

    /// <summary>Удобная перегрузка для <see cref="TimeSpan"/>.</summary>
    public static CountdownProgress At(TimeSpan total, TimeSpan elapsed)
        => At(total.TotalSeconds, elapsed.TotalSeconds);
}
