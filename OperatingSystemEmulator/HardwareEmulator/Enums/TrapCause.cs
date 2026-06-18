namespace HardwareEmulator.Enums;

[Flags]
public enum TrapCause : ushort
{
    SysCall = 1 << 0,
    InstructionAccessFault = 1 << 1,
    IllegalInstruction = 1 << 2,
    LoadAccessFault = 1 << 3,
    StoreAccessFault = 1 << 4,
}
