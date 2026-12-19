# ARCHITECTURE.md — Архітектура системи

## Загальний огляд
Система побудована за принципами **Clean Architecture** з чітким відокремленням низькорівневої взаємодії з ОС Windows (P/Invoke та `unsafe` код) від бізнес-логіки та інтерфейсу користувача.

## Шари та компоненти

1. **Domain (`WindowManager.Domain`):**
   - **Відповідальність:** Базові моделі та контракти, незалежні від WinAPI.
   - **Компоненти:**
     - `WindowHandle` (обгортка над `nint` / `HWND` з валідацією `IsValid`).
     - `WindowInfo` (заголовок, клас вікна, координати, розміри, стан).
     - `WindowVisibilityState` (enum: `Hide`, `ShowNormal`, `ShowMinimized`, `ShowMaximized`, `Restore`).
     - `IWindowService` — інтерфейс керування вікнами.
   - *Правило:* Не містить `DllImport` та `unsafe` коду.

2. **Infrastructure (`WindowManager.Infrastructure`):**
   - **Відповідальність:** Пряма взаємодія з `user32.dll`, маршалінг, робота з некерованою пам'яттю.
   - **Компоненти:**
     - `NativeMethods` (`internal static partial class`): оголошення функцій WinAPI (`FindWindow`, `MoveWindow`, `ShowWindow`, `PostMessage`, `SendMessage`) через `[DllImport]`.
     - `NativeConstants`: коди повідомлень (`WM_CLOSE = 0x0010`, `WM_SETTEXT = 0x000C`) та прапорці `SW_*`.
     - `UnsafeBufferHelper`: робота з закріпленими буферами (`fixed (char* ptr = ...)`) для передачі даних у `SendMessage`.
     - `Win32WindowService`: реалізація `IWindowService`, що перетворює Win32-помилки у типізовані винятки (`Win32Exception`).

3. **Application (`WindowManager.Application`):**
   - **Відповідальність:** Сценарії використання (Use Cases), валідація параметрів (перевірка координат, порожніх заголовків/класів).

4. **Presentation (`WindowManager.UI` / `WindowManager.Console`):**
   - **Відповідальність:** Взаємодія з користувачем (CLI або GUI), відображення списку/стану вікон та передача команд у шар `Application`.
   - **Composition root:** Реєструє `IWindowService` та UseCase-и у стандартному контейнері `Microsoft.Extensions.DependencyInjection` і отримує готові об'єкти з контейнера. Інші шари не створюють контейнер.

## Потік даних
`User -> Presentation (DI composition root) -> Application (Validation) -> Win32WindowService (unsafe/fixed) -> NativeMethods ([DllImport("user32.dll")]) -> Windows OS`
