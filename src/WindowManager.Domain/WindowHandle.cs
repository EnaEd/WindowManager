namespace WindowManager.Domain;

public readonly record struct WindowHandle(nint Value)
{
    public bool IsValid => Value != nint.Zero;

    public override string ToString() => $"0x{(nuint)Value:X}";
}