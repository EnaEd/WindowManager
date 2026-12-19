namespace WindowManager.Infrastructure.Native;

internal static class NativeConstants
{
    internal const uint WmClose = 0x0010;
    internal const uint WmSetText = 0x000C;

    internal const int SwHide = 0;
    internal const int SwShowNormal = 1;
    internal const int SwShow = 5;
    internal const int SwMinimize = 6;
    internal const int SwRestore = 9;

    internal const string ProgramManagerClassName = "Progman";
    internal const string TaskbarClassName = "Shell_TrayWnd";
}