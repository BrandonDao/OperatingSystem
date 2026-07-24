namespace HardwareEmulator.Utility;

/// <summary>
/// Page Frame Number
/// </summary>
public readonly struct PFN(ushort value)
{
    private readonly ushort value = value;

    // PFN -> Integral Types
    public static implicit operator ushort(PFN pfn) => pfn.value;
    public static implicit operator uint(PFN pfn) => pfn.value;
    public static implicit operator ulong(PFN pfn) => pfn.value;

    // Integral Types -> PFN
    public static explicit operator PFN(ushort value) => new(value);

    public static explicit operator PFN(uint value)
        => value <= ushort.MaxValue
            ? new PFN((ushort)value)
            : throw new ArgumentOutOfRangeException(nameof(value), "Value exceeds the maximum value for PFN.");

    public static explicit operator PFN(int value)
        => value is >= 0 and <= ushort.MaxValue
            ? new PFN((ushort)value)
            : throw new ArgumentOutOfRangeException(nameof(value));

    public static explicit operator PFN(ulong value)
        => value is >= 0 and <= ushort.MaxValue
            ? new PFN((ushort)value)
            : throw new ArgumentOutOfRangeException(nameof(value), "Value exceeds the maximum value for PFN.");

    public static explicit operator PFN(long value)
        => value is >= 0 and <= ushort.MaxValue
            ? new PFN((ushort)value)
            : throw new ArgumentOutOfRangeException(nameof(value));
}