using System.Text.Json;
using System.Text.Json.Serialization;

namespace MouseTimer.Core;

/// <summary>
/// Преобразование настроек в JSON и обратно. Вынесено отдельно от файлового ввода-вывода,
/// чтобы сериализацию можно было проверять юнит-тестами без обращения к диску.
/// </summary>
public static class SettingsSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                // человекочитаемый config.json — можно править руками
        PropertyNameCaseInsensitive = true,  // терпим к регистру ключей при ручной правке
        Converters = { new JsonStringEnumConverter() }, // ClickButton как "Left", а не как число
    };

    /// <summary>Сериализовать настройки в JSON-строку.</summary>
    public static string ToJson(AppSettings settings)
        => JsonSerializer.Serialize(settings, Options);

    /// <summary>
    /// Разобрать настройки из JSON. При null/пустой/битой строке возвращает настройки
    /// по умолчанию. Результат всегда нормализован (значения в допустимых рамках).
    /// </summary>
    public static AppSettings FromJson(string? json)
    {
        AppSettings settings;
        if (string.IsNullOrWhiteSpace(json))
        {
            settings = new AppSettings();
        }
        else
        {
            try
            {
                settings = JsonSerializer.Deserialize<AppSettings>(json, Options) ?? new AppSettings();
            }
            catch (JsonException)
            {
                // Битый JSON (например, после неудачной ручной правки) — откатываемся к
                // умолчаниям, а не падаем. Лучше потерять настройки, чем не запуститься.
                settings = new AppSettings();
            }
        }

        settings.Normalize();
        return settings;
    }
}
