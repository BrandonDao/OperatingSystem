namespace HardwareEmulator.Utility;

public static class MemoryAccessExtensions
{
    public static byte ReadI8(this Memory<byte> memory, int relativeAddress)
        => memory.Span[relativeAddress];

    public static void WriteI8(this Memory<byte> memory, int relativeAddress, byte value)
        => memory.Span[relativeAddress] = value;

    public static ushort ReadI16(this Memory<byte> memory, int relativeAddress)
        => (ushort)((memory.Span[relativeAddress] << 8) | memory.Span[relativeAddress + 1]);

    public static void WriteI16(this Memory<byte> memory, int relativeAddress, ushort value)
    {
        memory.Span[relativeAddress] = (byte)((value >> 8) & 0xFF);
        memory.Span[relativeAddress + 1] = (byte)(value & 0xFF);
    }
}
