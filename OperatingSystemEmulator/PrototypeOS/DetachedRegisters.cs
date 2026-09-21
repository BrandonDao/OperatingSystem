using HardwareEmulator;
using HardwareEmulator.Utility;
using ISA;

namespace PrototypeOS;

/// <summary>
/// A register file that is not backed by any hardware. Used as the per-process save area
/// so that a context switch has somewhere to save to and restore from.
/// </summary>
public class DetachedRegisters : IRegisters
{
    private readonly uint[] GPRs = new uint[Constants.GPRCount];
    private readonly Dictionary<CSR, uint> CSRs
        = Enum.GetValues<CSR>()
            .Where(csr => !GlobalCSRSet.Set.Contains(csr))
            .ToDictionary(csr => csr, csr => (uint)0);

    public uint PC { get; set; }

    public uint this[CSR csrIndex]
    {
        get => GlobalCSRSet.Set.Contains(csrIndex)
            ? throw new InvalidOperationException($"CSR {csrIndex} is machine-global and has no per-process copy.")
            : CSRs[csrIndex];
        set
        {
            if (GlobalCSRSet.Set.Contains(csrIndex))
            {
                throw new InvalidOperationException($"CSR {csrIndex} is machine-global and has no per-process copy.");
            }
            CSRs[csrIndex] = value;
        }
    }
    public uint this[GPR gprIndex]
    {
        get => GPRs[(int)gprIndex];
        set
        {
            // x0 is hardwired to 0
            if (gprIndex == GPR.Zero)
            {
                return;
            }
            GPRs[(int)gprIndex] = value;
        }
    }
}
