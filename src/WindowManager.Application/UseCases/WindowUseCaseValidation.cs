using WindowManager.Domain;

namespace WindowManager.Application.UseCases;

internal static class WindowUseCaseValidation
{
    internal static void EnsureValidWindow(WindowHandle window)
    {
        if (!window.IsValid)
        {
            throw new ArgumentException("A valid window handle is required.", nameof(window));
        }
    }
}