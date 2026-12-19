using System.Runtime.InteropServices;
using WindowManager.Domain;
using WindowManager.Infrastructure.Native;

namespace WindowManager.Infrastructure.Services;

public sealed class Win32WindowService : IWindowService
{
    public WindowHandle FindWindow(string? className, string? windowTitle) =>
        new(NativeMethods.FindWindow(className, windowTitle));

    public void MoveWindow(WindowHandle window, int x, int y, int width, int height)
    {
        EnsureValidWindow(window);

        bool succeeded = NativeMethods.MoveWindow(window.Value, x, y, width, height, bRepaint: true);
        EnsureSuccess(succeeded, nameof(MoveWindow));
    }

    public void SetVisibility(WindowHandle window, WindowVisibilityState state)
    {
        EnsureValidWindow(window);

        if (state == WindowVisibilityState.Hide)
        {
            EnsureNotCriticalSystemWindow(window);
        }

        int command = state switch
        {
            WindowVisibilityState.Hide => NativeConstants.SwHide,
            WindowVisibilityState.ShowNormal => NativeConstants.SwShowNormal,
            WindowVisibilityState.Minimize => NativeConstants.SwMinimize,
            WindowVisibilityState.Restore => NativeConstants.SwRestore,
            _ => throw new ArgumentOutOfRangeException(nameof(state))
        };

        // ShowWindow returns the window's previous visibility, not an operation status.
        _ = NativeMethods.ShowWindow(window.Value, command);
    }

    public void CloseWindow(WindowHandle window)
    {
        EnsureValidWindow(window);
        EnsureNotCriticalSystemWindow(window);

        bool succeeded = NativeMethods.PostMessage(window.Value, NativeConstants.WmClose, 0, nint.Zero);
        EnsureSuccess(succeeded, nameof(CloseWindow));
    }

    public void SetWindowTitle(WindowHandle window, string newTitle)
    {
        EnsureValidWindow(window);
        ArgumentNullException.ThrowIfNull(newTitle);

        nint result = SendWindowTitle(window.Value, newTitle);
        EnsureSuccess(result != nint.Zero, nameof(SetWindowTitle));
    }

    private static void EnsureValidWindow(WindowHandle window)
    {
        if (!window.IsValid)
        {
            throw new ArgumentException("A valid window handle is required.", nameof(window));
        }
    }

    private static void EnsureNotCriticalSystemWindow(WindowHandle window)
    {
        if (IsSystemWindow(window, NativeConstants.ProgramManagerClassName) ||
            IsSystemWindow(window, NativeConstants.TaskbarClassName))
        {
            throw new InvalidOperationException("Hiding or closing the Windows desktop and taskbar is blocked.");
        }
    }

    private static bool IsSystemWindow(WindowHandle window, string className) =>
        NativeMethods.FindWindow(className, null) == window.Value;

    private static void EnsureSuccess(bool succeeded, string operationName)
    {
        if (!succeeded)
        {
            int errorCode = Marshal.GetLastPInvokeError();
            throw new WindowOperationException(operationName, errorCode);
        }
    }

    /// <summary>
    /// Pins the UTF-16 title while the synchronous WM_SETTEXT call copies it, avoiding an
    /// intermediate marshalled string and ensuring the garbage collector cannot move it.
    /// The pointer is never retained after this method returns.
    /// </summary>
    private static unsafe nint SendWindowTitle(nint window, string newTitle)
    {
        if (newTitle.Length == 0)
        {
            char* emptyTitle = stackalloc char[1];
            *emptyTitle = '\0';
            return NativeMethods.SendMessage(window, NativeConstants.WmSetText, 0, (nint)emptyTitle);
        }

        fixed (char* titlePointer = newTitle)
        {
            if (titlePointer is null)
            {
                throw new ArgumentException("The title buffer cannot be null.", nameof(newTitle));
            }

            return NativeMethods.SendMessage(window, NativeConstants.WmSetText, 0, (nint)titlePointer);
        }
    }
}