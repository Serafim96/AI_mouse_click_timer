# STATE — текущее состояние проекта
> Читать **первым** при возобновлении работы. Короткий снимок: что решено / что готово /
> что в работе / что дальше. Подробности — в `WORKLOG.md` и `DECISIONS.md`.

**Обновлено:** 2026-06-24
**Фаза:** ГОТОВО. Сценарий проверен пользователем («всё отлично работает»), self-contained
`.exe` собран, проект **запушен на GitHub**: https://github.com/Serafim96/AI_mouse_click_timer
Возможные доработки — по запросу пользователя.

## Решено (зафиксировано с пользователем)
- Стек: **C# / WinForms / .NET 8** (`net8.0-windows`). Готовый продукт — **self-contained
  single-file `.exe`**. Сторонних NuGet-пакетов в приложении нет (только BCL + P/Invoke); тесты — xUnit.
- Подтверждение клика: **вспышка (белый fade) + звук**.
- Доп. функции: **отсчёт 3-2-1**, **отмена по Esc**, **запоминание точки/таймера**, **режим серии**.
- **Масштаб цифр отсчёта настраивается** (под 2K/4K); приложение DPI-aware.

## Окружение
- Установлен **.NET 8 SDK 8.0.422** (`C:\Program Files\dotnet`), runtime .NET 8 тоже есть.
- Сборка `dotnet build` и `dotnet test` проходят (1 дымовой тест зелёный).

## Готово
- [x] git-репозиторий (ветка `main`), `.gitignore` (.NET), `.gitattributes`
- [x] `README.md`, `Permissions.md`
- [x] Журналы `docs/STATE.md` / `WORKLOG.md` / `DECISIONS.md`
- [x] `.claude/settings.json` (правила доступа). **Заблокирован от изменений ассистентом** (deny на Task.md и сам settings.json).
- [x] Solution `MouseTimer.sln` + 3 проекта: `Core` (логика), `App` (WinForms+Win32), `Tests` (xUnit)
- [x] **`MouseTimer.Core`**: `AppSettings` (+`Normalize`/`Validate`), `ClickPoint`, `ClickButton`,
      `CountdownProgress` (математика отсчёта), `SeriesPlan`, `SettingsSerializer`/`SettingsFile`. **37 тестов.**
- [x] **`Native`**: `MouseClicker` (SetCursorPos+SendInput), `Sound` (winmm). Плумбинг проверен.
- [x] **`UI`**: `CaptureOverlayForm` (выбор точки), `CountdownOverlayForm` (отсчёт, масштаб цифр),
      `FlashOverlayForm` (вспышка, click-through), `MainForm` (оркестрация, пресеты, серия, Esc, config).
- [x] Приложение запускается (`MouseTimer.exe`), стартовых ошибок нет.
- [x] Коммиты по ходу

## В работе
- Ничего. Проект завершён и опубликован. (При желании — Release-ассет с `.exe` на GitHub.)

## Готовый .exe
- Собран **self-contained single-file**: `dist\MouseTimer.exe` (~68 МБ), проверен — запускается
  в одиночку из любой папки, без установленного .NET. `dist/` в `.gitignore` (в git не коммитим).
- Команда сборки — в README. Для пуша на GitHub exe планируется как Release-ассет (обсудить).

## Дальше (план разработки)
1. ✅ `MouseTimer.Core` + юнит-тесты. **СДЕЛАНО.**
2. ✅ `Native`: инжекция клика (`SendInput`) и звук. **СДЕЛАНО.**
3. ✅ `UI`: окно, пресеты 3/5/10 + своё, экранный отсчёт, серия, `Esc`, масштаб, `config.json`. **СДЕЛАНО.**
4. ⏳ Интерактивная проверка (с пользователем): выбор точки, отсчёт, реальный клик, вспышка/звук, отмена.
5. Финал: сборка self-contained `.exe` (докачка рантайм-паков — с подтверждением),
   пуш на GitHub. (Блокировка `settings.json` уже выполнена.)

## Открытые вопросы к пользователю (на потом)
- URL GitHub-репозитория + приватный/публичный (нужно на финальном пуше).
- Подтверждение докачки рантайм-паков NuGet при первой публикации `.exe`.
- Тип клика по умолчанию (предполагается одиночный левый).
