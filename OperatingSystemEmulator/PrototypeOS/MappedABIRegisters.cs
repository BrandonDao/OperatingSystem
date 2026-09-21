using HardwareEmulator;
using HardwareEmulator.Enums;
using ISA;

namespace PrototypeOS;

/// <summary>
/// A view onto the CPU's register file that adds ABI names on top of the raw GPRs.
/// It owns no storage, so every instance built from the same <see cref="Hardware"/> refers to the
/// same registers. Saving and restoring a process' context goes through
/// <see cref="SavedContext"/>, never between two of these.
/// </summary>
public class MappedABIRegisters(Hardware hardware)
{
    public Registers BackingRegisters { get; } = hardware.CPU.Registers;

    public uint this[ABIRegister miscRegister]
    {
        get => BackingRegisters[(GPR)miscRegister];
        set => BackingRegisters[(GPR)miscRegister] = value;
    }

    // Forwarding Properties
    public uint PC { get => BackingRegisters.PC; set => BackingRegisters.PC = value; }
    public uint this[GPR gprIndex] { get => BackingRegisters[gprIndex]; set => BackingRegisters[gprIndex] = value; }
    public uint this[CSR csrIndex] { get => BackingRegisters[csrIndex]; set => BackingRegisters[csrIndex] = value; }
}
