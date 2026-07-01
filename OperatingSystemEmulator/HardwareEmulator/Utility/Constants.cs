namespace HardwareEmulator.Utility;

public static class Constants
{
    public const int InstructionSize = 4;

    public const int GPRCount = 32;
}

public static class Config
{
    public const int PageSize = 1 << 11; // 2KB
    public const int MemorySize = 1 << 20; // 1MB
    public const int PageCount = MemorySize / PageSize; // 512 pages (max 4 bytes per PTE to fit in a page)
    
    // public const ushort KSpaceSize = MemorySize / 2;
    // public const ushort KSpaceBaseAddress = MemorySize - KSpaceSize;
    // public const ushort KStackSize = 16;


    // public const ushort USpaceSize = MemorySize / 2;
    // public const ushort USpaceBaseAddress = 0;
}
