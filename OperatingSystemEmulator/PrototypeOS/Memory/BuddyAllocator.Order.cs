using System.Diagnostics;

namespace PrototypeOS.Memory;

public partial class BuddyAllocator
{
    [DebuggerDisplay("BlockSize: {BlockSize}")]
    class Order(ushort blockSize)
    {
        public ushort BlockSize { get; } = blockSize;
        
        // For each alloc/dealloc operation, the corresponding bit is flipped to indicate whether the block is free
        // or allocated. Upon freeing a block and flipping the bit, if the bit is 0 then the buddy must be free
        public byte BuddyBitmap { get; set; }
        public FreeBlock Sentinel { get; set; } = new FreeBlock(0, 0);
        public FreeBlock? Head { get => Sentinel.Next; set => Sentinel.Next = value; }

        public void FlipBuddyBit(ushort address)
            => BuddyBitmap ^= (byte)(1 << (address / (2 * BlockSize)));

        public void ClearBuddyBit(ushort address)
            => BuddyBitmap &= (byte)~(1 << (address / (2 * BlockSize)));

        public bool IsBuddyFree(ushort address)
            => (BuddyBitmap & (1 << (address / (2 * BlockSize)))) == 0;

        public ushort GetLeftmostAddress(ushort address)
            => (ushort)(address & ~(BlockSize - 1));
    }
}
