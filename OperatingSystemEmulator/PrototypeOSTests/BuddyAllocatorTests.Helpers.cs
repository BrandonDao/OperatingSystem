
using HardwareEmulator;
using PrototypeOS.Memory;

namespace PrototypeOSTests;

public partial class BuddyAllocatorTests
{
    private const ushort NullAddress = ushort.MaxValue; // sentinel for "no memory"
    private const ushort MinBlock = 2;
    private const ushort MaxBlock = 32;

    private static BuddyAllocator MakeAllocator() =>
        new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);

    private static bool IsValidAddress(ushort addr) =>
        addr is not NullAddress and < MaxBlock;


    private static bool RangesOverlap(int startA, int sizeA, int startB, int sizeB) =>
        startA < startB + sizeB && startB < startA + sizeA;
}
