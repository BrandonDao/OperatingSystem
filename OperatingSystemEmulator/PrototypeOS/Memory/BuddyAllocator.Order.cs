using System.Diagnostics;

namespace PrototypeOS.Memory;

public partial class BuddyAllocator
{
    [DebuggerDisplay("BlockSize: {BlockSize}")]
    class Order(ushort blockSize)
    {
        public ushort BlockSize { get; } = blockSize;
        public FreeBlock Sentinel { get; set; } = new FreeBlock(0, 0);
        public FreeBlock? Head { get => Sentinel.Next; set => Sentinel.Next = value; }
    }
}
