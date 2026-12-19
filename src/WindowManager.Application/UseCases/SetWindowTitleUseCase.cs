using WindowManager.Domain;

namespace WindowManager.Application.UseCases;

public sealed class SetWindowTitleUseCase(IWindowService windowService)
{
    private const int MaximumWindowTitleLength = 32_767;
    private readonly IWindowService _windowService = windowService
                                                     ?? throw new ArgumentNullException(nameof(windowService));

    public void Execute(WindowHandle window, string newTitle)
    {
        WindowUseCaseValidation.EnsureValidWindow(window);
        ArgumentNullException.ThrowIfNull(newTitle);

        if (newTitle.Length > MaximumWindowTitleLength)
        {
            throw new ArgumentException($"The title cannot exceed {MaximumWindowTitleLength} characters.", nameof(newTitle));
        }

        _windowService.SetWindowTitle(window, newTitle);
    }
}