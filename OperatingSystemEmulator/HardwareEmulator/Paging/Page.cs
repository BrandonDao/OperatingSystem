namespace HardwareEmulator.Paging;

/// <summary>
/// Physical Page
/// </summary>
public class Page(uint address)
{
    public static int Size { get; set; } = Utility.Config.PageSize;

    public uint Address { get; } = address;
    public int RefCount { get; set; } = 0;

    /// <summary>
    /// Page Frame Number
    /// </summary>
    public ushort PFN { get; } = AddrToPFN(address);

    public static ushort AddrToPFN(uint address) => (ushort)(address / Size);
}