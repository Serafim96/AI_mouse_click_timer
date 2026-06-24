namespace MouseTimer.Core;

/// <summary>
/// Загрузка/сохранение настроек в файл. Тонкая обёртка над <see cref="SettingsSerializer"/>:
/// вся «умная» логика (разбор, нормализация, устойчивость к мусору) — в сериализаторе,
/// который покрыт тестами; здесь только работа с диском.
/// </summary>
public static class SettingsFile
{
    /// <summary>
    /// Загрузить настройки из файла. Если файла нет или он нечитаем — вернуть умолчания:
    /// приложение должно стартовать всегда, даже при проблемах с config.json.
    /// </summary>
    public static AppSettings Load(string path)
    {
        try
        {
            if (!File.Exists(path)) return SettingsSerializer.FromJson(null);
            return SettingsSerializer.FromJson(File.ReadAllText(path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return SettingsSerializer.FromJson(null);
        }
    }

    /// <summary>Сохранить настройки в файл (создаёт каталог при необходимости).</summary>
    public static void Save(string path, AppSettings settings)
    {
        var dir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(path, SettingsSerializer.ToJson(settings));
    }
}
