using HardwareEmulator.Utility;

namespace HardwareEmulator.Paging;

/// <summary>
/// Physical Page
/// </summary>
public class Page(uint address)
{
    public static int Size { get; set; } = Config.PageSize;

    public uint Address { get; } = address;
    public int RefCount { get; set; } = 0;

    /// <summary>
    /// Page Frame Number
    /// </summary>
    public PFN PFN { get; } = AddrToPFN(address);

    public static PFN AddrToPFN(uint address) => (PFN)(address / Size);
}