# ROADMAP.md — План розвитку проєкту

## Етап 1: Налаштування проєкту та інфраструктури P/Invoke (MVP)
- [ ] Створення рішення на базі **C# / .NET 11 (`net11.0-windows`)** із розділенням на шари (`Domain`, `Application`, `Infrastructure`, `Console`).
- [ ] Увімкнення `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>` виключно в проєкті `WindowManager.Infrastructure`.
- [ ] Оголошення сигнатур `user32.dll` (`FindWindowW`, `MoveWindow`, `ShowWindow`, `PostMessageW`, `SendMessageW`) через `[DllImport]` з явними `EntryPoint`, `ExactSpelling`, `CharSet` та `SetLastError`.

## Етап 2: Реалізація базових операцій керування вікнами
- [ ] Реалізація пошуку вікна верхнього рівня за заголовком або класом (`FindWindowW`).
- [ ] Реалізація переміщення та зміни розмірів (`MoveWindow`).
- [ ] Реалізація приховування, відображення, згортання та відновлення (`ShowWindow` з прапорцями `SW_HIDE`, `SW_SHOW`, `SW_MINIMIZE`, `SW_RESTORE`).
- [ ] Реалізація асинхронного закриття вікна (`PostMessageW` + `WM_CLOSE`).
- [ ] Реалізація зміни заголовка вікна (`SendMessageW` + `WM_SETTEXT`) з використанням `unsafe`, вказівників (`char*`) та `fixed`.

## Етап 3: Надійність, тестування та UX
- [ ] Додавання обробки помилок Win32 (`Marshal.GetLastPInvokeError()`) та обмежень UIPI (`ERROR_ACCESS_DENIED`).
- [ ] Захист системних вікон Windows (`Progman`, `Shell_TrayWnd`) від закриття/приховування.
- [ ] Написання модульних та інтеграційних тестів (на прикладі тестового процесу/вікна).
- [ ] Оформлення інтерактивного меню користувача (CLI) для зручного тестування всіх функцій.

## Етап 4: Розширення функціональності (Backlog)
- [ ] Отримання списку всіх відкритих вікон верхнього рівня через `EnumWindows`.
- [ ] Додавання таймауту при зміні заголовка (`SendMessageTimeoutW`) для захисту від «завислих» процесів.
