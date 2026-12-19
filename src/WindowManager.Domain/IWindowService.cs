namespace WindowManager.Domain;

public interface IWindowService
{
    WindowHandle FindWindow(string? className, string? windowTitle);

    void MoveWindow(WindowHandle window, int x, int y, int width, int height);

    void SetVisibility(WindowHandle window, WindowVisibilityState state);

    void CloseWindow(WindowHandle window);

    void SetWindowTitle(WindowHandle window, string newTitle);
}