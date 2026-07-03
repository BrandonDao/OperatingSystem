using HardwareEmulator.Enums;
using ISA;

namespace HardwareEmulator;

public interface IRegisters
{
    public uint PC { get; set; }

    public uint this[GPR gprIndex] { get; set; }
    public uint this[CSR csrIndex] { get; set; }
}
