using Microsoft.Extensions.DependencyInjection;
using WindowManager.Application.UseCases;
using WindowManager.Domain;
using WindowManager.Infrastructure.Services;

namespace WindowManager.ConsoleApp;

internal static class Program
{
    private static void Main()
    {
        IServiceProvider serviceProvider = ConfigureServices();
        using IDisposable serviceProviderLifetime = (IDisposable)serviceProvider;
        FindWindowUseCase findWindowUseCase = serviceProvider.GetRequiredService<FindWindowUseCase>();
        MoveWindowUseCase moveWindowUseCase = serviceProvider.GetRequiredService<MoveWindowUseCase>();
        HideWindowUseCase hideWindowUseCase = serviceProvider.GetRequiredService<HideWindowUseCase>();
        ShowWindowUseCase showWindowUseCase = serviceProvider.GetRequiredService<ShowWindowUseCase>();
        MinimizeWindowUseCase minimizeWindowUseCase = serviceProvider.GetRequiredService<MinimizeWindowUseCase>();
        RestoreWindowUseCase restoreWindowUseCase = serviceProvider.GetRequiredService<RestoreWindowUseCase>();
        CloseWindowUseCase closeWindowUseCase = serviceProvider.GetRequiredService<CloseWindowUseCase>();
        SetWindowTitleUseCase setWindowTitleUseCase = serviceProvider.GetRequiredService<SetWindowTitleUseCase>();
        WindowHandle selectedWindow = default;

        while (true)
        {
            PrintMenu(selectedWindow);
            Console.Write("Оберіть дію: ");
            string? choice = Console.ReadLine();

            if (choice is null || choice == "0")
            {
                return;
            }

            try
            {
                switch (choice)
                {
                    case "1":
                        selectedWindow = FindWindow(findWindowUseCase);
                        Console.WriteLine(selectedWindow.IsValid
                            ? $"Знайдено вікно: {selectedWindow}"
                            : "Вікно не знайдено.");
                        break;
                    case "2":
                        MoveWindow(moveWindowUseCase, selectedWindow);
                        break;
                    case "3":
                        ChangeVisibility(selectedWindow, hideWindowUseCase.Execute, "Вікно приховано.");
                        break;
                    case "4":
                        ChangeVisibility(selectedWindow, showWindowUseCase.Execute, "Вікно відображено.");
                        break;
                    case "5":
                        ChangeVisibility(selectedWindow, minimizeWindowUseCase.Execute, "Вікно згорнуто.");
                        break;
                    case "6":
                        ChangeVisibility(selectedWindow, restoreWindowUseCase.Execute, "Вікно відновлено.");
                        break;
                    case "7":
                        if (TryGetSelectedWindow(selectedWindow, out WindowHandle closeTarget))
                        {
                            closeWindowUseCase.Execute(closeTarget);
                            selectedWindow = default;
                            Console.WriteLine("Надіслано запит на закриття вікна.");
                        }

                        break;
                    case "8":
                        SetWindowTitle(setWindowTitleUseCase, selectedWindow);
                        break;
                    default:
                        Console.WriteLine("Невідома команда.");
                        break;
                }
            }
            catch (WindowOperationException exception) when (exception.ErrorCode == 5)
            {
                Console.WriteLine("Доступ заборонено Windows (UIPI). Для керування цим вікном запустіть програму з правами адміністратора.");
            }
            catch (WindowOperationException exception)
            {
                Console.WriteLine($"Помилка Win32 під час операції «{exception.OperationName}»: код {exception.ErrorCode}.");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine($"Некоректні дані: {exception.Message}");
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(exception.Message);
            }

            Console.WriteLine();
        }
    }

    private static IServiceProvider ConfigureServices()
    {
        return new ServiceCollection()
            .AddSingleton<IWindowService, Win32WindowService>()
            .AddTransient<FindWindowUseCase>()
            .AddTransient<MoveWindowUseCase>()
            .AddTransient<HideWindowUseCase>()
            .AddTransient<ShowWindowUseCase>()
            .AddTransient<MinimizeWindowUseCase>()
            .AddTransient<RestoreWindowUseCase>()
            .AddTransient<CloseWindowUseCase>()
            .AddTransient<SetWindowTitleUseCase>()
            .BuildServiceProvider();
    }

    private static void PrintMenu(WindowHandle selectedWindow)
    {
        Console.WriteLine("=== Керування вікнами Windows ===");
        Console.WriteLine(selectedWindow.IsValid
            ? $"Поточне вікно: {selectedWindow}"
            : "Поточне вікно не вибране.");
        Console.WriteLine("1. Знайти вікно за заголовком та/або класом");
        Console.WriteLine("2. Перемістити / змінити розмір");
        Console.WriteLine("3. Приховати");
        Console.WriteLine("4. Показати");
        Console.WriteLine("5. Згорнути");
        Console.WriteLine("6. Відновити");
        Console.WriteLine("7. Закрити");
        Console.WriteLine("8. Змінити заголовок");
        Console.WriteLine("0. Вийти");
    }

    private static WindowHandle FindWindow(FindWindowUseCase useCase)
    {
        Console.Write("Точний заголовок (Enter — пропустити): ");
        string? title = ReadOptionalLine();
        Console.Write("Назва класу (Enter — пропустити): ");
        string? className = ReadOptionalLine();

        return useCase.Execute(className, title);
    }

    private static string? ReadOptionalLine()
    {
        string? value = Console.ReadLine();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static void MoveWindow(MoveWindowUseCase useCase, WindowHandle selectedWindow)
    {
        if (!TryGetSelectedWindow(selectedWindow, out WindowHandle target) ||
            !TryReadInteger("X: ", out int x) ||
            !TryReadInteger("Y: ", out int y) ||
            !TryReadInteger("Ширина: ", out int width) ||
            !TryReadInteger("Висота: ", out int height))
        {
            return;
        }

        useCase.Execute(target, x, y, width, height);
        Console.WriteLine("Позицію та розмір вікна змінено.");
    }

    private static void ChangeVisibility(
        WindowHandle selectedWindow,
        Action<WindowHandle> execute,
        string successMessage)
    {
        if (TryGetSelectedWindow(selectedWindow, out WindowHandle target))
        {
            execute(target);
            Console.WriteLine(successMessage);
        }
    }

    private static void SetWindowTitle(SetWindowTitleUseCase useCase, WindowHandle selectedWindow)
    {
        if (!TryGetSelectedWindow(selectedWindow, out WindowHandle target))
        {
            return;
        }

        Console.Write("Новий заголовок (можна залишити порожнім): ");
        string newTitle = Console.ReadLine() ?? string.Empty;
        useCase.Execute(target, newTitle);
        Console.WriteLine("Заголовок змінено.");
    }

    private static bool TryGetSelectedWindow(WindowHandle selectedWindow, out WindowHandle target)
    {
        target = selectedWindow;
        if (target.IsValid)
        {
            return true;
        }

        Console.WriteLine("Спочатку знайдіть вікно за допомогою команди 1.");
        return false;
    }

    private static bool TryReadInteger(string prompt, out int value)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out value))
        {
            return true;
        }

        Console.WriteLine("Введіть ціле число.");
        return false;
    }
}