using HardwareEmulator.Paging;
using HardwareEmulator.Utility;
using PrototypeOS.Memory;

namespace PrototypeOSTests;

public static class PageTableImplementations
{
    public static uint PageCount => ushort.MaxValue + 1;

    private static readonly Dictionary<string, Func<IPageTable>> Factories = new()
    {
        [nameof(FlatPageTable)] = () => new FlatPageTable(PageCount)
    };

    public static TheoryData<string> Names
        => new(Factories.Keys.Count >= 0
            ? [.. Factories.Keys]
            : []);

    public static IPageTable Create(string implementationName) => Factories[implementationName]();
}

public class IPageTableTests
{
    [Theory]
    [MemberData(nameof(PageTableImplementations.Names), MemberType = typeof(PageTableImplementations))]
    public void Get_OnEmptyPageTable_ReturnsNull(string implementationName)
    {
        IPageTable pageTable = PageTableImplementations.Create(implementationName);

        PageTableEntry? result = pageTable.Get((PFN)1);

        Assert.Null(result);
    }

    [Theory]
    [MemberData(nameof(PageTableImplementations.Names), MemberType = typeof(PageTableImplementations))]
    public void Set_ThenGet_ReturnsMatchingEntry(string implementationName)
    {
        IPageTable pageTable = PageTableImplementations.Create(implementationName);
        PFN pfn = (PFN)7;
        PageTableEntry entry = new() { PFN = pfn, Flags = PTEFlags.Read | PTEFlags.Write };

        pageTable.Set(pfn, entry);
        PageTableEntry? result = pageTable.Get(pfn);

        Assert.NotNull(result);
        Assert.True(entry == result);
    }

    [Theory]
    [MemberData(nameof(PageTableImplementations.Names), MemberType = typeof(PageTableImplementations))]
    public void Set_CalledTwiceForSamePfn_LastWriteWins(string implementationName)
    {
        IPageTable pageTable = PageTableImplementations.Create(implementationName);
        PFN pfn = (PFN)3;
        pageTable.Set(pfn, new PageTableEntry { PFN = pfn, Flags = PTEFlags.Read });
        PageTableEntry updated = new() { PFN = pfn, Flags = PTEFlags.Write | PTEFlags.Execute };

        pageTable.Set(pfn, updated);
        PageTableEntry? result = pageTable.Get(pfn);

        Assert.NotNull(result);
        Assert.True(updated == result);
    }

    [Theory]
    [MemberData(nameof(PageTableImplementations.Names), MemberType = typeof(PageTableImplementations))]
    public void Set_DifferentPfns_AreStoredIndependently(string implementationName)
    {
        IPageTable pageTable = PageTableImplementations.Create(implementationName);
        PFN pfnA = (PFN)1;
        PFN pfnB = (PFN)2;
        PageTableEntry entryA = new() { PFN = pfnA, Flags = PTEFlags.Read };
        PageTableEntry entryB = new() { PFN = pfnB, Flags = PTEFlags.Write | PTEFlags.Valid };

        pageTable.Set(pfnA, entryA);
        pageTable.Set(pfnB, entryB);

        PageTableEntry? resultA = pageTable.Get(pfnA);
        PageTableEntry? resultB = pageTable.Get(pfnB);

        Assert.NotNull(resultA);
        Assert.NotNull(resultB);
        Assert.True(entryA == resultA);
        Assert.True(entryB == resultB);
    }

    [Theory]
    [MemberData(nameof(PageTableImplementations.Names), MemberType = typeof(PageTableImplementations))]
    public void Get_ForPfnNeverSet_ReturnsNullEvenAfterOtherEntriesExist(string implementationName)
    {
        IPageTable pageTable = PageTableImplementations.Create(implementationName);
        pageTable.Set((PFN)5, new PageTableEntry { PFN = (PFN)5, Flags = PTEFlags.Valid });

        PageTableEntry? result = pageTable.Get((PFN)6);

        Assert.Null(result);
    }

    [Theory]
    [MemberData(nameof(PageTableImplementations.Names), MemberType = typeof(PageTableImplementations))]
    public void Set_ThenGet_WorksForBoundaryPfnValues(string implementationName)
    {
        IPageTable pageTable = PageTableImplementations.Create(implementationName);
        ushort[] boundaryValues = [ushort.MinValue, 1, (ushort.MaxValue - 1), ushort.MaxValue];

        foreach (ushort raw in boundaryValues)
        {
            PFN pfn = (PFN)raw;
            PageTableEntry entry = new() { PFN = pfn, Flags = PTEFlags.Execute };

            pageTable.Set(pfn, entry);
            PageTableEntry? result = pageTable.Get(pfn);

            Assert.NotNull(result);
            Assert.True(entry == result);
        }
    }

    [Theory]
    [MemberData(nameof(PageTableImplementations.Names), MemberType = typeof(PageTableImplementations))]
    public void Set_OverwritingFlags_UpdatesFlagsOnly(string implementationName)
    {
        IPageTable pageTable = PageTableImplementations.Create(implementationName);
        PFN pfn = (PFN)10;
        pageTable.Set(pfn, new PageTableEntry { PFN = pfn, Flags = PTEFlags.Valid });

        PageTableEntry readOnlyEntry = new() { PFN = pfn, Flags = PTEFlags.Read | PTEFlags.Valid };
        pageTable.Set(pfn, readOnlyEntry);
        PageTableEntry? result = pageTable.Get(pfn);

        Assert.NotNull(result);
        Assert.True(result!.Flags.HasFlag(PTEFlags.Read));
        Assert.True(result.Flags.HasFlag(PTEFlags.Valid));
        Assert.False(result.Flags.HasFlag(PTEFlags.Write));
        Assert.False(result.Flags.HasFlag(PTEFlags.Execute));
    }
}