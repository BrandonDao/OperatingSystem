
using HardwareEmulator;
using PrototypeOS.Memory;

namespace PrototypeOSTests;

public partial class BuddyAllocatorTests
{
    private const uint NullAddress = uint.MaxValue; // sentinel for "no memory"
    private const uint MinBlock = 2;
    private const uint MaxBlock = 32;

    private static BuddyAllocator MakeAllocator() =>
        new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);

    private static bool IsValidAddress(uint addr) =>
        addr is not NullAddress and < MaxBlock;


    private static bool RangesOverlap(uint startA, uint sizeA, uint startB, uint sizeB) =>
        startA < startB + sizeB && startB < startA + sizeA;
}
