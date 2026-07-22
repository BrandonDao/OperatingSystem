
using HardwareEmulator;
using HardwareEmulator.Paging;
using PrototypeOS.Memory;

namespace PrototypeOSTests;

internal class DummyOperatingSystem : IOperatingSystem
{
    internal const int PageSize = 1;
    internal const int PageCount = 32;

    public Hardware Hardware { get; } = new Hardware(new DummyLogOutput());
    public Page[] MemMap { get; } = new Page[PageCount];

    public DummyOperatingSystem()
    {
        for (uint i = 0; i < PageCount; i++)
        {
            MemMap[i] = new Page(i * PageSize);
        }
    }


    public static IOperatingSystem Create(Hardware hardware) => new DummyOperatingSystem();

    public void Boot() => throw new NotImplementedException();
    public void HandleException() => throw new NotImplementedException();
}

public partial class BuddyAllocatorTests
{
    private const uint MinBlock = 2;
    private const uint MaxBlock = 32;

    private static BuddyAllocator MakeAllocator()
    {
        Page.Size = DummyOperatingSystem.PageSize;
        return new(new DummyOperatingSystem(), orderCount: 5, MinBlock);
    }

    private static bool IsValidAddress(uint addr) =>
        addr is < MaxBlock;


    private static bool RangesOverlap(uint startA, uint sizeA, uint startB, uint sizeB) =>
        startA < startB + sizeB && startB < startA + sizeA;
}
