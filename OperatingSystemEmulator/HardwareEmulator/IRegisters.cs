using HardwareEmulator.Enums;
using ISA;

namespace HardwareEmulator;

public interface IRegisters
{
    public ushort PC { get; set; }

    public ushort this[GPR gprIndex] { get; set; }
    public ushort this[CSR csrIndex] { get; set; }
}
