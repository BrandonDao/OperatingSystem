using HardwareEmulator.Enums;

namespace HardwareEmulator;

public class Registers() : IRegisters
{
    protected Memory<ushort> GPRs = new ushort[Constants.GPRCount];

    public ushort this[int index]
    {
        get => GPRs.Span[index];
        set => GPRs.Span[index] = value;
    }

    public ushort KProcessPtr { get; set; }
    public ushort PC { get; set; }
    public ushort TPC { get; set; }
    public ushort TVec { get; set; }
    public TrapCause TCause { get; set; }
}
