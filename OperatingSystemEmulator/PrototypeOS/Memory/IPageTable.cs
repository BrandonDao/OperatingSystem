using HardwareEmulator.Paging;
using HardwareEmulator.Utility;

namespace PrototypeOS.Memory;

public interface IPageTable : IHardwarePageTable
{
    public void Set(PFN PFN, PageTableEntry PTE);
}
