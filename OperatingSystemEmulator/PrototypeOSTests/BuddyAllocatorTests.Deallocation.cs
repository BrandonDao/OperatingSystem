using HardwareEmulator.Paging;
using PrototypeOS.Memory;

namespace PrototypeOSTests;

public partial class BuddyAllocatorTests
{
    // -------------------------------------------------------------------------
    // Basic deallocation: freed block becomes re-allocatable
    // -------------------------------------------------------------------------

    [Fact]
    public void Deallocate_FreedBlock_CanBeReallocated()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(2);

        Assert.NotNull(page);

        allocator.Deallocate(page, 2);

        Page? page2 = allocator.Allocate(2);
        Assert.NotNull(page2);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void Deallocate_ExactOrderSizes_CanBeReallocatedAtSameOrder(uint size)
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(size);
        Assert.NotNull(page);

        allocator.Deallocate(page, size);

        Page? page2 = allocator.Allocate(size);
        Assert.NotNull(page2);
    }

    [Fact]
    public void Deallocate_EntirePool_CanReallocateEntirePool()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(32);
        Assert.NotNull(page);

        allocator.Deallocate(page, 32);

        Page? page2 = allocator.Allocate(32);
        Assert.NotNull(page2);
    }

    [Fact]
    public void Deallocate_NonPowerOfTwoSize_CanBeReallocated()
    {
        // The caller tracks whatever size they passed to Allocate, including
        // non-power-of-two values.  Deallocate must round up the same way.
        BuddyAllocator allocator = MakeAllocator();
        Page? page = allocator.Allocate(5); // rounded to 8 internally
        Assert.NotNull(page);

        allocator.Deallocate(page, 5); // same raw size handed back

        Page? page2 = allocator.Allocate(8);
        Assert.NotNull(page2);
    }

    // -------------------------------------------------------------------------
    // Coalescing: buddy pairs must merge after both are freed
    // -------------------------------------------------------------------------

    [Fact]
    public void Deallocate_BothOrder0Buddies_CoalesceIntoOrder1Block()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(2);
        Page? b = allocator.Allocate(2); // buddy of a

        Assert.NotNull(a);
        Assert.NotNull(b);

        // Consume the rest of the pool so only a 4 B gap would satisfy a 4 B request
        Page? rest = allocator.Allocate(4);
        Assert.NotNull(rest);

        allocator.Allocate(8);
        allocator.Allocate(16);

        // Free rest so a coalesced [a,b] is the only candidate for a 4 B request
        allocator.Deallocate(rest, 4);

        // Free both buddies — they should coalesce into the 4 B block
        allocator.Deallocate(a, 2);
        allocator.Deallocate(b, 2);

        Page? merged = allocator.Allocate(4);
        Assert.NotNull(merged);
    }

    [Fact]
    public void Deallocate_BuddiesFreedInReverseOrder_StillCoalesce()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(2);
        Page? b = allocator.Allocate(2);

        Assert.NotNull(a);
        Assert.NotNull(b);

        Page? rest = allocator.Allocate(4);

        Assert.NotNull(rest);

        allocator.Allocate(8);
        allocator.Allocate(16);
        allocator.Deallocate(rest, 4);

        // Free in reverse order (b before a)
        allocator.Deallocate(b, 2);
        allocator.Deallocate(a, 2);

        Page? merged = allocator.Allocate(4);
        Assert.NotNull(merged);
    }

    [Fact]
    public void Deallocate_BothOrder1Buddies_CoalesceIntoOrder2Block()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(4);
        Page? b = allocator.Allocate(4);

        Assert.NotNull(a);
        Assert.NotNull(b);

        Page? rest = allocator.Allocate(8);

        Assert.NotNull(rest);

        allocator.Allocate(16);
        allocator.Deallocate(rest, 8);

        allocator.Deallocate(a, 4);
        allocator.Deallocate(b, 4);

        Page? merged = allocator.Allocate(8);
        Assert.NotNull(merged);
    }

    [Fact]
    public void Deallocate_BothOrder2Buddies_CoalesceIntoOrder3Block()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(8);
        Page? b = allocator.Allocate(8);

        Assert.NotNull(a);
        Assert.NotNull(b);

        allocator.Allocate(16);

        allocator.Deallocate(a, 8);
        allocator.Deallocate(b, 8);

        Page? merged = allocator.Allocate(16);
        Assert.NotNull(merged);
    }

    [Fact]
    public void Deallocate_BothOrder3Buddies_CoalesceIntoFullPool()
    {
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(16);
        Page? b = allocator.Allocate(16);

        Assert.NotNull(a);
        Assert.NotNull(b);

        allocator.Deallocate(a, 16);
        allocator.Deallocate(b, 16);

        // The two 16 B halves should merge back into a single 32 B block
        Page? merged = allocator.Allocate(32);
        Assert.NotNull(merged);
    }

    [Fact]
    public void Deallocate_NonBuddyBlock_DoesNotMergePrematurely()
    {
        // Freeing only one block of a buddy pair must NOT produce a larger block.
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(16);
        Page? b = allocator.Allocate(16); // buddy of a — keep it allocated

        Assert.NotNull(a);
        Assert.NotNull(b);

        allocator.Deallocate(a, 16);

        // Only 16 B is free; a 32 B request must fail
        Page? shouldFail = allocator.Allocate(32);
        Assert.Null(shouldFail);

        // But a 16 B request must succeed (the freed block is still there)
        Page? ok = allocator.Allocate(16);
        Assert.NotNull(ok);

        _ = b; // keep b "in use" — suppress unused-variable warning
    }

    [Fact]
    public void Deallocate_AllSmallBlocks_FullyCoalesceToMaxOrder()
    {
        // Fill the pool with sixteen 2 B blocks, free them all, then verify the
        // allocator has coalesced everything back into a single 32 B block.
        BuddyAllocator allocator = MakeAllocator();
        Page[] addresses = new Page[16];
        for (int i = 0; i < 16; i++)
        {
            Page? temp = allocator.Allocate(2);
            Assert.NotNull(temp);
            addresses[i] = temp;
        }

        foreach (Page? page in addresses)
        {
            allocator.Deallocate(page!, 2);
        }

        Page? full = allocator.Allocate(32);
        Assert.NotNull(full);
    }

    // -------------------------------------------------------------------------
    // Combined alloc / dealloc cycles
    // -------------------------------------------------------------------------

    [Fact]
    public void AllocateDeallocate_RepeatedCycle_NeverFails()
    {
        // Allocating and immediately freeing the same block repeatedly must never
        // exhaust the pool or corrupt the free lists.
        BuddyAllocator allocator = MakeAllocator();
        for (int i = 0; i < 64; i++)
        {
            Page? page = allocator.Allocate(8);
            Assert.NotNull(page);
            allocator.Deallocate(page, 8);
        }
    }

    [Fact]
    public void AllocateDeallocate_InterleavedSizes_PoolRemainsConsistent()
    {
        // Interleave allocs and frees of different sizes, then verify the pool
        // can still satisfy a fresh full-pool request at the end.
        BuddyAllocator allocator = MakeAllocator();

        Page? a = allocator.Allocate(4);
        Page? b = allocator.Allocate(8);

        Assert.NotNull(a);
        Assert.NotNull(b);

        allocator.Deallocate(a, 4);          // free 4 B; b still held

        Page? c = allocator.Allocate(2);    // should reuse part of freed 4 B

        Assert.NotNull(c);

        allocator.Deallocate(b, 8);
        allocator.Deallocate(c, 2);

        // All blocks freed; pool must coalesce to full capacity
        Page? full = allocator.Allocate(32);
        Assert.NotNull(full);
    }

    [Fact]
    public void AllocateDeallocate_FillThenPartialFree_CorrectCapacityRemains()
    {
        // Fill with four 8 B blocks, free two of them, then verify exactly 16 B
        // is available (one 16 B allocation succeeds; a second must fail).
        BuddyAllocator allocator = MakeAllocator();
        Page? a = allocator.Allocate(8);
        Page? b = allocator.Allocate(8);
        Page? c = allocator.Allocate(8);
        Page? d = allocator.Allocate(8);

        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.NotNull(c);
        Assert.NotNull(d);

        allocator.Deallocate(a, 8);
        allocator.Deallocate(b, 8); // a and b should coalesce into 16 B

        // Exactly one 16 B block is free
        Page? first = allocator.Allocate(16);
        Assert.NotNull(first);

        Page? second = allocator.Allocate(16); // c and d still held
        Assert.Null(second);

        _ = c; _ = d;
    }

    [Fact]
    public void AllocateDeallocate_FragmentedFreeAndRealloc_MergesCorrectly()
    {
        // Allocate small blocks, free alternating ones, then free the remaining
        // ones and confirm the pool fully coalesces.
        BuddyAllocator allocator = MakeAllocator();
        Page[] addresses = new Page[8]; // eight 4 B blocks = 32 B
        for (int i = 0; i < 8; i++)
        {
            Page? temp = allocator.Allocate(4);
            Assert.NotNull(temp);
            addresses[i] = temp;
        }

        // Free even-indexed blocks (fragmented state)
        for (int i = 0; i < 8; i += 2)
        {
            allocator.Deallocate(addresses[i], 4);
        }

        // A 32 B request must still fail (odd-indexed blocks still held)
        Assert.Null(allocator.Allocate(32));

        // Free odd-indexed blocks — all buddies now freed, full coalesce expected
        for (int i = 1; i < 8; i += 2)
        {
            allocator.Deallocate(addresses[i], 4);
        }

        Page? full = allocator.Allocate(32);
        Assert.NotNull(full);
    }
}
