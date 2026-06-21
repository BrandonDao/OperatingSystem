using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace OperatingSystem;

public class RegisterStates : MemoryBacked, IRegisters
{
    public static ushort Size { get; } = (ushort)(2 * (Constants.GPRCount + Enum.GetValues<CSR>().Length));

    private readonly Memory<byte> gprBackingMemory;
    private readonly Memory<byte> csrBackingMemory;

    /*  Memory Layout
        PC
        GPRs
        CSRs
    */

    public RegisterStates(Hardware hardware, int startAddress)
        : base(hardware.Memory,
               startAddress,
               length: Size)
    {
        const ushort gprOffset = 2 * 1; // PC takes up 2 bytes
        const ushort csrOffset = gprOffset + 2 * Constants.GPRCount;

        gprBackingMemory = BackingMemory[gprOffset..csrOffset];
        csrBackingMemory = BackingMemory[csrOffset..];
    }

    public ushort PC
    {
        get => csrBackingMemory.ReadI16(0);
        set => csrBackingMemory.WriteI16(0, value);
    }
    public ushort this[GPR gprIndex]
    {
        get => gprBackingMemory.ReadI16((int)gprIndex);
        set => gprBackingMemory.WriteI16((int)gprIndex, value);
    }
    public ushort this[CSR csrIndex]
    {
        get => csrBackingMemory.ReadI16((int)csrIndex);
        set => csrBackingMemory.WriteI16((int)csrIndex, value);
    }
    public ushort this[MiscRegister miscIndex]
    {
        get => this[(GPR)miscIndex];
        set => this[(GPR)miscIndex] = value;
    }

    public static void CopyState(IRegisters source, IRegisters destination)
    {
        destination.PC = source.PC;

        for (int i = 0; i < Constants.GPRCount; i++)
        {
            destination[(GPR)i] = source[(GPR)i];
        }
        foreach (CSR csr in Enum.GetValues<CSR>())
        {
            destination[csr] = source[csr];
        }
    }
}
