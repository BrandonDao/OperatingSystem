using System.Diagnostics;

namespace PrototypeOS.Memory;

public partial class BuddyAllocator
{
    [DebuggerDisplay("Start: {Start}, Size: {Size}")]
    public class FreeBlock(uint start, uint size, FreeBlock? next)
    {
        public uint Start { get; set; } = start;
        public uint Size { get; set; } = size;
        public FreeBlock? Next { get; set; } = next;

        public FreeBlock(uint start, uint size)
            : this(start, size, null) { }
    }
}
