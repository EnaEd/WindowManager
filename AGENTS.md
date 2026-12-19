# AGENTS.md — Обов'язкові правила роботи для ШІ-агентів

## Контекст проєкту
- **Стек:** C# 14 / .NET 11 (`net11.0-windows`), WinAPI (P/Invoke), `unsafe` memory management.
- **Призначення:** Програма для керування вікнами верхнього рівня (Top-Level Windows) у Windows.
- **Компіляція:** У файлі `.csproj` обов'язково увімкнено `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`.

## Обов'язкові інструкції для ШІ
1. **Перед генерацією коду** вивчи `ARCHITECTURE.md`, `CODING_STANDARDS.md`, `PROJECT_STRUCTURE.md` та `REQUIREMENTS.md`.
2. **Використовуй `[DllImport]`:** За технічними вимогами проєкту для викликів WinAPI використовуй класичний `[DllImport]` (не `[LibraryImport]`), явно вказуючи `EntryPoint`, `ExactSpelling`, `CharSet` та `SetLastError`.
3. **Робота з пам'яттю:** Для передачі текстових буферів (наприклад, у `SendMessage` з `WM_SETTEXT`) використовуй `unsafe`, вказівники (`char*` / `nint`) та конструкцію `fixed` замість неявного маршалінгу рядків там, де це передбачено архітектурою.
4. **Обробка помилок WinAPI:** Після кожного виклику WinAPI з `SetLastError = true` перевіряй результат та викликай `Marshal.GetLastWin32Error()` / `Marshal.GetLastPInvokeError()` у разі збою.
5. **Ізоляція P/Invoke:** Заборонено викликати методи `user32.dll` напряму з UI або бізнес-логіки. Усі нативні сигнатури мають бути ізольовані в шарі `Native` (`Infrastructure`).
6. **Без сторонніх бібліотек:** Не додавай NuGet-пакети без явного запиту. Використовуй стандартну бібліотеку .NET 11 та WinAPI.
