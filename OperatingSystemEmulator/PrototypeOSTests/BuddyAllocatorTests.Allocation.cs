using HardwareEmulator.Paging;
using PrototypeOS.Memory;
using Xunit.Sdk;

namespace PrototypeOSTests;

public partial class BuddyAllocatorTests
{
    // -------------------------------------------------------------------------
    // Happy-path: exact power-of-two sizes
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_Order0_ReturnsValidAddress()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(2);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    [Fact]
    public void Allocate_Order1_ReturnsValidAddress()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(4);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    [Fact]
    public void Allocate_Order2_ReturnsValidAddress()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(8);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    [Fact]
    public void Allocate_Order3_ReturnsValidAddress()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(16);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    [Fact]
    public void Allocate_Order4_EntirePool_ReturnsValidAddress()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(32);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    // -------------------------------------------------------------------------
    // Rounding: non-power-of-two sizes must round up to the next order
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(1)]  // rounds up to order 0 (2 B)
    [InlineData(2)]  // exact order 0
    public void Allocate_SizesRoundingToOrder0_Succeed(uint size)
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(size);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    [Theory]
    [InlineData(3)]  // rounds up to order 1 (4 B)
    [InlineData(4)]  // exact order 1
    public void Allocate_SizesRoundingToOrder1_Succeed(uint size)
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(size);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    [Theory]
    [InlineData(5)]  // rounds up to order 2 (8 B)
    [InlineData(7)]
    [InlineData(8)]  // exact order 2
    public void Allocate_SizesRoundingToOrder2_Succeed(uint size)
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(size);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    [Theory]
    [InlineData(9)]  // rounds up to order 3 (16 B)
    [InlineData(15)]
    [InlineData(16)] // exact order 3
    public void Allocate_SizesRoundingToOrder3_Succeed(uint size)
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(size);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
    }

    [Theory]
    [InlineData(17)] // rounds up to order 4 (32 B)
    [InlineData(31)]
    [InlineData(32)] // exact order 4
    public void Allocate_SizesRoundingToOrder4_Succeed(uint size)
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(size);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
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
    public void Allocate_ReturnedAddress_IsAlignedToBlockSize(uint size, int expectedAlignment)
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(size);
        Assert.NotNull(page);
        Assert.True(IsValidAddress(page.Address));
        Assert.Equal(0, page.Address % expectedAlignment);
    }

    // -------------------------------------------------------------------------
    // Multiple allocations must not overlap
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_TwoOrder0Blocks_DoNotOverlap()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(2);
        Page? b = allocator.Allocate(2);

        Assert.NotNull(a);
        Assert.NotNull(b);

        Assert.True(IsValidAddress(a.Address));
        Assert.True(IsValidAddress(b.Address));
        Assert.NotEqual(a, b);

        // Ranges [a, a+2) and [b, b+2) must not overlap
        Assert.False(a.Address < b.Address + 2 && b.Address < a.Address + 2 && a != b,
            $"Blocks overlap: addr1={a}, addr2={b}");
    }

    [Fact]
    public void Allocate_TwoOrder1Blocks_DoNotOverlap()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(4);
        Page? b = allocator.Allocate(4);

        Assert.NotNull(a);
        Assert.NotNull(b);

        Assert.True(IsValidAddress(a.Address));
        Assert.True(IsValidAddress(b.Address));
        Assert.False(a.Address < b.Address + 4 && b.Address < a.Address + 4 && a != b,
            $"Blocks overlap: addr1={a}, addr2={b}");
    }

    [Fact]
    public void Allocate_MixedSizes_DoNotOverlap()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(8);  // takes upper or lower half
        Page? b = allocator.Allocate(4);  // fits in the remaining 8 B
        Page? c = allocator.Allocate(2);  // fits in the remaining 4 B

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotNull(c);

        Assert.True(IsValidAddress(a.Address));
        Assert.True(IsValidAddress(b.Address));
        Assert.True(IsValidAddress(c.Address));

        // None of the three ranges should overlap
        Assert.False(RangesOverlap(a.Address, 8, b.Address, 4), $"Blocks a and b overlap: {a}, {b}");
        Assert.False(RangesOverlap(a.Address, 8, c.Address, 2), $"Blocks a and c overlap: {a}, {c}");
        Assert.False(RangesOverlap(b.Address, 4, c.Address, 2), $"Blocks b and c overlap: {b}, {c}");
    }

    // -------------------------------------------------------------------------
    // Exhaustion: filling the pool must leave nothing left
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_AfterFullPool_ReturnsNullAddress()
    {
        BuddyAllocator allocator = MakeAllocator();
        allocator.Allocate(32); // consume the entire pool
        Page? page = allocator.Allocate(2);

        Assert.Null(page);
    }

    [Fact]
    public void Allocate_FillWith16Order0Blocks_ThenFails()
    {
        BuddyAllocator allocator = MakeAllocator();

        // 32 B / 2 B = 16 max order-0 blocks
        for (int i = 0; i < 16; i++)
        {
            Page? page = allocator.Allocate(2);

            Assert.NotNull(page);

            Assert.True(IsValidAddress(page.Address), $"Allocation {i + 1} of 16 failed unexpectedly");
        }

        Page? overflow = allocator.Allocate(2);
        Assert.Null(overflow);
    }

    [Fact]
    public void Allocate_FillWithOrder3ThenRequestOrder3_Fails()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(16); // first half
        Page? b = allocator.Allocate(16); // second half — pool now full
        Page? c = allocator.Allocate(16); // should fail

        Assert.NotNull(a);
        Assert.NotNull(b);

        Assert.True(IsValidAddress(a.Address));
        Assert.True(IsValidAddress(b.Address));
        Assert.Null(c);
    }

    // -------------------------------------------------------------------------
    // Edge / boundary cases
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_SizeZero_ReturnsNullAddress()
    {
        // Size 0 is meaningless; allocator should reject it
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(0);
        Assert.Null(page);
    }

    [Fact]
    public void Allocate_SizeExceedingMax_ReturnsNullAddress()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(33); // one byte over max order
        Assert.Null(page);
    }

    [Fact]
    public void Allocate_LargeSize_ReturnsNullAddress()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(1000);
        Assert.Null(page);
    }

    [Fact]
    public void Allocate_FreshAllocator_AddressIsWithinPoolBounds()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(8);

        Assert.NotNull(page);

        Assert.True(page.Address + 8 <= MaxBlock,
            $"Allocated block [{page.Address}, {page.Address + 8}) extends outside the pool [0, {MaxBlock})");
    }

    // -------------------------------------------------------------------------
    // Splitting: buddy blocks become available after a split
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_SplitIntoOrderWithExistingLowerBlock_InsertsInSortedOrder()
    {
        BuddyAllocator allocator = MakeAllocator();

        // Allocate two 4-byte buddies, then free only the first using the same
        // raw size it was requested with. That leaves a smaller-than-order free
        // block at address 0 in order 1 while the buddy remains allocated.
        Page? first = allocator.Allocate(3);
        Page? second = allocator.Allocate(4);

        Assert.NotNull(first);
        Assert.NotNull(second);

        allocator.Deallocate(first, 3);

        // The next 4-byte request must consult the undersized free block at 0,
        // split the next higher-order block, and insert the new pair after it.
        Page? third = allocator.Allocate(4);
        Page? fourth = allocator.Allocate(4);

        Assert.NotNull(third);
        Assert.NotNull(fourth);

        Assert.Equal(0U, first.Address);
        Assert.Equal(4U, second.Address);
        Assert.Equal(0U, third.Address);
        Assert.Equal(8U, fourth.Address);
    }

    [Fact]
    public void Allocate_SmallBlock_MakesBuddyAvailableAtSameOrder()
    {
        // Allocating 2 B forces the pool to split all the way down to order 0.
        // The buddy of the returned block must also be allocatable at order 0.
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(2);
        Page? b = allocator.Allocate(2); // should use the buddy, not split again

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Allocate_SmallBlock_LeavesBuddiesAtEveryOrder()
    {
        // One order-0 allocation splits the 32 B pool into:
        //   one 2 B block (returned)  +  one 2 B buddy
        //   +  one 4 B buddy  +  one 8 B buddy  +  one 16 B buddy
        // Each of those buddies must be independently allocatable.
        BuddyAllocator allocator = MakeAllocator();
        Page? small = allocator.Allocate(2);

        Page? buddy2 = allocator.Allocate(2);   // consumes the 2 B buddy
        Page? buddy4 = allocator.Allocate(4);   // consumes the 4 B buddy
        Page? buddy8 = allocator.Allocate(8);   // consumes the 8 B buddy
        Page? buddy16 = allocator.Allocate(16);  // consumes the 16 B buddy

        Assert.NotNull(small);
        Assert.NotNull(buddy2);
        Assert.NotNull(buddy4);
        Assert.NotNull(buddy8);
        Assert.NotNull(buddy16);

        // Pool is now completely exhausted
        Assert.Null(allocator.Allocate(2));
    }

    [Fact]
    public void Allocate_Order1Block_SplitsOnce_LeavesBuddyAt4B()
    {
        // A single 4 B request splits the 32 B pool once per level down to order 1.
        // The 4 B buddy must still be allocatable.
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(4);
        Page? b = allocator.Allocate(4); // buddy at the same level

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Allocate_Order2Block_SplitsOnce_LeavesBuddyAt8B()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(8);
        Page? b = allocator.Allocate(8);

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Allocate_Order3Block_SplitsOnce_LeavesBuddyAt16B()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(16);
        Page? b = allocator.Allocate(16);

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Allocate_BuddyAddresses_DifferByExactlyBlockSize()
    {
        // In a buddy system the two halves of a split block are always exactly
        // one block-size apart.  Check this for every order.
        foreach (uint blockSize in new uint[] { 2, 4, 8, 16 })
        {
            BuddyAllocator allocator = MakeAllocator();
            Page? a = allocator.Allocate(blockSize);
            Page? b = allocator.Allocate(blockSize);

            Assert.NotNull(a);
            Assert.NotNull(b);
            Assert.Equal(blockSize, (uint)Math.Abs(b.Address - a.Address));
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
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(2);
        Page? b = allocator.Allocate(2);
        Page? c = allocator.Allocate(2); // needs a second split at order 1

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotNull(c);
        Assert.True(new[] { a, b, c }.Distinct().Count() == 3, "All three addresses must be distinct");
    }

    [Fact]
    public void Allocate_TwoOrder1Blocks_ThenOrder0_TriggersDeepSplit()
    {
        // Two 4 B allocations consume the first 8 B.  A subsequent 2 B request
        // must split one of the remaining larger buddies (8 B or 16 B) to satisfy.
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(4);
        Page? b = allocator.Allocate(4);
        Page? c = allocator.Allocate(2);

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotNull(c);
    }

    // -------------------------------------------------------------------------
    // Mixed-size allocations filling the entire pool
    // -------------------------------------------------------------------------

    [Fact]
    public void Allocate_AllOrdersInDescendingSize_FillsPool()
    {
        // 16 + 8 + 4 + 2 + 2 = 32 B — exactly the pool size.
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(16);
        Page? b = allocator.Allocate(8);
        Page? c = allocator.Allocate(4);
        Page? d = allocator.Allocate(2);
        Page? e = allocator.Allocate(2);

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotNull(c);
        Assert.NotNull(d);
        Assert.NotNull(e);
        Assert.Null(allocator.Allocate(2)); // pool exhausted
    }

    [Fact]
    public void Allocate_AllOrdersInAscendingSize_FillsPool()
    {
        // 2 + 2 + 4 + 8 + 16 = 32 B
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(2);
        Page? b = allocator.Allocate(2);
        Page? c = allocator.Allocate(4);
        Page? d = allocator.Allocate(8);
        Page? e = allocator.Allocate(16);

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotNull(c);
        Assert.NotNull(d);
        Assert.NotNull(e);
        Assert.Null(allocator.Allocate(2));
    }

    [Fact]
    public void Allocate_MixedSizes_CoverEntirePool_NoGaps()
    {
        // Collect all allocated ranges and verify they tile [0, 32) perfectly:
        // no overlaps, no gaps.
        BuddyAllocator allocator = MakeAllocator();

        (Page? page, uint Size)[] allocations =
        [
            (allocator.Allocate(2),  2),
            (allocator.Allocate(2),  2),
            (allocator.Allocate(4),  4),
            (allocator.Allocate(8),  8),
            (allocator.Allocate(16), 16),
        ];

        foreach ((Page? page, uint _) in allocations)
        {
            Assert.NotNull(page);
        }

        // Sort by address and confirm contiguous coverage of [0, 32)
        (Page page, uint Size)[] sorted = [.. allocations.OrderBy(x => x.page!.Address)!];
        Assert.Equal(0U, sorted[0].page.Address); // starts at base

        for (int i = 0; i + 1 < sorted.Length; i++)
        {
            uint expectedNext = sorted[i].page.Address + sorted[i].Size;
            Assert.Equal(expectedNext, sorted[i + 1].page.Address);
        }

        uint end = sorted[^1].page.Address + sorted[^1].Size;
        Assert.Equal(32U, end); // ends at pool boundary
    }

    [Fact]
    public void Allocate_NonPowerOfTwo_MixedSizes_AllSucceed()
    {
        // Sizes that aren't powers of two must still round up and allocate without error.
        // 3→4, 5→8, 9→16 = 4+8+16 = 28 B consumed; a final 4 B should still fit.
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(3);   // rounds to 4
        Page? b = allocator.Allocate(5);   // rounds to 8
        Page? c = allocator.Allocate(9);   // rounds to 16
        Page? d = allocator.Allocate(4);   // 4 B still available

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotNull(c);
        Assert.NotNull(d);

        Assert.Null(allocator.Allocate(4)); // 32 B now fully used
    }
}
