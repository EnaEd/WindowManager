using WindowManager.Domain;

namespace WindowManager.Application.UseCases;

public sealed class MoveWindowUseCase(IWindowService windowService)
{
    private readonly IWindowService _windowService = windowService
                                                     ?? throw new ArgumentNullException(nameof(windowService));

    public void Execute(WindowHandle window, int x, int y, int width, int height)
    {
        WindowUseCaseValidation.EnsureValidWindow(window);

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
}