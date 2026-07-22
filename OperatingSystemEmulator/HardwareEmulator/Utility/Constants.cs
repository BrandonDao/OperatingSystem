namespace HardwareEmulator.Utility;

public static class Constants
{
    public const int InstructionSize = 4;

    public const int GPRCount = 32;
}

public static class Config
{
    public const int PageSize = 1 << 12; // 4KB
    public const int MemorySize = 1 << 30; // 1GB
    public const int PageCount = MemorySize / PageSize;

    // public const ushort KSpaceSize = MemorySize / 2;
    // public const ushort KSpaceBaseAddress = MemorySize - KSpaceSize;
    // public const ushort KStackSize = 16;


    // public const ushort USpaceSize = MemorySize / 2;
    // public const ushort USpaceBaseAddress = 0;
}

