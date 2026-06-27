using HardwareEmulator;
using HardwareEmulator.Utility.DebugLoggers;

namespace PrototypeOS.Memory;

public partial class BuddyAllocator : IAllocator
{
    public class BuddyAllocatorDebugLogger(Hardware hardware)
        : DebugLogger(hardware, hardware.DebugLogOutput)
    {
        public override void Log(string message) => base.Log(source: "BuddyAllocator", message);
    }

    readonly BuddyAllocatorDebugLogger debugLogger;
    readonly ushort minBlockSize;
    readonly ushort maxBlockSize;
    readonly Order[] orders;

    /// <param name="memory">The memory to be managed</param>
    /// <param name="orderCount">Number of orders</param>
    /// <param name="minBlockSize">Minimum block size (measured in bytes)</param>
    public BuddyAllocator(Hardware hardware, int orderCount, ushort minBlockSize)
    {
        debugLogger = new BuddyAllocatorDebugLogger(hardware);

        this.minBlockSize = minBlockSize;
        maxBlockSize = (ushort)(minBlockSize << (orderCount - 1));
        orders = new Order[orderCount];

        for (int i = 0; i < orderCount; i++)
        {
            orders[i] = new Order(blockSize: (ushort)(minBlockSize << i));
        }
        orders[^1].Head = new FreeBlock(0, maxBlockSize);
    }

    /// <summary>
    /// Allocates a block of memory of the specified size.
    /// </summary>
    /// <param name="size">The size of the block to allocate.</param>
    /// <returns>The address of the allocated block, or ushort.MaxValue if allocation fails.</returns>
    /// <exception cref="OutOfMemoryException"></exception>
    public ushort Allocate(ushort size)
    {
        if (size == 0)
        {
            debugLogger.Log("Alloc Failed: requested size is zero");
            return ushort.MaxValue;
        }
        if (size > maxBlockSize)
        {
            debugLogger.Log($"Alloc Failed: requested size ({size}) is larger than the max block size ({maxBlockSize})");
            return ushort.MaxValue;
        }

        ushort targetOrderIdx = GetOrderIndex(size);
        ushort orderIdx = targetOrderIdx;

        while (orders[orderIdx].Head is null || orders[orderIdx].Head.Size < size)
        {
            orderIdx++;
            if (orderIdx >= orders.Length)
            {
                debugLogger.Log($"Alloc Failed: requested size ({size}) is too large");
                return ushort.MaxValue;
            }
        }

        while (orderIdx > targetOrderIdx)
        {
            ushort splitSize = (ushort)(orders[orderIdx].BlockSize / 2);
            ushort leftStart = orders[orderIdx].Head.Start;
            ushort rightStart = (ushort)(leftStart + splitSize);

            orders[orderIdx].Head = orders[orderIdx].Head.Next;
            orders[orderIdx].FlipBuddyBit(leftStart);

            // go down an order
            orderIdx--;
            FreeBlock newRightBlock = new(rightStart, splitSize);
            FreeBlock newLeftBlock = new(leftStart, splitSize, newRightBlock);
            // orders[orderIdx].FlipBuddyBit(newLeftBlock.Start);

            FreeBlock? oldSentinel = orders[orderIdx].Sentinel;

            FreeBlock current = oldSentinel;
            while (current.Next is not null && current.Next.Start < newLeftBlock.Start)
            {
                current = current.Next;
            }
            newRightBlock.Next = current.Next;
            current.Next = newLeftBlock;
        }

        FreeBlock allocatedBlock = orders[orderIdx].Head
            ?? throw new OutOfMemoryException("No free blocks available (There's a bug if this is reached)");

        orders[orderIdx].Head = orders[orderIdx].Head.Next;
        orders[orderIdx].FlipBuddyBit(allocatedBlock.Start);

        debugLogger.Log($"Allocated block (Size {allocatedBlock.Size} @ 0x{allocatedBlock.Start:X4})");
        return allocatedBlock.Start;
    }

    public void Deallocate(ushort address, ushort size)
    {
        ushort orderIdx = GetOrderIndex(size);
        Order order = orders[orderIdx];
        order.FlipBuddyBit(address);

        bool merged = false;

        while (orderIdx < orders.Length - 1 && order.IsBuddyFree(address))
        {
            merged = true;

            // Merge with buddy into a higher order
            ushort buddyAddress = (ushort)(address ^ order.BlockSize);
            FreeBlock beforeBuddy = order.Sentinel;

            while (beforeBuddy.Next is not null && beforeBuddy.Next.Start < buddyAddress)
            {
                beforeBuddy = beforeBuddy.Next;
            }
            beforeBuddy.Next = beforeBuddy.Next?.Next;

            // move up an order
            orderIdx++;
            order = orders[orderIdx];
            FreeBlock mergedBlock = new(order.GetLeftmostAddress(address), order.BlockSize, order.Head);
            order.Head = mergedBlock;
            order.FlipBuddyBit(mergedBlock.Start);
        }
        
        if(!merged)
        {
            FreeBlock freedBlock = new(address, size, next: order.Head);
            order.Head = freedBlock;
        }
    }

    private ushort GetOrderIndex(ushort size)
    {
        if (size <= minBlockSize)
        {
            return 0;
        }

        ushort blockSize = minBlockSize;
        ushort order = 0;
        while (blockSize < size)
        {
            blockSize <<= 1;
            order++;
        }
        return order;
    }
}
