using HardwareEmulator;
using HardwareEmulator.Enums;
using ISA;

namespace PrototypeOS;

public class MappedABIRegisters(Registers registers)
{
    public Registers BackingRegisters { get; } = registers;

    public ushort this[ABIRegister miscRegister] { get => BackingRegisters[(GPR)miscRegister]; set => BackingRegisters[(GPR)miscRegister] = value; }

    // Forwarding Properties
    public ushort PC { get => BackingRegisters.PC; set => BackingRegisters.PC = value; }
    public ushort this[GPR gprIndex] { get => BackingRegisters[gprIndex]; set => BackingRegisters[gprIndex] = value; }
    public ushort this[CSR csrIndex] { get => BackingRegisters[csrIndex]; set => BackingRegisters[csrIndex] = value; }

    public static void Copy(MappedABIRegisters source, MappedABIRegisters target)
    {
        target.PC = source.PC;
        foreach (GPR gpr in Enum.GetValues<GPR>())
        {
            target[gpr] = source[gpr];
        }
        foreach (CSR csr in Enum.GetValues<CSR>())
        {
            target[csr] = source[csr];
        }
    }
    public MappedABIRegisters Clone()
    {
        MappedABIRegisters clone = new(new Registers());
        Copy(this, clone);
        return clone;
    }
}
