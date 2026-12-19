# PROJECT_STRUCTURE.md — Структура каталогів

```text
├── docs/                           # Проєктна документація (цей набір .md файлів)
├── src/
│   ├── WindowManager.Domain/
│   │   ├── Entities/
│   │   │   └── WindowInfo.cs       # Модель даних вікна
│   │   ├── Enums/
│   │   │   └── ShowWindowCommand.cs # Команди SW_HIDE, SW_MINIMIZE, SW_RESTORE тощо
│   │   ├── Exceptions/
│   │   │   └── WindowOperationException.cs
│   │   └── Interfaces/
│   │       └── IWindowService.cs   # Контракт керування вікнами
│   ├── WindowManager.Infrastructure/
│   │   ├── Native/
│   │   │   ├── NativeConstants.cs  # WM_CLOSE, WM_SETTEXT, SW_*
│   │   │   └── NativeMethods.cs    # [DllImport("user32.dll")] декларації
│   │   └── Services/
│   │       └── Win32WindowService.cs # Реалізація з використанням unsafe та fixed
│   ├── WindowManager.Application/
│   │   └── UseCases/               # Сценарії пошуку, переміщення, зміни заголовка
│   └── WindowManager.Console/      # Точка входу (Program.cs), інтерфейс користувача
├── tests/
│   └── WindowManager.UnitTests/    # Модульні тести (xUnit / NUnit)
├── WindowManager.slnx              # Рішення .NET 11
├── AGENTS.md
└── README.md
```

## Правила розміщення файлів
- **Один файл — один тип:** Кожен клас, інтерфейс чи enum зберігається в окремому файлі з ідентичною назвою.
- **Ізоляція `unsafe`:** Усі файли, що містять ключове слово `unsafe`, знаходяться виключно в проєкті `WindowManager.Infrastructure`. Інші збірки не повинні мати `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`.
