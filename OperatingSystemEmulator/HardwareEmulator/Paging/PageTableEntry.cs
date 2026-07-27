
using HardwareEmulator.Utility;

namespace HardwareEmulator.Paging;

[Flags]
public enum PTEFlags : byte
{
    Read = 1 << 0,
    Write = 1 << 1,
    Execute = 1 << 2,

    /// <summary>
    /// Set when the page is present / valid in the page table. 
    /// </summary>
    Valid = 1 << 7
}

public class PageTableEntry
{
    /// <summary>
    /// Page Frame Number
    /// </summary>
    public PFN PFN { get; set; }
    public PTEFlags Flags { get; set; }

    public static bool operator ==(PageTableEntry lhs, PageTableEntry rhs) => lhs.Equals(rhs);
    public static bool operator !=(PageTableEntry lhs, PageTableEntry rhs) => !(lhs == rhs);

    public override bool Equals(object? obj)
    {
        if (obj is not PageTableEntry other)
        {
            return false;
        }

        return PFN == other.PFN && Flags == other.Flags;
    }
    public override int GetHashCode() => HashCode.Combine(PFN, Flags);
}