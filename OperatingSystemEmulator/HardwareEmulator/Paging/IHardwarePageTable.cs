
using HardwareEmulator.Utility;

namespace HardwareEmulator.Paging;

/// <summary>
/// Represents a Page Table with hardware-supported PTE access
/// </summary>
public interface IHardwarePageTable
{
    public PageTableEntry? Get(PFN PFN);
}
