using WindowManager.Domain;

namespace WindowManager.Application;

public sealed class WindowManagementUseCases(IWindowService windowService)
{
    private const int MaximumWindowTitleLength = 32_767;
    private readonly IWindowService _windowService = windowService 
                                                     ?? throw new ArgumentNullException(nameof(windowService));

    public WindowHandle FindWindow(string? className, string? windowTitle)
    {
        if (string.IsNullOrWhiteSpace(className))
        {
            className = null;
        }

        if (string.IsNullOrWhiteSpace(windowTitle))
        {
            windowTitle = null;
        }

        if (className is null && windowTitle is null)
        {
            throw new ArgumentException("Specify a window title, a class name, or both.");
        }

        return _windowService.FindWindow(className, windowTitle);
    }

    public void MoveWindow(WindowHandle window, int x, int y, int width, int height)
    {
        EnsureValidWindow(window);

        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be greater than zero.");
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than zero.");
        }

        _windowService.MoveWindow(window, x, y, width, height);
    }

    public void SetVisibility(WindowHandle window, WindowVisibilityState state)
    {
        EnsureValidWindow(window);

        if (!Enum.IsDefined(state))
        {
            throw new ArgumentOutOfRangeException(nameof(state));
        }

        _windowService.SetVisibility(window, state);
    }

    public void CloseWindow(WindowHandle window)
    {
        EnsureValidWindow(window);
        _windowService.CloseWindow(window);
    }

    public void SetWindowTitle(WindowHandle window, string newTitle)
    {
        EnsureValidWindow(window);
        ArgumentNullException.ThrowIfNull(newTitle);

        if (newTitle.Length > MaximumWindowTitleLength)
        {
            throw new ArgumentException($"The title cannot exceed {MaximumWindowTitleLength} characters.", nameof(newTitle));
        }

        _windowService.SetWindowTitle(window, newTitle);
    }

    private static void EnsureValidWindow(WindowHandle window)
    {
        if (!window.IsValid)
        {
            throw new ArgumentException("A valid window handle is required.", nameof(window));
        }
    }
}