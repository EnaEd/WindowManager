namespace WindowManager.Domain;

public sealed class WindowOperationException : Exception
{
    public WindowOperationException(string operationName, int errorCode)
        : base($"The Win32 operation '{operationName}' failed with error {errorCode}.")
    {
        OperationName = operationName;
        ErrorCode = errorCode;
    }

    public string OperationName { get; }

    public int ErrorCode { get; }
}