using HardwareEmulator.Enums;

namespace HardwareEmulator;

public interface IRegisters
{
    // To fix: hardcoded count
    public const int TotalCount = Constants.GPRCount + 6;

    public ushort this[int index] { get; set; }

    public ushort KProcessPtr { get; set; }
    public ushort PC { get; set; }

    /// <summary>
    /// Trap Program Counter (PC value to return to after handling a trap)
    /// </summary>
    public ushort TPC { get; set; }
    /// <summary>
    /// Trap Vector (address of the trap handler)
    /// </summary>
    public ushort TVec { get; set; }
    /// <summary>
    /// Trap Cause (reason for the trap)
    /// </summary>
    public TrapCause TCause { get; set; }
}
