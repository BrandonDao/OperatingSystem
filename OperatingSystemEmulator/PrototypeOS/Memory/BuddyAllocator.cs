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

    private const uint NullAddress = uint.MaxValue;

    readonly BuddyAllocatorDebugLogger debugLogger;
    readonly uint minBlockSize;
    readonly uint maxBlockSize;
    readonly Order[] orders;

    /// <param name="memory">The memory to be managed</param>
    /// <param name="orderCount">Number of orders</param>
    /// <param name="minBlockSize">Minimum block size (measured in bytes)</param>
    public BuddyAllocator(Hardware hardware, int orderCount, uint minBlockSize)
    {
        debugLogger = new BuddyAllocatorDebugLogger(hardware);

        this.minBlockSize = minBlockSize;
        maxBlockSize = minBlockSize << (orderCount - 1);
        orders = new Order[orderCount];

        for (int i = 0; i < orderCount; i++)
        {
            orders[i] = new Order(blockSize: minBlockSize << i);
        }
        orders[^1].Head = new FreeBlock(0, maxBlockSize);
    }

    /// <summary>
    /// Allocates a block of memory of the specified size.
    /// </summary>
    /// <param name="size">The size of the block to allocate.</param>
    /// <returns>The address of the allocated block, or uint.MaxValue if allocation fails.</returns>
    /// <exception cref="OutOfMemoryException"></exception>
    public uint Allocate(uint size)
    {
        if (size == 0)
        {
            debugLogger.Log("Alloc Failed: requested size is zero");
            return NullAddress;
        }
        if (size > maxBlockSize)
        {
            debugLogger.Log($"Alloc Failed: requested size ({size}) is larger than the max block size ({maxBlockSize})");
            return NullAddress;
        }

        uint targetOrderIdx = GetOrderIndex(size);
        uint orderIdx = targetOrderIdx;


        FreeBlock? head = orders[orderIdx].Head; // local for Head to ensure compiler nullability checks work as intended
        while (head is null || head.Size < size)
        {
            orderIdx++;
            if (orderIdx >= orders.Length)
            {
                debugLogger.Log($"Alloc Failed: requested size ({size}) is too large");
                return NullAddress;
            }
            // update local head
            head = orders[orderIdx].Head;
        }

        while (orderIdx > targetOrderIdx)
        {
            uint splitSize = orders[orderIdx].BlockSize / 2;
            uint leftStart = head.Start;
            uint rightStart = leftStart + splitSize;

            orders[orderIdx].Head = head.Next;
            orders[orderIdx].FlipBuddyBit(leftStart);

            // go down an order
            orderIdx--;
            FreeBlock newRightBlock = new(rightStart, splitSize);
            FreeBlock newLeftBlock = new(leftStart, splitSize, newRightBlock);

            // find where to add the newly-split blocks
            FreeBlock current = orders[orderIdx].Sentinel;
            while (current.Next is not null && current.Next.Start < newLeftBlock.Start)
            {
                current = current.Next;
            }
            // split
            newRightBlock.Next = current.Next;
            current.Next = newLeftBlock;

            // head should REALLY be non-null because we just split
            head = orders[orderIdx].Head!;
        }

        FreeBlock allocatedBlock = head;

        orders[orderIdx].Head = allocatedBlock.Next;
        orders[orderIdx].FlipBuddyBit(allocatedBlock.Start);

        debugLogger.Log($"Allocated block (Size {allocatedBlock.Size} @ 0x{allocatedBlock.Start:X4})");
        return allocatedBlock.Start;
    }

    public void Deallocate(uint address, uint size)
    {
        uint orderIdx = GetOrderIndex(size);
        Order order = orders[orderIdx];
        order.FlipBuddyBit(address);

        bool merged = false;

        while (orderIdx < orders.Length - 1 && order.IsBuddyFree(address))
        {
            merged = true;

            // Merge with buddy into a higher order
            uint buddyAddress = address ^ order.BlockSize;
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

        if (!merged)
        {
            FreeBlock freedBlock = new(address, size, next: order.Head);
            order.Head = freedBlock;
        }
    }

    private uint GetOrderIndex(uint size)
    {
        if (size <= minBlockSize)
        {
            return 0;
        }

        uint blockSize = minBlockSize;
        uint order = 0;
        while (blockSize < size)
        {
            blockSize <<= 1;
            order++;
        }
        return order;
    }
}
