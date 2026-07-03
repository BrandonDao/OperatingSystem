using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace OperatingSystem;

public class RegisterStates : MemoryBacked, IRegisters
{
    public static ushort Size { get; } = (ushort)(4 * (Constants.GPRCount + Enum.GetValues<CSR>().Length));

    private readonly Memory<byte> gprBackingMemory;
    private readonly Memory<byte> csrBackingMemory;

    /*  Memory Layout
        PC
        GPRs
        CSRs
    */

    public RegisterStates(Memory<byte> backingMemory)
        : base(backingMemory,
               start: 0,
               length: Size)
    {
        if(backingMemory.Length < Size)
        {
            throw new ArgumentException($"Backing memory must be at least {Size} bytes long.");
        }

        const ushort gprOffset = 4; // PC takes up 4 bytes
        const ushort csrOffset = gprOffset + 4 * Constants.GPRCount;

        gprBackingMemory = BackingMemory[gprOffset..csrOffset];
        csrBackingMemory = BackingMemory[csrOffset..];
    }

    public uint PC
    {
        get => csrBackingMemory.ReadI32(0);
        set => csrBackingMemory.WriteI32(0, value);
    }
    public uint this[GPR gprIndex]
    {
        get => gprBackingMemory.ReadI32((int)gprIndex);
        set => gprBackingMemory.WriteI32((int)gprIndex, value);
    }
    public uint this[CSR csrIndex]
    {
        get => csrBackingMemory.ReadI32((int)csrIndex);
        set => csrBackingMemory.WriteI32((int)csrIndex, value);
    }
    public uint this[ABIRegister miscIndex]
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
