namespace HardwareEmulator.Utility;

public static class Constants
{
    public const int InstructionSize = 4;

    public const int GPRCount = 32;

    public const int MemorySize = 1 << 11; // 2KB
    public const ushort KSpaceSize = MemorySize / 2;
    public const ushort KSpaceBaseAddress = MemorySize - KSpaceSize;
    public const ushort KStackSize = 16;


    public const ushort USpaceSize = MemorySize / 2;
    public const ushort USpaceBaseAddress = 0;
}
