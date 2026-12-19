using WindowManager.Domain;

namespace WindowManager.Application.UseCases;

public sealed class MinimizeWindowUseCase(IWindowService windowService)
{
    private readonly IWindowService _windowService = windowService
                                                     ?? throw new ArgumentNullException(nameof(windowService));

    public void Execute(WindowHandle window)
    {
        WindowUseCaseValidation.EnsureValidWindow(window);
        _windowService.SetVisibility(window, WindowVisibilityState.Minimize);
    }
}