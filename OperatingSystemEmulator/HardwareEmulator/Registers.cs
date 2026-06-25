using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace HardwareEmulator;

public class GlobalCSRs
{
    private readonly Dictionary<GlobalCSR, ushort> CSRs;

    public GlobalCSRs()
    {
        CSRs = Enum.GetValues<GlobalCSR>().ToDictionary(csr => csr, csr => (ushort)0);
    }

    public ushort this[GlobalCSR csrIndex]
    {
        get => CSRs[csrIndex];
        set => CSRs[csrIndex] = value;
    }
}

public class Registers : IRegisters
{
    private readonly Memory<ushort> GPRs;
    private readonly Dictionary<CSR, ushort> CSRs;

    public Registers()
    {
        GPRs = new ushort[Constants.GPRCount];
        CSRs = Enum.GetValues<CSR>().ToDictionary(csr => csr, csr => (ushort)0);
    }

    public ushort PC { get; set; }

    public ushort this[CSR csrIndex]
    {
        get => CSRs[csrIndex];
        set => CSRs[csrIndex] = value;
    }
    public ushort this[GPR gprIndex]
    {
        get => GPRs.Span[(int)gprIndex];
        set => GPRs.Span[(int)gprIndex] = value;
    }
}
