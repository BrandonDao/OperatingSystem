namespace OperatingSystem;

public abstract class MemoryBacked(ushort[] memory, int start, int length)
{
    protected Memory<ushort> BackingMemory { get; } = new(memory, start, length);
}
