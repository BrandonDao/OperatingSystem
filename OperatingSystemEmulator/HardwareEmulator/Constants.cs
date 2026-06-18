namespace HardwareEmulator;

public static class Constants
{
    public const int KernelStackSize = 32;
    public const int GPRCount = 32;

    /// <summary>
    /// Size of memory in 16-bit units (byte total is 2 * MemorySize)
    /// </summary>
    public const int MemorySize = 1024 / 2;
}
