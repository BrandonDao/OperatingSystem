namespace HardwareEmulator.Utility;

public static class MemoryAccessExtensions
{
    public static byte ReadI8(this Memory<byte> memory, int relativeAddress)
        => memory.Span[relativeAddress];

    public static void WriteI8(this Memory<byte> memory, int relativeAddress, byte value)
        => memory.Span[relativeAddress] = value;

    public static ushort ReadI16(this Memory<byte> memory, int relativeAddress)
        => (ushort)((memory.Span[relativeAddress + 1] << 8) | memory.Span[relativeAddress]);

    public static void WriteI16(this Memory<byte> memory, int relativeAddress, ushort value)
    {
        memory.Span[relativeAddress + 1] = (byte)((value >> 8) & 0xFF);
        memory.Span[relativeAddress] = (byte)(value & 0xFF);
    }

    public static uint ReadI32(this Memory<byte> memory, int relativeAddress)
        => (uint)((memory.Span[relativeAddress + 3] << 24)
        | (memory.Span[relativeAddress + 2] << 16)
        | (memory.Span[relativeAddress + 1] << 8)
        | memory.Span[relativeAddress]);
    public static void WriteI32(this Memory<byte> memory, int relativeAddress, uint value)
    {
        memory.Span[relativeAddress + 3] = (byte)((value >> 24) & 0xFF);
        memory.Span[relativeAddress + 2] = (byte)((value >> 16) & 0xFF);
        memory.Span[relativeAddress + 1] = (byte)((value >> 8) & 0xFF);
        memory.Span[relativeAddress] = (byte)(value & 0xFF);
    }
}
