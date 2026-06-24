namespace MouseTimer.Core;

/// <summary>
/// Расписание кликов в режиме серии. Чистая логика: по количеству и интервалу
/// возвращает смещения каждого клика относительно момента первого клика.
/// </summary>
public static class SeriesPlan
{
    /// <summary>
    /// Смещения кликов в секундах: первый — 0, далее через равный интервал.
    /// Пример: count=3, interval=2 → [0, 2, 4].
    /// Некорректные входы приводятся к разумным: count&lt;1 → 1, отрицательный/NaN интервал → 0.
    /// </summary>
    public static IReadOnlyList<double> ClickOffsets(int count, double intervalSeconds)
    {
        if (count < 1) count = 1;
        if (double.IsNaN(intervalSeconds) || intervalSeconds < 0) intervalSeconds = 0;

        var offsets = new double[count];
        for (int i = 0; i < count; i++)
            offsets[i] = i * intervalSeconds;
        return offsets;
    }
}
