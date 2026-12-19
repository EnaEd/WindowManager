using WindowManager.Domain;

namespace WindowManager.Application.UseCases;

public sealed class FindWindowUseCase(IWindowService windowService)
{
    private readonly IWindowService _windowService = windowService
                                                     ?? throw new ArgumentNullException(nameof(windowService));

    public WindowHandle Execute(string? className, string? windowTitle)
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
}