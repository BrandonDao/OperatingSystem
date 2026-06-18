using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;

namespace OperatingSystem;

public class RegisterStates : MemoryBacked, IRegisters
{
    private readonly Memory<byte> gprBackingMemory;
    private readonly Memory<byte> csrBackingMemory;

    /*  Memory Layout
        PC
        GPRs
        CSRs
    */

    public RegisterStates(Hardware hardware, int startAddress)
        : base(hardware.Memory, startAddress, Constants.GPRCount + Enum.GetValues<CSR>().Length)
    {
        const int gprOffset = 1;
        const int csrOffset = gprOffset + Constants.GPRCount;

        gprBackingMemory = BackingMemory[1..gprOffset];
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
}
