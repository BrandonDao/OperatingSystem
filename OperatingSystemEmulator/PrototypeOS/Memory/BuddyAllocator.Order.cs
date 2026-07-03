using System.Diagnostics;

namespace PrototypeOS.Memory;

public partial class BuddyAllocator
{
    [DebuggerDisplay("BlockSize: {BlockSize}")]
    class Order(uint blockSize)
    {
        public uint BlockSize { get; } = blockSize;

        // For each alloc/dealloc operation, the corresponding bit is flipped to indicate whether the block is free
        // or allocated. Upon freeing a block and flipping the bit, if the bit is 0 then the buddy must be free
        public byte BuddyBitmap { get; set; }
        public FreeBlock Sentinel { get; set; } = new FreeBlock(0, 0);
        public FreeBlock? Head { get => Sentinel.Next; set => Sentinel.Next = value; }

        public void FlipBuddyBit(uint address)
            => BuddyBitmap ^= (byte)(1 << (int)(address / (2 * BlockSize)));
        public bool IsBuddyFree(uint address)
            => (BuddyBitmap & (1 << (int)(address / (2 * BlockSize)))) == 0;

        public uint GetLeftmostAddress(uint address)
            => address & ~(BlockSize - 1);
    }
}
