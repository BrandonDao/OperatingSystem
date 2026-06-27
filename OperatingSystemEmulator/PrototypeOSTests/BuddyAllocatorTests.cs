using HardwareEmulator;
using HardwareEmulator.Utility.DebugLoggers;
using PrototypeOS.Memory;

namespace PrototypeOSTests;

// Assumptions:
//   - Class: BuddyAllocator, fresh 32-byte pool on construction
//   - Orders: 0=2B, 1=4B, 2=8B, 3=16B, 4=32B  (5 orders total)
//   - Allocate(ushort size) returns ushort address into the pool
//   - Invalid/failed allocation returns ushort.MaxValue
//   - Adjust NullAddress and any exception assertions to match your actual API

public class BuddyAllocatorTests
{
    private class DummyLogOutput : ILogOutput
    {
        private readonly List<DebugLog> logs = [];
        public void Log(DebugLog log) => logs.Add(log);
    }

    private const ushort NullAddress = ushort.MaxValue; // sentinel for "no memory"

    private const ushort MinBlock = 2;
    private const ushort MaxBlock = 32;

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    private static bool IsValidAddress(ushort addr) =>
        addr is not NullAddress and < MaxBlock;

    // -------------------------------------------------------------------------
    // Happy-path: exact power-of-two sizes
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_Order0_ReturnsValidAddress()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(2);
        Assert.True(IsValidAddress(addr));
    }

    [Fact]
    public void Allocate_Order1_ReturnsValidAddress()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(4);
        Assert.True(IsValidAddress(addr));
    }

    [Fact]
    public void Allocate_Order2_ReturnsValidAddress()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(8);
        Assert.True(IsValidAddress(addr));
    }

    [Fact]
    public void Allocate_Order3_ReturnsValidAddress()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(16);
        Assert.True(IsValidAddress(addr));
    }

    [Fact]
    public void Allocate_Order4_EntirePool_ReturnsValidAddress()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(32);
        Assert.True(IsValidAddress(addr));
    }

    // -------------------------------------------------------------------------
    // Rounding: non-power-of-two sizes must round up to the next order
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1)]  // rounds up to order 0 (2 B)
    [InlineData(2)]  // exact order 0
    public void Allocate_SizesRoundingToOrder0_Succeed(ushort size)
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(size);
        Assert.True(IsValidAddress(addr));
    }

    [Theory]
    [InlineData(3)]  // rounds up to order 1 (4 B)
    [InlineData(4)]  // exact order 1
    public void Allocate_SizesRoundingToOrder1_Succeed(ushort size)
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(size);
        Assert.True(IsValidAddress(addr));
    }

    [Theory]
    [InlineData(5)]  // rounds up to order 2 (8 B)
    [InlineData(7)]
    [InlineData(8)]  // exact order 2
    public void Allocate_SizesRoundingToOrder2_Succeed(ushort size)
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(size);
        Assert.True(IsValidAddress(addr));
    }

    [Theory]
    [InlineData(9)]  // rounds up to order 3 (16 B)
    [InlineData(15)]
    [InlineData(16)] // exact order 3
    public void Allocate_SizesRoundingToOrder3_Succeed(ushort size)
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(size);
        Assert.True(IsValidAddress(addr));
    }

    [Theory]
    [InlineData(17)] // rounds up to order 4 (32 B)
    [InlineData(31)]
    [InlineData(32)] // exact order 4
    public void Allocate_SizesRoundingToOrder4_Succeed(ushort size)
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(size);
        Assert.True(IsValidAddress(addr));
    }

    // -------------------------------------------------------------------------
    // Addresses must be aligned to their block size
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(2, 2)]
    [InlineData(4, 4)]
    [InlineData(8, 8)]
    [InlineData(16, 16)]
    [InlineData(32, 32)]
    public void Allocate_ReturnedAddress_IsAlignedToBlockSize(ushort size, int expectedAlignment)
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(size);
        Assert.True(IsValidAddress(addr));
        Assert.Equal(0, addr % expectedAlignment);
    }

    // -------------------------------------------------------------------------
    // Multiple allocations must not overlap
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_TwoOrder0Blocks_DoNotOverlap()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(2);
        ushort b = allocator.Allocate(2);

        Assert.True(IsValidAddress(a));
        Assert.True(IsValidAddress(b));
        Assert.NotEqual(a, b);

        // Ranges [a, a+2) and [b, b+2) must not overlap
        Assert.False(a < b + 2 && b < a + 2 && a != b,
            $"Blocks overlap: addr1={a}, addr2={b}");
    }

    [Fact]
    public void Allocate_TwoOrder1Blocks_DoNotOverlap()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(4);
        ushort b = allocator.Allocate(4);

        Assert.True(IsValidAddress(a));
        Assert.True(IsValidAddress(b));
        Assert.False(a < b + 4 && b < a + 4 && a != b,
            $"Blocks overlap: addr1={a}, addr2={b}");
    }

    [Fact]
    public void Allocate_MixedSizes_DoNotOverlap()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(8);  // takes upper or lower half
        ushort b = allocator.Allocate(4);  // fits in the remaining 8 B
        ushort c = allocator.Allocate(2);  // fits in the remaining 4 B

        Assert.True(IsValidAddress(a));
        Assert.True(IsValidAddress(b));
        Assert.True(IsValidAddress(c));

        // None of the three ranges should overlap
        Assert.False(RangesOverlap(a, 8, b, 4), $"Blocks a and b overlap: {a}, {b}");
        Assert.False(RangesOverlap(a, 8, c, 2), $"Blocks a and c overlap: {a}, {c}");
        Assert.False(RangesOverlap(b, 4, c, 2), $"Blocks b and c overlap: {b}, {c}");
    }

    // -------------------------------------------------------------------------
    // Exhaustion: filling the pool must leave nothing left
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_AfterFullPool_ReturnsNullAddress()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        allocator.Allocate(32); // consume the entire pool
        ushort addr = allocator.Allocate(2);
        Assert.Equal(NullAddress, addr);
    }

    [Fact]
    public void Allocate_FillWith16Order0Blocks_ThenFails()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);

        // 32 B / 2 B = 16 max order-0 blocks
        for (int i = 0; i < 16; i++)
        {
            ushort addr = allocator.Allocate(2);
            Assert.True(IsValidAddress(addr), $"Allocation {i + 1} of 16 failed unexpectedly");
        }

        ushort overflow = allocator.Allocate(2);
        Assert.Equal(NullAddress, overflow);
    }

    [Fact]
    public void Allocate_FillWithOrder3ThenRequestOrder3_Fails()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(16); // first half
        ushort b = allocator.Allocate(16); // second half — pool now full
        ushort c = allocator.Allocate(16); // should fail

        Assert.True(IsValidAddress(a));
        Assert.True(IsValidAddress(b));
        Assert.Equal(NullAddress, c);
    }

    // -------------------------------------------------------------------------
    // Edge / boundary cases
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_SizeZero_ReturnsNullAddress()
    {
        // Size 0 is meaningless; allocator should reject it
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(0);
        Assert.Equal(NullAddress, addr);
    }

    [Fact]
    public void Allocate_SizeExceedingMax_ReturnsNullAddress()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(33); // one byte over max order
        Assert.Equal(NullAddress, addr);
    }

    [Fact]
    public void Allocate_LargeSize_ReturnsNullAddress()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(1000);
        Assert.Equal(NullAddress, addr);
    }

    [Fact]
    public void Allocate_FreshAllocator_AddressIsWithinPoolBounds()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort addr = allocator.Allocate(8);
        Assert.True(addr + 8 <= MaxBlock,
            $"Allocated block [{addr}, {addr + 8}) extends outside the pool [0, {MaxBlock})");
    }

    // -------------------------------------------------------------------------
    // Splitting: buddy blocks become available after a split
    // -------------------------------------------------------------------------
 
    [Fact]
    public void Allocate_SmallBlock_MakesBuddyAvailableAtSameOrder()
    {
        // Allocating 2 B forces the pool to split all the way down to order 0.
        // The buddy of the returned block must also be allocatable at order 0.
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(2);
        ushort b = allocator.Allocate(2); // should use the buddy, not split again
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(a, b);
    }
 
    [Fact]
    public void Allocate_SmallBlock_LeavesBuddiesAtEveryOrder()
    {
        // One order-0 allocation splits the 32 B pool into:
        //   one 2 B block (returned)  +  one 2 B buddy
        //   +  one 4 B buddy  +  one 8 B buddy  +  one 16 B buddy
        // Each of those buddies must be independently allocatable.
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort small = allocator.Allocate(2);
 
        ushort buddy2  = allocator.Allocate(2);   // consumes the 2 B buddy
        ushort buddy4  = allocator.Allocate(4);   // consumes the 4 B buddy
        ushort buddy8  = allocator.Allocate(8);   // consumes the 8 B buddy
        ushort buddy16 = allocator.Allocate(16);  // consumes the 16 B buddy
 
        Assert.NotEqual(NullAddress, small);
        Assert.NotEqual(NullAddress, buddy2);
        Assert.NotEqual(NullAddress, buddy4);
        Assert.NotEqual(NullAddress, buddy8);
        Assert.NotEqual(NullAddress, buddy16);
 
        // Pool is now completely exhausted
        Assert.Equal(NullAddress, allocator.Allocate(2));
    }
 
    [Fact]
    public void Allocate_Order1Block_SplitsOnce_LeavesBuddyAt4B()
    {
        // A single 4 B request splits the 32 B pool once per level down to order 1.
        // The 4 B buddy must still be allocatable.
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(4);
        ushort b = allocator.Allocate(4); // buddy at the same level
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(a, b);
    }
 
    [Fact]
    public void Allocate_Order2Block_SplitsOnce_LeavesBuddyAt8B()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(8);
        ushort b = allocator.Allocate(8);
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(a, b);
    }
 
    [Fact]
    public void Allocate_Order3Block_SplitsOnce_LeavesBuddyAt16B()
    {
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(16);
        ushort b = allocator.Allocate(16);
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(a, b);
    }
 
    [Fact]
    public void Allocate_BuddyAddresses_DifferByExactlyBlockSize()
    {
        // In a buddy system the two halves of a split block are always exactly
        // one block-size apart.  Check this for every order.
        foreach (ushort blockSize in new ushort[] { 2, 4, 8, 16 })
        {
            BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
            ushort a = allocator.Allocate(blockSize);
            ushort b = allocator.Allocate(blockSize);
 
            Assert.NotEqual(NullAddress, a);
            Assert.NotEqual(NullAddress, b);
            Assert.Equal(blockSize, (ushort)Math.Abs(b - a));
        }
    }
 
    // -------------------------------------------------------------------------
    // Splitting: second-level splits when first buddy is taken
    // -------------------------------------------------------------------------
 
    [Fact]
    public void Allocate_ThreeOrder0Blocks_RequiresTwoSplitsAtOrder0()
    {
        // Block 1 & 2 consume the first pair of 2 B buddies produced by the initial
        // cascade of splits.  Block 3 must trigger a fresh split of the next free
        // 4 B buddy to satisfy the request.
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(2);
        ushort b = allocator.Allocate(2);
        ushort c = allocator.Allocate(2); // needs a second split at order 1
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(NullAddress, c);
        Assert.True(new[] { a, b, c }.Distinct().Count() == 3, "All three addresses must be distinct");
    }
 
    [Fact]
    public void Allocate_TwoOrder1Blocks_ThenOrder0_TriggersDeepSplit()
    {
        // Two 4 B allocations consume the first 8 B.  A subsequent 2 B request
        // must split one of the remaining larger buddies (8 B or 16 B) to satisfy.
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(4);
        ushort b = allocator.Allocate(4);
        ushort c = allocator.Allocate(2);
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(NullAddress, c);
    }
 
    // -------------------------------------------------------------------------
    // Mixed-size allocations filling the entire pool
    // -------------------------------------------------------------------------
 
    [Fact]
    public void Allocate_AllOrdersInDescendingSize_FillsPool()
    {
        // 16 + 8 + 4 + 2 + 2 = 32 B — exactly the pool size.
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(16);
        ushort b = allocator.Allocate(8);
        ushort c = allocator.Allocate(4);
        ushort d = allocator.Allocate(2);
        ushort e = allocator.Allocate(2);
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(NullAddress, c);
        Assert.NotEqual(NullAddress, d);
        Assert.NotEqual(NullAddress, e);
        Assert.Equal(NullAddress, allocator.Allocate(2)); // pool exhausted
    }
 
    [Fact]
    public void Allocate_AllOrdersInAscendingSize_FillsPool()
    {
        // 2 + 2 + 4 + 8 + 16 = 32 B
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(2);
        ushort b = allocator.Allocate(2);
        ushort c = allocator.Allocate(4);
        ushort d = allocator.Allocate(8);
        ushort e = allocator.Allocate(16);
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(NullAddress, c);
        Assert.NotEqual(NullAddress, d);
        Assert.NotEqual(NullAddress, e);
        Assert.Equal(NullAddress, allocator.Allocate(2));
    }
 
    [Fact]
    public void Allocate_MixedSizes_CoverEntirePool_NoGaps()
    {
        // Collect all allocated ranges and verify they tile [0, 32) perfectly:
        // no overlaps, no gaps.
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);

        (ushort Addr, ushort Size)[] allocations =
        [
            (allocator.Allocate(2),  2),
            (allocator.Allocate(2),  2),
            (allocator.Allocate(4),  4),
            (allocator.Allocate(8),  8),
            (allocator.Allocate(16), 16),
        ];
 
        foreach ((ushort addr, ushort _) in allocations)
        {
            Assert.NotEqual(NullAddress, addr);
        }

        // Sort by address and confirm contiguous coverage of [0, 32)
        (ushort Addr, ushort Size)[] sorted = [.. allocations.OrderBy(x => x.Addr)];
        Assert.Equal(0, sorted[0].Addr); // starts at base
 
        for (int i = 0; i + 1 < sorted.Length; i++)
        {
            ushort expectedNext = (ushort)(sorted[i].Addr + sorted[i].Size);
            Assert.Equal(expectedNext, sorted[i + 1].Addr);
        }
 
        ushort end = (ushort)(sorted[^1].Addr + sorted[^1].Size);
        Assert.Equal(32, end); // ends at pool boundary
    }
 
    [Fact]
    public void Allocate_NonPowerOfTwo_MixedSizes_AllSucceed()
    {
        // Sizes that aren't powers of two must still round up and allocate without error.
        // 3→4, 5→8, 9→16 = 4+8+16 = 28 B consumed; a final 4 B should still fit.
        BuddyAllocator allocator = new(new Hardware(new DummyLogOutput()), orderCount: 5, MinBlock);
        ushort a = allocator.Allocate(3);   // rounds to 4
        ushort b = allocator.Allocate(5);   // rounds to 8
        ushort c = allocator.Allocate(9);   // rounds to 16
        ushort d = allocator.Allocate(4);   // 4 B still available
 
        Assert.NotEqual(NullAddress, a);
        Assert.NotEqual(NullAddress, b);
        Assert.NotEqual(NullAddress, c);
        Assert.NotEqual(NullAddress, d);
 
        Assert.Equal(NullAddress, allocator.Allocate(4)); // 32 B now fully used
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    private static bool RangesOverlap(int startA, int sizeA, int startB, int sizeB) =>
        startA < startB + sizeB && startB < startA + sizeA;
}