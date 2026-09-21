using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace PrototypeOS;

public class MappedABIRegisters(IRegisters registers)
{
    public IRegisters BackingRegisters { get; } = registers;

    /// <summary>
    /// Wraps the CPU's live register file. Every instance built this way aliases the same registers.
    /// </summary>
    public MappedABIRegisters(Hardware hardware)
        : this(hardware.CPU.Registers)
    { }

    /// <summary>
    /// Wraps a fresh buffer that no other view can reach, suitable for saving a process' context into.
    /// </summary>
    public static MappedABIRegisters CreateDetached() => new(new DetachedRegisters());

    public uint this[ABIRegister miscRegister]
    {
        get => BackingRegisters[(GPR)miscRegister];
        set => BackingRegisters[(GPR)miscRegister] = value;
    }

    // Forwarding Properties
    public uint PC { get => BackingRegisters.PC; set => BackingRegisters.PC = value; }
    public uint this[GPR gprIndex] { get => BackingRegisters[gprIndex]; set => BackingRegisters[gprIndex] = value; }
    public uint this[CSR csrIndex] { get => BackingRegisters[csrIndex]; set => BackingRegisters[csrIndex] = value; }

    public static void Copy(MappedABIRegisters source, MappedABIRegisters target)
    {
        target.PC = source.PC;

        // skip x0 since it's always 0
        for (int i = 1; i < Constants.GPRCount; i++)
        {
            target[(GPR)i] = source[(GPR)i];
        }
        foreach (CSR csr in Enum.GetValues<CSR>())
        {
            // global CSRs are machine-wide, not part of a process' context
            if (GlobalCSRSet.Set.Contains(csr))
            {
                continue;
            }
            target[csr] = source[csr];
        }
    }
    public MappedABIRegisters Clone()
    {
        MappedABIRegisters clone = CreateDetached();
        Copy(this, clone);
        return clone;
    }
}
