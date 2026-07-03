using HardwareEmulator.Utility;
using HardwareEmulator.Utility.DebugLoggers;
using ISA;

namespace HardwareEmulator;

public class Registers(Hardware hardware) : IRegisters
{
    private class RegistersDebugLogger(Hardware hardware)
        : DebugLogger(hardware, hardware.DebugLogOutput)
    {
        public override void Log(string message) => base.Log("Registers", message);
    }

    private readonly RegistersDebugLogger debugLogger = new(hardware);

    private readonly Memory<uint> GPRs = new uint[Constants.GPRCount];
    private readonly Dictionary<CSR, uint> CSRs
        = Enum.GetValues<CSR>()
            .Where(csr => !GlobalCSRSet.Set.Contains(csr))
            .ToDictionary(csr => csr, csr => (uint)0);

    private static readonly Dictionary<CSR, uint> globalCSRs;
    static Registers() => globalCSRs = GlobalCSRSet.Set.ToDictionary(csr => csr, csr => (uint)0);


    public uint PC { get; set; }

    public uint this[CSR csrIndex]
    {
        get
        {
            if (GlobalCSRSet.Set.Contains(csrIndex))
            {
                return globalCSRs[csrIndex];
            }
            return CSRs[csrIndex];
        }
        set
        {
            if (GlobalCSRSet.Set.Contains(csrIndex))
            {
                globalCSRs[csrIndex] = value;
                return;
            }
            CSRs[csrIndex] = value;
        }
    }
    public uint this[GPR gprIndex]
    {
        get => GPRs.Span[(int)gprIndex];
        set
        {
            if (gprIndex == GPR.Zero)
            {
                debugLogger.Log($"Attempted to write to the Zero register, which is read-only. Ignoring write of value {value}.");
                return;
            }
            GPRs.Span[(int)gprIndex] = value;
        }
    }
}
