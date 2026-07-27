using HardwareEmulator.Paging;
using HardwareEmulator.Utility;

namespace PrototypeOS.Memory;

public class FlatPageTable(uint pageCount) : IPageTable
{
    private readonly PageTableEntry[] entries = new PageTableEntry[pageCount];

    public PageTableEntry? Get(PFN PFN) => entries[PFN];

    public void Set(PFN PFN, PageTableEntry PTE) => entries[PFN] = PTE;
}
