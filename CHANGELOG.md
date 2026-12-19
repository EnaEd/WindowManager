# CHANGELOG.md — Історія змін програмного продукту

Формат базується на [Keep a Changelog](https://keepachangelog.com/uk/1.0.0/), версіонування відповідає [Semantic Versioning](https://semver.org/).

## [Unreleased]
### Added
- Базова проєктна документація, адаптована під C# / .NET 11 та WinAPI (`user32.dll`).
- CLI-застосунок і шари Domain, Application та Infrastructure для пошуку й керування вікнами через WinAPI.
- Явні Unicode `[DllImport]` сигнатури, обробка помилок Win32 та безпечна передача заголовка через `unsafe`/`fixed`.

### Changed
- Сценарії керування вікнами розділено на окремі UseCase-класи в `WindowManager.Application/UseCases`.
- Реєстрацію сервісу та UseCase-ів перенесено до DI-контейнера в composition root консольного застосунку.

## [0.1.0] - 2026-12-19
### Added
- Архітектурні правила та стандарти роботи з `[DllImport]` (`EntryPoint`, `ExactSpelling`, `CharSet`, `SetLastError`).
- Специфікація безпечної роботи з пам'яттю (`unsafe`, `char*`, `fixed`) для передачі текстових буферів у `SendMessageW` (`WM_SETTEXT`).
- Функціональні та нефункціональні вимоги до керування вікнами верхнього рівня (пошук, переміщення, зміна розміру, приховування, згортання, відновлення, закриття, зміна заголовка).
