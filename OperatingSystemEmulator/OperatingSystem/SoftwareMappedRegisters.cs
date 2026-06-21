using HardwareEmulator;
using HardwareEmulator.Enums;
using ISA;

namespace OperatingSystem;

public class SoftwareMappedRegisters(Registers registers)
{
    private readonly Registers registers = registers;

    public ushort this[ArgumentRegister argumentIndex]
    {
        get => registers[(GPR)argumentIndex];
        set => registers[(GPR)argumentIndex] = value;
    }
    public ushort this[MiscRegister miscRegister]
    {
        get => registers[(GPR)miscRegister];
        set => registers[(GPR)miscRegister] = value;
    }

    // Forwarding Properties
    public ushort PC { get => registers.PC; set => registers.PC = value; }
    public ushort this[GPR gprIndex] { get => registers[gprIndex]; set => registers[gprIndex] = value; }
    public ushort this[CSR csrIndex] { get => registers[csrIndex]; set => registers[csrIndex] = value; }
}
