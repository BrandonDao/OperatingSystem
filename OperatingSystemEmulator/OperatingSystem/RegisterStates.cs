using HardwareEmulator;
using HardwareEmulator.Enums;

namespace OperatingSystem;

public class RegisterStates : MemoryBacked, IRegisters
{
    private readonly Memory<ushort> gprBackingMemory;
    private readonly Memory<ushort> csrBackingMemory;

    public RegisterStates(Hardware hardware, int startAddress)
        : base(hardware.Memory, startAddress, IRegisters.TotalCount)
    {
        gprBackingMemory = BackingMemory[..Constants.GPRCount];
        csrBackingMemory = BackingMemory[Constants.GPRCount..];
    }

    public ushort this[int index]
    {
        get => gprBackingMemory.Span[index];
        set => gprBackingMemory.Span[index] = value;
    }

    public PrivilegeMode KMode
    {
        get => (PrivilegeMode)csrBackingMemory.Span[0];
        set => csrBackingMemory.Span[0] = (ushort)value;
    }
    public ushort KProcessPtr
    {
        get => csrBackingMemory.Span[1];
        set => csrBackingMemory.Span[1] = value;
    }
    public ushort PC
    {
        get => csrBackingMemory.Span[2];
        set => csrBackingMemory.Span[2] = value;
    }
    public ushort TPC
    {
        get => csrBackingMemory.Span[3];
        set => csrBackingMemory.Span[3] = value;
    }
    public ushort TVec
    {
        get => csrBackingMemory.Span[4];
        set => csrBackingMemory.Span[4] = value;
    }
    public TrapCause TCause
    {
        get => (TrapCause)csrBackingMemory.Span[5];
        set => csrBackingMemory.Span[5] = (ushort)value;
    }
}
