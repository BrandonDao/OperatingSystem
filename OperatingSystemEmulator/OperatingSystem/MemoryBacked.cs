namespace OperatingSystem;

public abstract class MemoryBacked(Memory<byte> memory, int start, int length)
{
    protected Memory<byte> BackingMemory { get; } = memory.Slice(start, length);
}
