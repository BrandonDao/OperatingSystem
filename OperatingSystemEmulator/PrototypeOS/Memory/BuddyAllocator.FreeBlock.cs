using System.Diagnostics;

namespace PrototypeOS.Memory;

public partial class BuddyAllocator
{
    [DebuggerDisplay("Start: {Start}, Size: {Size}")]
    public class FreeBlock(ushort start, ushort size, FreeBlock? next)
    {
        public ushort Start { get; set; } = start;
        public ushort Size { get; set; } = size;
        public FreeBlock? Next { get; set; } = next;

        public FreeBlock(ushort start, ushort size)
            : this(start, size, null) { }
    }
}
